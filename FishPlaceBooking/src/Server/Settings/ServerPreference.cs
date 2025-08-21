using System.Linq;
using FishPlaceBooking.Shared.Constants.Localization;
using FishPlaceBooking.Shared.Settings;

namespace FishPlaceBooking.Server.Settings
{
    public record ServerPreference : IPreference
    {
        public string LanguageCode { get; set; } = LocalizationConstants.SupportedLanguages.FirstOrDefault()?.Code ?? "en-US";

        //TODO - add server preferences
    }
}