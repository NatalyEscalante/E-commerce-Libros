using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.DTOs
{
    public class PromocionCategoriaDTO
    {
        public int IdPromocionCategoria { get; set; }
        public int IdPromocion { get; set; }
        public int IdCategoria { get; set; }
        public virtual CategoriaDTO? Categoria { get; set; }
        public virtual PromocionDTO IdPromocionNavigation { get; set; } = null!;
        public virtual ICollection<CategoriaDTO>? Categorias { get; set; }


    }
}
