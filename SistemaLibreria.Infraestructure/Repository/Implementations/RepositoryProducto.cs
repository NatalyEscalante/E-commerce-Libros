using Microsoft.EntityFrameworkCore;
using SistemaLibreria.Infraestructure.Data;
using SistemaLibreria.Infraestructure.Models;
using SistemaLibreria.Infraestructure.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Infraestructure.Repository.Implementations
{
    public class RepositoryProducto : IRepositoryProducto
    {

        private readonly LibreriaContext _context;
        public RepositoryProducto(LibreriaContext context)
        {
            _context = context;
        }
        public async Task<ICollection<TbProducto>> ListAsync()
        {
            return await _context.TbProducto
                .Include(p => p.TbImagenProducto)
                .Include(p => p.IdSubCategoriaNavigation)
                .Include(p=>p.TbEtiquetaProducto).ThenInclude(e=>e.IdCategoriaEtiquetaNavigation)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<TbProducto> FindByIdAsync(int id)
        {
            var producto = await _context.TbProducto
                .Include(p => p.TbImagenProducto)
                .Include(p => p.IdSubCategoriaNavigation!)
                    .ThenInclude(c => c!.IdCategoriaNavigation!)
                    .ThenInclude(c => c!.TbPromocionCategoria!)
                    .ThenInclude(pc => pc!.IdPromocionNavigation!)
                .Include(p => p.TbResena!)
                    .ThenInclude(r => r!.IdUsuarioNavigation!)
                .Include(p => p.TbEtiquetaProducto!)
                    .ThenInclude(e => e!.IdCategoriaEtiquetaNavigation!)
                .Include(p => p.TbPromocionProducto!)
                    .ThenInclude(pp => pp!.IdPromocionNavigation!)
                .FirstOrDefaultAsync(p => p.IdProducto == id);

            return producto ?? throw new KeyNotFoundException($"Producto con ID {id} no encontrado");
        }

        public async Task<List<TbImagenProducto>> GetByProductoIdAsync(int productoId)
        {
            return await _context.TbImagenProducto
                .Where(i => i.IdProducto == productoId)
                .ToListAsync();
        }

        //metodo para productos relacionados
        public async Task<List<TbProducto>> GetBySubCategoriaAsync(int idSubCategoria, int excludeProductoId)
        {
            return await _context.TbProducto
                .Where(p => p.IdSubCategoria == idSubCategoria && p.IdProducto != excludeProductoId)
                .Include(p => p.TbImagenProducto)
                .Include(p => p.IdSubCategoriaNavigation)
                .Take(4) 
                .ToListAsync();

        }
        //Metodo para todas la categorias para promociones
        public async Task<ICollection<TbProducto>> GetByCategoriaIdAsync(int idCategoria)
        {
            return await _context.TbSubCategoria
                .Where(s => s.IdCategoria == idCategoria)
                .Include(s => s.TbProducto!)
                .ThenInclude(p => p.TbImagenProducto!)
                .SelectMany(s => s.TbProducto!)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<int> AddAsync(TbProducto entity)
        {
            await _context.Set<TbProducto>().AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity.IdProducto;
        }
       
        public async Task<int> UpdateAsync(TbProducto entity)
        {
            var productoExistente = await _context.TbProducto
         .FirstOrDefaultAsync(x => x.IdProducto == entity.IdProducto)
         ?? throw new Exception("Producto no encontrado");

            _context.Entry(productoExistente).CurrentValues.SetValues(entity);
            productoExistente.IdSubCategoria = entity.IdSubCategoria;

            await _context.SaveChangesAsync();
            return productoExistente.IdProducto;
        }

       /* public async Task<ICollection<TbProducto>> BuscarByNombreAsync(string nombre)
        {
            var collection = await _context.Set<TbProducto>()
                            .Where(p => p.NombreProducto.Contains(nombre))
                            .ToListAsync();
            return collection;
        }*/
    }
}
