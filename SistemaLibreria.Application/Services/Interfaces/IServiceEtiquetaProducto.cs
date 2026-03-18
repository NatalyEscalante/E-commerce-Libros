using SistemaLibreria.Application.DTOs;
using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.Services.Interfaces
{
    public interface IServiceEtiquetaProducto
    {
        Task<int> AddAsync(EtiquetaProductoDTO dto);
        Task DeleteAsync(EtiquetaProductoDTO dto);

        Task<ICollection<EtiquetaProductoDTO>> ListAsync();

    }
}
