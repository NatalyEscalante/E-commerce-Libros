
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Reflection.Metadata;
using SistemaLibreria.Infraestructure.Data;
using SistemaLibreria.Infraestructure.Models;
using Microsoft.EntityFrameworkCore;
using SistemaLibreria.Infraestructure.Repository.Interfaces;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace SistemaLibreria.Infraestructure.Repository.Implementations
{
    public class RepositoryUsuario : IRepositoryUsuario
    {
        private readonly LibreriaContext _context;

        public RepositoryUsuario(LibreriaContext context)
        {
            _context = context;
        }

        public async Task<ICollection<TbUsuario>> FindByNameAsync(string nombre)
        {
           var collection = await _context.Set<TbUsuario>().Where(p=> p.NombreUsuario.Contains(nombre)).ToListAsync();   
            return collection;
        }

        public  async Task<ICollection<TbUsuario>> ListAsync()
        {
            var collection = await _context.Set<TbUsuario>().Include(u => u.IdRolNavigation).OrderByDescending(u=> u.IdRol).AsNoTracking().ToListAsync();
            return collection;
        }

        public async Task<TbUsuario> FindByIdAsync(int id)
        {
            var @object = await _context.Set<TbUsuario>().Where(x => x.IdUsuario == id).Include(x => x.IdRolNavigation).FirstAsync();
            return @object!;
        }

        public async Task<int> AddAsync(TbUsuario entity)
        {
            await _context.Set<TbUsuario>().AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity.IdUsuario;
        }

        //Metodo para actualizar un Usuario
        public async Task UpdateAsync(TbUsuario entity)
        {
            // Convertir bool? a byte si es necesario
            if (entity.Activo.HasValue)
            {
                // Asumiendo que en la base es 1/0
                entity.Activo = entity.Activo.Value ? true : false;
            }

            var rol = await _context.Set<TbRol>().FindAsync(entity.IdRol);
            entity.IdRolNavigation = rol!;

            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var @object = await FindByIdAsync(id);
            _context.Remove(@object);
            _context.SaveChanges();
        }

        public async Task<TbUsuario> LoginAsync(string id, string password)
        {
            var @object = await _context.Set<TbUsuario>()
                                        .Include(b => b.IdRolNavigation)
                                        .Where(p => p.Correo == id && p.Contrasena == password)
                                        .FirstOrDefaultAsync();
            return @object!;
        }
    }
}
