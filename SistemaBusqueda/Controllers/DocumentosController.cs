using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaBusqueda.Data;
using SistemaBusqueda.Models;
using SistemaBusqueda.Models.DTOs;
using SistemaBusqueda.Services;

namespace SistemaBusqueda.Controllers
{
    public class DocumentosController : Controller
    {
        private readonly SGPAContext _context;
        private readonly PdfStorageService _pdfStorage;
        private readonly IWebHostEnvironment _environment;

        public DocumentosController(
            SGPAContext context,
            PdfStorageService pdfStorage,
            IWebHostEnvironment environment)
        {
            _context = context;
            _pdfStorage = pdfStorage;
            _environment = environment;
        }

        [HttpGet]
        public IActionResult SeleccionarTipo(string tipoDocumento)
        {
            switch (tipoDocumento)
            {
                case "Proyecto":
                    return RedirectToAction("Proyecto");

                case "Linvestigacion":
                    return RedirectToAction("Linvestigacion");

                case "Informe":
                    return RedirectToAction("Informe");

                default:
                    return RedirectToAction("Subir", "Home");
            }
        }

        public IActionResult Subir()
        {
            return View();
        }

        public IActionResult Proyecto()
        {
            return View();
        }

        // ---------------------------------------------- Proyecto ----------------------------------------------------

        [HttpPost]
        public async Task<IActionResult> GuardarProyecto(
            Proyecto proyecto,
            IFormFile archivo)
        {
            // Validar que se haya seleccionado un archivo
            if (archivo == null || archivo.Length == 0)
            {
                ModelState.AddModelError(
                    "archivo",
                    "Debe seleccionar un archivo PDF.");

                return View("Proyecto", proyecto);
            }

            // Validar que realmente sea PDF
            if (!Path.GetExtension(archivo.FileName)
                .Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(
                    "archivo",
                    "Solo se permiten archivos PDF.");

                return View("Proyecto", proyecto);
            }

            // Validar el tamaño máximo
            if (archivo.Length > 50 * 1024 * 1024)
            {
                ModelState.AddModelError(
                    "archivo",
                    "El archivo supera el tamaño máximo permitido de 50 MB.");

                return View("Proyecto", proyecto);
            }

            // Validar la fecha
            if (!DateTime.TryParseExact(
                proyecto.Fecha,
                "yyyy-MM",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime fecha))
            {
                ModelState.AddModelError(
                    nameof(proyecto.Fecha),
                    "Seleccione una fecha válida.");

                return View("Proyecto", proyecto);
            }

            // Si hay otros errores de validación
            if (!ModelState.IsValid)
            {
                return View("Proyecto", proyecto);
            }

            string? rutaGuardada = null;

            try
            {
                // Obtener el siguiente número de proyecto
                int numero = await ObtenerSiguienteNumeroAsync("Proyecto");

                // Guardar físicamente el PDF
                rutaGuardada = await _pdfStorage.GuardarPdfAsync(
                    archivo,
                    "proyecto",
                    numero,
                    fecha.Year);

                // Crear registro general del documento
                var documento = new Documento
                {
                    TipoDocumento = "Proyecto",
                    Nombre = proyecto.Nombre,
                    MesDocumento = (byte)fecha.Month,
                    AnioDocumento = (short)fecha.Year,
                    RutaDocumento = rutaGuardada,
                    FechaRegistro = DateTime.Now
                };

                _context.Documentos.Add(documento);

                // Guardamos primero Documento para obtener su Id
                await _context.SaveChangesAsync();

                // Crear registro específico del proyecto
                var nuevoProyecto = new Proyecto
                {
                    DocumentoId = documento.Id,
                    Asesor = proyecto.Asesor.Trim(),
                    Colaborador = string.IsNullOrWhiteSpace(proyecto.Colaborador)
                        ? null
                        : proyecto.Colaborador.Trim(),
                    Categoria = proyecto.Categoria,
                    Lider = proyecto.Lider,
                    HorasInvestigacion = proyecto.HorasInvestigacion
                };

                _context.Proyectos.Add(nuevoProyecto);

                await _context.SaveChangesAsync();

                // Guardar integrantes
                var integrantes = new[]
                {
                    proyecto.Integrante1,
                    proyecto.Integrante2,
                    proyecto.Integrante3,
                    proyecto.Integrante4,
                    proyecto.Integrante5
        };

                foreach (var integrante in integrantes)
                {
                    if (!string.IsNullOrWhiteSpace(integrante))
                    {
                        _context.ProyectoIntegrantes.Add(
                            new ProyectoIntegrante
                            {
                                ProyectoId = nuevoProyecto.Id,
                                NombreIntegrante = integrante.Trim()
                            });
                    }
                }

                await _context.SaveChangesAsync();

                TempData["MensajeExito"] =
                    "El proyecto se guardó correctamente.";

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                // Si el PDF ya se guardó pero algo falló después,
                // intentamos eliminarlo para no dejar archivos huérfanos.
                if (!string.IsNullOrEmpty(rutaGuardada))
                {
                    try
                    {
                        string rutaFisica = Path.Combine(
                            Directory.GetCurrentDirectory(),
                            "wwwroot",
                            rutaGuardada.Replace("/", Path.DirectorySeparatorChar.ToString()));

                        if (System.IO.File.Exists(rutaFisica))
                        {
                            System.IO.File.Delete(rutaFisica);
                        }
                    }
                    catch
                    {
                        // No ocultamos el error original.
                    }
                }

                ModelState.AddModelError(
                    "",
                    "Ocurrió un error al guardar el proyecto: " + ex.Message);

                return View("Proyecto", proyecto);
            }
        }

