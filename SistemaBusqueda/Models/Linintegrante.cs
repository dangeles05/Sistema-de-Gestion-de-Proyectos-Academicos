namespace SistemaBusqueda.Models
{
    public class Linintegrante
    {
        public int Id { get; set; }

        public int LineaInvestigacionId { get; set; }

        public string NombreIntegrante { get; set; } = string.Empty;
    }
}