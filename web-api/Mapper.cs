using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Collections.Generic;
using System.Text;
using Entities;
using DTO;

namespace web_api
{
    public class Mapper:Profile
    {
        public Mapper() {
           
            CreateMap<Order, OrderDTOGet>().ReverseMap();
            CreateMap<Order, OrderDTOCreate>().ReverseMap();
            CreateMap<Category, CategoryDTO>().ReverseMap();
            CreateMap<Product, ProductDTO>().ReverseMap();
            CreateMap<User, UserDTOGet>().ReverseMap();
            CreateMap<User, UserDTOGetPost>().ReverseMap();
            CreateMap<User, UserDTOTo>().ReverseMap();
        }
        
    }
}
