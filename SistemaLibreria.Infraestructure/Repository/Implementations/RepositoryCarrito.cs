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
    public class RepositoryCarrito : IRepositoryCarrito
    {
        private readonly LibreriaContext _context;
        public RepositoryCarrito(LibreriaContext context)
        {
            _context = context;
        }
        public async Task<int> AddAsync(TbCarrito entity)
        {
            await _context.Set<TbCarrito>().AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity.IdCarrito;
        }

        public async Task DeleteAsync(int id)
        {
            var carrito = await _context.Set<TbCarrito>().FindAsync(id);
            if (carrito != null)
            {
                _context.Set<TbCarrito>().Remove(carrito);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<ICollection<TbCarrito>> ListAsync()
        {
            return await _context.TbCarrito
                .Include(p => p.IdUsuarioNavigation)
                .Include(p => p.TbItemCarrito).ThenInclude(t => t.IdProductoNavigation).ThenInclude(i=>i.TbImagenProducto)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<ICollection<TbCarrito>> ListByUserAndDateAsync(int userId, DateTime fecha)
        {
            return await _context.TbCarrito
        .Include(p => p.TbItemCarrito).ThenInclude(p => p.IdProductoNavigation).ThenInclude(i => i.TbImagenProducto)
        .Where(i => i.IdUsuario == userId && i.FechaCreacion.Value.Date == fecha.Date)
        .AsNoTracking()
        .ToListAsync();
        }
    }
}
