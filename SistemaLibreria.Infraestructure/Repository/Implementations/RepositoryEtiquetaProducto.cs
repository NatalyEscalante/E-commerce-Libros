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
    public class RepositoryEtiquetaProducto : IRepositoryEtiquetaProducto
    {
        private readonly LibreriaContext _context;
        public RepositoryEtiquetaProducto(LibreriaContext context)
        {
            _context = context;
        }
 
        public async Task<int> AddAsync(TbEtiquetaProducto entidad)
        {
            await _context.Set<TbEtiquetaProducto>().AddAsync(entidad);
            await _context.SaveChangesAsync();
            return (int)entidad.IdCategoriaEtiqueta;
        }

        public async Task DeleteAsync(TbEtiquetaProducto entity)
        {
            var existing = await _context.TbEtiquetaProducto
            .FirstOrDefaultAsync(e => e.IdProducto == entity.IdProducto &&
                                    e.IdCategoriaEtiqueta == entity.IdCategoriaEtiqueta);

            if (existing != null)
            {
                _context.TbEtiquetaProducto.Remove(existing);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<ICollection<TbEtiquetaProducto>> ListAsync()
        {
            return await _context.TbEtiquetaProducto
           .Include(x => x.IdCategoriaEtiquetaNavigation)
           .Include(x => x.IdProductoNavigation)
           .AsNoTracking()
           .ToListAsync();
        }
    }
}
