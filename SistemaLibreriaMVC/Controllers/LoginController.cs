using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaLibreria.Application.Services.Interfaces;
using SistemaLibreriaMVC.ViewModels;
using System.Security.Claims;
using SistemaLibreriaMVC.Util;
using SistemaLibreria.Infraestructure.Models;

namespace SistemaLibreriaMVC.Controllers
{
    public class LoginController : Controller
    {
        private readonly IServiceUsuario _serviceUsuario;
        private readonly ILogger<LoginController> _logger;
        public LoginController(IServiceUsuario serviceUsuario, ILogger<LoginController> logger)
        {
            _serviceUsuario = serviceUsuario;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            if (TempData.ContainsKey("Mensaje"))
            {
                ViewBag.NotificationMessage = TempData["Mensaje"];
            }
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogIn(ViewModelLogin viewModelLogin)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", viewModelLogin);
            }

            var usuarioDTO = await _serviceUsuario.LoginAsync(viewModelLogin.User, viewModelLogin.Contraseña);

            if (usuarioDTO == null)
            {
                ViewBag.Message = "Credenciales incorrectas";
                return View("Index", viewModelLogin);
            }

            // Crear claims y autenticar
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, usuarioDTO.NombreUsuario),
        new Claim(ClaimTypes.Email, usuarioDTO.Correo),
        new Claim("UserId", usuarioDTO.IdUsuario.ToString()),
        new Claim(ClaimTypes.Role, usuarioDTO.IdRolNavigation?.NombreRol!)   
    };
     

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity));

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = true, redirectUrl = Url.Action("Index", "Home") });
            }

            return RedirectToAction("Index", "Home");
        }

        /* Solo la usuario conectada puede cerrar sesión */
        [Authorize]
        public async Task<IActionResult> LogOff()
        {
            _logger.LogInformation($"Desconexion correcta de {User!.Identity!.Name}");
            await HttpContext.SignOutAsync();

            return RedirectToAction("Index", "Login");
        }
        public IActionResult Forbidden()
        {
            return View();
        }
    }
}
