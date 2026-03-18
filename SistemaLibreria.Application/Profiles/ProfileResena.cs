using SistemaLibreria.Application.DTOs;
using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;

namespace SistemaLibreria.Application.Profiles
{
    public class ResenasProfile : Profile
    {
        public ResenasProfile()
        {
            CreateMap<ResenaDTO, TbResena>().ReverseMap();
            CreateMap<ResenaDTO, TbResena>();
        }
    }
}
