using FishPlaceBooking.Application.Interfaces.Services;
using System;

namespace FishPlaceBooking.Infrastructure.Shared.Services
{
    public class SystemDateTimeService : IDateTimeService
    {
        public DateTime NowUtc => DateTime.UtcNow;
    }
}