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
    public class RepositoryCompra : IRepositoryCompra
    {
        private readonly LibreriaContext _context;
        public RepositoryCompra(LibreriaContext context)
        {
            _context = context;
        }
        public async Task<int> AddAsync(TbCompra entity)
        {
            await _context.Set<TbCompra>().AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity.IdCompra;
        }

        public async Task<TbCompra> FindByIdAsync(int id)
        {
            var @object = await _context.TbCompra
                 .Include(p => p.IdMetodoPagoNavigation)
                 .Include(p => p.IdUsuarioNavigation)
                 .Include(p => p.IdEstadoNavigation)
                 .Include(p => p.TbDetalleCompra).ThenInclude(r => r.IdProductoNavigation)
                 .FirstOrDefaultAsync(P => P.IdCompra == id);
            return @object!;
        }

        public async Task<ICollection<TbCompra>> ListAsync()
        {
            return await _context.TbCompra
                 .Include(p => p.IdMetodoPagoNavigation)
                 .Include(p => p.IdEstadoNavigation)
                 .Include(p => p.IdUsuarioNavigation)
                 .AsNoTracking()
                 .ToListAsync();
        }
    }
}
