namespace TransportePublico.DTOs
{
    public class CrearConductorDTO
    {
        public string IdConductor { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string NumeroLicencia { get; set; } = string.Empty;
    }

    public class ActualizarConductorDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public string NumeroLicencia { get; set; } = string.Empty;
    }

    public class AsignarConductorDTO
    {
        public string IdConductor { get; set; } = string.Empty;
        public string IdBus { get; set; } = string.Empty;
    }
}
