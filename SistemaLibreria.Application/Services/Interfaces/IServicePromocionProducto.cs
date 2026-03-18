using SistemaLibreria.Application.DTOs;
using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.Services.Interfaces
{
    public interface IServicePromocionProducto
    {
        Task<int> AddAsync(PromocionProductoDTO dto);
        Task DeleteAsync(PromocionProductoDTO dto);

        Task<ICollection<PromocionProductoDTO>> ListAsync();

    }
}
