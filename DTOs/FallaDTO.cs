namespace TransportePublico.DTOs
{
    public class CrearFallaDTO
    {
        public string IdBus { get; set; } = string.Empty;
        public string IdConductor { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Gravedad { get; set; } = "Baja";
    }

    public class ActualizarFallaDTO
    {
        public string Tipo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Gravedad { get; set; } = string.Empty;
        public bool Resuelta { get; set; }
    }
}
