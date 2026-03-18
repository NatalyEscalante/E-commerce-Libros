using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.DTOs
{
    public class CrearCompraDTO
    {
        public string DireccionEnvio { get; set; }
        public int IdMetodoPago { get; set; }
        public List<ItemCompraDTO> Detalles { get; set; }
    }
}
