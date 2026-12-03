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
           
            CreateMap<Order, OrderDTORequest>().ReverseMap();
            CreateMap<Order, OrderDTOResponse>().ReverseMap();
            CreateMap<Category, CategoryDTO>().ReverseMap();
            CreateMap<Product, ProductDTO>().ForCtorParam("CategoryName", opt => opt.MapFrom(src => src.Category.CategoryName)).ReverseMap();
            
            CreateMap<OrderItem, OrderItemDTOResponse>().ForCtorParam("ProductName", opt => opt.MapFrom(src => src.Product.ProductName)).ReverseMap();
            CreateMap<User, UserDTORequest>().ReverseMap();
            CreateMap<User, UserDTOResponse>().ReverseMap();
            CreateMap<User, LogInUserDTO>().ReverseMap();
            CreateMap<OrderItem, OrderItemDTORequest>().ReverseMap();
            
        }
        
    }
}
