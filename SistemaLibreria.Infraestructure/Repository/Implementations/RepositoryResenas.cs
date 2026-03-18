using Microsoft.EntityFrameworkCore;
using SistemaLibreria.Infraestructure.Data;
using SistemaLibreria.Infraestructure.Models;
using SistemaLibreria.Infraestructure.Repository.Interfaces;

public class RepositoryResenas : IRepositoryResenas
{

    private readonly LibreriaContext _context;
    public RepositoryResenas(LibreriaContext context)
    {
        _context = context;
    }
    public async Task<ICollection<TbResena>> ListAsync()
    {
        return await _context.TbResena
            .Include(x => x.IdProductoNavigation)
            .Include(x => x.IdUsuarioNavigation)
            .AsNoTracking()
            .ToListAsync();
    }


    public async Task<TbResena> FindByIdAsync(int id)
    {
        var @object = await _context.TbResena
            .Include(p => p.IdProductoNavigation)
            .Include(p => p.IdUsuarioNavigation)
            
            .FirstOrDefaultAsync(p => p.IdResena == id);
        return @object!;
    }

    public async Task<int> AddAsync(TbResena entity)
    {
        await _context.Set<TbResena>().AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity.IdProducto;
    }
}

