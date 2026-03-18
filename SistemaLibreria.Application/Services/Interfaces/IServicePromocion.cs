using SistemaLibreria.Application.DTOs;
using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.Services.Interfaces
{
    public interface IServicePromocion
    {
        Task<ICollection<PromocionDTO>> ListAsync();
        
        Task<PromocionProductoDTO> FindByProductIdAsync(int id);
        Task<PromocionCategoriaDTO> FindByCategoriatIdAsync(int id);
        Task<PromocionDTO> FindByIdAsync(int id);
        Task<int> AddAsync(PromocionDTO dto);
        Task<int> UpdateAsync(PromocionDTO dto);
    }
}
