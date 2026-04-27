using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Domain.Entities
{
    /// <summary>
    /// 评论点赞记录
    /// </summary>
    public class CommentLike : BaseEntity
    {
        /// <summary>
        /// 评论ID
        /// </summary>
        public Guid CommentId { get; set; }

        /// <summary>
        /// 评论
        /// </summary>
        public Comment Comment { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        public User User { get; set; }
    }
}
