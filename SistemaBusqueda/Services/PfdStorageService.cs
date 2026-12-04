using Microsoft.AspNetCore.Http;
namespace SistemaBusqueda.Services
{
    public class PdfStorageService
    {
        private readonly IWebHostEnvironment _environment;

        private const long MaxFileSize = 50 * 1024 * 1024;

        public PdfStorageService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> GuardarPdfAsync(
            IFormFile archivo,
            string tipo,
            int numero,
            int año)
        {
            // Validar que exista archivo
            if (archivo == null || archivo.Length == 0)
            {
                throw new ArgumentException("No se recibió ningún archivo PDF.");
            }

            // Validar tamaño
            if (archivo.Length > MaxFileSize)
            {
                throw new ArgumentException(
                    "El archivo supera el tamaño máximo permitido de 50 MB.");
            }

            // Validar extensión
            string extension =
                Path.GetExtension(archivo.FileName);

            if (!extension.Equals(
                    ".pdf",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "Solo se permiten archivos PDF.");
            }

            // Determinar carpeta y prefijo
            string carpeta;
            string prefijo;

            switch (tipo.ToLower())
            {
                case "proyecto":

                    carpeta = "proyectos";
                    prefijo = "PROY";

                    break;

                case "linea":

                    carpeta = "lineas-investigacion";
                    prefijo = "LIN";

                    break;

                case "informe":

                    carpeta = "informes";
                    prefijo = "INF";

                    break;

                default:

                    throw new ArgumentException(
                        "Tipo de documento no válido.");
            }

            // Ruta física de la carpeta
            string carpetaDestino = Path.Combine(
                _environment.WebRootPath,
                "documentos",
                carpeta,
                año.ToString());

            // Crear carpeta si no existe
            Directory.CreateDirectory(carpetaDestino);

            // Generar nombre automático
            string nombreArchivo =
                $"{prefijo}-{numero:D4}.pdf";

            // Ruta física completa
            string rutaCompleta = Path.Combine(
                carpetaDestino,
                nombreArchivo);

            // Guardar archivo
            using (var stream = new FileStream(
                rutaCompleta,
                FileMode.Create))
            {
                await archivo.CopyToAsync(stream);
            }

            // Ruta que posteriormente guardaremos en SQL Server
            return Path.Combine(
                "documentos",
                carpeta,
                año.ToString(),
                nombreArchivo
            ).Replace("\\", "/");
        }
    }
}