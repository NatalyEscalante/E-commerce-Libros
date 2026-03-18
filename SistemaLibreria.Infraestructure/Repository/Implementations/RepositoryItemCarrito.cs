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
    public class RepositoryItemCarrito : IRepositoryItemCarrito
    {
        private readonly LibreriaContext _context;
        public RepositoryItemCarrito(LibreriaContext context)
        {
            _context = context;
        }
        public async Task<int> AddAsync(TbItemCarrito entity)
        {
            await _context.Set<TbItemCarrito>().AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity.IdItem;
        }

        public async Task DeleteAsync(int id)
        {
            var carrito = await _context.Set<TbItemCarrito>().FindAsync(id);
            if (carrito != null)
            {
                _context.Set<TbItemCarrito>().Remove(carrito);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<TbItemCarrito> FindByIdAsync(int id)
        {
            var @objeto = await _context.TbItemCarrito
                .Include(p => p.IdCarritoNavigation).ThenInclude(c => c.IdUsuarioNavigation)
                .Include(p => p.IdProductoNavigation).ThenInclude(i => i.TbImagenProducto)
                .FirstOrDefaultAsync(p => p.IdItem == id);

            return objeto!;
        }



        public async Task UpdateAsync(TbItemCarrito entity)
        {
           
                var @objecto = await _context.Set<TbItemCarrito>().Where(x => x.IdItem == entity.IdItem).FirstOrDefaultAsync();
                objecto!.Cantidad = entity.Cantidad; 
                await _context.SaveChangesAsync();
            
        }
    }
}
