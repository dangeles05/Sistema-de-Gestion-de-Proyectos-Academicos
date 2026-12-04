using System.Collections.Generic;
namespace SistemaBusqueda.Models
{
    public class DashboardViewModel
    {
        public int TotalProyectos { get; set; }

        public int TotalLineasInvestigacion { get; set; }

        public int TotalInformes { get; set; }

        public List<Documento> DocumentosRecientes { get; set; } = new();
    }
}