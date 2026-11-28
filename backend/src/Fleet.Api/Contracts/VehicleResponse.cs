namespace Fleet.Api.Contracts
{
    public sealed record VehicleResponse(
    string VehicleId,
    double LastLat,
    double LastLng,
    DateTimeOffset LastSeen,
    string Status);
}
