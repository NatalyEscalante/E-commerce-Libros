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
    public class MetodoPagoProfile : Profile
    {
        public MetodoPagoProfile()
        {
            CreateMap<MetodoPagoDTO, TbMetodoPago>().ReverseMap();
            CreateMap<MetodoPagoDTO, TbMetodoPago>();
        }
    }
}
