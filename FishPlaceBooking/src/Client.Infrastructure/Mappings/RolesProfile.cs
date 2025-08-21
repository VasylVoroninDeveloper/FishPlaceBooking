using AutoMapper;
using FishPlaceBooking.Application.Requests.Identity;
using FishPlaceBooking.Application.Responses.Identity;

namespace FishPlaceBooking.Client.Infrastructure.Mappings
{
    public class RoleProfile : Profile
    {
        public RoleProfile()
        {
            CreateMap<PermissionResponse, PermissionRequest>().ReverseMap();
            CreateMap<RoleClaimResponse, RoleClaimRequest>().ReverseMap();
        }
    }
}