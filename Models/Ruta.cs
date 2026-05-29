namespace TransportePublico.Models
{
    public class Ruta
    {
        public string IdRuta { get; set; } = string.Empty;
        public string Origen { get; set; } = string.Empty;
        public string Destino { get; set; } = string.Empty;
        public List<string> Paradas { get; set; } = new();
        public double DistanciaKm { get; set; }
        public int TiempoEstimadoMin { get; set; }
        public List<string> HorariosSalida { get; set; } = new(); // Formato "HH:mm"
    }
}
