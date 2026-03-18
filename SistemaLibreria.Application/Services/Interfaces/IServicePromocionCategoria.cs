using SistemaLibreria.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.Services.Interfaces
{
    public interface IServicePromocionCategoria 
    {
        Task<int> AddAsync(PromocionCategoriaDTO dto);
        Task DeleteAsync(PromocionCategoriaDTO dto);

        Task<ICollection<PromocionCategoriaDTO>> ListAsync();
    }
}
