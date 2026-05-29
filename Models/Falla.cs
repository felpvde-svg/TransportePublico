namespace TransportePublico.Models
{
    public class Falla
    {
        // Tipos posibles: "Motor", "Frenos", "Neumatico", "Electrico", "Carroceria", "Otro"
        // Gravedad posible: "Baja", "Media", "Alta"
        public string IdFalla { get; set; } = string.Empty;
        public string IdBus { get; set; } = string.Empty;
        public string IdConductor { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Gravedad { get; set; } = "Baja";
        public bool Resuelta { get; set; } = false;
        public DateTime Fecha { get; set; } = DateTime.Now;
    }
}
