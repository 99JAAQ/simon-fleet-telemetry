
using System.Globalization;
using System.Text.Json;
using Fleet.Api.Domain;

namespace Fleet.Api.Services
{
    public static class GpsReadingValidator
    {
        private static readonly string[] Iso8601Formats =
        [
            "yyyy-MM-ddTHH:mm:ssK",
            "yyyy-MM-ddTHH:mm:ss.FFFFFFFK"
        ];

        public static GpsReadingValidationResult Validate(JsonElement body)
        {
            var errors = new Dictionary<string, string[]>();

            if (body.ValueKind != JsonValueKind.Object)
            {
                errors["body"] = ["El cuerpo de la petición debe ser un objeto JSON."];
                return GpsReadingValidationResult.Failure(errors);
            }

            var vehicleId = ReadVehicleId(body, errors);
            var latitude = ReadCoordinate(body, "lat", -90, 90, errors);
            var longitude = ReadCoordinate(body, "lng", -180, 180, errors);
            var timestamp = ReadTimestamp(body, errors);

            if (errors.Count > 0)
                return GpsReadingValidationResult.Failure(errors);

            var reading = new GpsReading(vehicleId!, latitude!.Value, longitude!.Value, timestamp!.Value);
            return GpsReadingValidationResult.Success(reading);
        }

        private static string? ReadVehicleId(JsonElement body, Dictionary<string, string[]> errors)
        {
            const string field = "vehicle_id";

            if (!TryGetRequiredField(body, field, errors, out var value))
                return null;

            if (value.ValueKind != JsonValueKind.String)
            {
                errors[field] = [$"El campo {field} debe ser un texto."];
                return null;
            }

            var text = value.GetString();
            if (string.IsNullOrWhiteSpace(text))
            {
                errors[field] = [$"El campo {field} no puede estar vacío."];
                return null;
            }

            return text.Trim();
        }

        private static double? ReadCoordinate(
            JsonElement body, string field, double min, double max, Dictionary<string, string[]> errors)
        {
            if (!TryGetRequiredField(body, field, errors, out var value))
                return null;

            if (value.ValueKind != JsonValueKind.Number)
            {
                errors[field] = [$"El campo {field} debe ser numérico."];
                return null;
            }

            var number = value.GetDouble();
            if (number < min || number > max)
            {
                errors[field] = [$"El campo {field} debe estar entre {min} y {max}."];
                return null;
            }

            return number;
        }

        private static DateTimeOffset? ReadTimestamp(JsonElement body, Dictionary<string, string[]> errors)
        {
            const string field = "timestamp";

            if (!TryGetRequiredField(body, field, errors, out var value))
                return null;

            if (value.ValueKind == JsonValueKind.String
                && DateTimeOffset.TryParseExact(
                    value.GetString(),
                    Iso8601Formats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal,
                    out var timestamp))
            {
                return timestamp;
            }

            errors[field] = [$"El campo {field} debe tener formato ISO 8601 (ej: 2025-06-01T10:00:00Z)."];
            return null;
        }

        private static bool TryGetRequiredField(
            JsonElement body, string field, Dictionary<string, string[]> errors, out JsonElement value)
        {
            if (body.TryGetProperty(field, out value) && value.ValueKind != JsonValueKind.Null)
                return true;

            errors[field] = [$"El campo {field} es obligatorio."];
            return false;
        }
    }
}
