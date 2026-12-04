namespace SistemaBusqueda.Models
{
    public class ProyectoIntegrante
    {
        public int Id { get; set; }

        public int ProyectoId { get; set; }

        public string NombreIntegrante { get; set; } = string.Empty;
    }
}