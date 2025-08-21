using FishPlaceBooking.Application.Interfaces.Common;
using FishPlaceBooking.Application.Requests.Identity;
using FishPlaceBooking.Shared.Wrapper;
using System.Threading.Tasks;

namespace FishPlaceBooking.Application.Interfaces.Services.Account
{
    public interface IAccountService : IService
    {
        Task<IResult> UpdateProfileAsync(UpdateProfileRequest model, string userId);

        Task<IResult> ChangePasswordAsync(ChangePasswordRequest model, string userId);

        Task<IResult<string>> GetProfilePictureAsync(string userId);

        Task<IResult<string>> UpdateProfilePictureAsync(UpdateProfilePictureRequest request, string userId);
    }
}