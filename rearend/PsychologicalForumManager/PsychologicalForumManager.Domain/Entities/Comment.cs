using System.ComponentModel.DataAnnotations;

namespace PsychologicalForumManager.Domain.Entities
{
    /// <summary>
    /// 评论
    /// </summary>
    public class Comment : BaseEntity
    {
        /// <summary>
        /// 内容
        /// </summary>
        [Required]
        public string Content { get; set; }

        /// <summary>
        /// 点赞数
        /// </summary>
        public int LikeCount { get; set; }

        /// <summary>
        /// 所属帖子ID
        /// </summary>
        public Guid PostId { get; set; }

        /// <summary>
        /// 所属帖子
        /// </summary>
        public Post Post { get; set; }

        /// <summary>
        /// 作者ID
        /// </summary>
        public Guid AuthorId { get; set; }

        /// <summary>
        /// 作者
        /// </summary>
        public User Author { get; set; }

        /// <summary>
        /// 父评论ID
        /// </summary>
        public Guid? ParentId { get; set; }

        /// <summary>
        /// 父评论
        /// </summary>
        public Comment Parent { get; set; }

        /// <summary>
        /// 子评论列表
        /// </summary>
        public List<Comment> Children { get; set; }

        /// <summary>
        /// 回复的用户ID
        /// </summary>
        public Guid? ReplyToUserId { get; set; }

        /// <summary>
        /// 回复的用户
        /// </summary>
        public User ReplyToUser { get; set; }

        /// <summary>
        /// 点赞记录列表
        /// </summary>
        public List<CommentLike> Likes { get; set; }

        public Comment()
        {
            Likes = new List<CommentLike>();
        }
    }
}