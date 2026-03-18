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
    public class RepositoryPromocionProducto : IRepositoryPromocionProducto
    {
        private readonly LibreriaContext _context;
        public RepositoryPromocionProducto(LibreriaContext context)
        {
            _context = context;
        }
        public async Task<int> AddAsync(TbPromocionProducto entidad)
        {
            await _context.Set<TbPromocionProducto>().AddAsync(entidad);
            await _context.SaveChangesAsync();
            return (int)entidad.IdProducto;
        }

        public async Task DeleteAsync(TbPromocionProducto entity)
        {
            var existing = await _context.TbPromocionProducto
            .FirstOrDefaultAsync(e => e.IdPromocion == entity.IdPromocion &&
                                    e.IdProducto == entity.IdProducto);

            if (existing != null)
            {
                _context.TbPromocionProducto.Remove(existing);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<ICollection<TbPromocionProducto>> ListAsync()
        {
            return await _context.TbPromocionProducto
           .Include(x => x.IdPromocionNavigation)
           .Include(x => x.IdProductoNavigation)
           .AsNoTracking()
           .ToListAsync(); 
        }
    }
}
