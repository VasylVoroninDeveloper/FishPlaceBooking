using FishPlaceBooking.Client.Infrastructure.Extensions;
using FishPlaceBooking.Shared.Wrapper;
using System.Net.Http;
using System.Threading.Tasks;
using FishPlaceBooking.Application.Features.Dashboards.Queries.GetData;

namespace FishPlaceBooking.Client.Infrastructure.Managers.Dashboard
{
    public class DashboardManager : IDashboardManager
    {
        private readonly HttpClient _httpClient;

        public DashboardManager(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IResult<DashboardDataResponse>> GetDataAsync()
        {
            var response = await _httpClient.GetAsync(Routes.DashboardEndpoints.GetData);
            var data = await response.ToResult<DashboardDataResponse>();
            return data;
        }
    }
}