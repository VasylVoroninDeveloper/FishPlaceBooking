using System.Collections.Generic;
using System.Threading.Tasks;
using FishPlaceBooking.Application.Requests.Identity;
using FishPlaceBooking.Application.Responses.Identity;
using FishPlaceBooking.Shared.Wrapper;

namespace FishPlaceBooking.Client.Infrastructure.Managers.Identity.RoleClaims
{
    public interface IRoleClaimManager : IManager
    {
        Task<IResult<List<RoleClaimResponse>>> GetRoleClaimsAsync();

        Task<IResult<List<RoleClaimResponse>>> GetRoleClaimsByRoleIdAsync(string roleId);

        Task<IResult<string>> SaveAsync(RoleClaimRequest role);

        Task<IResult<string>> DeleteAsync(string id);
    }
}