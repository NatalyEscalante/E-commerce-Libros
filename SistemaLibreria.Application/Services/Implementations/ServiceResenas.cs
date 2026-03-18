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
    public class ServiceResenas : IServiceResenas
    {
        private readonly IRepositoryResenas _repository;
        private readonly IMapper _mapper;

        public ServiceResenas(IRepositoryResenas repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResenaDTO> FindByIdAsync(int id)
        {
            var @object = await _repository.FindByIdAsync(id);
            var objectMapped = _mapper.Map<ResenaDTO>(@object);
            return objectMapped;
        }

        public async Task<ICollection<ResenaDTO>> ListAsync()
        {
            //Obtener datos del repositorio
            var list = await _repository.ListAsync();
            // Map List<Autor> a ICollection<BodegaDTO>
            var collection = _mapper.Map<ICollection<ResenaDTO>>(list);
            // Return lista
            return collection;
        }
       
        public async Task<int> AddAsync(ResenaDTO entity)
        {
            var resenaObjeto =  _mapper.Map<TbResena>(entity);
            return await _repository.AddAsync(resenaObjeto);
        }
    }
}
