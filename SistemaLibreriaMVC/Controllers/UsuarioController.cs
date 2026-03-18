using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaLibreria.Application.DTOs;
using SistemaLibreria.Application.Services.Interfaces;
using SistemaLibreriaMVC.ViewModels;
namespace SistemaLibreriaMVC.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly IServiceUsuario _serviceUsuario;
        private readonly HttpClient _httpClient;
        public UsuarioController(IServiceUsuario serviceUsuario)
        {
            _serviceUsuario = serviceUsuario;
            _httpClient = new HttpClient();

        }

        public async Task<IActionResult> Index()
        {
            var collection = await _serviceUsuario.ListAsync();
            return View(collection);
        }
        // GET: UsuarioController/Create
        public async Task<IActionResult> Create()
        {
            try
            {
                var response = await _httpClient.GetAsync("https://countriesnow.space/api/v0.1/countries");
                if (response.IsSuccessStatusCode)
                {
                    var resultado = await response.Content.ReadFromJsonAsync<PaisApiResponse>();
                    ViewBag.Paises = new SelectList(resultado?.Data?.Select(p => p.Country));
                }
                else
                {
                    ViewBag.ErrorMessage = "Error al cargar la lista de países. Por favor, intente nuevamente.";
                }
            }
            catch
            {
                ViewBag.ErrorMessage = "Ocurrió un error inesperado al cargar la página. Por favor, intente nuevamente.";
            }
            return View();
        }

        // POST: UsuarioController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UsuarioDTO dto)
        {
            try
            {
                // Recargar países para el dropdown en caso de error
                var response = await _httpClient.GetAsync("https://countriesnow.space/api/v0.1/countries");
                if (response.IsSuccessStatusCode)
                {
                    var resultado = await response.Content.ReadFromJsonAsync<PaisApiResponse>();
                    ViewBag.Paises = new SelectList(resultado?.Data?.Select(p => p.Country));
                }

                if (!ModelState.IsValid)
                {
                    string errors = string.Join("; ", ModelState.Values
                                           .SelectMany(x => x.Errors)
                                           .Select(x => x.ErrorMessage));
                    ViewBag.ErrorMessage = "Por favor, corrija los siguientes errores: " + errors;
                    return View(dto);
                }

                dto.IdRol = 2;
                dto.Activo = true;

                await _serviceUsuario.AddAsync(dto);


                TempData["SuccessMessage"] = "¡El usuario se ha creado correctamente!";
                return RedirectToAction("Create", "Usuario");
            }
            catch
            {
                // Recargar países para el dropdown
                var response = await _httpClient.GetAsync("https://countriesnow.space/api/v0.1/countries");
                if (response.IsSuccessStatusCode)
                {
                    var resultado = await response.Content.ReadFromJsonAsync<PaisApiResponse>();
                    ViewBag.Paises = new SelectList(resultado?.Data?.Select(p => p.Country));
                }
                ViewBag.ErrorMessage = "Ocurrió un error al crear el usuario. Por favor, intente nuevamente.";
                return View(dto);
            }
        }


        // GET:  
        public async Task<IActionResult> Login(string id, string contraseña)
        {
            var @object = await _serviceUsuario.LoginAsync(id, contraseña);
            if (@object == null)
            {
                ViewBag.Message = "Error en Login o Password";
                return View("Login");
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }


        }

        // GET: UsuarioController/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var @object = await _serviceUsuario.FindByIdAsync(id);
            return View(@object);
        }

        // POST: UsuarioController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, IFormCollection collection)
        {
            await _serviceUsuario.DeleteAsync(id);
            return RedirectToAction("Index");
        }

    }
}
