using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Dtos.Chat
{
    /// <summary>
    /// 聊天消息DTO
    /// </summary>
    public class ChatMessageDto
    {
        /// <summary>
        /// 消息ID
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 发送者ID
        /// </summary>
        public Guid SenderId { get; set; }

        /// <summary>
        /// 发送者昵称
        /// </summary>
        public string SenderNickName { get; set; }

        /// <summary>
        /// 发送者头像
        /// </summary>
        public string SenderAvatar { get; set; }

        /// <summary>
        /// 消息内容
        /// </summary>
        public string Content { get; set; }

        public string MessageType { get; set; }

        /// <summary>
        /// 发送时间
        /// </summary>
        public DateTime SendTime { get; set; }
    }
}
