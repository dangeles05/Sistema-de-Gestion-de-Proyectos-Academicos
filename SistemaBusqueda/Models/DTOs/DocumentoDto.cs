namespace SistemaBusqueda.Models.DTOs
{
    public class DocumentoDto
    {
        public int Id { get; set; }
        public string TipoDocumento { get; set; } = string.Empty;

        public string Nombre { get; set; } = string.Empty;
        
        public byte MesDocumento { get; set; }

        public short AnioDocumento { get; set; }

        public string RutaDocumento { get; set; } = string.Empty;
    }
}