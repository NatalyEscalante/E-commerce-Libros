using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.DTOs
{
    public class EstadoCompraDTO
    {
        public int IdEstado { get; set; }

        public string NombreEstado { get; set; } = null!;

        public string? Descripcion { get; set; }

        public virtual ICollection<CompraDTO> TbCompra { get; set; } = new List<CompraDTO>();
    }
}
