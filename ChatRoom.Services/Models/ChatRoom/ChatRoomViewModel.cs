using System.Collections.Generic;

using ChatRoom.Services.Models.Message;

namespace ChatRoom.Services.Models.ChatRoom
{
    public class ChatRoomViewModel<TMessage>
        where TMessage : MessageViewModel, new()
    {
        public int Id { get; init; }

        public string CurrentUser { get; init; }

        public string OwnerId { get; set; }

        public IEnumerable<TMessage> Messages { get; set; } = new List<TMessage>();

        public IEnumerable<string> Members { get; set; } = new List<string>();
    }
}