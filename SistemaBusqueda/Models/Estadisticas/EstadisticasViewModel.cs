namespace SistemaBusqueda.Models.Estadisticas
{
    public class EstadisticasViewModel
    {
        public List<string> Asesores { get; set; } = new();

        public List<EstadisticaAnualDto> ProyectosPorAnioAsesor { get; set; } = new();

        public List<EstadisticaAnualDto> LineasPorAnioAsesor { get; set; } = new();

        public List<EstadisticaAnualDto> EvolucionAnual { get; set; } = new();

        public List<EstadisticaCategoriaDto> ProyectosPorCategoria { get; set; } = new();

        public List<EstadisticaCategoriaDto> LineasPorArea { get; set; } = new();

        public List<EstadisticaCategoriaDto> InformesPorDestinatario { get; set; } = new();

        public string? AsesorSeleccionado { get; set; }

        public string? RolSeleccionado { get; set; }

        public int AnioActual { get; set; }
    }
}
