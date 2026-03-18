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
    public class ServicePromocionCategoria : IServicePromocionCategoria
    {

        private readonly IRepositoryPromocionCategoria _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<ServicePromocionCategoria> _logger;

        public ServicePromocionCategoria(
            IRepositoryPromocionCategoria repository,
            IMapper mapper,
            ILogger<ServicePromocionCategoria> logger
            )
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<int> AddAsync(PromocionCategoriaDTO dto)
        {
            var model = _mapper.Map<TbPromocionCategoria>( dto );
            return await _repository.AddAsync( model );
        }


        public async Task DeleteAsync(PromocionCategoriaDTO dto)
        {
            var model = _mapper.Map<TbPromocionCategoria>(dto);
            await _repository.DeleteAsync(model); 
        }

        public async Task<ICollection<PromocionCategoriaDTO>> ListAsync()
        {
            var list = await _repository.ListAsync();
            var collection = _mapper.Map<ICollection<PromocionCategoriaDTO>>(list);
            return collection;
        }
    }
}
