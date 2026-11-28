using Fleet.Api.Contracts;
using Fleet.Api.Domain;
using Fleet.Api.Services;
using Fleet.Api.Storage;

namespace Fleet.Api.Endpoints
{
    public static class VehicleEndpoints
    {
        public static IEndpointRouteBuilder MapVehicleEndpoints(this IEndpointRouteBuilder app)
        {
            var vehicles = app.MapGroup("/vehicles");

            vehicles.MapGet("/", GetAll);
            vehicles.MapGet("/{id}", GetById);
            vehicles.MapDelete("/{id}", Delete);

            return app;
        }

        private static IResult GetAll(
            IVehicleRepository repository, VehicleStatusCalculator calculator, TimeProvider timeProvider)
        {
            var now = timeProvider.GetUtcNow();

            var vehicles = repository.GetAll()
                .Select(entry => ToResponse(entry.Value, calculator, now))
                .OrderBy(vehicle => vehicle.VehicleId)
                .ToList();

            return Results.Ok(vehicles);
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

        private static IResult VehicleNotFound(string id) =>
            Results.Problem(
                title: "Vehículo no encontrado",
                detail: $"No existe un vehículo con id '{id}'.",
                statusCode: StatusCodes.Status404NotFound);
    }
}
