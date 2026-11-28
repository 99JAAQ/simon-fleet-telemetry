using Fleet.Api.Domain;

namespace Fleet.Api.Storage
{
    public interface IVehicleRepository
    {
        void AddReading(GpsReading reading);
        IReadOnlyList<GpsReading>? GetReadings(string vehicleId);
        IReadOnlyDictionary<string, IReadOnlyList<GpsReading>> GetAll();
        bool Delete(string vehicleId);

    }
}
