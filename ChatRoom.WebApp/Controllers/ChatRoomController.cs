using System.Threading.Tasks;

using ChatRoom.Services.Contracts;
using ChatRoom.WebApp.Claims;
using ChatRoom.WebApp.Models.ChatRoom;
using ChatRoom.WebApp.Models.Message;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatRoom.WebApp.Controllers
{
    [Authorize]
    public class ChatRoomController : Controller
    {
        private readonly IChatService chatService;

        public ChatRoomController(IChatService chatService)
        {
            this.chatService = chatService;
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            ChatRoomViewModel chatRoom =
                await this.chatService.GetChatDetailsAsync<ChatRoomViewModel, MessageViewModel>(id, this.User);

            if (chatRoom == null)
            {
                bool roomExists = await this.chatService.ChatRoomExistsAsync(id);
                return roomExists ? this.Unauthorized() : this.NotFound();
            }

            return this.View(chatRoom);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ChatRoomFormModel model = new ChatRoomFormModel();

            return this.View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ChatRoomFormModel model)
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            string ownerId = this.User.Id();

            await this.chatService.SaveChatRoomAsync(model, ownerId);

            return this.RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            ChatRoom.Data.ChatRoom room = await this.chatService.FindRoomByIdAsync(id);
            if (room == null)
            {
                return this.NotFound();
            }

            string currentUserId = this.User.Id();
            if (currentUserId != room.OwnerId)
            {
                return this.Unauthorized();
            }

            ChatRoomModel model = new ChatRoomModel
            {
                Id = room.Id,
                Name = room.Name,
                Owner = room.OwnerId
            };

            return this.View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(ChatRoomModel model)
        {
            string currentUserId = this.User.Id();

            bool deleted = await this.chatService.DeleteChatRoomAsync(model.Id, currentUserId);
            if (!deleted)
            {
                return this.Unauthorized();
            }

            return this.RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            ChatRoom.Data.ChatRoom room = await this.chatService.FindRoomByIdAsync(id);
            if (room == null)
            {
                return this.NotFound();
            }

            string currentUserId = this.User.Id();
            if (currentUserId != room.OwnerId)
            {
                return this.Unauthorized();
            }

            ChatRoomFormModel model = new ChatRoomFormModel
            {
                Name = room.Name,
            };

            return this.View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, ChatRoomFormModel model)
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            string currentUserId = this.User.Id();

            bool edited = await this.chatService.EditChatRoomAsync(id, model, currentUserId);
            if (!edited)
            {
                return this.Unauthorized();
            }

            return this.RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> AddUser(int chatRoomId)
        {
            string currentUserId = this.User.Id();

            UserFormModel model = await this.chatService.GetUsersToAddAsync<UserFormModel>(chatRoomId, currentUserId);

            if (model == null)
            {
                return await this.NotFoundOrUnauthorizedAsync(chatRoomId, currentUserId);
            }

            return this.View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddUser(string userId, UserFormModel model)
        {
            string currentUserId = this.User.Id();

            bool added = await this.chatService.AddUserToRoomAsync(model.Id, userId, currentUserId);
            if (!added)
            {
                return await this.NotFoundOrUnauthorizedAsync(model.Id, currentUserId);
            }

            return this.RedirectToAction("Details", new { id = model.Id });
        }

        [HttpGet]
        public async Task<IActionResult> RemoveUser(int chatRoomId)
        {
            string currentUserId = this.User.Id();

            UserFormModel model = await this.chatService.GetUsersToRemoveAsync<UserFormModel>(chatRoomId, currentUserId);

            if (model == null)
            {
                return await this.NotFoundOrUnauthorizedAsync(chatRoomId, currentUserId);
            }

            return this.View(model);
        }

        [HttpPost]
        public async Task<IActionResult> RemoveUser(string userId, UserFormModel model)
        {
            string currentUserId = this.User.Id();

            bool removed = await this.chatService.RemoveUserFromRoomAsync(model.Id, userId, currentUserId);
            if (!removed)
            {
                return await this.NotFoundOrUnauthorizedAsync(model.Id, currentUserId);
            }

            return this.RedirectToAction("Details", new { id = model.Id });
        }

        private async Task<IActionResult> NotFoundOrUnauthorizedAsync(int chatRoomId, string currentUserId)
        {
            ChatRoom.Data.ChatRoom room = await this.chatService.FindRoomByIdAsync(chatRoomId);

            if (room == null)
            {
                return this.NotFound();
            }

            return this.Unauthorized();
        }
    }
}