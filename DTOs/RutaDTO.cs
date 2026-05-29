namespace TransportePublico.DTOs
{
    public class CrearRutaDTO
    {
        public string IdRuta { get; set; } = string.Empty;
        public string Origen { get; set; } = string.Empty;
        public string Destino { get; set; } = string.Empty;
        public double DistanciaKm { get; set; }
        public int TiempoEstimadoMin { get; set; }
        public List<string> Paradas { get; set; } = new();
        public List<string> HorariosSalida { get; set; } = new();
    }

    public class ActualizarRutaDTO
    {
        public string Origen { get; set; } = string.Empty;
        public string Destino { get; set; } = string.Empty;
        public double DistanciaKm { get; set; }
        public int TiempoEstimadoMin { get; set; }
        public List<string> Paradas { get; set; } = new();
        public List<string> HorariosSalida { get; set; } = new();
    }
}
