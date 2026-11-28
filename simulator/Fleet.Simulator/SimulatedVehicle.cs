namespace Fleet.Simulator;

public enum VehicleBehavior
{
    Moving,
    Parked,
    LosesSignal
}

public sealed class SimulatedVehicle(string id, double latitude, double longitude, VehicleBehavior behavior)
{
    private const double MinLatitude = 4.60;
    private const double MaxLatitude = 4.75;
    private const double MinLongitude = -74.20;
    private const double MaxLongitude = -73.95;

    private const double MinStepInDegrees = 0.0002;
    private const double MaxStepInDegrees = 0.0006;

    private static readonly TimeSpan SignalLossAfter = TimeSpan.FromSeconds(60);

    public string Id { get; } = id;
    public double Latitude { get; private set; } = latitude;
    public double Longitude { get; private set; } = longitude;

    public bool IsTransmitting(TimeSpan elapsed) =>
        behavior != VehicleBehavior.LosesSignal || elapsed < SignalLossAfter;

    public void Advance()
    {
        if (behavior == VehicleBehavior.Parked)
            return;

        Latitude = Math.Clamp(Latitude + RandomStep(), MinLatitude, MaxLatitude);
        Longitude = Math.Clamp(Longitude + RandomStep(), MinLongitude, MaxLongitude);
    }

    private static double RandomStep()
    {
        var magnitude = MinStepInDegrees + Random.Shared.NextDouble() * (MaxStepInDegrees - MinStepInDegrees);
        var direction = Random.Shared.Next(2) == 0 ? -1 : 1;
        return magnitude * direction;
    }
}