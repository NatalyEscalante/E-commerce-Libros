using SistemaLibreria.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.Services.Interfaces
{
    public interface IServiceRol
    {
        Task<ICollection<RolDTOs>> ListAsync();
        Task<RolDTOs> FindByIdAsync(int id);
    }
}
