using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Models.Home;

using Microsoft.AspNetCore.Identity;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class HomeService : IHomeService
    {
        private readonly ApplicationDbContext dbContext;

        public HomeService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task<TViewModel> GetUserRoomsAsync<TViewModel, TChatRoom>(ClaimsPrincipal user)
            where TViewModel : HomeViewModel<TChatRoom>, new()
            where TChatRoom : ChatRoomModel, new()
        {
            string userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

            List<int> userChatRooms = await this.dbContext.ChatRoomsUsers
                .Where(cru => cru.ChatUserId == userId)
                .Select(cru => cru.ChatRoomId)
                .ToListAsync();

            List<TChatRoom> chatRooms = await this.dbContext.ChatRooms
                .Where(c => userChatRooms.Contains(c.Id))
                .Select(c => new TChatRoom
                {
                    Id = c.Id,
                    Name = c.Name,
                    Owner = c.Owner.UserName
                })
                .ToListAsync();

            return new TViewModel
            {
                ChatRooms = chatRooms
            };
        }
    }
}