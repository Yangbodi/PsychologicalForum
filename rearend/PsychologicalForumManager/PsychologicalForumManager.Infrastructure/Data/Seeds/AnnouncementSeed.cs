using Microsoft.EntityFrameworkCore;
using PsychologicalForumManager.Domain.Entities;
using PsychologicalForumManager.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Infrastructure.Data.Seeds
{
    public static class AnnouncementSeed
    {
        public static void Initialize(ApplicationDbContext context)
        {
            if (context.Announcements.Any())
            {
                return; // 数据库中已经有数据，不需要初始化
            }


            // 添加公告种子数据
            var announcements = new List<Announcement>{
                new Announcement
                {
                    Id = Guid.NewGuid(),
                    Title = "欢迎来到心理论坛",
                    Content = "心理论坛致力于为大家提供一个温暖、安全的交流平台。请大家遵守论坛规则，互帮互助。",
                    IsTop = true,
                    SortOrder = 1,
                    PublisherId =Guid.Parse("86C04F7A-B3DE-490C-B86C-F97E29A869F2"), // 需要定义一个管理员用户ID常量
                    CreateTime = DateTime.Now,
                    IsDeleted = false
                },
                new Announcement
                {
                    Id = Guid.NewGuid(),
                    Title = "论坛新功能上线通知",
                    Content = "即日起，论坛新增在线咨询功能，欢迎大家体验使用。",
                    IsTop = true,
                    SortOrder = 2,
                    PublisherId = Guid.Parse("86C04F7A-B3DE-490C-B86C-F97E29A869F2"),
                    CreateTime = DateTime.Now,
                    IsDeleted = false
                }
            };

            context.Announcements.AddRange(announcements);
            context.SaveChanges();
        }
    }
}
