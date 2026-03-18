

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.Elfie.Diagnostics;
using SistemaLibreria.Application.DTOs;
using SistemaLibreria.Application.Services.Implementations;
using SistemaLibreria.Application.Services.Interfaces;
using SistemaLibreria.Infraestructure.Models;
using System.IO;
using System.Security.Principal;



namespace SistemaLibreriaMVC.Controllers
{
   
    public class ProductoController : Controller
    {

        private readonly IServiceProducto _serviceProducto;
        private readonly IServiceEtiquetaProducto _serviceEtiquetaProducto;
        private readonly IServiceImagenProducto _serviceImagenProducto;
        private readonly IServiceEtiqueta _serviceEtiqueta;
        private readonly IServiceSubCategoria _serviceSubCategoria;
        private readonly IServiceResenas _serviceResena;
        private readonly IServiceCarrito _serviceCarrito;
        private readonly IServiceItemCarrito _serviceItemCarrito;


        public ProductoController(
            IServiceProducto serviceProducto,
            IServiceEtiqueta serviceEtiqueta,
            IServiceEtiquetaProducto serviceEtiquetaProducto,
            IServiceImagenProducto serviceImagenProducto,
            IServiceSubCategoria serviceSubCategoria,
            IServiceResenas serviceResena,
            IServiceCarrito serviceCarrito,
            IServiceItemCarrito serviceItemCarrito
            )
        {
            _serviceProducto = serviceProducto;
            _serviceEtiquetaProducto = serviceEtiquetaProducto;
            _serviceImagenProducto = serviceImagenProducto;
            _serviceEtiqueta = serviceEtiqueta;
            _serviceSubCategoria = serviceSubCategoria;
            _serviceResena = serviceResena;
            _serviceCarrito = serviceCarrito;
            _serviceItemCarrito = serviceItemCarrito;
        }

        //Pagina principal
        public async Task<IActionResult> Index()
        {
            var productos = await _serviceProducto.ListAsync();
            return View(productos);
        }

        //Detalle
        public async Task<IActionResult> Details(int id)
        {
            var producto = await _serviceProducto.FindByIdAsync(id);
            if (producto == null) return NotFound();

            
            var productosRelacionados = await _serviceProducto.GetBySubCategoriaAsync(
                producto.IdSubCategoria,
                producto.IdProducto);

            ViewBag.ProductosRelacionados = productosRelacionados ?? new List<ProductoDTO>();
            
            return View(producto);
        }


        [HttpGet]
        public async Task<IActionResult> CrearProducto()
        {
            // Listas de datos viewBag
            var subCategorias = await _serviceSubCategoria.ListAsync();
            var etiquetas = await _serviceEtiqueta.ListAsync();
            var productos = await _serviceProducto.ListAsync();

            ViewBag.ListSubCategorias = subCategorias;
            ViewBag.ListEtiquetas = etiquetas;
            ViewBag.ListProductos = productos;

            return View(new ProductoDTO());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearProducto(
            ProductoDTO productoDto,
            List<int> selectedEtiquetas,
            List<IFormFile> imageFiles
            )
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    
                    var subCategorias = await _serviceSubCategoria.ListAsync();
                    var etiquetas = await _serviceEtiqueta.ListAsync();
                    var productos = await _serviceProducto.ListAsync();

                    ViewBag.ListSubCategorias = subCategorias;
                    ViewBag.ListEtiquetas = etiquetas;
                    ViewBag.ListProductos = productos;

                    return View(productoDto);
                }

                    // 1. Crear el producto
                    var productoId = await _serviceProducto.AddAsync(productoDto);

                    // 2. Crear las etiquetas
                    if (selectedEtiquetas != null && selectedEtiquetas.Any())
                    {
                        foreach (var etiquetaId in selectedEtiquetas)
                        {
                            var etiquetaProducto = new EtiquetaProductoDTO
                            {
                                IdProducto = productoId,
                                IdCategoriaEtiqueta = etiquetaId
                            };
                            await _serviceEtiquetaProducto.AddAsync(etiquetaProducto);
                        }
                    }

                    // 3. Guardar imágenes
                    if (imageFiles != null && imageFiles.Count > 0)
                    {
                        for (int i = 0; i < imageFiles.Count; i++)
                        {
                            using (var memoryStream = new MemoryStream())
                            {
                                await imageFiles[i].CopyToAsync(memoryStream);

                                bool esPrincipal = false;

                                if (i == 0)
                                {
                                    esPrincipal = true;
                                }

                                await _serviceImagenProducto.AddAsync(new ImagenProductoDTO
                                {
                                    IdProducto = productoId,
                                    UrlImagen = memoryStream.ToArray(),
                                    EsPrincipal = esPrincipal
                                });
                            }
                        }
                    }

                    // Mensaje de éxito y limpieza
                    TempData["SuccessMessage"] = "Producto creado exitosamente!";
                     
