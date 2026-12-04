using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaBusqueda.Models
{
    public class Linvestigacion
    {
        public int Id { get; set; }

        public int DocumentoId { get; set; }

        [Required(ErrorMessage = "El asesor es obligatorio.")]
        [StringLength(150)]
        [Display(Name = "Asesor")]
        public string Asesor { get; set; } = string.Empty;

        [StringLength(150)]
        [Display(Name = "Colaborador")]
        public string? Colaborador { get; set; }

        [NotMapped]
        [Required]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Área del conocimiento")]
        public string AreaConocimiento { get; set; } = string.Empty;

        [NotMapped]
        [Required]
        [Display(Name = "Fecha")]
        public string Fecha { get; set; } = string.Empty;

        [Required]
        public string Lider { get; set; } = string.Empty;

        [NotMapped]
        [Display(Name = "Integrante 1")]
        public string? Integrante1 { get; set; }

        [NotMapped]
        [Display(Name = "Integrante 2")]
        public string? Integrante2 { get; set; }

        [NotMapped]
        [Display(Name = "Integrante 3")]
        public string? Integrante3 { get; set; }

        [NotMapped]
        [Display(Name = "Integrante 4")]
        public string? Integrante4 { get; set; }

        [NotMapped]
        [Display(Name = "Integrante 5")]
        public string? Integrante5 { get; set; }

        [Required]
        [Display(Name = "Cuerpo Académico")]
        public string CuerpoAcademico { get; set; } = string.Empty;

        [NotMapped]
        public string? RutaDocumento { get; set; }
    }
}