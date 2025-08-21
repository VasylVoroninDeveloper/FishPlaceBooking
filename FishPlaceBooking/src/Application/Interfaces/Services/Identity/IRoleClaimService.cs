using System.Collections.Generic;
using System.Threading.Tasks;
using FishPlaceBooking.Application.Interfaces.Common;
using FishPlaceBooking.Application.Requests.Identity;
using FishPlaceBooking.Application.Responses.Identity;
using FishPlaceBooking.Shared.Wrapper;

namespace FishPlaceBooking.Application.Interfaces.Services.Identity
{
    public interface IRoleClaimService : IService
    {
        Task<Result<List<RoleClaimResponse>>> GetAllAsync();

        Task<int> GetCountAsync();

        Task<Result<RoleClaimResponse>> GetByIdAsync(int id);

        Task<Result<List<RoleClaimResponse>>> GetAllByRoleIdAsync(string roleId);

        Task<Result<string>> SaveAsync(RoleClaimRequest request);

        Task<Result<string>> DeleteAsync(int id);
    }
}