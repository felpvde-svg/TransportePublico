namespace TransportePublico.DTOs
{
    public class CrearBusDTO
    {
        public string IdBus { get; set; } = string.Empty;
        public string Placa { get; set; } = string.Empty;
        public int Capacidad { get; set; }
    }

    public class ActualizarBusDTO
    {
        public string Placa { get; set; } = string.Empty;
        public int Capacidad { get; set; }
        public string Estado { get; set; } = string.Empty;
    }
}
