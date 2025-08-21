using AutoMapper;
using FishPlaceBooking.Application.Features.Products.Commands.AddEdit;
using FishPlaceBooking.Domain.Entities.Catalog;

namespace FishPlaceBooking.Application.Mappings
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<AddEditProductCommand, Product>().ReverseMap();
        }
    }
}