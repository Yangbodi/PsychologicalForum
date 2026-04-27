using PsychologicalForumManager.Domain.Constants;
using PsychologicalForumManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Domain.Extensions
{
    public static class UserExtensions
    {
        /// <summary>
        /// 更新用户等级
        /// </summary>
        /// <param name="user">用户实体</param>
        public static void UpdateLevel(this User user)
        {
            if (user == null)
                return;

            var oldLevel = user.Level;

            var nextLevel = UserLevelConstants.LevelExperience
                .Where(x => x.Value > user.Experience)
                .OrderBy(x => x.Value)
                .FirstOrDefault();

            // 如果找不到下一级，说明已经是最高级
            if (nextLevel.Key == 0)
            {
                user.Level = UserLevelConstants.LevelExperience.Count;
            }
            else
            {
                // 当前等级是下一级减1
                user.Level = nextLevel.Key - 1;
            }

            // 如果等级提升，可以在这里添加升级通知
            if (user.Level > oldLevel)
            {
                // TODO: 添加升级通知
                // 例如：_notificationService.SendLevelUpNotification(user, oldLevel, user.Level);
            }
        }

        /// <summary>
        /// 增加经验值并更新等级
        /// </summary>
        /// <param name="user">用户实体</param>
        /// <param name="experience">增加的经验值</param>
        public static void AddExperience(this User user, int experience)
        {
            if (user == null)
                return;

            user.Experience += experience;
            user.UpdateLevel();
        }
    }
}
