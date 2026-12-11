using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;

using Microsoft.EntityFrameworkCore;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class UserServiceTests : UnitTestsBase
    {
        private IUserService userService;
        private IChatService chatService;

        [SetUp]
        public void SetUp()
        {
            this.userService = new UserService(this.dbContext);
            this.chatService = new ChatService(this.dbContext);
        }

        [Test]
        public async Task Test_GetUsersToAdd_ReturnsCorrectUsers()
        {
            UserFormModel model = await this.userService.GetUsersToAddAsync(this.testDb.LondonChatRoom.Id);

            Assert.That(model, Is.Not.Null);
            Assert.That(model.Id, Is.EqualTo(this.testDb.LondonChatRoom.Id));
            Assert.That(model.RoomName, Is.EqualTo("Our Journey to London"));

            // GuestUser and GuestUserTwo are already members, so only Maria remains
            Assert.That(model.Users.Count, Is.EqualTo(1));
            Assert.That(model.Users.Single().Id, Is.EqualTo(this.testDb.UserMaria.Id));
            Assert.That(model.Users.Any(u => u.Id == this.testDb.GuestUser.Id), Is.False);
            Assert.That(model.Users.Any(u => u.Id == this.testDb.GuestUserTwo.Id), Is.False);
        }

        [Test]
        public async Task Test_AddUserToRoom_AddsCorrectly()
        {
            bool result = await this.userService.AddUserToRoomAsync(this.testDb.LondonChatRoom.Id, this.testDb.UserMaria.Id);

            Assert.That(result, Is.True);

            bool isMember = await this.dbContext.ChatRoomsUsers
                .AnyAsync(cru => cru.ChatRoomId == this.testDb.LondonChatRoom.Id && cru.ChatUserId == this.testDb.UserMaria.Id);

            Assert.That(isMember, Is.True);

            int memberCount = await this.dbContext.ChatRoomsUsers
                .CountAsync(cru => cru.ChatRoomId == this.testDb.LondonChatRoom.Id);

            Assert.That(memberCount, Is.EqualTo(3));
        }

        [Test]
        public async Task Test_AddUserToRoom_DuplicateAttempt_DoesNotAddTwice()
        {
            // GuestUser is already a member of LondonChatRoom
            bool result = await this.userService.AddUserToRoomAsync(this.testDb.LondonChatRoom.Id, this.testDb.GuestUser.Id);

            Assert.That(result, Is.False);

            int memberCount = await this.dbContext.ChatRoomsUsers
                .CountAsync(cru => cru.ChatRoomId == this.testDb.LondonChatRoom.Id && cru.ChatUserId == this.testDb.GuestUser.Id);

            Assert.That(memberCount, Is.EqualTo(1));
        }

        [Test]
        public async Task Test_AddUserToRoom_InvalidRoom_ReturnsFalse()
        {
            bool result = await this.userService.AddUserToRoomAsync(999, this.testDb.UserMaria.Id);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task Test_AddUserToRoom_InvalidUser_ReturnsFalse()
        {
            bool result = await this.userService.AddUserToRoomAsync(this.testDb.LondonChatRoom.Id, "nonexistent-user-id");

            Assert.That(result, Is.False);

            int memberCount = await this.dbContext.ChatRoomsUsers
                .CountAsync(cru => cru.ChatRoomId == this.testDb.LondonChatRoom.Id);

            Assert.That(memberCount, Is.EqualTo(2));
        }

        [Test]
        public async Task Test_GetUsersToRemove_ReturnsCorrectUsers()
        {
            UserFormModel model = await this.userService.GetUsersToRemoveAsync(this.testDb.LondonChatRoom.Id);

            Assert.That(model, Is.Not.Null);
            Assert.That(model.Id, Is.EqualTo(this.testDb.LondonChatRoom.Id));
            Assert.That(model.RoomName, Is.EqualTo("Our Journey to London"));
            Assert.That(model.Users.Count, Is.EqualTo(2));
            Assert.That(model.Users.Select(u => u.Id), Is.EquivalentTo(new[] { this.testDb.GuestUser.Id, this.testDb.GuestUserTwo.Id }));
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_RemovesCorrectly()
        {
            bool result = await this.userService.RemoveUserFromRoomAsync(this.testDb.LondonChatRoom.Id, this.testDb.GuestUserTwo.Id);

            Assert.That(result, Is.True);

            bool isMember = await this.dbContext.ChatRoomsUsers
                .AnyAsync(cru => cru.ChatRoomId == this.testDb.LondonChatRoom.Id && cru.ChatUserId == this.testDb.GuestUserTwo.Id);

            Assert.That(isMember, Is.False);

            int memberCount = await this.dbContext.ChatRoomsUsers
                .CountAsync(cru => cru.ChatRoomId == this.testDb.LondonChatRoom.Id);

            Assert.That(memberCount, Is.EqualTo(1));
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_NonMember_ReturnsFalse()
        {
            // UserMaria is not a member of LondonChatRoom
            bool result = await this.userService.RemoveUserFromRoomAsync(this.testDb.LondonChatRoom.Id, this.testDb.UserMaria.Id);

            Assert.That(result, Is.False);

            int memberCount = await this.dbContext.ChatRoomsUsers
                .CountAsync(cru => cru.ChatRoomId == this.testDb.LondonChatRoom.Id);

            Assert.That(memberCount, Is.EqualTo(2));
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_InvalidRoom_ReturnsFalse()
        {
            bool result = await this.userService.RemoveUserFromRoomAsync(999, this.testDb.GuestUser.Id);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task Test_NonOwner_CannotManageMembers()
        {
            // GuestUserTwo does not own LondonChatRoom (GuestUser does)
            bool addResult = await this.chatService.AddUserToRoomAsync(this.testDb.LondonChatRoom.Id, this.testDb.UserMaria.Id, this.testDb.GuestUserTwo.Id);
            bool removeResult = await this.chatService.RemoveUserFromRoomAsync(this.testDb.LondonChatRoom.Id, this.testDb.GuestUser.Id, this.testDb.GuestUserTwo.Id);

            Assert.That(addResult, Is.False);
            Assert.That(removeResult, Is.False);

            int memberCount = await this.dbContext.ChatRoomsUsers
                .CountAsync(cru => cru.ChatRoomId == this.testDb.LondonChatRoom.Id);

            Assert.That(memberCount, Is.EqualTo(2));
            Assert.That(await this.dbContext.ChatRoomsUsers
                .AnyAsync(cru => cru.ChatRoomId == this.testDb.LondonChatRoom.Id && cru.ChatUserId == this.testDb.UserMaria.Id), Is.False);
        }

        [Test]
        public async Task Test_GetUsersToAdd_NonOwner_ReturnsNull()
        {
            UserFormModel model = await this.chatService.GetUsersToAddAsync<UserFormModel>(this.testDb.LondonChatRoom.Id, this.testDb.GuestUserTwo.Id);

            Assert.That(model, Is.Null);
        }

        [Test]
        public async Task Test_GetUsersToRemove_NonOwner_ReturnsNull()
        {
            UserFormModel model = await this.chatService.GetUsersToRemoveAsync<UserFormModel>(this.testDb.LondonChatRoom.Id, this.testDb.GuestUserTwo.Id);

            Assert.That(model, Is.Null);
        }
    }
}