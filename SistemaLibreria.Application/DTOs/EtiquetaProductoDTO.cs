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
    public class EtiquetaProductoDTO
    {
        public int IdEtiquetaProducto { get; set; }
        [Key]
        public int IdProducto { get; set; }
        [Key]
        public int IdCategoriaEtiqueta { get; set; }
        [JsonIgnore]
        public virtual CategoriaEtiquetaDTO? IdCategoriaEtiquetaNavigation { get; set; } 

        public virtual ProductoDTO? IdProductoNavigation { get; set; } 
    }
}
