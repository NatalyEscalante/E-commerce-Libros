using SistemaLibreria.Application.DTOs;
using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.Services.Interfaces
{
    public interface IServiceImagenProducto
    {
        Task AddAsync(ImagenProductoDTO dto);
        Task DeleteAsync(int id);
        Task<ICollection<ImagenProductoDTO>> ListAsync();

    }
}

