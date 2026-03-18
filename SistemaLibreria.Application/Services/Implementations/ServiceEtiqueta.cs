using AutoMapper;
using SistemaLibreria.Application.DTOs;
using SistemaLibreria.Application.Services.Interfaces;
using SistemaLibreria.Infraestructure.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.Services.Implementations
{
    
    public class ServiceEtiqueta : IServiceEtiqueta
    {
        private readonly IRepositoryEtiqueta _repository;
        private readonly IMapper _mapper;

        public ServiceEtiqueta(IRepositoryEtiqueta repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ICollection<CategoriaEtiquetaDTO>> ListAsync()
        {
            var lista = await _repository.ListAsync();
            var collection = _mapper.Map<ICollection<CategoriaEtiquetaDTO>>(lista); 
            return collection;
        }
    }
}
