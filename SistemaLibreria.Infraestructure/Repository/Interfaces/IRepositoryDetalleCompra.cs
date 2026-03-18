using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Infraestructure.Repository.Interfaces
{
    public interface IRepositoryDetalleCompra
    {
        Task<ICollection<TbDetalleCompra>> ListAsync();
        Task<TbDetalleCompra> FindByIdAsync(int id);

        Task<int> AddAsync(TbDetalleCompra entity);
    }
}
