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
    public class ServiceDetalleCompra : IServiceDetalleCompra
    {
        private readonly IRepositoryDetalleCompra _repository;
        private readonly IMapper _mapper;

        public ServiceDetalleCompra(IRepositoryDetalleCompra repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<int> AddAsync(DetalleCompraDTO entity)
        {
            var objeto = _mapper.Map<TbDetalleCompra>(entity);
            return await _repository.AddAsync(objeto);
        }

        public async Task<DetalleCompraDTO> FindByIdAsync(int id)
        {
            var entity = await _repository.FindByIdAsync(id);
            var dto = _mapper.Map<DetalleCompraDTO>(entity);
            return dto;
        }

        public async Task<ICollection<DetalleCompraDTO>> ListAsync()
        {
            var list = await _repository.ListAsync();
            var collection = _mapper.Map<ICollection<DetalleCompraDTO>>(list);
            return collection;
        }
    }
}