        // -------------------------------- Metodo para obtener numero de PDF -------------------------------------

        private async Task<int> ObtenerSiguienteNumeroAsync(string tipo)
        {
            var documentos = await _context.Documentos
                .Where(d => d.TipoDocumento == tipo)
                .Select(d => d.RutaDocumento)
                .ToListAsync();

            string prefijo = tipo switch
            {
                "Proyecto" => "PROY",
                "LineaInvestigacion" => "LIN",
                "Informe" => "INF",
                _ => throw new ArgumentException("Tipo de documento no válido.")
            };

            int mayorNumero = 0;

            foreach (var ruta in documentos)
            {
                if (string.IsNullOrWhiteSpace(ruta))
                    continue;

                string nombreArchivo = Path.GetFileNameWithoutExtension(ruta);

                if (nombreArchivo.StartsWith(prefijo + "-", StringComparison.OrdinalIgnoreCase))
                {
                    string numeroTexto = nombreArchivo[(prefijo.Length + 1)..];

                    if (int.TryParse(numeroTexto, out int numero))
                    {
                        if (numero > mayorNumero)
                            mayorNumero = numero;
                    }
                }
            }

            return mayorNumero + 1;
        }

// ---------------------------------------- Linea de Investigación -------------------------------------------------

        [HttpPost]
        public async Task<IActionResult> GuardarLineaInvestigacion(
            Linvestigacion linea,
            IFormFile archivo)
        {
            // Validar archivo
            if (archivo == null || archivo.Length == 0)
            {
                ModelState.AddModelError(
                    "archivo",
                    "Debe seleccionar un archivo PDF.");

                return View("Linvestigacion", linea);
            }

            // Validar extensión
            if (!Path.GetExtension(archivo.FileName)
                .Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(
                    "archivo",
                    "Solo se permiten archivos PDF.");

                return View("Linvestigacion", linea);
            }

            // Validar tamaño máximo
            if (archivo.Length > 50 * 1024 * 1024)
            {
                ModelState.AddModelError(
                    "archivo",
                    "El archivo supera el tamaño máximo permitido de 50 MB.");

                return View("Linvestigacion", linea);
            }

            // Validar fecha
            if (!DateTime.TryParseExact(
                linea.Fecha,
                "yyyy-MM",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime fecha))
            {
                ModelState.AddModelError(
                    nameof(linea.Fecha),
                    "Seleccione una fecha válida.");

                return View("Linvestigacion", linea);
            }

            // Validar el resto del modelo
            if (!ModelState.IsValid)
            {
                return View("Linvestigacion", linea);
            }

            string? rutaGuardada = null;

            try
            {
                // Obtener siguiente número
                int numero = await ObtenerSiguienteNumeroAsync("LineaInvestigacion");

                // Guardar PDF físicamente
                rutaGuardada = await _pdfStorage.GuardarPdfAsync(
                    archivo,
                    "linea",
                    numero,
                    fecha.Year);

                // Crear documento general
                var documento = new Documento
                {
                    TipoDocumento = "LineaInvestigacion",
                    Nombre = linea.Nombre,
                    MesDocumento = (byte)fecha.Month,
                    AnioDocumento = (short)fecha.Year,
                    RutaDocumento = rutaGuardada,
                    FechaRegistro = DateTime.Now
                };

                _context.Documentos.Add(documento);

                // Guardar para obtener DocumentoId
                await _context.SaveChangesAsync();

                // Crear línea de investigación
                var nuevaLinea = new Linvestigacion
                {
                    DocumentoId = documento.Id,
                    Asesor = linea.Asesor.Trim(),
                    Colaborador = string.IsNullOrWhiteSpace(linea.Colaborador)
                        ? null
                        : linea.Colaborador.Trim(),
                    AreaConocimiento = linea.AreaConocimiento,
                    CuerpoAcademico = linea.CuerpoAcademico,
                    Lider = linea.Lider
                };

                _context.LineasInvestigacion.Add(nuevaLinea);

                await _context.SaveChangesAsync();

                // Guardar integrantes
                var integrantes = new[]
                {
                    linea.Integrante1,
                    linea.Integrante2,
                    linea.Integrante3,
                    linea.Integrante4,
                    linea.Integrante5
                };

                foreach (var integrante in integrantes)
                {
                    if (!string.IsNullOrWhiteSpace(integrante))
                    {
                        _context.LineaIntegrantes.Add(
                            new Linintegrante
                            {
                                LineaInvestigacionId = nuevaLinea.Id,
                                NombreIntegrante = integrante.Trim()
                            });
                    }
                }

                await _context.SaveChangesAsync();

                TempData["MensajeExito"] =
                    "La línea de investigación se guardó correctamente.";

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                // Si el PDF se guardó pero posteriormente ocurrió un error,
                // intentamos eliminar el archivo para evitar archivos huérfanos.
                if (!string.IsNullOrEmpty(rutaGuardada))
                {
                    try
                    {
                        string rutaFisica = Path.Combine(
                            Directory.GetCurrentDirectory(),
                            "wwwroot",
                            rutaGuardada.Replace(
                                "/",
                                Path.DirectorySeparatorChar.ToString()));

                        if (System.IO.File.Exists(rutaFisica))
                        {
                            System.IO.File.Delete(rutaFisica);
                        }
                    }
                    catch
                    {
                        // Conservamos el error original.
                    }
                }

                string mensajeError = ex.InnerException?.Message ?? ex.Message;

                ModelState.AddModelError(
                    "",
                    "Ocurrió un error al guardar la línea de investigación: "
                    + mensajeError);

                return View("Linvestigacion", linea);
            }
        }

