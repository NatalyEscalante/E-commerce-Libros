using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.DTOs
{
    public class DetalleCompraDTO
    {
        public int IdDetalle { get; set; }

        public int IdCompra { get; set; }

        public int IdProducto { get; set; }

        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

        public decimal? DescuentoAplicado { get; set; }

        public virtual CompraDTO IdCompraNavigation { get; set; } = null!;

        public virtual ProductoDTO IdProductoNavigation { get; set; } = null!;
    }
}
