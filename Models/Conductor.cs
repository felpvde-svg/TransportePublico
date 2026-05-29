namespace TransportePublico.Models
{
    public class Conductor
    {
        public string IdConductor { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string NumeroLicencia { get; set; } = string.Empty;
        public string? IdBusAsignado { get; set; }
    }
}
