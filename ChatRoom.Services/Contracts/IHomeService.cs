using System.Security.Claims;
using System.Threading.Tasks;

using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Models.Home;

namespace ChatRoom.Services.Contracts
{
    public interface IHomeService
    {
        Task<TViewModel> GetUserRoomsAsync<TViewModel, TChatRoom>(ClaimsPrincipal user)
            where TViewModel : HomeViewModel<TChatRoom>, new()
            where TChatRoom : ChatRoomModel, new();
    }
}