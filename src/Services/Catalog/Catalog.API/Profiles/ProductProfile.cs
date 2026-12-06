using AutoMapper;
using AutoMapper.Configuration;
using Catalog.API.Dtos;
using Catalog.API.Entities;

namespace Catalog.API.Profiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<Product, ProductReadDto>();
            CreateMap<ProductWriteDto, Product>();
        }
    }
}
