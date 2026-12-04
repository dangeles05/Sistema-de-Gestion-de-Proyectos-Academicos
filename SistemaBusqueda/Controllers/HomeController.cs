using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaBusqueda.Data;
using SistemaBusqueda.Models;

namespace SistemaBusqueda.Controllers
{
    public class HomeController : Controller
    {
        private readonly SGPAContext _context;

        public HomeController(SGPAContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var modelo = new DashboardViewModel
            {
                TotalProyectos = await _context.Proyectos.CountAsync(),

                TotalLineasInvestigacion =
                    await _context.LineasInvestigacion.CountAsync(),

                TotalInformes = await _context.Informes.CountAsync(),

                DocumentosRecientes = await _context.Documentos
                    .AsNoTracking()
                    .OrderByDescending(d => d.FechaRegistro)
                    .ThenByDescending(d => d.Id)
                    .Take(3)
                    .ToListAsync()
            };

            return View(modelo);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Acerca()
        {
            return View();
        }

        public IActionResult Buscar()
        {
            return View();
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}