using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Dtos.Forum
{
    /// <summary>
    /// 论坛统计DTO
    /// </summary>
    public class ForumStatsDto
    {
        /// <summary>
        /// 今日发帖数
        /// </summary>
        public int TodayPostCount { get; set; }

        /// <summary>
        /// 总帖子数
        /// </summary>
        public int TotalPostCount { get; set; }

        /// <summary>
        /// 会员数
        /// </summary>
        public int MemberCount { get; set; }

        /// <summary>
        /// 在线人数
        /// </summary>
        public int OnlineCount { get; set; }
    }
}
