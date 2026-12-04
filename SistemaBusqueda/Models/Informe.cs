using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaBusqueda.Models
{
    public class Informe
    {
        public int Id { get; set; }

        public int DocumentoId { get; set; }

        [NotMapped]
        [Required]
        public string Nombre { get; set; } = string.Empty;

        [Display(Name = "Código o Folio")]
        public string CodigoFolio { get; set; } = string.Empty;

        [NotMapped]
        [Required]
        [Display(Name = "Fecha")]
        public string Fecha { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Autor / Responsable")]
        public string AutorResponsable { get; set; } = string.Empty;

        [Required]
        public string Destinatario { get; set; } = string.Empty;

        [NotMapped]
        public string? RutaDocumento { get; set; }
    }
}