        // ----------------------------------- Informe -----------------------------------------------

        [HttpPost]
        public async Task<IActionResult> GuardarInforme(
    Informe informe,
    IFormFile archivo)
        {
            // Validar archivo
            if (archivo == null || archivo.Length == 0)
            {
                ModelState.AddModelError(
                    "archivo",
                    "Debe seleccionar un archivo PDF.");

                return View("Informe", informe);
            }

            // Validar extensión
            if (!Path.GetExtension(archivo.FileName)
                .Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(
                    "archivo",
                    "Solo se permiten archivos PDF.");

                return View("Informe", informe);
            }

            // Validar tamaño máximo
            if (archivo.Length > 50 * 1024 * 1024)
            {
                ModelState.AddModelError(
                    "archivo",
                    "El archivo supera el tamaño máximo permitido de 50 MB.");

                return View("Informe", informe);
            }

            // Validar fecha
            if (!DateTime.TryParseExact(
                informe.Fecha,
                "yyyy-MM",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime fecha))
            {
                ModelState.AddModelError(
                    nameof(informe.Fecha),
                    "Seleccione una fecha válida.");

                return View("Informe", informe);
            }

            // Validar el resto del modelo
            if (!ModelState.IsValid)
            {
                return View("Informe", informe);
            }

            string? rutaGuardada = null;

            try
            {
                // Obtener siguiente número de informe
                int numero = await ObtenerSiguienteNumeroAsync("Informe");

                // Guardar PDF físicamente
                rutaGuardada = await _pdfStorage.GuardarPdfAsync(
                    archivo,
                    "informe",
                    numero,
                    fecha.Year);

                // Crear registro general
                var documento = new Documento
                {
                    TipoDocumento = "Informe",
                    Nombre = informe.Nombre,
                    MesDocumento = (byte)fecha.Month,
                    AnioDocumento = (short)fecha.Year,
                    RutaDocumento = rutaGuardada,
                    FechaRegistro = DateTime.Now
                };

                _context.Documentos.Add(documento);

                // Guardar para obtener DocumentoId
                await _context.SaveChangesAsync();

                // Crear registro específico del informe
                var nuevoInforme = new Informe
                {
                    DocumentoId = documento.Id,
                    CodigoFolio = informe.CodigoFolio,
                    AutorResponsable = informe.AutorResponsable,
                    Destinatario = informe.Destinatario
                };

                _context.Informes.Add(nuevoInforme);

                await _context.SaveChangesAsync();

                TempData["MensajeExito"] =
                    "El informe se guardó correctamente.";

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                // Si el PDF se guardó pero posteriormente ocurrió un error,
                // intentamos eliminarlo para evitar archivos huérfanos.
                if (!string.IsNullOrEmpty(rutaGuardada))
                {
                    try
                    {
                        string rutaFisica = Path.Combine(
                            Directory.GetCurrentDirectory(),
                            "wwwroot",
                            rutaGuardada.Replace(
                                "/",
                                Path.DirectorySeparatorChar.ToString()));

                        if (System.IO.File.Exists(rutaFisica))
                        {
                            System.IO.File.Delete(rutaFisica);
                        }
                    }
                    catch
                    {
                        // Conservamos el error original.
                    }
                }

                string mensajeError = ex.InnerException?.Message ?? ex.Message;

                ModelState.AddModelError(
                    "",
                    "Ocurrió un error al guardar el informe: "
                    + mensajeError);

                return View("Informe", informe);
            }
        }

