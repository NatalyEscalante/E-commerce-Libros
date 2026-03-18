using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Infraestructure.Repository.Interfaces
{
    public interface IRepositoryPromocion
    {
        Task<ICollection<TbPromocion>> ListAsync();
        Task<TbPromocionProducto> FindByProductIdAsync(int id);
        Task<TbPromocionCategoria> FindByCategoriatIdAsync(int id);
        Task<TbPromocion> FindByIdAsync(int id);
        Task<int> AddAsync(TbPromocion entidad);
        Task<int> UpdateAsync(TbPromocion entidad);
    }
}
