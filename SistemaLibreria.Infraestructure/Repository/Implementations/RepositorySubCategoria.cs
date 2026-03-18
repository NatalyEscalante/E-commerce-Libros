using SistemaLibreria.Infraestructure.Data;
using SistemaLibreria.Infraestructure.Models;
using SistemaLibreria.Infraestructure.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Infraestructure.Repository.Implementations
{
    public class RepositorySubCategoria : IRepositorySubCategoria
    {
        private readonly LibreriaContext _context;
        public RepositorySubCategoria(LibreriaContext context)
        {
            _context = context;
        }

        public async Task<ICollection<TbSubCategoria>> ListAsync()
        {
            return await _context.Set<TbSubCategoria>()
                .Include(s => s.TbProducto).ThenInclude(p=>p.TbImagenProducto)
                .Include(s=>s.TbProducto).ThenInclude(p=>p.TbEtiquetaProducto)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<TbSubCategoria> FindByIdAsync(int id)
        {
            var @object = await _context.TbSubCategoria
                 .Include(s => s.TbProducto).ThenInclude(p => p.TbImagenProducto)
                .Include(s => s.TbProducto).ThenInclude(p => p.TbEtiquetaProducto)
                 .FirstOrDefaultAsync(P => P.IdSubCategoria == id);
            return @object!;

        }
    }
}
