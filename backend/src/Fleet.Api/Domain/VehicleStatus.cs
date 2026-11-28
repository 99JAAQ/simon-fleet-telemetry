namespace Fleet.Api.Domain
{
    public enum VehicleStatus
    {
        Moving,
        Stopped,
        NoSignal
    }

    public static class VehicleStatusExtensions
    {
        public static string ToDsiplayText(this VehicleStatus status) => status switch
        {
            VehicleStatus.Moving => "En movimiento",
            VehicleStatus.Stopped => "Detenido",
            VehicleStatus.NoSignal => "Sin señal",
            _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Estado no encontrado")
        };
    }
}
