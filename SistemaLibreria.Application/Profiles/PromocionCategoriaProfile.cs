using AutoMapper;
using SistemaLibreria.Application.DTOs;
using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.Profiles
{
    public class PromocionCategoriaProfile : Profile
    {
        public PromocionCategoriaProfile()
        {
            CreateMap<PromocionCategoriaDTO, TbPromocionCategoria>().ReverseMap();
            CreateMap<PromocionCategoriaDTO, TbPromocionCategoria>();
        }
    }
}
