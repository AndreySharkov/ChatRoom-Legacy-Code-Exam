using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.Message;

using Microsoft.EntityFrameworkCore;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class MessageServiceTests : UnitTestsBase
    {
        private IMessageService messageService;

        [SetUp]
        public void SetUp()
        {
            this.messageService = new MessageService(this.dbContext);
        }

        [Test]
        public async Task Test_SaveComment_AddsCorrectly()
        {
            MessageFormModel model = new MessageFormModel { NewMessage = "Hello from the test!" };

            bool result = await this.messageService.SaveMessageAsync(this.testDb.LondonChatRoom.Id, model, this.testDb.GuestUser.Id);

            Assert.That(result, Is.True);

            Message message = await this.dbContext.Messages
                .FirstOrDefaultAsync(m => m.Content == "Hello from the test!");

            Assert.That(message, Is.Not.Null);
            Assert.That(message.ChatRoomId, Is.EqualTo(this.testDb.LondonChatRoom.Id));
            Assert.That(message.OwnerId, Is.EqualTo(this.testDb.GuestUser.Id));

            int messageCount = await this.dbContext.Messages
                .CountAsync(m => m.ChatRoomId == this.testDb.LondonChatRoom.Id);

            Assert.That(messageCount, Is.EqualTo(3));
        }
    }
}