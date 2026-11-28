using Fleet.Api.Domain;

namespace Fleet.Api.Storage
{
    public sealed class InMemoryVehicleRepository : IVehicleRepository
    {
        private const int MaxReadingsVehicle = 100;

        private readonly Dictionary<string, List<GpsReading>> _readingsByVehicle =
            new(StringComparer.OrdinalIgnoreCase);

        private readonly Lock _lock = new();

        public void AddReading(GpsReading reading)
        {
            lock (_lock)
            {
                if(!_readingsByVehicle.TryGetValue(reading.VehicleId, out var readings))
                {
                    readings = [];
                    _readingsByVehicle[reading.VehicleId] = readings;
                }

                readings.Add(reading);

                if (readings.Count > MaxReadingsVehicle)
                    readings.RemoveAt(0);
            }
        }

        public IReadOnlyList<GpsReading>? GetReadings(string vehicleId)
        {
            lock (_lock)
            {
                return _readingsByVehicle.TryGetValue(vehicleId, out var readings)
                    ? readings.ToList()
                    : null;
            }
        }

        public IReadOnlyDictionary<string, IReadOnlyList<GpsReading>> GetAll()
        {
            lock (_lock)
            {
                return _readingsByVehicle.ToDictionary(
                    entry => entry.Key,
                    entry => (IReadOnlyList<GpsReading>)entry.Value.ToList());
            }
        }

        public bool Delete(string vehicleId)
        {
            lock (_lock)
            {
                return _readingsByVehicle.Remove(vehicleId);
            }
        }
    }
}
