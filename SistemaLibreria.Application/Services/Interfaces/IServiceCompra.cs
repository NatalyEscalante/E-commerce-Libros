using SistemaLibreria.Application.DTOs;
using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.Services.Interfaces
{
    public interface IServiceCompra
    {
        Task<int> AddAsync(CompraDTO entity);
        Task<ICollection<CompraDTO>> ListAsync();
        Task<CompraDTO> FindByIdAsync(int id);
    }
}
