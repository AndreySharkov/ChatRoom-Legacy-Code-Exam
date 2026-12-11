using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext dbContext;

        public UserService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task<UserFormModel> GetUsersToAddAsync(int chatRoomId)
        {
            Data.ChatRoom room = await this.dbContext.ChatRooms
                .FirstOrDefaultAsync(c => c.Id == chatRoomId);

            if (room == null)
            {
                return null;
            }

            List<string> memberIds = await this.dbContext.ChatRoomsUsers
                .Where(cru => cru.ChatRoomId == chatRoomId)
                .Select(cru => cru.ChatUserId)
                .ToListAsync();

            List<ChatUser> usersNotInRoom = await this.dbContext.Users
                .Where(u => !memberIds.Contains(u.Id))
                .ToListAsync();

            return new UserFormModel
            {
                Id = chatRoomId,
                RoomName = room.Name,
                Users = usersNotInRoom,
            };
        }

        public async Task<bool> AddUserToRoomAsync(int chatRoomId, string userIdToAdd)
        {
            Data.ChatRoom room = await this.dbContext.ChatRooms
                .FirstOrDefaultAsync(c => c.Id == chatRoomId);

            if (room == null)
            {
                return false;
            }

            bool userExists = await this.dbContext.Users
                .AnyAsync(u => u.Id == userIdToAdd);

            if (!userExists)
            {
                return false;
            }

            bool alreadyMember = await this.dbContext.ChatRoomsUsers
                .AnyAsync(cru => cru.ChatRoomId == chatRoomId && cru.ChatUserId == userIdToAdd);

            if (alreadyMember)
            {
                return false;
            }

            ChatRoomUser membership = new ChatRoomUser
            {
                ChatRoomId = chatRoomId,
                ChatUserId = userIdToAdd,
            };

            this.dbContext.ChatRoomsUsers.Add(membership);
            await this.dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<UserFormModel> GetUsersToRemoveAsync(int chatRoomId)
        {
            Data.ChatRoom room = await this.dbContext.ChatRooms
                .FirstOrDefaultAsync(c => c.Id == chatRoomId);

            if (room == null)
            {
                return null;
            }

            List<ChatUser> members = await this.dbContext.ChatRoomsUsers
                .Where(cru => cru.ChatRoomId == chatRoomId)
                .Select(cru => cru.ChatUser)
                .ToListAsync();

            return new UserFormModel
            {
                Id = chatRoomId,
                RoomName = room.Name,
                Users = members,
            };
        }

        public async Task<bool> RemoveUserFromRoomAsync(int chatRoomId, string userIdToRemove)
        {
            Data.ChatRoom room = await this.dbContext.ChatRooms
                .FirstOrDefaultAsync(c => c.Id == chatRoomId);

            if (room == null)
            {
                return false;
            }

            ChatRoomUser membership = await this.dbContext.ChatRoomsUsers
                .FirstOrDefaultAsync(cru => cru.ChatRoomId == chatRoomId && cru.ChatUserId == userIdToRemove);

            if (membership == null)
            {
                return false;
            }

            this.dbContext.ChatRoomsUsers.Remove(membership);
            await this.dbContext.SaveChangesAsync();

            return true;
        }
    }
}