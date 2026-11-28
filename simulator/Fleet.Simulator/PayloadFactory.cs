using System.Globalization;
using System.Text.Json;

namespace Fleet.Simulator;

public static class PayloadFactory
{
    private const double InvalidPayloadProbability = 0.10;
    private const int InvalidPayloadVariants = 6;

    public static (string Json, bool IsValid) Create(SimulatedVehicle vehicle)
    {
        return Random.Shared.NextDouble() < InvalidPayloadProbability
            ? (CreateInvalid(vehicle), false)
            : (CreateValid(vehicle), true);
    }

    private static string CreateValid(SimulatedVehicle vehicle) =>
        JsonSerializer.Serialize(new
        {
            vehicle_id = vehicle.Id,
            lat = vehicle.Latitude,
            lng = vehicle.Longitude,
            timestamp = CurrentTimestamp()
        });

    private static string CreateInvalid(SimulatedVehicle vehicle) =>
        Random.Shared.Next(InvalidPayloadVariants) switch
        {
            0 => JsonSerializer.Serialize(new { vehicle_id = vehicle.Id, lng = vehicle.Longitude, timestamp = CurrentTimestamp() }),
            1 => JsonSerializer.Serialize(new { vehicle_id = vehicle.Id, lat = 123.45, lng = vehicle.Longitude, timestamp = CurrentTimestamp() }),
            2 => JsonSerializer.Serialize(new { vehicle_id = vehicle.Id, lat = "no-es-numero", lng = vehicle.Longitude, timestamp = CurrentTimestamp() }),
            3 => JsonSerializer.Serialize(new { vehicle_id = "", lat = vehicle.Latitude, lng = vehicle.Longitude, timestamp = CurrentTimestamp() }),
            4 => JsonSerializer.Serialize(new { vehicle_id = vehicle.Id, lat = vehicle.Latitude, lng = vehicle.Longitude, timestamp = "ayer a las 3" }),
            _ => $"{{ \"vehicle_id\": \"{vehicle.Id}\", \"lat\": "
        };

    private static string CurrentTimestamp() =>
        DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture);
}