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
    public class SubCategoriaProfile : Profile
    {
        public SubCategoriaProfile()
        {
            CreateMap<SubCategoriaDTO, TbSubCategoria>().ReverseMap();
            CreateMap<SubCategoriaDTO, TbSubCategoria>();
        }
    }
}
