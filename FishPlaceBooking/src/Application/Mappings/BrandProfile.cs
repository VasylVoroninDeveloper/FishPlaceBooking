using AutoMapper;
using FishPlaceBooking.Application.Features.Brands.Commands.AddEdit;
using FishPlaceBooking.Application.Features.Brands.Queries.GetAll;
using FishPlaceBooking.Application.Features.Brands.Queries.GetById;
using FishPlaceBooking.Domain.Entities.Catalog;

namespace FishPlaceBooking.Application.Mappings
{
    public class BrandProfile : Profile
    {
        public BrandProfile()
        {
            CreateMap<AddEditBrandCommand, Brand>().ReverseMap();
            CreateMap<GetBrandByIdResponse, Brand>().ReverseMap();
            CreateMap<GetAllBrandsResponse, Brand>().ReverseMap();
        }
    }
}