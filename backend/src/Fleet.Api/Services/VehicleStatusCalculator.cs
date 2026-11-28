using Fleet.Api.Domain;

namespace Fleet.Api.Services
{
    public sealed class VehicleStatusCalculator
    {
        public static readonly TimeSpan NoSignalLimit = TimeSpan.FromMinutes(2);
        public static readonly TimeSpan MovementWindow = TimeSpan.FromSeconds(60);
        public const double MovementLimitInMeters = 10;

        public VehicleStatus Calculate(IReadOnlyList<GpsReading> readings,DateTimeOffset now)                                                               
        {
            if(readings.Count == 0)
                throw new ArgumentException("Se necesita al menos una lectura", nameof(readings));     
            

            var orderedReadings = readings.OrderBy(reading => reading.Timestamp).ToList();
            var lastReading = orderedReadings[^1];

            if (now - lastReading.Timestamp > NoSignalLimit)
                return VehicleStatus.NoSignal;

            var windowStart = now - MovementWindow;

            return HasMovedSince(orderedReadings, windowStart)
                ? VehicleStatus.Moving
                : VehicleStatus.Stopped;
        }

        private static bool HasMovedSince(List<GpsReading> orderedReadings, DateTimeOffset windowStart)
        {
            for (var i = 1; i < orderedReadings.Count; i++)
            {
                var current = orderedReadings[i];
                if (current.Timestamp < windowStart)
                    continue;

                var previous = orderedReadings[i - 1];
                if (GeoDistance.InMeters(previous, current) > MovementLimitInMeters)
                    return true;
            }

            return false;
        }
    }
}
