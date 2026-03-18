using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Infraestructure.Repository.Interfaces
{
    public interface IRepositoryResenas
    {
        Task<ICollection<TbResena>> ListAsync();
        Task<TbResena> FindByIdAsync(int id);
        Task<int> AddAsync(TbResena entity);
    }
}
