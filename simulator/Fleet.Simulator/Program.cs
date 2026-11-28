using System.Diagnostics;
using System.Text;
using Fleet.Simulator;

var apiBaseUrl = args.Length > 0 ? args[0] : "http://localhost:5000";

using var httpClient = new HttpClient
{
    BaseAddress = new Uri(apiBaseUrl),
    Timeout = TimeSpan.FromSeconds(5)
};

using var cancellation = new CancellationTokenSource();
Console.CancelKeyPress += (_, eventArgs) =>
{
    eventArgs.Cancel = true;
    cancellation.Cancel();
};

SimulatedVehicle[] vehicles =
[
    new("VH-001", 4.7110, -74.0721, VehicleBehavior.Moving),
    new("VH-002", 4.6500, -74.1000, VehicleBehavior.Moving),
    new("VH-003", 4.6097, -74.0817, VehicleBehavior.Parked),
    new("VH-004", 4.6800, -74.0500, VehicleBehavior.LosesSignal)
];

Console.WriteLine($"Simulador enviando datos a {apiBaseUrl}. Presiona Ctrl+C para detener.");

var elapsed = Stopwatch.StartNew();

try
{
    await Task.WhenAll(vehicles.Select(vehicle =>
        RunVehicleAsync(vehicle, httpClient, elapsed, cancellation.Token)));
}
catch (OperationCanceledException)
{
    // Cancelación esperada al presionar Ctrl+C.
}

Console.WriteLine("Simulador detenido.");

static async Task RunVehicleAsync(
    SimulatedVehicle vehicle, HttpClient httpClient, Stopwatch elapsed, CancellationToken cancellationToken)
{
    while (!cancellationToken.IsCancellationRequested)
    {
        if (vehicle.IsTransmitting(elapsed.Elapsed))
        {
            vehicle.Advance();
            await SendReadingAsync(vehicle, httpClient, cancellationToken);
        }

        var secondsUntilNextReading = Random.Shared.Next(3, 6);
        await Task.Delay(TimeSpan.FromSeconds(secondsUntilNextReading), cancellationToken);
    }
}

static async Task SendReadingAsync(
    SimulatedVehicle vehicle, HttpClient httpClient, CancellationToken cancellationToken)
{
    var (json, isValid) = PayloadFactory.Create(vehicle);
    using var content = new StringContent(json, Encoding.UTF8, "application/json");
    var payloadKind = isValid ? "válido  " : "INVÁLIDO";

    try
    {
        using var response = await httpClient.PostAsync("/gps", content, cancellationToken);
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {vehicle.Id} {payloadKind} → {(int)response.StatusCode}");
    }
    catch (HttpRequestException exception)
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {vehicle.Id} sin conexión con la API: {exception.Message}");
    }
    catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {vehicle.Id} la API no respondió a tiempo.");
    }
}