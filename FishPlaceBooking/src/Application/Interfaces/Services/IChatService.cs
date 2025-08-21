using FishPlaceBooking.Application.Responses.Identity;
using FishPlaceBooking.Shared.Wrapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using FishPlaceBooking.Application.Interfaces.Chat;
using FishPlaceBooking.Application.Models.Chat;

namespace FishPlaceBooking.Application.Interfaces.Services
{
    public interface IChatService
    {
        Task<Result<IEnumerable<ChatUserResponse>>> GetChatUsersAsync(string userId);

        Task<IResult> SaveMessageAsync(ChatHistory<IChatUser> message);

        Task<Result<IEnumerable<ChatHistoryResponse>>> GetChatHistoryAsync(string userId, string contactId);
    }
}