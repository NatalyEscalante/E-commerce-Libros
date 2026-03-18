using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaLibreria.Infraestructure.Models;


namespace SistemaLibreria.Infraestructure.Repository.Interfaces
{
    public interface IRepositoryUsuario
    {
        Task<ICollection<TbUsuario>> FindByNameAsync(string nombre);
        Task<ICollection<TbUsuario>> ListAsync();
        Task<TbUsuario> FindByIdAsync(int id);
        Task<TbUsuario> LoginAsync(string id, string password);
        Task<int> AddAsync(TbUsuario entity);
        Task UpdateAsync(TbUsuario entity);
        Task DeleteAsync(int id);

    }
}
