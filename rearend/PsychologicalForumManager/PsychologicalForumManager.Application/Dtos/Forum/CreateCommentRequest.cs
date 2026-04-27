using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Dtos.Forum
{
    /// <summary>
    /// 创建评论请求
    /// </summary>
    public class CreateCommentRequest
    {
        /// <summary>
        /// 帖子ID
        /// </summary>
        public Guid PostId { get; set; }

        /// <summary>
        /// 评论内容
        /// </summary>
        [Required]
        [StringLength(1000)]
        public string Content { get; set; }

        /// <summary>
        /// 父评论ID（回复评论时使用）
        /// </summary>
        public Guid? ParentId { get; set; }

        /// <summary>
        /// 回复的用户ID（@用户时使用）
        /// </summary>
        public Guid? ReplyToUserId { get; set; }
    }
}
