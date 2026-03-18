using AutoMapper;
using SistemaLibreria.Application.DTOs;
using SistemaLibreria.Application.Services.Interfaces;
using SistemaLibreria.Infraestructure.Models;
using SistemaLibreria.Infraestructure.Repository.Implementations;
using SistemaLibreria.Infraestructure.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.Services.Implementations
{
    public class ServicePromocion : IServicePromocion
    {
        private readonly IRepositoryPromocion _repository;
        private readonly IMapper _mapper;

        public ServicePromocion(IRepositoryPromocion repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
            
        }

        public async Task<ICollection<PromocionDTO>> ListAsync()
        {
            var promociones = await _repository.ListAsync();
            return _mapper.Map<ICollection<PromocionDTO>>(promociones);
        }

        public async Task<int> AddAsync(PromocionDTO dto)
        {
            var promocionObjeto = _mapper.Map<TbPromocion>(dto);
            return await _repository.AddAsync(promocionObjeto);
        }

        public async Task<int> UpdateAsync(PromocionDTO dto)
        {
            var productoObjeto = _mapper.Map<TbPromocion>(dto);
            return await _repository.UpdateAsync(productoObjeto);
        }

        public async Task<PromocionProductoDTO> FindByProductIdAsync(int id)
        {
            var entity = await _repository.FindByProductIdAsync(id);
            var dto = _mapper.Map<PromocionProductoDTO>(entity);

            // Mapear los productos adicionales
            if (entity?.IdPromocionNavigation?.TbPromocionProducto != null)
            {
                dto.Productos = _mapper.Map<ICollection<ProductoDTO>>(
                    entity.IdPromocionNavigation.TbPromocionProducto
                        .Select(pp => pp.IdProductoNavigation)
                        .Where(p => p != null)
                        .ToList()
                );
            }

            return dto;
        }

        public async Task<PromocionCategoriaDTO> FindByCategoriatIdAsync(int id)
        {
            var entity = await _repository.FindByCategoriatIdAsync(id);
            var dto = _mapper.Map<PromocionCategoriaDTO>(entity);

            // Mapear las categorías adicionales
            if (entity?.IdPromocionNavigation?.TbPromocionCategoria != null)
            {
                dto.Categorias = _mapper.Map<ICollection<CategoriaDTO>>(
                    entity.IdPromocionNavigation.TbPromocionCategoria
                        .Select(pc => pc.IdCategoriaNavigation)
                        .Where(c => c != null)
                        .ToList()
                );
            }

            return dto;
        }

        public async Task<PromocionDTO> FindByIdAsync(int id)
        {
            var entity = await _repository.FindByIdAsync(id);
            var dto = _mapper.Map<PromocionDTO>(entity);
            return dto;
        }
    }
}
