using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SistemaLibreria.Application.DTOs;
using SistemaLibreria.Application.Services.Interfaces;
using SistemaLibreria.Infraestructure.Models;
using SistemaLibreria.Infraestructure.Repository.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.Services.Implementations
{
    public class ServiceProducto : IServiceProducto
    {
        private readonly IRepositoryProducto _repository;
        private readonly IMapper _mapper;

        public ServiceProducto(IRepositoryProducto repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ProductoDTO> FindByIdAsync(int id)
        { 
            var entity = await _repository.FindByIdAsync(id);
            var dto = _mapper.Map<ProductoDTO>(entity);
            return dto;
        }

        public async Task<List<ImagenProductoDTO>> GetByProductoIdAsync(int productoId)
        {
            var imagenes = await _repository.GetByProductoIdAsync(productoId);
            return _mapper.Map<List<ImagenProductoDTO>>(imagenes);
        }

        public async Task<ICollection<ProductoDTO>> ListAsync()
        {
            var list = await _repository.ListAsync();
            var collection = _mapper.Map<ICollection<ProductoDTO>>(list);
            return collection;
        }

        public async Task<List<ProductoDTO>> GetBySubCategoriaAsync(int idSubCategoria, int excludeProductoId)
        {
            var productos = await _repository.GetBySubCategoriaAsync(idSubCategoria, excludeProductoId);
            var dtos = _mapper.Map<List<ProductoDTO>>(productos);

            return dtos;
        }

        public async Task<int> AddAsync(ProductoDTO dto)
        {
            var productoObjeto = _mapper.Map<TbProducto>(dto);
            return await _repository.AddAsync(productoObjeto);
        }

        public async Task<int> UpdateAsync(ProductoDTO dto)
        {
            var productoObjeto = _mapper.Map<TbProducto>(dto);
            return await _repository.UpdateAsync(productoObjeto);
        }

       /* public async Task<ICollection<TbProducto>> BuscarByNombreAsync(string nombre)
        {
            var list = await _repository.BuscarByNombreAsync(nombre);

            var collection = _mapper.Map<ICollection<TbProducto>>(list);

            return collection;
        }*/

        
    }
}