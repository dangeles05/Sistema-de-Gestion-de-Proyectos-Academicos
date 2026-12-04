using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaBusqueda.Data;
using SistemaBusqueda.Models;

namespace SistemaBusqueda.Controllers
{
    public class BusquedaController : Controller
    {
        private readonly SGPAContext _context;

        public BusquedaController(SGPAContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            string? nombre,
            string? asesor,
            string? tipo,
            int? anio)
        {
            var consulta = _context.Documentos
                .AsNoTracking()
                .AsQueryable();

            // Filtrar por nombre
            if (!string.IsNullOrWhiteSpace(nombre))
            {
                consulta = consulta.Where(d =>
                    d.Nombre.Contains(nombre.Trim()));
            }

            // Guardar el asesor seleccionado para conservarlo en el formulario.
            ViewBag.AsesorSeleccionado = asesor;

            // Buscar por asesor en proyectos y líneas de investigación.
            if (!string.IsNullOrWhiteSpace(asesor))
            {
                asesor = asesor.Trim();

                consulta = consulta.Where(d =>
                    _context.Proyectos.Any(p =>
                        p.DocumentoId == d.Id &&
                        p.Asesor.Contains(asesor))
                    ||
                    _context.LineasInvestigacion.Any(l =>
                        l.DocumentoId == d.Id &&
                        l.Asesor.Contains(asesor))
                );
            }

            // Filtrar por tipo de documento
            if (!string.IsNullOrWhiteSpace(tipo))
            {
                consulta = consulta.Where(d =>
                    d.TipoDocumento == tipo);
            }

            // Filtrar por año
            if (anio.HasValue)
            {
                consulta = consulta.Where(d =>
                    d.AnioDocumento == anio.Value);
            }

            var documentos = await consulta
                .OrderByDescending(d => d.AnioDocumento)
                .ThenByDescending(d => d.MesDocumento)
                .ThenBy(d => d.Nombre)
                .ToListAsync();

            ViewBag.NombreBuscado = nombre;
            ViewBag.TipoBuscado = tipo;
            ViewBag.AnioBuscado = anio;

            return View("Buscar", documentos);
        }
    }
}