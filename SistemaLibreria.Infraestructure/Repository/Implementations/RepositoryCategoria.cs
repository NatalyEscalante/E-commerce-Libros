using Microsoft.EntityFrameworkCore;
using SistemaLibreria.Infraestructure.Data;
using SistemaLibreria.Infraestructure.Models;
using SistemaLibreria.Infraestructure.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SistemaLibreria.Infraestructure.Repository.Implementations
{
    public class RepositoryCategoria : IRepositoryCategoria
    {
        private readonly LibreriaContext _context;

        public RepositoryCategoria(LibreriaContext context)
        {
            _context = context;
        }

        // Obtener todas las categorías con sus relaciones
        public async Task<ICollection<TbCategoria>> ListAsync()
        {
            return await _context.Set<TbCategoria>()
                .Include(s => s.TbSubCategoria).ThenInclude(p => p.TbProducto).ThenInclude(i => i.TbImagenProducto)
                .Include(s => s.TbSubCategoria).ThenInclude(p => p.TbProducto).ThenInclude(e => e.TbEtiquetaProducto)
                .AsNoTracking()
                .ToListAsync();
        }

        // Obtener una categoría por ID con sus relaciones
        public async Task<TbCategoria> FindByIdAsync(int id)
        {
            
            var @object = await _context.TbCategoria
                .Include(s => s.TbSubCategoria).ThenInclude(p => p!.TbProducto).ThenInclude(i=>i.TbImagenProducto)
                .Include(s => s.TbSubCategoria).ThenInclude(p => p.TbProducto).ThenInclude(e=>e.TbEtiquetaProducto)
                .FirstOrDefaultAsync(P => P.IdCategoria == id);
            return @object!;
        }
    }
}
