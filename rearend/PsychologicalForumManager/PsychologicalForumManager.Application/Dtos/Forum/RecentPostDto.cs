using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Dtos.Forum
{
    /// <summary>
    /// 最新/热门帖子DTO
    /// </summary>
    public class RecentPostDto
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
        /// 所属子版块名称
        /// </summary>
        public string SectionName { get; set; }

        public Guid SectionId { get; set; }

        /// <summary>
        /// 作者昵称
        /// </summary>
        public string AuthorNickName { get; set; }

        /// <summary>
        /// 发布时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
