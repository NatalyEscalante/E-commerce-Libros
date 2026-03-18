using AutoMapper;
using Microsoft.Extensions.Logging;
using SistemaLibreria.Application.DTOs;
using SistemaLibreria.Application.Services.Interfaces;
using SistemaLibreria.Infraestructure.Models;
using SistemaLibreria.Infraestructure.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.Services.Implementations
{
    public class ServiceEtiquetaProducto : IServiceEtiquetaProducto
    {
        private readonly IRepositoryEtiquetaProducto _repository;
        private readonly IMapper _mapper;
       

        public ServiceEtiquetaProducto(
            IRepositoryEtiquetaProducto repository, 
            IMapper mapper)
        {
            _mapper = mapper;
            _repository = repository;
        }
        public async Task<int> AddAsync(EtiquetaProductoDTO dto)
        {
            var model = _mapper.Map<TbEtiquetaProducto>( dto );
            return await _repository.AddAsync( model );
            
        }

        public async Task DeleteAsync(EtiquetaProductoDTO dto)
        {
            var model = _mapper.Map<TbEtiquetaProducto>(dto);
            await _repository.DeleteAsync(model);
        }

        public async Task<ICollection<EtiquetaProductoDTO>> ListAsync()
        {
            var list = await _repository.ListAsync();
            var collection = _mapper.Map<ICollection<EtiquetaProductoDTO>>(list);
            return collection;
        }

    }
}
