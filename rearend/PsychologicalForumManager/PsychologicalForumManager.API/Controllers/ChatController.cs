using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PsychologicalForumManager.Application.Dtos.Chat;
using PsychologicalForumManager.Application.Interfaces;
using PsychologicalForumManager.Application.Models;

namespace PsychologicalForumManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [EnableCors]
    public class ChatController : ControllerBase
    {

        private readonly IChatService _chatService;

        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        /// <summary>
        /// 获取所有聊天室列表
        /// </summary>
        [HttpGet("rooms")]
        public async Task<ApiResponse<List<ChatRoomDto>>> GetChatRooms()
        {
            var rooms = await _chatService.GetAllChatRoomsAsync();
            return ApiResponse<List<ChatRoomDto>>.Success(rooms);
        }

        /// <summary>
        /// 获取聊天室历史消息
        /// </summary>
        [HttpGet("rooms/{roomId}/messages")]
        public async Task<ApiResponse<PagedList<ChatMessageDto>>> GetChatHistory(
            Guid roomId,
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 20)
        {
            var messages = await _chatService.GetChatHistoryAsync(roomId, pageIndex, pageSize);
            return ApiResponse<PagedList<ChatMessageDto>>.Success(messages);
        }
    }
}
