using AutoMapper;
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
    public class ServiceSubCategoria : IServiceSubCategoria
    {
        private readonly IRepositorySubCategoria _repository;
        private readonly IMapper _mapper;

        public ServiceSubCategoria(IRepositorySubCategoria repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<SubCategoriaDTO> FindByIdAsync(int id)
        {
            var entity = await _repository.FindByIdAsync(id);
            return _mapper.Map<SubCategoriaDTO>(entity);
        }

        public async Task<ICollection<SubCategoriaDTO>> ListAsync()
        {
            var list = await _repository.ListAsync();
            return _mapper.Map<ICollection<SubCategoriaDTO>>(list);
        }
    }
}
