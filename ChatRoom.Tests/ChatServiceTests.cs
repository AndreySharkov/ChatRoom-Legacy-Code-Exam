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
    public class ChatServiceTests : UnitTestsBase
    {
        private IChatService chatService;

        [SetUp]
        public void SetUp()
        {
            this.chatService = new ChatService(this.dbContext);
        }

        [Test]
        public async Task Test_GetChatDetails_ReturnsCorrectInfo()
        {
            ChatRoomViewModel<ChatRoom.Services.Models.Message.MessageViewModel> details = await this.chatService
                .GetChatDetailsAsync<ChatRoomViewModel<ChatRoom.Services.Models.Message.MessageViewModel>, ChatRoom.Services.Models.Message.MessageViewModel>(this.testDb.LondonChatRoom.Id, TestClaims.CreatePrincipal(this.testDb.GuestUser));

            Assert.That(details, Is.Not.Null);
            Assert.That(details.Id, Is.EqualTo(this.testDb.LondonChatRoom.Id));
            Assert.That(details.OwnerId, Is.EqualTo(this.testDb.GuestUser.Id));
            Assert.That(details.CurrentUser, Is.EqualTo(this.testDb.GuestUser.UserName));
            Assert.That(details.Messages.Count(), Is.EqualTo(2));
            Assert.That(details.Members.Count(), Is.EqualTo(2));
            Assert.That(details.Members, Does.Contain(this.testDb.GuestUser.UserName));
            Assert.That(details.Members, Does.Contain(this.testDb.GuestUserTwo.UserName));
        }

        [Test]
        public async Task Test_GetChatDetails_NonMember_ReturnsNull()
        {
            ChatRoomViewModel<ChatRoom.Services.Models.Message.MessageViewModel> details = await this.chatService
                .GetChatDetailsAsync<ChatRoomViewModel<ChatRoom.Services.Models.Message.MessageViewModel>, ChatRoom.Services.Models.Message.MessageViewModel>(this.testDb.LondonChatRoom.Id, TestClaims.CreatePrincipal(this.testDb.UserMaria));

            Assert.That(details, Is.Null);
        }

        [Test]
        public async Task Test_SaveChatRoom_AddsCorrectly()
        {
            ChatRoomFormModel model = new ChatRoomFormModel { Name = "New Test Room" };

            bool result = await this.chatService.SaveChatRoomAsync(model, this.testDb.UserMaria.Id);

            Assert.That(result, Is.True);

            Data.ChatRoom room = await this.dbContext.ChatRooms
                .FirstOrDefaultAsync(c => c.Name == "New Test Room");

            Assert.That(room, Is.Not.Null);
            Assert.That(room.OwnerId, Is.EqualTo(this.testDb.UserMaria.Id));

            bool ownerIsMember = await this.dbContext.ChatRoomsUsers
                .AnyAsync(cru => cru.ChatRoomId == room.Id && cru.ChatUserId == this.testDb.UserMaria.Id);

            Assert.That(ownerIsMember, Is.True);
        }

        [Test]
        public async Task Test_DeleteChatRoom_RemovesCorrectly()
        {
            bool result = await this.chatService.DeleteChatRoomAsync(this.testDb.LondonChatRoom.Id, this.testDb.GuestUser.Id);

            Assert.That(result, Is.True);
            Assert.That(await this.dbContext.ChatRooms.AnyAsync(c => c.Id == this.testDb.LondonChatRoom.Id), Is.False);
        }

        [Test]
        public async Task Test_DeleteChatRoom_NonOwner_DoesNotRemove()
        {
            bool result = await this.chatService.DeleteChatRoomAsync(this.testDb.LondonChatRoom.Id, this.testDb.GuestUserTwo.Id);

            Assert.That(result, Is.False);
            Assert.That(await this.dbContext.ChatRooms.AnyAsync(c => c.Id == this.testDb.LondonChatRoom.Id), Is.True);
        }

        [Test]
        public async Task Test_EditChatRoom_ChangesCorrectly()
        {
            ChatRoomFormModel model = new ChatRoomFormModel { Name = "Renamed Room" };

            bool result = await this.chatService.EditChatRoomAsync(this.testDb.LondonChatRoom.Id, model, this.testDb.GuestUser.Id);

            Assert.That(result, Is.True);

            Data.ChatRoom room = await this.dbContext.ChatRooms
                .FirstOrDefaultAsync(c => c.Id == this.testDb.LondonChatRoom.Id);

            Assert.That(room.Name, Is.EqualTo("Renamed Room"));
        }

        [Test]
        public async Task Test_EditChatRoom_NonOwner_DoesNotChange()
        {
            ChatRoomFormModel model = new ChatRoomFormModel { Name = "Hacked Name" };

            bool result = await this.chatService.EditChatRoomAsync(this.testDb.LondonChatRoom.Id, model, this.testDb.GuestUserTwo.Id);

            Assert.That(result, Is.False);

            Data.ChatRoom room = await this.dbContext.ChatRooms
                .FirstOrDefaultAsync(c => c.Id == this.testDb.LondonChatRoom.Id);

            Assert.That(room.Name, Is.EqualTo("Our Journey to London"));
        }
    }
}