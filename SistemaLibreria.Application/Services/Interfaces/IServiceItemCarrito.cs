using SistemaLibreria.Application.DTOs;
using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.Services.Interfaces
{
    public interface IServiceItemCarrito
    {
        Task<int> AddAsync(ItemCarritoDTO entity);
        Task DeleteAsync(int id);
        Task UpdateAsync(ItemCarritoDTO entity);
        
        Task<ItemCarritoDTO> FindByIdAsync(int id);
        
    }
}
