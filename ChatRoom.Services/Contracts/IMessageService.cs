using System.Threading.Tasks;

using ChatRoom.Services.Models.Message;

namespace ChatRoom.Services.Contracts
{
    public interface IMessageService
    {
        Task<bool> SaveMessageAsync(int chatRoomId, MessageFormModel model, string ownerId);
    }
}