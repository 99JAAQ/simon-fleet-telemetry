namespace Fleet.Api.Domain
{
    public sealed record GpsReading(
        string VehicleId, 
        double Latitude, 
        double Longitude, 
        DateTimeOffset Timestamp);
}
