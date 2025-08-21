using System.ComponentModel.DataAnnotations;

namespace FishPlaceBooking.Application.Requests.Identity
{
    public class ForgotPasswordRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}