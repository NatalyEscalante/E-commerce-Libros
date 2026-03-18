using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.DTOs
{
    public class PromocionProductoDTO
    {
        public int IdPromocionProducto { get; set; }
        public int IdPromocion { get; set; }
        public int IdProducto { get; set; }
        public virtual ProductoDTO? Producto { get; set; }
        public virtual PromocionDTO IdPromocionNavigation { get; set; } = null!;

        public virtual ICollection<ProductoDTO>? Productos { get; set; }
    }
}
