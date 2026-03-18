using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Infraestructure.Repository.Interfaces
{
    public interface IRepositoryPromocionCategoria
    {
        Task<int> AddAsync(TbPromocionCategoria entidad);
        Task DeleteAsync(TbPromocionCategoria entity);
        Task<ICollection<TbPromocionCategoria>> ListAsync();
    }
}
