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
    public class ItemCarritoProfile : Profile
    {
        public ItemCarritoProfile()
        {
            CreateMap<ItemCarritoDTO, TbItemCarrito>().ReverseMap();
            CreateMap<ItemCarritoDTO, TbItemCarrito>();
        }
    }
}
