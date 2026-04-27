using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Domain.Constants
{
    /// <summary>
    /// 用户等级规则常量
    /// </summary>
    public static class UserLevelConstants
    {
        /// <summary>
        /// 等级经验值要求
        /// </summary>
        public static readonly Dictionary<int, int> LevelExperience = new()
    {
        { 1, 0 },      // Lv1: 0经验值
        { 2, 100 },    // Lv2: 100经验值
        { 3, 300 },    // Lv3: 300经验值
        { 4, 600 },    // Lv4: 600经验值
        { 5, 1000 },   // Lv5: 1000经验值
        { 6, 2000 },   // Lv6: 2000经验值
    };

        /// <summary>
        /// 行为获得的经验值
        /// </summary>
        public static class ExperiencePoints
        {
            /// <summary>
            /// 发帖经验值
            /// </summary>
            public const int CreatePost = 10;

            /// <summary>
            /// 评论经验值
            /// </summary>
            public const int CreateComment = 5;

            /// <summary>
            /// 获得点赞经验值
            /// </summary>
            public const int ReceiveLike = 2;

            /// <summary>
            /// 帖子被设为精华经验值
            /// </summary>
            public const int PostSetAsEssence = 50;

        }
        public const int Level2Experience = 100;   // 升到2级需要100经验
        public const int Level3Experience = 300;   // 升到3级需要300经验
        public const int Level4Experience = 600;   // 升到4级需要600经验
        public const int Level5Experience = 1000;  // 升到5级需要1000经验
        public const int Level6Experience = 2000;  // 升到6级需要2000经验
    }
}
