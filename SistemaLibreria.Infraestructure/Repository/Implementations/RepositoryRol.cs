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
    public class RepositoryRol : IRepositoryRol
    {
        private readonly LibreriaContext _context;

        public RepositoryRol(LibreriaContext context)
        {
            _context = context;
        }

        public Task<TbRol> FindByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<ICollection<TbRol>> ListAsync()
        {
            //Select * from Tb_Rol
            var collection = await _context.Set<TbRol>().ToListAsync();
            return collection;
        }
    }
}
