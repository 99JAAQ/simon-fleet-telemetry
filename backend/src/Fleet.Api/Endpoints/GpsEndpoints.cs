using System.Text.Json;
using Fleet.Api.Contracts;
using Fleet.Api.Services;
using Fleet.Api.Storage;

namespace Fleet.Api.Endpoints;

public static class GpsEndpoints
{
    public static IEndpointRouteBuilder MapGpsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/gps", RegisterReadingAsync);
        return app;
    }

    private static async Task<IResult> RegisterReadingAsync(HttpRequest request, IVehicleRepository repository)
    {
        using var document = await TryParseJsonAsync(request.Body, request.HttpContext.RequestAborted);
        if (document is null)
        {
            return Results.ValidationProblem(
                new Dictionary<string, string[]> { ["body"] = ["El cuerpo de la petición no es un JSON válido."] },
                title: "Datos inválidos");
        }

        var validation = GpsReadingValidator.Validate(document.RootElement);
        if (!validation.IsValid)
            return Results.ValidationProblem(validation.Errors, title: "Datos inválidos");

        var reading = validation.Reading!;
        repository.AddReading(reading);

        return Results.Created(
            $"/vehicles/{Uri.EscapeDataString(reading.VehicleId)}",
            GpsReadingResponse.FromReading(reading));
    }

    private static async Task<JsonDocument?> TryParseJsonAsync(Stream body, CancellationToken cancellationToken)
    {
        try
        {
            return await JsonDocument.ParseAsync(body, cancellationToken: cancellationToken);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}