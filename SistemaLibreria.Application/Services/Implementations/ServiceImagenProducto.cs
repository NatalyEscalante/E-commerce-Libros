using AutoMapper;
using Microsoft.AspNetCore.Http;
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
    public class ServiceImagenProducto : IServiceImagenProducto
    {
        private readonly IRepositoryImagenProducto _repository;
        private readonly IMapper _mapper;

        public ServiceImagenProducto(IRepositoryImagenProducto repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ICollection<ImagenProductoDTO>> ListAsync()
        {
            var list = await _repository.ListAsync();
            var collection = _mapper.Map<ICollection<ImagenProductoDTO>>(list);
            return collection;
        }
        public async Task AddAsync(ImagenProductoDTO dto)
        {
            var imagen = _mapper.Map<TbImagenProducto>(dto);
            await _repository.AddAsync(imagen);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }


    }
}
