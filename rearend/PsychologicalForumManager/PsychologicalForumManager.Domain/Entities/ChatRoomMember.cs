namespace PsychologicalForumManager.Domain.Entities
{
    public class ChatRoomMember : BaseEntity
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
        /// 用户ID
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        public virtual User User { get; set; }

        /// <summary>
        /// 加入时间
        /// </summary>
        public DateTime JoinTime { get; set; }

        /// <summary>
        /// 是否是管理员
        /// </summary>
        public bool IsAdmin { get; set; }

        /// <summary>
        /// 最后阅读消息时间
        /// </summary>
        public DateTime LastReadTime { get; set; }

    }
}