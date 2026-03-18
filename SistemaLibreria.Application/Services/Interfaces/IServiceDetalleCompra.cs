using SistemaLibreria.Application.DTOs;
using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.Services.Interfaces
{
    public interface IServiceDetalleCompra
    {
        Task<ICollection<DetalleCompraDTO>> ListAsync();
        Task<DetalleCompraDTO> FindByIdAsync(int id);

        Task<int> AddAsync(DetalleCompraDTO entity);
    }
}
