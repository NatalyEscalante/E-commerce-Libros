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
    public class RepositoryMetodoPago : IRepositoryMetodoPago
    {
        private readonly LibreriaContext _context;
        public RepositoryMetodoPago(LibreriaContext context)
        {
            _context = context;
        }
        public async Task<ICollection<TbMetodoPago>> ListAsync()
        {
            return await _context.Set<TbMetodoPago>()
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
