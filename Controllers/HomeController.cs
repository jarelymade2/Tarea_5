using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Tarea_5.Models;
using Tarea_5.Data;

namespace Tarea_5.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            var plantas = _context.Plantas.ToList();

            return View(plantas);
        }

        public IActionResult Detalle(int id)
        {
            var planta = _context.Plantas.FirstOrDefault(p => p.Id == id);

            if (planta == null) return NotFound();
            return View(planta);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
