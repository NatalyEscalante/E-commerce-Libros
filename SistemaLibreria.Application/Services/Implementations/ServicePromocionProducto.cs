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
    public class ServicePromocionProducto : IServicePromocionProducto
    {
        private readonly IRepositoryPromocionProducto _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<ServicePromocionProducto> _logger;

        public ServicePromocionProducto(
            IRepositoryPromocionProducto repository,
            IMapper mapper,
            ILogger<ServicePromocionProducto> logger
            )
        {
            _mapper = mapper;
            _repository = repository;
            _logger = logger;

        }

        public async Task<int> AddAsync(PromocionProductoDTO dto)
        {
            var model = _mapper.Map<TbPromocionProducto>(dto);
            return await _repository.AddAsync(model);
        }

        public async Task DeleteAsync(PromocionProductoDTO dto)
        {
            var model = _mapper.Map<TbPromocionProducto>(dto);
            await _repository.DeleteAsync(model);
        }

        public async Task<ICollection<PromocionProductoDTO>> ListAsync()
        {
            var list = await _repository.ListAsync();
            var collection = _mapper.Map<ICollection<PromocionProductoDTO>>(list);
            return collection;
        }
    }
}
