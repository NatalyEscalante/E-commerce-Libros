using SistemaLibreria.Application.DTOs;
using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.Services.Interfaces
{
    public interface IServiceProducto
    {
        Task<ICollection<ProductoDTO>> ListAsync();
        Task<ProductoDTO> FindByIdAsync(int id);
        Task<List<ImagenProductoDTO>> GetByProductoIdAsync(int productoId);
        Task<List<ProductoDTO>> GetBySubCategoriaAsync(int idSubCategoria, int excludeProductoId);
        Task<int> AddAsync(ProductoDTO dto);
        Task<int> UpdateAsync(ProductoDTO dto);
       // Task<ICollection<TbProducto>> BuscarByNombreAsync(string nombre);

    }
}
