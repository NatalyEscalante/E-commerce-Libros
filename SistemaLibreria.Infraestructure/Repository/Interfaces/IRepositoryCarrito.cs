using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Infraestructure.Repository.Interfaces
{
    public interface IRepositoryCarrito
    {
        Task<int> AddAsync(TbCarrito entity);
        Task<ICollection<TbCarrito>> ListAsync();
        
        Task DeleteAsync(int id);

        Task<ICollection<TbCarrito>> ListByUserAndDateAsync(int userId, DateTime fecha);
    }
}
