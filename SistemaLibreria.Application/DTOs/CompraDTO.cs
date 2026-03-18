using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.DTOs
{
    public class CompraDTO
    {
        public int IdCompra { get; set; }

        public int IdUsuario { get; set; }

        public decimal Subtotal { get; set; }

        public decimal Impuesto { get; set; }

        public decimal Total { get; set; }

        public DateTime? FechaCreacion { get; set; }

        public int IdEstado { get; set; }

        public string DireccionEnvio { get; set; } = null!;

        public int? IdMetodoPago { get; set; }

        public virtual EstadoCompraDTO IdEstadoNavigation { get; set; } = null!;

        public virtual MetodoPagoDTO? IdMetodoPagoNavigation { get; set; }

        public virtual UsuarioDTO IdUsuarioNavigation { get; set; } = null!;

        public virtual ICollection<DetalleCompraDTO> TbDetalleCompra { get; set; } = new List<DetalleCompraDTO>();
    }
}
