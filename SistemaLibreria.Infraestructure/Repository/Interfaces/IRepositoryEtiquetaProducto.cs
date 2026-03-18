using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Infraestructure.Repository.Interfaces
{
    public  interface IRepositoryEtiquetaProducto
    {
        Task<int> AddAsync(TbEtiquetaProducto entidad);
        Task DeleteAsync(TbEtiquetaProducto entity);

        Task<ICollection<TbEtiquetaProducto>> ListAsync();

         

    }
}
