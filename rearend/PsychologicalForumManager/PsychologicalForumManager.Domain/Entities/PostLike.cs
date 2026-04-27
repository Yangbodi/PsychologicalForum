using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Domain.Entities
{
    /// <summary>
    /// 帖子点赞记录
    /// </summary>
    public class PostLike : BaseEntity
    {
        /// <summary>
        /// 帖子ID
        /// </summary>
        public Guid PostId { get; set; }

        /// <summary>
        /// 帖子
        /// </summary>
        public Post Post { get; set; }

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
