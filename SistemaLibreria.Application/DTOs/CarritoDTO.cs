using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.DTOs
{
    public class CarritoDTO
    {
        public int IdCarrito { get; set; }

        public int IdUsuario { get; set; }

        public DateTime? FechaCreacion { get; set; }

        public DateTime? FechaActualizacion { get; set; }

        public virtual UsuarioDTO IdUsuarioNavigation { get; set; } = null!;

        public virtual ICollection<ItemCarritoDTO> TbItemCarrito { get; set; } = new List<ItemCarritoDTO>();
    }
}
