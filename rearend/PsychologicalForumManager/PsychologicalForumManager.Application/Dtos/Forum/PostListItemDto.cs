using PsychologicalForumManager.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Dtos.Forum
{
    /// <summary>
    /// 帖子列表项DTO
    /// </summary>
    public class PostListItemDto
    {
        /// <summary>
        /// 帖子ID
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 摘要（内容前200字）
        /// </summary>
        public string Summary { get; set; }

        /// <summary>
        /// 帖子类型
        /// </summary>
        public PostType Type { get; set; }

        /// <summary>
        /// 标签
        /// </summary>
        public List<string> Tags { get; set; }

        /// <summary>
        /// 浏览数
        /// </summary>
        public int ViewCount { get; set; }

        /// <summary>
        /// 评论数
        /// </summary>
        public int CommentCount { get; set; }

        /// <summary>
        /// 点赞数
        /// </summary>
        public int LikeCount { get; set; }

        /// <summary>
        /// 发布时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 作者ID
        /// </summary>
        public Guid AuthorId { get; set; }

        /// <summary>
        /// 用户等级
        /// </summary>
        public int Level { get; set; }

        /// <summary>
        /// 作者昵称
        /// </summary>
        public string AuthorNickName { get; set; }

        /// <summary>
        /// 作者头像
        /// </summary>
        public string AuthorAvatar { get; set; }

        /// <summary>
        /// 是否匿名发布
        /// </summary>
        public bool IsAnonymous { get; set; }
    }
}
