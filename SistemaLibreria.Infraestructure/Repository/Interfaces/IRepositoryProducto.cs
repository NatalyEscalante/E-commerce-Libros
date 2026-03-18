using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Infraestructure.Repository.Interfaces
{
    public interface IRepositoryProducto
    {
        Task<ICollection<TbProducto>> ListAsync();
        Task<TbProducto> FindByIdAsync(int id);
        Task<List<TbImagenProducto>> GetByProductoIdAsync(int productoId);
        Task<List<TbProducto>> GetBySubCategoriaAsync(int idSubCategoria, int excludeProductoId);
        Task<ICollection<TbProducto>> GetByCategoriaIdAsync(int idCategoria);
        Task<int> AddAsync(TbProducto entity);
        Task<int> UpdateAsync(TbProducto entity);
        //Task<ICollection<TbProducto>> BuscarByNombreAsync(string nombre);
    }
}
