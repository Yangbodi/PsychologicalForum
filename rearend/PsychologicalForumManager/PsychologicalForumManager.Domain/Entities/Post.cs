using PsychologicalForumManager.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace PsychologicalForumManager.Domain.Entities
{
    public class Post : BaseEntity
    {
        /// <summary>
        /// 标题
        /// </summary>
        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        [Required]
        public string Content { get; set; }

        /// <summary>
        /// 帖子类型
        /// </summary>
        public PostType Type { get; set; }

        /// <summary>
        /// 所属板块ID
        /// </summary>
        public Guid SectionId { get; set; }

        /// <summary>
        /// 所属板块
        /// </summary>
        public virtual ForumSection Section { get; set; }

        /// <summary>
        /// 作者ID
        /// </summary>
        public Guid AuthorId { get; set; }

        /// <summary>
        /// 作者
        /// </summary>
        public virtual User Author { get; set; }

        /// <summary>
        /// 是否匿名发布
        /// </summary>
        public bool IsAnonymous { get; set; }

        /// <summary>
        /// 浏览次数
        /// </summary>
        public int ViewCount { get; set; }

        /// <summary>
        /// 点赞数
        /// </summary>
        public int LikeCount { get; set; }

        /// <summary>
        /// 评论数
        /// </summary>
        public int CommentCount { get; set; }

        /// <summary>
        /// 是否置顶
        /// </summary>
        public bool IsSticky { get; set; }

        /// <summary>
        /// 是否精华
        /// </summary>
        public bool IsEssence { get; set; }

        /// <summary>
        /// 标签（用逗号分隔）
        /// </summary>
        [StringLength(200)]
        public string Tags { get; set; }

        /// <summary>
        /// 评论集合
        /// </summary>
        public virtual ICollection<Comment> Comments { get; set; }
        /// <summary>
        /// 点赞记录列表
        /// </summary>
        public List<PostLike> Likes { get; set; }

        public Post()
        {
            Comments = new List<Comment>();
            Likes = new List<PostLike>();
        }
    }
}