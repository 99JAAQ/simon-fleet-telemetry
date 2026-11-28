using Fleet.Api.Domain;

namespace Fleet.Api.Contracts
{
    public sealed record GpsReadingResponse(string VehicleId, double Lat, double Lng, DateTimeOffset Timestamp)
    {
        public static GpsReadingResponse FromReading(GpsReading reading) =>
            new(reading.VehicleId, reading.Latitude, reading.Longitude, reading.Timestamp);
    }
}