        // --------------------------------------- Contexto JSON -----------------------------------------------

        [HttpGet]
        public async Task<IActionResult> GetJsonDoc()
        {
            var documentos = await _context.Documentos
                .Select(d => new DocumentoDto
                {
                    Id = d.Id,
                    TipoDocumento = d.TipoDocumento,
                    Nombre = d.Nombre,
                    MesDocumento = d.MesDocumento,
                    AnioDocumento = d.AnioDocumento,
                    RutaDocumento = d.RutaDocumento
                })
                .ToListAsync();

            return Json(documentos);
        }

// ----------------------------- Metodo para ver el PDF almacenado ---------------------------------------

        [HttpGet]
        public async Task<IActionResult> ShowPdf(int id)
        {
            var documento = await _context.Documentos
                .FirstOrDefaultAsync(d => d.Id == id);

            if (documento == null)
            {
                return NotFound("El documento no existe.");
            }

            if (string.IsNullOrWhiteSpace(documento.RutaDocumento))
            {
                return NotFound("El documento no tiene un PDF asociado.");
            }

            string rutaFisica = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                documento.RutaDocumento.Replace(
                    "/",
                    Path.DirectorySeparatorChar.ToString()));

            if (!System.IO.File.Exists(rutaFisica))
            {
                return NotFound("El archivo PDF no se encuentra en el servidor.");
            }

            byte[] archivo = await System.IO.File.ReadAllBytesAsync(rutaFisica);

            return File(
                archivo,
                "application/pdf");
        }


        [HttpGet]
        public async Task<IActionResult> ListaDocumentos(
            int? anio,
            int? mes,
            string? tipo,
            string? orden)
        {
            // El total general no cambia aunque se apliquen filtros.
            ViewBag.TotalDocumentos = await _context.Documentos
                .AsNoTracking()
                .CountAsync();

            // Obtener los años disponibles para el filtro.
            ViewBag.AniosDisponibles = await _context.Documentos
                .AsNoTracking()
                .Select(d => d.AnioDocumento)
                .Distinct()
                .OrderByDescending(a => a)
                .ToListAsync();

            // Guardar las selecciones para mantenerlas en pantalla.
            ViewBag.AnioSeleccionado = anio;
            ViewBag.MesSeleccionado = mes;
            ViewBag.TipoSeleccionado = tipo ?? "";
            ViewBag.OrdenSeleccionado = orden ?? "fechaDesc";

            var consulta = _context.Documentos
                .AsNoTracking()
                .AsQueryable();

            // Filtro por año.
            if (anio.HasValue)
            {
                consulta = consulta.Where(d => d.AnioDocumento == anio.Value);
            }

            // Filtro por mes.
            if (mes.HasValue)
            {
                consulta = consulta.Where(d => d.MesDocumento == mes.Value);
            }

            // Filtro por tipo de documento.
            if (!string.IsNullOrWhiteSpace(tipo))
            {
                consulta = consulta.Where(d => d.TipoDocumento == tipo);
            }

            // Ordenamiento.
            switch (orden)
            {
                case "fechaAsc":
                    consulta = consulta
                        .OrderBy(d => d.AnioDocumento)
                        .ThenBy(d => d.MesDocumento)
                        .ThenBy(d => d.Nombre);
                    break;

                case "nombreAsc":
                    consulta = consulta
                        .OrderBy(d => d.Nombre)
                        .ThenBy(d => d.Id);
                    break;

                case "nombreDesc":
                    consulta = consulta
                        .OrderByDescending(d => d.Nombre)
                        .ThenByDescending(d => d.Id);
                    break;

                default:
                    // Más recientes primero.
                    consulta = consulta
                        .OrderByDescending(d => d.AnioDocumento)
                        .ThenByDescending(d => d.MesDocumento)
                        .ThenByDescending(d => d.FechaRegistro)
                        .ThenByDescending(d => d.Id);
                    break;
            }

            var documentos = await consulta.ToListAsync();

            return View(documentos);
        }


