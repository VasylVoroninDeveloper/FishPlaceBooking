using FishPlaceBooking.Shared.Settings;
using System.Threading.Tasks;
using FishPlaceBooking.Shared.Wrapper;

namespace FishPlaceBooking.Shared.Managers
{
    public interface IPreferenceManager
    {
        Task SetPreference(IPreference preference);

        Task<IPreference> GetPreference();

        Task<IResult> ChangeLanguageAsync(string languageCode);
    }
}