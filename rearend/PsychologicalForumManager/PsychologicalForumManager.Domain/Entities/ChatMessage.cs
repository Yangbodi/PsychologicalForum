using System.ComponentModel.DataAnnotations;

namespace PsychologicalForumManager.Domain.Entities
{
    /// <summary>
    /// 聊天消息
    /// </summary>
    public class ChatMessage : BaseEntity
    {
        /// <summary>
        /// 聊天室ID
        /// </summary>
        public Guid ChatRoomId { get; set; }

        /// <summary>
        /// 聊天室
        /// </summary>
        public virtual ChatRoom ChatRoom { get; set; }

        /// <summary>
        /// 发送者ID
        /// </summary>
        public Guid SenderId { get; set; }

        /// <summary>
        /// 发送者
        /// </summary>
        public virtual User Sender { get; set; }

        /// <summary>
        /// 消息内容
        /// </summary>
        [Required]
        public string Content { get; set; }

        /// <summary>
        /// 发送时间
        /// </summary>
        public DateTime SendTime { get; set; }

        /// <summary>
        /// 消息类型（文本、图片、表情等）
        /// </summary>
        public string MessageType { get; set; }

        /// <summary>
        /// 是否是系统消息
        /// </summary>
        public bool IsSystem { get; set; }

        /// <summary>
        /// 是否已读
        /// </summary>
        public bool IsRead { get; set; }
    }
}