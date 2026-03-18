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
    public class RepositoryPromocion : IRepositoryPromocion
    {
        private readonly LibreriaContext _context;

        public RepositoryPromocion(LibreriaContext context)
        {
            _context = context;
        }

        public async Task<ICollection<TbPromocion>> ListAsync()
        {
            return await _context.TbPromocion
               
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<TbPromocionProducto> FindByProductIdAsync(int id)
        {
            return await _context.TbPromocionProducto
                .Include(p => p.IdPromocionNavigation)
                .Include(p => p.IdProductoNavigation)
                    .ThenInclude(pp => pp.TbImagenProducto)
                .Include(p => p.IdPromocionNavigation.TbPromocionProducto)
            .ThenInclude(pp => pp.IdProductoNavigation)
                .ThenInclude(p => p.TbImagenProducto)
                .FirstOrDefaultAsync(p=> p.IdPromocion == id) ?? throw new Exception("Promoción no encontrada");
        }



        public async Task<TbPromocionCategoria> FindByCategoriatIdAsync(int id)
        {
            var @object = await _context.TbPromocionCategoria
                .Include(p => p.IdPromocionNavigation)
                .Include(P => P.IdCategoriaNavigation)
                    .ThenInclude(s => s!.TbSubCategoria!)
                            .ThenInclude(sc => sc!.TbProducto!)
                                .ThenInclude(p => p.TbImagenProducto)
                .FirstOrDefaultAsync(p => p.IdPromocion == id) ?? throw new Exception("Promoción no encontrada");

            return @object!;
        }


        public async Task<int> AddAsync(TbPromocion entidad)
        {
            await _context.Set<TbPromocion>().AddAsync(entidad);
            await _context.SaveChangesAsync();
            return entidad.IdPromocion;

        }

        public async Task<int> UpdateAsync(TbPromocion entidad)
        {
            var promocionesExistente = await _context.TbPromocion.FirstOrDefaultAsync(x => x.IdPromocion == entidad.IdPromocion)
                ?? throw new Exception("Promoción no encontrado"); ;

            // Actualizar propiedades
            _context.Entry(promocionesExistente).CurrentValues.SetValues(entidad);
            
            await _context.SaveChangesAsync();
            return promocionesExistente.IdPromocion;

        }

        public async Task<TbPromocion> FindByIdAsync(int id)
        {
            var @object = await _context.TbPromocion
                 
                 .Include(P => P.TbPromocionProducto)
                 .Include(p=>  p.TbPromocionCategoria)  
                 .FirstOrDefaultAsync(p => p.IdPromocion == id) ;

            return @object!;
        }
    }
}
