using System.ComponentModel.DataAnnotations;
using PsychologicalForumManager.Domain.Enums;

namespace PsychologicalForumManager.Domain.Entities
{
    public class ChatRoom : BaseEntity
    {
        /// <summary>
        /// 聊天室名称
        /// </summary>
        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        /// <summary>
        /// 聊天室描述
        /// </summary>
        [StringLength(200)]
        public string Description { get; set; }

        /// <summary>
        /// 聊天室类型
        /// </summary>
        [Required]
        public ChatRoomType Type { get; set; }

        /// <summary>
        /// 当前在线人数
        /// </summary>
        public int OnlineCount { get; set; }

        /// <summary>
        /// 最大容纳人数
        /// </summary>
        public int MaxCapacity { get; set; }

        /// <summary>
        /// 是否需要审核才能进入
        /// </summary>
        public bool RequireApproval { get; set; }

        /// <summary>
        /// 创建者ID
        /// </summary>
        public Guid CreatorId { get; set; }

        /// <summary>
        /// 创建者
        /// </summary>
        public virtual User Creator { get; set; }

        /// <summary>
        /// 聊天消息
        /// </summary>
        public virtual ICollection<ChatMessage> Messages { get; set; }

        /// <summary>
        /// 聊天室成员
        /// </summary>
        public virtual ICollection<ChatRoomMember> Members { get; set; }
    }
}