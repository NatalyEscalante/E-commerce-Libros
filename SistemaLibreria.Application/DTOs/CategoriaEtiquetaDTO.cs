using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.DTOs
{
    public class CategoriaEtiquetaDTO
    {
        public int IdCategoriaEtiqueta { get; set; }

        public string NombreEtiqueta { get; set; } = null!;

        public string? Descripcion { get; set; }

        public virtual ICollection<EtiquetaProductoDTO> TbEtiquetaProducto { get; set; } = new List<EtiquetaProductoDTO>();

    }
}
