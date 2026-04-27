using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Dtos.Forum
{
    /// <summary>
    /// 帖子详情DTO
    /// </summary>
    public class PostDetailDto : PostListItemDto
    {
        /// <summary>
        /// 内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 所属板块
        /// </summary>
        public SectionSelectDto Section { get; set; }

        /// <summary>
        /// 评论列表
        /// </summary>
        public List<CommentDto> Comments { get; set; }
    }

    /// <summary>
    /// 评论DTO
    /// </summary>
    public class CommentDto
    {
        /// <summary>
        /// 评论ID
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 发布时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 作者ID
        /// </summary>
        public Guid AuthorId { get; set; }

        /// <summary>
        /// 作者昵称
        /// </summary>
        public string AuthorNickName { get; set; }

        /// <summary>
        /// 作者头像
        /// </summary>
        public string AuthorAvatar { get; set; }

        /// <summary>
        /// 点赞数
        /// </summary>
        public int LikeCount { get; set; }

        /// <summary>
        /// 父评论ID
        /// </summary>
        public Guid? ParentId { get; set; }

        /// <summary>
        /// 回复的用户ID
        /// </summary>
        public Guid? ReplyToUserId { get; set; }

        /// <summary>
        /// 回复的用户昵称
        /// </summary>
        public string ReplyToUserNickName { get; set; }

        /// <summary>
        /// 子评论列表
        /// </summary>
        public List<CommentDto> Children { get; set; }
    }
}
