using System.Text.Json;
using FishPlaceBooking.Application.Interfaces.Serialization.Options;

namespace FishPlaceBooking.Application.Serialization.Options
{
    public class SystemTextJsonOptions : IJsonSerializerOptions
    {
        public JsonSerializerOptions JsonSerializerOptions { get; } = new();
    }
}