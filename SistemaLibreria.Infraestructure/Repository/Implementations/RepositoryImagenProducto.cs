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
    public class RepositoryImagenProducto : IRepositoryImagenProducto
    {
        private readonly LibreriaContext _context;
        public RepositoryImagenProducto(LibreriaContext context)
        {
            _context = context;
        }

        public async Task<ICollection<TbImagenProducto>> ListAsync()
        {
            return await _context.TbImagenProducto
                .Include(p => p.IdProductoNavigation)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task DeleteAsync(int id)
        {
           
            var imagen = await _context.Set<TbImagenProducto>().FindAsync(id);
            if (imagen != null)
            {
                _context.Set<TbImagenProducto>().Remove(imagen);
                await _context.SaveChangesAsync();
            }
        }
        public async Task AddAsync(TbImagenProducto imagen)
        {
            await _context.Set<TbImagenProducto>().AddAsync(imagen);
            await _context.SaveChangesAsync();
        }


    }
}
