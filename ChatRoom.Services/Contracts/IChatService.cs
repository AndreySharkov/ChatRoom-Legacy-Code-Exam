using System.Security.Claims;
using System.Threading.Tasks;

using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Models.Message;

namespace ChatRoom.Services.Contracts
{
    public interface IChatService
    {
        Task<TViewModel> GetChatDetailsAsync<TViewModel, TMessage>(int chatRoomId, ClaimsPrincipal user)
            where TViewModel : ChatRoomViewModel<TMessage>, new()
            where TMessage : MessageViewModel, new();

        Task<bool> SaveChatRoomAsync(ChatRoomFormModel model, string ownerId);

        Task<bool> DeleteChatRoomAsync(int chatRoomId, string currentUserId);

        Task<bool> EditChatRoomAsync(int chatRoomId, ChatRoomFormModel model, string currentUserId);

        Task<TUserForm> GetUsersToAddAsync<TUserForm>(int chatRoomId, string currentUserId)
            where TUserForm : UserFormModel, new();

        Task<bool> AddUserToRoomAsync(int chatRoomId, string userIdToAdd, string currentUserId);

        Task<TUserForm> GetUsersToRemoveAsync<TUserForm>(int chatRoomId, string currentUserId)
            where TUserForm : UserFormModel, new();

        Task<bool> RemoveUserFromRoomAsync(int chatRoomId, string userIdToRemove, string currentUserId);

        Task<Data.ChatRoom> FindRoomByIdAsync(int chatRoomId);

        Task<bool> ChatRoomExistsAsync(int chatRoomId);
    }
}