using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Domain.Enums
{
    /// <summary>
    /// 帖子类型
    /// </summary>
    public enum PostType
    {
        /// <summary>
        /// 普通帖子
        /// </summary>
        Normal = 0,

        /// <summary>
        /// 提问求助
        /// </summary>
        Question = 1,

        /// <summary>
        /// 经验分享
        /// </summary>
        Experience = 2,

        /// <summary>
        /// 心理测试
        /// </summary>
        Test = 3,

        /// <summary>
        /// 活动
        /// </summary>
        Activity = 4,

        /// <summary>
        /// 公告
        /// </summary>
        Announcement = 5
    }
}
