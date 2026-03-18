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
    public class ServiceCompra : IServiceCompra
    {
        private readonly IRepositoryCompra _repository;
        private readonly IMapper _mapper;

        public ServiceCompra(IRepositoryCompra repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<int> AddAsync(CompraDTO entity)
        {
            var objeto = _mapper.Map<TbCompra>(entity);
            return await _repository.AddAsync(objeto);
        }

        public async Task<CompraDTO> FindByIdAsync(int id)
        {
            var @object = await _repository.FindByIdAsync(id);
            var objectM = _mapper.Map<CompraDTO>(@object);
            return objectM;
        }

        public async Task<ICollection<CompraDTO>> ListAsync()
        {
            var list = await _repository.ListAsync();
            var collection = _mapper.Map<ICollection<CompraDTO>>(list);
            return collection;
        }
    }
}
