using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Infraestructure.Repository.Interfaces
{
    public interface IRepositorySubCategoria
    {
        Task<ICollection<TbSubCategoria>> ListAsync();
        Task<TbSubCategoria> FindByIdAsync(int id);
       
    }

}
