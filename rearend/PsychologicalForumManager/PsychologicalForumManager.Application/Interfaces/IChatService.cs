using PsychologicalForumManager.Application.Dtos.Chat;
using PsychologicalForumManager.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Interfaces
{
    public interface IChatService
    {
        /// <summary>
        /// 获取所有聊天室列表
        /// </summary>
        Task<List<ChatRoomDto>> GetAllChatRoomsAsync();

        /// <summary>
        /// 获取聊天室历史消息
        /// </summary>
        /// <param name="roomId">聊天室ID</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">每页大小</param>
        Task<PagedList<ChatMessageDto>> GetChatHistoryAsync(Guid roomId, int pageIndex = 1, int pageSize = 20);

        /// <summary>
        /// 加入聊天室
        /// </summary>
        Task JoinChatRoomAsync(Guid roomId, Guid userId);

        /// <summary>
        /// 离开聊天室
        /// </summary>
        Task LeaveChatRoomAsync(Guid roomId, Guid userId);

        /// <summary>
        /// 获取聊天室在线人数
        /// </summary>
        Task<int> GetOnlineCountAsync(Guid roomId);

        /// <summary>
        /// 保存聊天消息
        /// </summary>
        Task<ChatMessageDto> SaveMessageAsync(Guid roomId, Guid senderId, string content, string messageType);
    }
}
