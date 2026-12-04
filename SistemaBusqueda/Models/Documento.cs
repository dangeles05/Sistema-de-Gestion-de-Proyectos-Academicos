using System.ComponentModel.DataAnnotations;

namespace SistemaBusqueda.Models
{
    public class Documento
    {
        public int Id { get; set; }

        [Required]
        public string TipoDocumento { get; set; } = string.Empty;

        [Required]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public byte MesDocumento { get; set; }

        [Required]
        public short AnioDocumento { get; set; }

        [Required]
        public string RutaDocumento { get; set; } = string.Empty;

        public DateTime FechaRegistro { get; set; }
    }
}