using Fleet.Api.Domain;

namespace Fleet.Api.Services
{
    public sealed record GpsReadingValidationResult(
        GpsReading? Reading,
        Dictionary<string, string[]> Errors)
    {
        public bool IsValid => Errors.Count == 0;

        public static GpsReadingValidationResult Success(GpsReading reading) =>
            new(reading, []);

        public static GpsReadingValidationResult Failure(Dictionary<string, string[]> errors) =>
            new(null, errors);
    }
}
