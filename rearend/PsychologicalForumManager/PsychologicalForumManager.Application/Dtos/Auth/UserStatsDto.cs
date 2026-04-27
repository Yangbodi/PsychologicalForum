using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Dtos.Auth
{
    public class UserStatsDto
    {
        /// <summary>
        /// 发帖数量
        /// </summary>
        public int PostCount { get; set; }

        /// <summary>
        /// 回复数量
        /// </summary>
        public int ReplyCount { get; set; }

        /// <summary>
        /// 获得的点赞数
        /// </summary>
        public int LikeCount { get; set; }

        /// <summary>
        /// 经验值
        /// </summary>
        public int Experience { get; set; }

        /// <summary>
        /// 用户等级
        /// </summary>
        public int Level { get; set; }

        /// <summary>
        /// 距离下一级所需经验值
        /// </summary>
        public int NextLevelExperience { get; set; }
    }
}
