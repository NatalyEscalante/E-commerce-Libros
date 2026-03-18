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
    public class CategoriaDTO
    {
        [ValidateNever]
        public int IdCategoria { get; set; }

        public string NombreCategoria { get; set; } = null!;

        public virtual ICollection<PromocionCategoriaDTO> TbPromocionCategoria { get; set; } = new List<PromocionCategoriaDTO>();

        public virtual ICollection<SubCategoriaDTO> TbSubCategoria { get; set; } = new List<SubCategoriaDTO>();

    }
}
