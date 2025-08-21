
using FishPlaceBooking.Application.Interfaces.Serialization.Settings;
using Newtonsoft.Json;

namespace FishPlaceBooking.Application.Serialization.Settings
{
    public class NewtonsoftJsonSettings : IJsonSerializerSettings
    {
        public JsonSerializerSettings JsonSerializerSettings { get; } = new();
    }
}