        // ------------------------------------- Eliminar Documento -------------------------------------------------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var documento = await _context.Documentos
                .FirstOrDefaultAsync(d => d.Id == id);

            if (documento == null)
            {
                TempData["MensajeError"] =
                    "El documento que intentas eliminar no existe.";

                return RedirectToAction(nameof(ListaDocumentos));
            }

            // Comprobar que la ruta del archivo esté dentro de la carpeta
            // de documentos del sistema.
            string carpetaDocumentos = Path.GetFullPath(
                Path.Combine(_environment.WebRootPath, "documentos"))
                + Path.DirectorySeparatorChar;

            string rutaFisica = Path.GetFullPath(
                Path.Combine(
                    _environment.WebRootPath,
                    documento.RutaDocumento.Replace(
                        '/',
                        Path.DirectorySeparatorChar)));

            if (!rutaFisica.StartsWith(
                    carpetaDocumentos,
                    StringComparison.OrdinalIgnoreCase))
            {
                TempData["MensajeError"] =
                    "No se pudo verificar la ubicación del PDF.";

                return RedirectToAction(nameof(ListaDocumentos));
            }

            try
            {
                // Iniciar una transacción para coordinar los cambios en SQL Server.
                await using var transaccion =
                    await _context.Database.BeginTransactionAsync();

                // 1. Eliminar el registro específico de Proyecto y sus integrantes.
                var proyecto = await _context.Proyectos
                    .FirstOrDefaultAsync(p => p.DocumentoId == id);

                if (proyecto != null)
                {
                    var integrantesProyecto = await _context.ProyectoIntegrantes
                        .Where(i => i.ProyectoId == proyecto.Id)
                        .ToListAsync();

                    _context.ProyectoIntegrantes.RemoveRange(integrantesProyecto);
                    _context.Proyectos.Remove(proyecto);
                }

                // 2. Eliminar el registro de Línea de investigación y sus integrantes.
                var linea = await _context.LineasInvestigacion
                    .FirstOrDefaultAsync(l => l.DocumentoId == id);

                if (linea != null)
                {
                    var integrantesLinea = await _context.LineaIntegrantes
                        .Where(i => i.LineaInvestigacionId == linea.Id)
                        .ToListAsync();

                    _context.LineaIntegrantes.RemoveRange(integrantesLinea);
                    _context.LineasInvestigacion.Remove(linea);
                }

                // 3. Eliminar el registro específico de Informe, si existe.
                var informe = await _context.Informes
                    .FirstOrDefaultAsync(i => i.DocumentoId == id);

                if (informe != null)
                {
                    _context.Informes.Remove(informe);
                }

                // 4. Eliminar el registro general del documento.
                _context.Documentos.Remove(documento);

                await _context.SaveChangesAsync();

                // 5. Eliminar el PDF físico, si todavía existe.
                if (System.IO.File.Exists(rutaFisica))
                {
                    System.IO.File.Delete(rutaFisica);
                }

                // Confirmar los cambios de base de datos.
                await transaccion.CommitAsync();

                TempData["MensajeExito"] =
                    "El documento y su PDF se eliminaron correctamente.";
            }
            catch (Exception)
            {
                TempData["MensajeError"] =
                    "No se pudo completar la eliminación. " +
                    "Verifica que el archivo no esté en uso y vuelve a intentarlo.";
            }

            return RedirectToAction(nameof(ListaDocumentos));
        }

// -----------------------------------------------------------------------------------------------------------

        public IActionResult Informe()
        {
            return View();
        }

        public IActionResult Linvestigacion()
        {
            return View();
        }
    }
}