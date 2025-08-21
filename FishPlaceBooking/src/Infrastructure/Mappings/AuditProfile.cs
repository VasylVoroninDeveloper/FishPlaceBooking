using AutoMapper;
using FishPlaceBooking.Infrastructure.Models.Audit;
using FishPlaceBooking.Application.Responses.Audit;

namespace FishPlaceBooking.Infrastructure.Mappings
{
    public class AuditProfile : Profile
    {
        public AuditProfile()
        {
            CreateMap<AuditResponse, Audit>().ReverseMap();
        }
    }
}