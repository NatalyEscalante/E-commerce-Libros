using AutoMapper;
using SistemaLibreria.Application.DTOs;
using SistemaLibreria.Infraestructure.Models;

namespace SistemaLibreria.Application.Profiles
{
    public class PromocionProfile : Profile
    {
        /*public PromocionProfile()
        {
            // Configuración principal de mapeos
            ConfigurePromocionMappings();
            ConfigureRelationalMappings();
            
        }

        private void ConfigurePromocionMappings()
        {
            CreateMap<TbPromocion, PromocionDTO>()
                .ForMember(dest => dest.Estado, opt => opt.Ignore())
                .ForMember(dest => dest.Categorias, opt => opt.MapFrom(src => src.TbPromocionCategoria))
                .ForMember(dest => dest.ProductosDirectos, opt => opt.MapFrom(src => src.TbPromocionProducto))
                .ReverseMap()
                .ForMember(dest => dest.TbPromocionCategoria, opt => opt.Ignore())
                .ForMember(dest => dest.TbPromocionProducto, opt => opt.Ignore());
        }

        private void ConfigureRelationalMappings()
        {
            // Mapeo de relaciones de Promoción
            CreateMap<TbPromocionCategoria, PromocionCategoriaDTO>()
                .ForMember(dest => dest.Categoria, opt => opt.MapFrom(src => src.IdCategoriaNavigation))
                .ReverseMap()
                .ForMember(dest => dest.IdCategoriaNavigation, opt => opt.Ignore());

            
            CreateMap<TbPromocionProducto, PromocionProductoDTO>()
                .ForMember(dest => dest.Producto, opt => opt.MapFrom(src => src.IdProductoNavigation))
                .ReverseMap()
                .ForMember(dest => dest.IdProductoNavigation, opt => opt.Ignore());
        }*/
        public PromocionProfile()
        {
            CreateMap<PromocionDTO, TbPromocion>().ReverseMap();
            CreateMap<PromocionDTO, TbPromocion>();
        }
        
    }
}