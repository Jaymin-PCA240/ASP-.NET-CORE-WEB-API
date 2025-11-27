using AutoMapper;
using MyWebApi.DTOs.Request;
using MyWebApi.DTOs.Response;
using MyWebApi.Models;

namespace MyWebApi.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateProductRequest, Product>();
            CreateMap<UpdateProductRequest, Product>();
            CreateMap<Product, ProductResponse>();
        }
    }
}
