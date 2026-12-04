
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaBusqueda.Data;
using SistemaBusqueda.Models.Estadisticas;

namespace SistemaBusqueda.Controllers
{
    public class EstadisticasController : Controller
    {
        private readonly SGPAContext _context;

        public EstadisticasController(SGPAContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? asesor, string? rol)
        {
            int anioActual = DateTime.Now.Year;

            // Obtener personas registradas como asesor o colaborador.
            var asesoresProyectos = await _context.Proyectos
                .AsNoTracking()
                .Where(p => p.Asesor != null && p.Asesor.Trim() != "")
                .Select(p => p.Asesor!.Trim())
                .Distinct()
                .ToListAsync();

            var asesoresLineas = await _context.LineasInvestigacion
                .AsNoTracking()
                .Where(l => l.Asesor != null && l.Asesor.Trim() != "")
                .Select(l => l.Asesor!.Trim())
                .Distinct()
                .ToListAsync();

            var colaboradoresProyectos = await _context.Proyectos
                .AsNoTracking()
                .Where(p => p.Colaborador != null && p.Colaborador.Trim() != "")
                .Select(p => p.Colaborador!.Trim())
                .Distinct()
                .ToListAsync();

            var colaboradoresLineas = await _context.LineasInvestigacion
                .AsNoTracking()
                .Where(l => l.Colaborador != null && l.Colaborador.Trim() != "")
                .Select(l => l.Colaborador!.Trim())
                .Distinct()
                .ToListAsync();

            var personas = asesoresProyectos
                .Concat(asesoresLineas)
                .Concat(colaboradoresProyectos)
                .Concat(colaboradoresLineas)
                .Distinct()
                .OrderBy(p => p)
                .ToList();

            // Validar persona seleccionada.
            if (string.IsNullOrWhiteSpace(asesor) || !personas.Contains(asesor))
            {
                asesor = personas.FirstOrDefault();
            }

            // Validar rol seleccionado.
            if (rol != "Asesor" && rol != "Colaborador")
            {
                rol = "Asesor";
            }

            var modelo = new EstadisticasViewModel
            {
                Asesores = personas,
                AsesorSeleccionado = asesor,
                RolSeleccionado = rol,
                AnioActual = anioActual
            };

            // Evolución anual: horas de proyectos y cantidad de líneas.
            var horasProyectosPorAnio = await (
                from p in _context.Proyectos.AsNoTracking()
                join d in _context.Documentos.AsNoTracking()
                    on p.DocumentoId equals d.Id
                where d.AnioDocumento >= 2000
                      && d.AnioDocumento <= anioActual
                group p by d.AnioDocumento into grupo
                select new
                {
                    Anio = (int)grupo.Key,
                    Horas = grupo.Sum(p => (int?)p.HorasInvestigacion) ?? 0
                }
            ).ToListAsync();

            var lineasPorAnio = await (
                from l in _context.LineasInvestigacion.AsNoTracking()
                join d in _context.Documentos.AsNoTracking()
                    on l.DocumentoId equals d.Id
                where d.AnioDocumento >= 2000
                      && d.AnioDocumento <= anioActual
                group l by d.AnioDocumento into grupo
                select new
                {
                    Anio = (int)grupo.Key,
                    Cantidad = grupo.Count()
                }
            ).ToListAsync();

            var horasProyectosDiccionario = horasProyectosPorAnio
                .ToDictionary(x => x.Anio, x => x.Horas);

            var lineasDiccionario = lineasPorAnio
                .ToDictionary(x => x.Anio, x => x.Cantidad);

            modelo.EvolucionAnual = Enumerable
                .Range(2000, anioActual - 2000 + 1)
                .Select(anio => new EstadisticaAnualDto
                {
                    Anio = anio,
                    HorasInvestigacion = horasProyectosDiccionario.TryGetValue(
                        anio, out int horas) ? horas : 0,
                    Lineas = lineasDiccionario.TryGetValue(
                        anio, out int cantidadLineas) ? cantidadLineas : 0
                })
                .ToList();

            // Estadísticas por persona y rol seleccionado.
            if (!string.IsNullOrWhiteSpace(asesor))
            {
                if (rol == "Asesor")
                {
                    modelo.ProyectosPorAnioAsesor = await (
                        from p in _context.Proyectos.AsNoTracking()
                        join d in _context.Documentos.AsNoTracking()
                            on p.DocumentoId equals d.Id
                        where p.Asesor == asesor
                              && d.AnioDocumento >= 2000
                              && d.AnioDocumento <= anioActual
                        group d by d.AnioDocumento into grupo
                        select new EstadisticaAnualDto
                        {
                            Anio = grupo.Key,
                            Proyectos = grupo.Count()
                        }
                    ).ToListAsync();

                    modelo.LineasPorAnioAsesor = await (
                        from l in _context.LineasInvestigacion.AsNoTracking()
                        join d in _context.Documentos.AsNoTracking()
                            on l.DocumentoId equals d.Id
                        where l.Asesor == asesor
                              && d.AnioDocumento >= 2000
                              && d.AnioDocumento <= anioActual
                        group d by d.AnioDocumento into grupo
                        select new EstadisticaAnualDto
                        {
                            Anio = grupo.Key,
                            Lineas = grupo.Count()
                        }
                    ).ToListAsync();
                }
                else
                {
                    modelo.ProyectosPorAnioAsesor = await (
                        from p in _context.Proyectos.AsNoTracking()
                        join d in _context.Documentos.AsNoTracking()
                            on p.DocumentoId equals d.Id
                        where p.Colaborador == asesor
                              && d.AnioDocumento >= 2000
                              && d.AnioDocumento <= anioActual
                        group d by d.AnioDocumento into grupo
                        select new EstadisticaAnualDto
                        {
                            Anio = grupo.Key,
                            Proyectos = grupo.Count()
                        }
                    ).ToListAsync();

                    modelo.LineasPorAnioAsesor = await (
                        from l in _context.LineasInvestigacion.AsNoTracking()
                        join d in _context.Documentos.AsNoTracking()
                            on l.DocumentoId equals d.Id
                        where l.Colaborador == asesor
                              && d.AnioDocumento >= 2000
                              && d.AnioDocumento <= anioActual
                        group d by d.AnioDocumento into grupo
                        select new EstadisticaAnualDto
                        {
                            Anio = grupo.Key,
                            Lineas = grupo.Count()
                        }
                    ).ToListAsync();
                }
            }

            // Proyectos agrupados por categoría.
            modelo.ProyectosPorCategoria = await _context.Proyectos
                .AsNoTracking()
                .GroupBy(p => p.Categoria)
                .Select(grupo => new EstadisticaCategoriaDto
                {
                    Nombre = grupo.Key ?? "Sin especificar",
                    Cantidad = grupo.Count()
                })
                .OrderByDescending(x => x.Cantidad)
                .ToListAsync();

            // Líneas agrupadas por área de conocimiento.
            modelo.LineasPorArea = await _context.LineasInvestigacion
                .AsNoTracking()
                .GroupBy(l => l.AreaConocimiento)
                .Select(grupo => new EstadisticaCategoriaDto
                {
                    Nombre = grupo.Key ?? "Sin especificar",
                    Cantidad = grupo.Count()
                })
                .OrderByDescending(x => x.Cantidad)
                .ToListAsync();

            // Informes agrupados por destinatario.
            modelo.InformesPorDestinatario = await _context.Informes
                .AsNoTracking()
                .GroupBy(i => i.Destinatario)
                .Select(grupo => new EstadisticaCategoriaDto
                {
                    Nombre = grupo.Key ?? "Sin especificar",
                    Cantidad = grupo.Count()
                })
                .OrderByDescending(x => x.Cantidad)
                .ToListAsync();

            return View(modelo);
        }
    }
}
