using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.DTOs
{
    public class SubCategoriaDTO
    {
        
        public int IdSubCategoria { get; set; }
       
        public string NombreSub { get; set; } = null!;
        
        public int IdCategoria { get; set; }

        public virtual CategoriaDTO? IdCategoriaNavigation { get; set; }
        public virtual ICollection<ProductoDTO>? TbProducto { get; set; } 
    }
}
