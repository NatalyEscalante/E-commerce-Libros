using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.DTOs
{
    public class ItemCarritoDTO
    {
        public int IdItem { get; set; }

        public int IdCarrito { get; set; }

        public int IdProducto { get; set; }

        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

        public decimal? Descuento { get; set; }

        public DateTime? FechaAgregado { get; set; }

        public virtual CarritoDTO IdCarritoNavigation { get; set; } = null!;

        public virtual ProductoDTO IdProductoNavigation { get; set; } = null!;
        
    }
}
