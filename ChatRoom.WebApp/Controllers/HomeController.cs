using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.WebApp.Claims;
using ChatRoom.WebApp.Models.Home;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ChatRoom.WebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHomeService homeService;

        public HomeController(IHomeService homeService)
        {
            this.homeService = homeService;
        }

        public async Task<IActionResult> Index()
        {
            if (!this.User.Identity.IsAuthenticated)
            {
                return this.View();
            }

            ChatRoom.WebApp.Models.Home.HomeViewModel homeModel =
                await this.homeService.GetUserRoomsAsync<ChatRoom.WebApp.Models.Home.HomeViewModel, ChatRoom.WebApp.Models.ChatRoom.ChatRoomModel>(this.User);

            return this.View(homeModel);
        }

        public IActionResult Error401()
            => View();

        public IActionResult Error404()
            => View();
    }
}