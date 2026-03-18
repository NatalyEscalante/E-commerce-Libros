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
    public class RepositoryPromocionCategoria : IRepositoryPromocionCategoria
    {
        private readonly LibreriaContext _context;

        public RepositoryPromocionCategoria(LibreriaContext context)
        {
            _context = context;
        }

        public async Task<int> AddAsync(TbPromocionCategoria entidad)
        {
            await _context.TbPromocionCategoria.AddAsync(entidad);
            await _context.SaveChangesAsync();
            return entidad.IdPromocionCategoria;
        }

        public async Task DeleteAsync(TbPromocionCategoria entity)
        {
            var existing = await _context.TbPromocionCategoria
                .FirstOrDefaultAsync(e => e.IdPromocion == entity.IdPromocion &&
                                        e.IdCategoria == entity.IdCategoria);

            if (existing != null)
            {
                _context.TbPromocionCategoria.Remove(existing);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<ICollection<TbPromocionCategoria>> ListAsync()
        {
            return await _context.TbPromocionCategoria
                .Include(pc => pc.IdPromocionNavigation)
                .Include(pc => pc.IdCategoriaNavigation)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
