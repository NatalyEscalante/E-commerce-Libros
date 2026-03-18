using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Infraestructure.Repository.Interfaces
{
    public interface IRepositoryCompra
    {
        Task<int> AddAsync(TbCompra entity);
        Task<ICollection<TbCompra>> ListAsync();
        Task<TbCompra> FindByIdAsync(int id);
    }
}
