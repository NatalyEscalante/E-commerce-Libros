using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.DTOs
{
    public class MetodoPagoDTO
    {
        public int IdMetodoPago { get; set; }

        public string? Metodo { get; set; }

        public virtual ICollection<CompraDTO> TbCompra { get; set; } = new List<CompraDTO>();
    }
}
