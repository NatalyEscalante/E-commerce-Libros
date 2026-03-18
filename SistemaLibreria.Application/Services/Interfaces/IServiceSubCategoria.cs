using SistemaLibreria.Application.DTOs;
using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.Services.Interfaces
{
    public interface IServiceSubCategoria
    {
        Task<ICollection<SubCategoriaDTO>> ListAsync();
        Task<SubCategoriaDTO> FindByIdAsync(int id);
    }
}
