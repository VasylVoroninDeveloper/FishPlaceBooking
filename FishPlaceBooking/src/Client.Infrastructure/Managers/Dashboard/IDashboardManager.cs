using FishPlaceBooking.Shared.Wrapper;
using System.Threading.Tasks;
using FishPlaceBooking.Application.Features.Dashboards.Queries.GetData;

namespace FishPlaceBooking.Client.Infrastructure.Managers.Dashboard
{
    public interface IDashboardManager : IManager
    {
        Task<IResult<DashboardDataResponse>> GetDataAsync();
    }
}