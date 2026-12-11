using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Models.Message;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class ChatService : IChatService
    {
        private readonly ApplicationDbContext dbContext;

        public ChatService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task<TViewModel> GetChatDetailsAsync<TViewModel, TMessage>(int chatRoomId, ClaimsPrincipal user)
            where TViewModel : ChatRoomViewModel<TMessage>, new()
            where TMessage : MessageViewModel, new()
        {
            string currentUserId = ChatService.GetUserId(user);

            bool isMember = await this.dbContext.ChatRoomsUsers
                .AnyAsync(cru => cru.ChatRoomId == chatRoomId && cru.ChatUserId == currentUserId);

            if (!isMember)
            {
                return default;
            }

            string currentUserName = await this.dbContext.Users
                .Where(u => u.Id == currentUserId)
                .Select(u => u.UserName)
                .FirstOrDefaultAsync();

            return await this.dbContext
                .ChatRooms
                .Where(c => c.Id == chatRoomId)
                .Select(c => new TViewModel
                {
                    Id = c.Id,
                    CurrentUser = currentUserName,
                    OwnerId = c.OwnerId,
                    Messages = c.Messages
                        .Select(m => new TMessage
                        {
                            Content = m.Content,
                            Owner = m.Owner.UserName
                        })
                        .ToList(),
                    Members = c.Members
                        .Select(m => m.ChatUser.UserName)
                        .ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> SaveChatRoomAsync(ChatRoomFormModel model, string ownerId)
        {
            Data.ChatRoom room = new Data.ChatRoom
            {
                Name = model.Name,
                OwnerId = ownerId,
            };

            this.dbContext.ChatRooms.Add(room);
            await this.dbContext.SaveChangesAsync();

            ChatRoomUser membership = new ChatRoomUser
            {
                ChatRoomId = room.Id,
                ChatUserId = ownerId,
            };

            this.dbContext.ChatRoomsUsers.Add(membership);
            await this.dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteChatRoomAsync(int chatRoomId, string currentUserId)
        {
            Data.ChatRoom room = await this.dbContext.ChatRooms
                .FirstOrDefaultAsync(c => c.Id == chatRoomId);

            if (room == null || room.OwnerId != currentUserId)
            {
                return false;
            }

            this.dbContext.ChatRooms.Remove(room);
            await this.dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> EditChatRoomAsync(int chatRoomId, ChatRoomFormModel model, string currentUserId)
        {
            Data.ChatRoom room = await this.dbContext.ChatRooms
                .FirstOrDefaultAsync(c => c.Id == chatRoomId);

            if (room == null || room.OwnerId != currentUserId)
            {
                return false;
            }

            room.Name = model.Name;
            await this.dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<TUserForm> GetUsersToAddAsync<TUserForm>(int chatRoomId, string currentUserId)
            where TUserForm : UserFormModel, new()
        {
            Data.ChatRoom room = await this.dbContext.ChatRooms
                .FirstOrDefaultAsync(c => c.Id == chatRoomId);

            if (room == null || room.OwnerId != currentUserId)
            {
                return default;
            }

            List<string> memberIds = await this.dbContext.ChatRoomsUsers
                .Where(cru => cru.ChatRoomId == chatRoomId)
                .Select(cru => cru.ChatUserId)
                .ToListAsync();

            List<ChatUser> usersNotInRoom = await this.dbContext.Users
                .Where(u => !memberIds.Contains(u.Id))
                .ToListAsync();

            return new TUserForm
            {
                Id = chatRoomId,
                RoomName = room.Name,
                Users = usersNotInRoom,
            };
        }

        public async Task<bool> AddUserToRoomAsync(int chatRoomId, string userIdToAdd, string currentUserId)
        {
            Data.ChatRoom room = await this.dbContext.ChatRooms
                .FirstOrDefaultAsync(c => c.Id == chatRoomId);

            if (room == null || room.OwnerId != currentUserId)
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

        public async Task<TUserForm> GetUsersToRemoveAsync<TUserForm>(int chatRoomId, string currentUserId)
            where TUserForm : UserFormModel, new()
        {
            Data.ChatRoom room = await this.dbContext.ChatRooms
                .FirstOrDefaultAsync(c => c.Id == chatRoomId);

            if (room == null || room.OwnerId != currentUserId)
            {
                return default;
            }

            List<ChatUser> members = await this.dbContext.ChatRoomsUsers
                .Where(cru => cru.ChatRoomId == chatRoomId)
                .Select(cru => cru.ChatUser)
                .ToListAsync();

            return new TUserForm
            {
                Id = chatRoomId,
                RoomName = room.Name,
                Users = members,
            };
        }

        public async Task<bool> RemoveUserFromRoomAsync(int chatRoomId, string userIdToRemove, string currentUserId)
        {
            Data.ChatRoom room = await this.dbContext.ChatRooms
                .FirstOrDefaultAsync(c => c.Id == chatRoomId);

            if (room == null || room.OwnerId != currentUserId)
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

        public async Task<Data.ChatRoom> FindRoomByIdAsync(int chatRoomId)
        {
            return await this.dbContext.ChatRooms
                .FirstOrDefaultAsync(c => c.Id == chatRoomId);
        }

        public async Task<bool> ChatRoomExistsAsync(int chatRoomId)
        {
            return await this.dbContext.ChatRooms
                .AnyAsync(c => c.Id == chatRoomId);
        }

        private static string GetUserId(ClaimsPrincipal user)
            => user.FindFirstValue(ClaimTypes.NameIdentifier);
    }
}