using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Infraestructure.Repository.Interfaces
{
    public interface IRepositoryItemCarrito
    {
        Task<int> AddAsync(TbItemCarrito entity);
        Task DeleteAsync(int id);
        Task UpdateAsync(TbItemCarrito entity);
       
        Task<TbItemCarrito> FindByIdAsync(int id);

    }
}
