using Microsoft.AspNetCore.Mvc;
using SistemaLibreria.Application.Services.Interfaces;
using SistemaLibreriaMVC.Models;
using System.Diagnostics;

namespace SistemaLibreriaMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IServiceCategoria _serviceCategoria;

        public HomeController(ILogger<HomeController> logger, IServiceCategoria serviceCategoria)
        {
            _logger = logger;
            _serviceCategoria = serviceCategoria;
        }

        public async Task<IActionResult> Index()
        {
            var objeto = await _serviceCategoria.ListAsync();
            return View(objeto);
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
