using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Dtos.Forum
{
    /// <summary>
    /// 帖子点赞请求
    /// </summary>
    public class PostLikeRequest
    {
        /// <summary>
        /// 帖子ID
        /// </summary>
        public Guid PostId { get; set; }

        /// <summary>
        /// 是否点赞（true=点赞，false=取消点赞）
        /// </summary>
        public bool IsLike { get; set; }
    }
}
