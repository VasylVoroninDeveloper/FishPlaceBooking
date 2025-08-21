using AutoMapper;
using FishPlaceBooking.Infrastructure.Models.Identity;
using FishPlaceBooking.Application.Responses.Identity;

namespace FishPlaceBooking.Infrastructure.Mappings
{
    public class RoleProfile : Profile
    {
        public RoleProfile()
        {
            CreateMap<RoleResponse, BlazorHeroRole>().ReverseMap();
        }
    }
}