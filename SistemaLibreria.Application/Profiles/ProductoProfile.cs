using AutoMapper;
using SistemaLibreria.Application.DTOs;
using SistemaLibreria.Infraestructure.Models;

namespace SistemaLibreria.Application.Profiles
{
    public class ProductoProfile : Profile
    {
        public ProductoProfile()
        {
            CreateMap<ProductoDTO, TbProducto>().ReverseMap();
            CreateMap<ProductoDTO, TbProducto>();

        }
    }
}