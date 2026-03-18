using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using SistemaLibreria.Application.DTOs;
using SistemaLibreria.Application.Services.Implementations;
using SistemaLibreria.Application.Services.Interfaces;
using SistemaLibreria.Infraestructure.Models;
using Humanizer;
using Microsoft.AspNetCore.Authorization;

namespace SistemaLibreriaMVC.Controllers
{
    [Authorize]
    public class PromocionController : Controller
    {
        private readonly IServicePromocion _servicePromocion;
        private readonly IServiceProducto _serviceProducto;
        private readonly IServicePromocionProducto _servicePromocionProducto;
        private readonly IServicePromocionCategoria _servicePromocionCategoria;
        private readonly IServiceCategoria _serviceCategoria;
        

        public PromocionController(
            IServicePromocion servicePromocion,
            IServiceProducto serviceProducto,
            IServicePromocionProducto servicePromocionProducto,
            IServicePromocionCategoria servicePromocionCategoria,
            IServiceCategoria serviceCategoria
            )
        {
            _servicePromocion = servicePromocion;
            _serviceProducto = serviceProducto;
            _servicePromocionProducto = servicePromocionProducto;
            _servicePromocionCategoria = servicePromocionCategoria;
            _serviceCategoria = serviceCategoria;
        }

        // GET: Promocion
        public async Task<IActionResult> Index()
        {
            var promociones = await _servicePromocion.ListAsync();
            return View(promociones);
        }

        // GET: Promocion/Details/5
        public async Task<IActionResult> DetailsProduct(int id)
        {
            var promocion = await _servicePromocion.FindByProductIdAsync(id);
            if (promocion == null)
            {
                return NotFound();
            }
            return View(promocion);
        }

        public async Task<IActionResult> DetailsCate(int id)
        {
            var promocion = await _servicePromocion.FindByCategoriatIdAsync(id);
            if (promocion == null)
            {
                return NotFound();
            }
            return View(promocion);
        }