                return RedirectToAction("CrearProducto");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error: {ex.Message}");
                ViewBag.ListSubCategorias = await _serviceSubCategoria.ListAsync();
                ViewBag.ListEtiquetas = await _serviceEtiqueta.ListAsync();
                return View(productoDto);
            }
        }

        [HttpGet]
        public async Task<ActionResult> Editar(int id)
        {
            var producto = await _serviceProducto.FindByIdAsync(id);
            if (producto == null) return NotFound();

            await CargarDatosViewBag(id);
            return View(producto);
        }

        private async Task CargarDatosViewBag(int productoId)
        {
            ViewBag.ListSubCategorias = await _serviceSubCategoria.ListAsync();
            ViewBag.ListEtiquetas = await _serviceEtiqueta.ListAsync();
            

            var etiquetasProducto = await _serviceEtiquetaProducto.ListAsync();
            ViewBag.EtiquetasSeleccionadas = etiquetasProducto
                .Where(x => x.IdProducto == productoId)
                .Select(x => x.IdCategoriaEtiqueta)
                .ToList();

           
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Editar(
            ProductoDTO productoDto,
            List<int> selectedEtiquetas,
            List<IFormFile> imageFiles
           
            )
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    await CargarDatosViewBag(productoDto.IdProducto);
                    return View(productoDto);
                }


                // 1. Actualizar producto
                var productoId =  await _serviceProducto.UpdateAsync(productoDto);
                if (productoId <= 0)
                {
                    ModelState.AddModelError("", "Error al actualizar el producto");
                    await CargarDatosViewBag(productoDto.IdProducto);
                    return View(productoDto);
                }

                // 2. Actualizar etiquetas 
                // Primero eliminar todas las etiquetas existentes
                var etiquetasActuales = await _serviceEtiquetaProducto.ListAsync();
                var etiquetasDelProducto = etiquetasActuales
                    .Where(e => e.IdProducto == productoDto.IdProducto)
                    .ToList();

                foreach (var etiqueta in etiquetasDelProducto)
                {
                    await _serviceEtiquetaProducto.DeleteAsync(etiqueta);
                }

                // Luego agregar las nuevas etiquetas seleccionadas
                if (selectedEtiquetas != null && selectedEtiquetas.Any())
                {
                    foreach (var etiquetaId in selectedEtiquetas)
                    {
                        await _serviceEtiquetaProducto.AddAsync(new EtiquetaProductoDTO
                        {
                            IdProducto = productoDto.IdProducto,
                            IdCategoriaEtiqueta = etiquetaId
                        });
                    }
                }

                // 4. Manejar imágenes
                // sin imágenes, con imágenes sin principal, con imágenes con principal)
                if (imageFiles != null && imageFiles.Count > 0)
                {
                    // Obtenemos las imágenes existentes del producto
                    var imagenesExistentes = productoDto.TbImagenProducto ?? new List<ImagenProductoDTO>();

                    // Determinamos si ya existe una imagen principal
                    bool tieneImagenPrincipal = imagenesExistentes.Any(i => i.EsPrincipal);

                    foreach (var imageFile in imageFiles)
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            await imageFile.CopyToAsync(memoryStream);

                            // La primera imagen será principal solo si no hay ninguna principal ya
                            bool esPrincipal = !tieneImagenPrincipal && imageFiles.IndexOf(imageFile) == 0;

                            await _serviceImagenProducto.AddAsync(new ImagenProductoDTO
                            {
                                IdProducto = productoId,
                                UrlImagen = memoryStream.ToArray(),
                                EsPrincipal = esPrincipal
                            });

                            // Si acabamos de asignar una principal, actualizamos la bandera
                            if (esPrincipal) tieneImagenPrincipal = true;
                        }
                    }
                }


                TempData["SuccessMessage"] = "Producto actualizado exitosamente!";
                return RedirectToAction("Editar", new { id = productoId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al actualizar: {ex.Message}");
                await CargarDatosViewBag(productoDto.IdProducto);
                return View(productoDto);
            }
        }
       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarImagen(int IdProducto, int idImagen)
        {
            await _serviceImagenProducto.DeleteAsync(idImagen);
            TempData["SuccessMessage"] = "Imagen eliminada exitosamente!";
            return RedirectToAction("Editar", new { id = IdProducto });
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearResena(
        int idProducto,
        ResenaDTO resenaDto)
        {
            // Validar que el producto existe
            var producto = await _serviceProducto.FindByIdAsync(idProducto);
            if (producto == null)
            {
                TempData["ErrorMessage"] = "Producto no encontrado";
                return RedirectToAction("Details", new { id = idProducto });
            }

            resenaDto.IdProducto = idProducto;
            
            var idResena = await _serviceResena.AddAsync(resenaDto);

            if (idResena <= 0)
            {
                TempData["ErrorMessage"] = "Error al crear la reseña";
                return RedirectToAction("Details", new { id = idProducto });
            }

            TempData["SuccessMessage"] = "¡Gracias por tu reseña!";
            return RedirectToAction("Details","Producto", new { id = idProducto });
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearCarrito(
        [FromForm] int idProducto,
        [FromForm] int cantidad,
        [FromForm] decimal descuento)
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserId")?.Value);
                var producto = await _serviceProducto.FindByIdAsync(idProducto);

                if (producto == null)
                {
                    return Json(new { success = false, message = "Producto no encontrado" });
                }

                if (producto.Stock < cantidad)
                {
                    return Json(new { success = false, message = "Stock insuficiente" });
                }

                // Buscar carrito activo del usuario hoy
                var carritos = await _serviceCarrito.ListAsync();
                var carritoHoy = carritos.FirstOrDefault(c =>
                    c.IdUsuario == userId &&
                    c.FechaCreacion?.Date == DateTime.Today);

                int carritoId;

                if (carritoHoy == null)
                {
                    // Crear nuevo carrito
                    carritoId = await _serviceCarrito.AddAsync(new CarritoDTO
                    {
                        IdUsuario = userId,
                        FechaCreacion = DateTime.Now
                    });
                }
                else
                {
                    carritoId = carritoHoy.IdCarrito;
                }

                // Agregar item al carrito
                await _serviceItemCarrito.AddAsync(new ItemCarritoDTO
                {
                    IdProducto = idProducto,
                    IdCarrito = carritoId,
                    Cantidad = cantidad,
                    PrecioUnitario = producto.Precio,
                    Descuento = descuento,
                    FechaAgregado = DateTime.Now
                });

                return Json(new { success = true, message = "Producto agregado al carrito" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }
    }
}
