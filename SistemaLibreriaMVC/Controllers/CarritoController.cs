using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaLibreria.Application.DTOs;
using SistemaLibreria.Application.Services.Implementations;
using SistemaLibreria.Application.Services.Interfaces;
using SistemaLibreria.Infraestructure.Models;

namespace SistemaLibreriaMVC.Controllers
{
    
    public class CarritoController : Controller
    {
        private readonly IServiceCarrito _serviceCarrito;
        private readonly IServiceItemCarrito _itemCarrito;
        private readonly IServiceMetodoPago _metodoPago;
        private readonly IServiceCompra _serviceCompra;
        private readonly IServiceDetalleCompra _serviceDetalleCompra;
        private readonly IMapper _mapper;
        private readonly IServiceProducto _serviceProducto;

        public CarritoController(
            IServiceCarrito serviceCarrito,
            IServiceItemCarrito itemCarrito,
            IServiceMetodoPago metodoPago,
            IServiceCompra serviceCompra,
            IServiceDetalleCompra serviceDetalleCompra,
            IMapper mapper,
        IServiceProducto serviceProducto)
        {
            _serviceCarrito = serviceCarrito;
            _itemCarrito = itemCarrito;
            _metodoPago = metodoPago;
            _serviceCompra = serviceCompra;
            _serviceDetalleCompra = serviceDetalleCompra;
           _mapper = mapper;
            _serviceProducto = serviceProducto;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirst("UserId")?.Value);
            var carritos = await _serviceCarrito.ListByUserAndDateAsync(userId, DateTime.Today);

            // Tomar el primer carrito o uno específico según tu lógica
            var carrito = carritos.FirstOrDefault();

            if (carrito == null)
            {
                // Manejar caso sin carrito (puedes crear uno vacío o mostrar mensaje)
                return View(new CarritoDTO());
            }

            // Mapear TbCarrito a CarritoDTO si es necesario
            var carritoDto = _mapper.Map<CarritoDTO>(carrito);

            return View(carritoDto);
        }


        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Compra()
        {
            var userId = int.Parse(User.FindFirst("UserId")?.Value);

            if (User.IsInRole("Administrador"))
            {
                var pedidos = await _serviceCompra.ListAsync();
                return View(pedidos);
            }
            else
            {
                var pedidos = await _serviceCompra.ListAsync();
                var pedidosUsuario = pedidos.Where(c => c.IdUsuario == userId).ToList();

                if (!pedidosUsuario.Any())
                {

                    return View(new List<CompraDTO>());
                }

                return View(pedidosUsuario);
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            var producto = await _serviceCompra.FindByIdAsync(id);
            if (producto == null) return NotFound();
            return View(producto);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarCantidad(int idItem, int cantidad)
        {
            try
            {
                var item = await _itemCarrito.FindByIdAsync(idItem);
                if (item == null) return Json(new { success = false, message = "Item no encontrado" });

                item.Cantidad = cantidad;
                await _itemCarrito.UpdateAsync(item);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarItem(int idItem)
        {
            try
            {
                var item = await _itemCarrito.FindByIdAsync(idItem);
                if (item == null) return Json(new { success = false, message = "Item no encontrado" });

                await _itemCarrito.DeleteAsync(idItem);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearCompra(string direccion, int metodoPago, TarjetaDTO? datosTarjeta = null)
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserId")?.Value);


                if (metodoPago == 1)
                {
                    if (datosTarjeta == null || !datosTarjeta.EsValido())
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Datos de tarjeta incompletos o inválidos"
                        });
                    }


                    // Validar fecha de expiración
                    if (!ValidarFechaExpiracion(datosTarjeta.FechaExpiracion))
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Fecha inválida o Tarjeta expirada"
                        });
                    }
                }

                var carrito = (await _serviceCarrito.ListAsync())
                    .FirstOrDefault(c => c.IdUsuario == userId &&
                                       c.FechaCreacion?.Date == DateTime.Today);

                if (carrito == null || !carrito.TbItemCarrito.Any())
                {
                    return Json(new { success = false, message = "No hay productos" });
                }

                // Calcular totales
                var subtotal = carrito.TbItemCarrito.Sum(i => i.PrecioUnitario * i.Cantidad);
                var descuentos = carrito.TbItemCarrito.Sum(i => i.PrecioUnitario * i.Cantidad * (i.Descuento ?? 0));
                var iva = (subtotal - descuentos) * 0.13m;
                var total = subtotal - descuentos + iva;

                // Crear compra
                var compra = new CompraDTO
                {
                    IdUsuario = userId,
                    Subtotal = subtotal,
                    Impuesto = iva,
                    Total = total,
                    FechaCreacion = DateTime.Now,
                    IdEstado = metodoPago == 2 ? 1 : 2, 
                    DireccionEnvio = direccion,
                    IdMetodoPago = metodoPago
                };

                var compraId = await _serviceCompra.AddAsync(compra);

                // Crear detalles de compra
                foreach (var item in carrito.TbItemCarrito)
                {
                    var detalle = new DetalleCompraDTO
                    {
                        IdCompra = compraId,
                        IdProducto = item.IdProducto,
                        Cantidad = item.Cantidad,
                        PrecioUnitario = item.PrecioUnitario,
                        DescuentoAplicado = item.Descuento
                    };

                    await _serviceDetalleCompra.AddAsync(detalle);
                }

                // Eliminar carrito
                await _serviceCarrito.DeleteAsync(carrito.IdCarrito);

                return Json(new { success = true, message = "¡Gracias por su compra!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }


        private bool ValidarFechaExpiracion(string fechaExpiracion)
        {
            try
            {
                var partes = fechaExpiracion.Split('/');
                if (partes.Length != 2) return false;

                var mes = int.Parse(partes[0]);
                var año = int.Parse("20" + partes[1]);

                var fechaExp = new DateTime(año, mes, 1).AddMonths(1).AddDays(-1);
                return fechaExp >= DateTime.Today;
            }
            catch
            {
                return false;
            }
        }



    }

    
}
