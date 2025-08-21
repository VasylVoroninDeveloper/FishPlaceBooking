using FishPlaceBooking.Application.Requests;

namespace FishPlaceBooking.Application.Interfaces.Services
{
    public interface IUploadService
    {
        string UploadAsync(UploadRequest request);
    }
}