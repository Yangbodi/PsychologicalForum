using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Dtos.Chat
{
    /// <summary>
    /// 聊天室DTO
    /// </summary>
    public class ChatRoomDto
    {
        /// <summary>
        /// 聊天室ID
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 聊天室名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 聊天室描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 创建者昵称
        /// </summary>
        public string CreatorNickName { get; set; }

        /// <summary>
        /// 在线人数
        /// </summary>
        public int OnlineCount { get; set; }

        /// <summary>
        /// 总人数
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
