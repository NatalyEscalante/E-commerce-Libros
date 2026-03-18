using SistemaLibreria.Application.DTOs;
using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.Services.Interfaces
{
    public interface IServiceCarrito
    {
        Task<int> AddAsync(CarritoDTO entity);
        Task<ICollection<CarritoDTO>> ListAsync();

        Task DeleteAsync(int id);
        Task<ICollection<TbCarrito>> ListByUserAndDateAsync(int userId, DateTime fecha);
    }
}
