using FishPlaceBooking.Application.Interfaces.Common;
using FishPlaceBooking.Application.Requests.Identity;
using FishPlaceBooking.Application.Responses.Identity;
using FishPlaceBooking.Shared.Wrapper;
using System.Threading.Tasks;

namespace FishPlaceBooking.Application.Interfaces.Services.Identity
{
    public interface ITokenService : IService
    {
        Task<Result<TokenResponse>> LoginAsync(TokenRequest model);

        Task<Result<TokenResponse>> GetRefreshTokenAsync(RefreshTokenRequest model);
    }
}