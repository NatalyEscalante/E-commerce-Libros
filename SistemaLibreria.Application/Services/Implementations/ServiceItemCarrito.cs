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
    public class ServiceItemCarrito : IServiceItemCarrito
    {
        private readonly IRepositoryItemCarrito _repository;
        private readonly IMapper _mapper;

        public ServiceItemCarrito(IRepositoryItemCarrito repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
            
        }
        public async Task<int> AddAsync(ItemCarritoDTO entity)
        {
            var Objeto = _mapper.Map<TbItemCarrito>(entity);
            return await _repository.AddAsync(Objeto);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<ItemCarritoDTO> FindByIdAsync(int id)
        {
            var entity = await _repository.FindByIdAsync(id);
            var dto = _mapper.Map<ItemCarritoDTO>(entity);
            return dto;
        }


        public async Task UpdateAsync(ItemCarritoDTO entity)
        {
            var Objeto = _mapper.Map<TbItemCarrito>(entity);
             await _repository.UpdateAsync(Objeto);
        }

        
    }
}
