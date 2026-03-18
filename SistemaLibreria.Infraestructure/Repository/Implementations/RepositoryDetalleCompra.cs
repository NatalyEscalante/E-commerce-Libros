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
    public class RepositoryDetalleCompra : IRepositoryDetalleCompra
    {
        private readonly LibreriaContext _context;
        public RepositoryDetalleCompra(LibreriaContext context)
        {
            _context = context;
        }
        public async Task<int> AddAsync(TbDetalleCompra entity)
        {
            await _context.Set<TbDetalleCompra>().AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity.IdDetalle;
        }

        public async Task<TbDetalleCompra> FindByIdAsync(int id)
        {
            var @object = await _context.TbDetalleCompra
                 .Include(d => d.IdProductoNavigation).ThenInclude(i => i.TbImagenProducto)
               .Include(d => d.IdCompraNavigation).ThenInclude(m => m.IdMetodoPagoNavigation)
               .Include(d => d.IdCompraNavigation).ThenInclude(e => e.IdEstadoNavigation)
               .Include(d => d.IdCompraNavigation).ThenInclude(u => u.IdUsuarioNavigation)
                 .FirstOrDefaultAsync(d => d.IdDetalle == id);

            return @object!;
        }

        public async Task<ICollection<TbDetalleCompra>> ListAsync()
        {
            return await _context.Set<TbDetalleCompra>()
               .Include(d => d.IdProductoNavigation).ThenInclude(i => i.TbImagenProducto)
               .Include(d => d.IdCompraNavigation).ThenInclude(m => m.IdMetodoPagoNavigation)
               .Include(d => d.IdCompraNavigation).ThenInclude(e => e.IdEstadoNavigation)
               .Include(d => d.IdCompraNavigation).ThenInclude(u => u.IdUsuarioNavigation)
               .AsNoTracking()
               .ToListAsync();
        }
    }
}
