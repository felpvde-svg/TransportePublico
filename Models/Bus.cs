namespace TransportePublico.Models
{
    public class Bus
    {
        // Estados posibles: "Disponible", "EnRuta", "Averiado", "EnMantenimiento"
        public string IdBus { get; set; } = string.Empty;
        public string Placa { get; set; } = string.Empty;
        public int Capacidad { get; set; }
        public string Estado { get; set; } = "Disponible";
        public string? IdConductorActual { get; set; }
    }
}
