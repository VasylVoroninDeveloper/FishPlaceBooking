using FishPlaceBooking.Application.Models.Chat;
using FishPlaceBooking.Application.Responses.Identity;
using FishPlaceBooking.Shared.Wrapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using FishPlaceBooking.Application.Interfaces.Chat;

namespace FishPlaceBooking.Client.Infrastructure.Managers.Communication
{
    public interface IChatManager : IManager
    {
        Task<IResult<IEnumerable<ChatUserResponse>>> GetChatUsersAsync();

        Task<IResult> SaveMessageAsync(ChatHistory<IChatUser> chatHistory);

        Task<IResult<IEnumerable<ChatHistoryResponse>>> GetChatHistoryAsync(string cId);
    }
}