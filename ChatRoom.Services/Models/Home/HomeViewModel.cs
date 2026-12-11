using System.Collections.Generic;

using ChatRoom.Services.Models.ChatRoom;

namespace ChatRoom.Services.Models.Home
{
    public class HomeViewModel<TChatRoom>
        where TChatRoom : ChatRoomModel, new()
    {
        public List<TChatRoom> ChatRooms { get; init; }
    }
}