using FishPlaceBooking.Application.Interfaces.Common;

namespace FishPlaceBooking.Application.Interfaces.Services
{
    public interface ICurrentUserService : IService
    {
        string UserId { get; }
    }
}