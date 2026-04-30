using AutoMapper;
using System.Runtime;
using test.DTOs;
using test.Models;

namespace test.Automapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile() {
            CreateMap<ProductInsertDto, Product>();
            CreateMap<Product, ProductDto>();
            CreateMap<ProductUpdateDto, Product>();

        }
    }
}
