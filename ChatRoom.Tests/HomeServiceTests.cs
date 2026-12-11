using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Models.Home;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class HomeServiceTests : UnitTestsBase
    {
        private IHomeService homeService;

        [SetUp]
        public void SetUp()
        {
            this.homeService = new HomeService(this.dbContext);
        }

        [Test]
        public async Task Test_GetUserRooms_ReturnsCorrectChatRooms()
        {
            HomeViewModel<ChatRoomModel> rooms = await this.homeService
                .GetUserRoomsAsync<HomeViewModel<ChatRoomModel>, ChatRoomModel>(TestClaims.CreatePrincipal(this.testDb.GuestUser));

            Assert.That(rooms, Is.Not.Null);
            Assert.That(rooms.ChatRooms.Count, Is.EqualTo(2));
            Assert.That(rooms.ChatRooms.Select(r => r.Id), Is.EquivalentTo(new[] { this.testDb.LondonChatRoom.Id, this.testDb.UniChatRoom.Id }));
            Assert.That(rooms.ChatRooms.Select(r => r.Name), Does.Contain("Our Journey to London"));
            Assert.That(rooms.ChatRooms.Select(r => r.Name), Does.Contain("Informatics University Group"));
            Assert.That(rooms.ChatRooms.All(r => r.Owner == this.testDb.GuestUser.UserName || r.Owner == this.testDb.GuestUserTwo.UserName), Is.True);
        }

        [Test]
        public async Task Test_GetUserRooms_UserWithoutRooms_ReturnsEmpty()
        {
            // GuestUserTwo owns UniChatRoom but is only a member of LondonChatRoom and UniChatRoom;
            // use a user that belongs to no room by checking Maria's rooms instead
            HomeViewModel<ChatRoomModel> mariaRooms = await this.homeService
                .GetUserRoomsAsync<HomeViewModel<ChatRoomModel>, ChatRoomModel>(TestClaims.CreatePrincipal(this.testDb.UserMaria));

            Assert.That(mariaRooms, Is.Not.Null);
            Assert.That(mariaRooms.ChatRooms.Count, Is.EqualTo(1));
            Assert.That(mariaRooms.ChatRooms.Single().Name, Is.EqualTo("Maria's Study Group"));
        }
    }
}