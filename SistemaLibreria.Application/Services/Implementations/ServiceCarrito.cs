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
    public class ServiceCarrito : IServiceCarrito
    {
        private readonly IRepositoryCarrito _repository;
        private readonly IMapper _mapper;

        public ServiceCarrito(IRepositoryCarrito repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<int> AddAsync(CarritoDTO entity)
        {
            var Objeto = _mapper.Map<TbCarrito>(entity);
            return await _repository.AddAsync(Objeto);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<ICollection<CarritoDTO>> ListAsync()
        {
            var list = await _repository.ListAsync();
            var collection = _mapper.Map<ICollection<CarritoDTO>>(list);
            return collection;
        }

        public async Task<ICollection<TbCarrito>> ListByUserAndDateAsync(int userId, DateTime fecha)
        {
            var list = await _repository.ListByUserAndDateAsync(userId, fecha);
            return _mapper.Map<ICollection<TbCarrito>>(list);
        }
    }
}
