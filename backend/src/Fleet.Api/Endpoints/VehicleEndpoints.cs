using Fleet.Api.Contracts;
using Fleet.Api.Domain;
using Fleet.Api.Services;
using Fleet.Api.Storage;
using System.Runtime.CompilerServices;

namespace Fleet.Api.Endpoints
{
    public static class VehicleEndpoints
    {

        private static readonly TimeSpan StreamCheckInterval = TimeSpan.FromSeconds(1);
        public static IEndpointRouteBuilder MapVehicleEndpoints(this IEndpointRouteBuilder app)
        {
            var vehicles = app.MapGroup("/vehicles");
            vehicles.MapGet("/stream", Stream);

            vehicles.MapGet("/", GetAll);
            vehicles.MapGet("/{id}", GetById);
            vehicles.MapDelete("/{id}", Delete);

            

            return app;
        }

        private static IResult GetAll(
        IVehicleRepository repository, VehicleStatusCalculator calculator, TimeProvider timeProvider)
        {
                return Results.Ok(BuildVehicleList(repository, calculator, timeProvider.GetUtcNow()));
        }

        private static IResult GetById(
            string id, IVehicleRepository repository, VehicleStatusCalculator calculator, TimeProvider timeProvider)
        {
            var readings = repository.GetReadings(id);
            if (readings is null)
                return VehicleNotFound(id);

            return Results.Ok(ToResponse(readings, calculator, timeProvider.GetUtcNow()));
        }

        private static IResult Delete(string id, IVehicleRepository repository)
        {
            return repository.Delete(id)
                ? Results.NoContent()
                : VehicleNotFound(id);
        }

        private static VehicleResponse ToResponse(
            IReadOnlyList<GpsReading> readings, VehicleStatusCalculator calculator, DateTimeOffset now)
        {
            var lastReading = readings.MaxBy(reading => reading.Timestamp)!;
            var status = calculator.Calculate(readings, now);

            return new VehicleResponse(
                lastReading.VehicleId,
                lastReading.Latitude,
                lastReading.Longitude,
                lastReading.Timestamp,
                status.ToDsiplayText());
        }

        private static List<VehicleResponse> BuildVehicleList(
        IVehicleRepository repository, VehicleStatusCalculator calculator, DateTimeOffset now) =>
        repository.GetAll()
            .Select(entry => ToResponse(entry.Value, calculator, now))
            .OrderBy(vehicle => vehicle.VehicleId)
            .ToList();

        private static IResult VehicleNotFound(string id) =>
            Results.Problem(
                title: "Vehículo no encontrado",
                detail: $"No existe un vehículo con id '{id}'.",
                statusCode: StatusCodes.Status404NotFound);


        /// =================== SSE =====================================
        private static IResult Stream(
        IVehicleRepository repository,
        VehicleStatusCalculator calculator,
        TimeProvider timeProvider,
        CancellationToken cancellationToken)
        {
            var changes = StreamVehicleChangesAsync(repository, calculator, timeProvider, cancellationToken);
            return TypedResults.ServerSentEvents(changes, eventType: "vehicles");
        }

        private static async IAsyncEnumerable<List<VehicleResponse>> StreamVehicleChangesAsync(
            IVehicleRepository repository,
            VehicleStatusCalculator calculator,
            TimeProvider timeProvider,
            [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            List<VehicleResponse>? lastSent = null;
            using var timer = new PeriodicTimer(StreamCheckInterval, timeProvider);

            do
            {
                var current = BuildVehicleList(repository, calculator, timeProvider.GetUtcNow());

                if (lastSent is null || !lastSent.SequenceEqual(current))
                {
                    lastSent = current;
                    yield return current;
                }
            }
            while (await timer.WaitForNextTickAsync(cancellationToken));
        }
    }
}
