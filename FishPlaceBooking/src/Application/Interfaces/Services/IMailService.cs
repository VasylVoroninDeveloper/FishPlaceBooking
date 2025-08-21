using FishPlaceBooking.Application.Requests.Mail;
using System.Threading.Tasks;

namespace FishPlaceBooking.Application.Interfaces.Services
{
    public interface IMailService
    {
        Task SendAsync(MailRequest request);
    }
}