        [HttpGet]
        public async Task<IActionResult> CrearPromocion()
        {
            // Listas de datos viewBag
           
            var categoria = await _serviceCategoria.ListAsync();
            var productos = await _serviceProducto.ListAsync();
            var promocion = await _servicePromocion.ListAsync();

            ViewBag.ListCategoria = categoria;
            ViewBag.ListProductos = productos;
            ViewBag.ListPromocion = promocion;
            return View(new PromocionDTO());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearPromocion(
            PromocionDTO promocionDto,
            List<int> selectedCategoria,
            List<int> selectedProducto
            )
        {
            try
            {
                if (promocionDto.TipoPromocion == "Categoria" &&
                  (selectedCategoria == null || !selectedCategoria.Any()))
                {
                    ModelState.AddModelError("", "Debe seleccionar al menos una categoría");
                }
                else if (promocionDto.TipoPromocion == "Producto" &&
                        (selectedProducto == null || !selectedProducto.Any()))
                {
                    ModelState.AddModelError("", "Debe seleccionar al menos un producto");
                }

                if (promocionDto.FechaInicio < DateTime.Today)
                {
                    ModelState.AddModelError("FechaInicio", "La fecha de inicio no puede ser anterior a hoy");
                }

                if (promocionDto.FechaFin < promocionDto.FechaInicio)
                {
                    ModelState.AddModelError("FechaFin", "La fecha fin no puede ser anterior a la fecha de inicio");
                }

 

                if (!ModelState.IsValid)
                {
                    // Reload dropdown data if validation fails
                    
                    var promocion = await _servicePromocion.ListAsync();
                    var categoria = await _serviceCategoria.ListAsync();
                    var productos = await _serviceProducto.ListAsync();

                    ViewBag.ListCategoria = categoria;
                    ViewBag.ListPromocion = promocion;
                    ViewBag.ListProductos = productos;

                    return View(promocionDto);
                }

                // 1. Crear el producto
                var promocionId = await _servicePromocion.AddAsync(promocionDto);

                // 2. Crear relación con categoria y promocion
                if (selectedCategoria != null && selectedCategoria.Any())
                {
                    foreach (var categoriaId in selectedCategoria)
                    {
                        var promocionCategoria = new PromocionCategoriaDTO
                        {
                            IdPromocion = promocionId,
                            IdCategoria = categoriaId
                        };
                        await _servicePromocionCategoria.AddAsync(promocionCategoria);
                    }
                }

                // 3. Crear relación con producto y promocion
                if (selectedProducto != null && selectedProducto.Any())
                {
                    foreach (var productoId in selectedProducto)
                    {
                       
                        var promocionProducto = new PromocionProductoDTO
                        {
                            IdPromocion = promocionId,
                            IdProducto = productoId 
                        };
                        await _servicePromocionProducto.AddAsync(promocionProducto);
                    }
                }


                // Mensaje de éxito y limpieza
                TempData["SuccessMessage"] = "Promoción creado exitosamente!";

                return RedirectToAction("CrearPromocion");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear: {ex.Message}");
                ViewBag.ListCategorias = await _serviceCategoria.ListAsync();
                ViewBag.ListEtiquetas =  await _serviceProducto.ListAsync();
                return View(promocionDto);
            }
        }

        // GET: LibroController/Editar/5
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {

            var @object = await _servicePromocion.FindByIdAsync(id);
            if(@object == null) return NotFound();

            await CargarDatosViewBag(id);   

            return View(@object);
        }

        private async Task CargarDatosViewBag(int promocionId)
        {
            ViewBag.ListCategoria = await _serviceCategoria.ListAsync();
            ViewBag.ListPromocion = await _servicePromocion.ListAsync();
            ViewBag.ListProductos = await _serviceProducto.ListAsync();

            
            var productoPromocion = await _servicePromocionProducto.ListAsync();
            ViewBag.PromocionPSeleccionadas = productoPromocion
                .Where(x => x.IdPromocion == promocionId)
                .Select(x => x.IdPromocionProducto)
                .ToList();

            var categoriaPromocion = await _servicePromocionCategoria.ListAsync();
            ViewBag.PromocionCSeleccionadas = categoriaPromocion
                .Where(x => x.IdPromocion == promocionId)
                .Select(x => x.IdPromocionCategoria)
                .ToList();
        }


        // POST: LibroController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Editar(
            PromocionDTO promociondto,
            List<int> selectedCategoria,
            List<int> selectedProducto

            )
        {

            if (!ModelState.IsValid)
            {
                return View(promociondto); 
            }

            // 1.Actualiza la Promocion
            var promocionId = await _servicePromocion.UpdateAsync(promociondto);

            if(promocionId <= 0)
            {
                ModelState.AddModelError("", "Error al actualizar la promoción");
                await CargarDatosViewBag(promociondto.IdPromocion);
                return View(promociondto);
            }

            //2. Actualiza promocion producto
            //Primero eliminar todos las promociones de los productos seleccionada
            var promocionActuales = await _servicePromocionProducto.ListAsync();
            var promocionesDelProducto = promocionActuales
                .Where(e => e.IdPromocion == promociondto.IdPromocion).ToList();
           
            foreach(var promocion in promocionesDelProducto)
            {
                await _servicePromocionProducto.DeleteAsync(promocion);
            }
            //luego agregar las nuevas promociones a ese producto
            if(selectedProducto != null && selectedProducto.Any())
            {
                foreach (var productoId in selectedProducto)
                {
                    var promocionProducto = new PromocionProductoDTO
                    {
                        IdPromocion = promocionId,
                        IdProducto = productoId
                    };
                    await _servicePromocionProducto.AddAsync(promocionProducto);

                }
            }

            //3.Lo mismo actualizar las categorias
            var categoriasActuales = await _servicePromocionCategoria.ListAsync();
            var categoriasdelProducto = categoriasActuales.Where(c=> c.IdPromocion == promociondto.IdPromocion).ToList();
            

            foreach(var categoria in categoriasdelProducto)
            {
                await _servicePromocionCategoria.DeleteAsync(categoria);
            }

            if(selectedCategoria != null && selectedCategoria.Any())
            {
                foreach( var categoriaId in selectedCategoria)
                {
                    var promocionCategoria = new PromocionCategoriaDTO
                    {
                        IdPromocion = promociondto.IdPromocion,
                        IdCategoria = categoriaId
                    };
                    await _servicePromocionCategoria.AddAsync(promocionCategoria);
                }
            }

            TempData["SuccessMessage"] = "Se ha actualizado la promoción";
            return RedirectToAction("Editar", new { id = promocionId });
        }

        
    }
    }

