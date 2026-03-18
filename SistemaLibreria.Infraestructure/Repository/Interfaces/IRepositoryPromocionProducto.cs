using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Infraestructure.Repository.Interfaces
{
    public interface IRepositoryPromocionProducto
    {
        Task<int> AddAsync(TbPromocionProducto entidad);
        Task DeleteAsync(TbPromocionProducto entity);
        Task<ICollection<TbPromocionProducto>> ListAsync();
    }
}
