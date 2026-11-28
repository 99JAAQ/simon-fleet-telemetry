using Fleet.Api.Domain;

namespace Fleet.Api.Services
{
    public static class GeoDistance
    {
        private const double EarthRadiusInMeters = 6_371_000;

        public static double InMeters(GpsReading from, GpsReading to)
        {
            var deltaLatitude = ToRadians(to.Latitude - from.Latitude);
            var deltaLongitude = ToRadians(to.Longitude - from.Longitude);

            var a = Math.Sin(deltaLatitude / 2) * Math.Sin(deltaLatitude / 2)
                  + Math.Cos(ToRadians(from.Latitude)) * Math.Cos(ToRadians(to.Latitude))
                  * Math.Sin(deltaLongitude / 2) * Math.Sin(deltaLongitude / 2);

            var centralAngle = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return EarthRadiusInMeters * centralAngle;
        }

        private static double ToRadians(double degrees) => degrees * Math.PI / 180;
    }
}
