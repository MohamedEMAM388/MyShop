using AutoMapper;
using myshop.Entities.Models;
using myShop.BLL.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myShop.BLL.Mapping
{
    internal class OrderProfile : Profile
    {

        public OrderProfile()
        {
            CreateMap<Order, OrderDTO>()
                .ForMember(
                    dest => dest.CustomerName,
                    opt => opt.MapFrom(src => src.ApplicationUser.Name)
                )
                .ForMember(
                    dest => dest.OrderDate,
                    opt => opt.MapFrom(src => src.OrderDate)
                )
                .ForMember(
                    dest => dest.Total,
                    opt => opt.MapFrom(src => src.TotalPrice)
                )
                .ForMember(
                    dest => dest.Status,
                    opt => opt.MapFrom(src => src.Status.ToString())
                );
        }
    }
}
