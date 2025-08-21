using AutoMapper;
using FishPlaceBooking.Application.Interfaces.Chat;
using FishPlaceBooking.Application.Models.Chat;
using FishPlaceBooking.Infrastructure.Models.Identity;

namespace FishPlaceBooking.Infrastructure.Mappings
{
    public class ChatHistoryProfile : Profile
    {
        public ChatHistoryProfile()
        {
            CreateMap<ChatHistory<IChatUser>, ChatHistory<BlazorHeroUser>>().ReverseMap();
        }
    }
}