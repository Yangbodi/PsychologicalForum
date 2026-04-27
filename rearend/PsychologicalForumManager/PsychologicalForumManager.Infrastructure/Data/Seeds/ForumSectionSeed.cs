using PsychologicalForumManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Infrastructure.Data.Seeds
{
    public static class ForumSectionSeed
    {
        public static async void Initialize(ApplicationDbContext context)
        {
            if (context.ForumSections.Any())
            {
                return; // 数据库中已经有数据，不需要初始化
            }

            var forumSections = new List<ForumSection>
            {
                new ForumSection
                {
                    Id = Guid.Parse("4E0512B8-8851-455B-87F1-F415546E97EA"),
                    Name = "心理成长",
                    Description = "探讨个人成长、自我认知和心理健康话题",
                    IconUrl = "/public/icon/心理成长.png",
                    SortOrder = 1,
                    ParentId = null,
                    CreateTime = DateTime.UtcNow
                },
                new ForumSection
                {
                    Id = Guid.Parse("04A19B9F-6C96-434D-A889-58529DE09573"),
                    Name = "情感世界",
                    Description = "分享情感经历，探讨情感困扰与解决之道",
                    IconUrl = "/public/icon/情感世界.png",
                    SortOrder = 2,
                    ParentId = null,
                    CreateTime = DateTime.UtcNow
                },
                new ForumSection
                {
                    Id = Guid.Parse("D8BF6C0F-514F-4174-ABBD-E14A212DB705"),
                    Name = "学业压力",
                    Description = "学习困扰、考试焦虑、升学压力等话题交流",
                    IconUrl = "/public/icon/学业压力.png",
                    SortOrder = 3,
                    ParentId = null,
                    CreateTime = DateTime.UtcNow
                },
                new ForumSection
                {
                    Id = Guid.Parse("29111504-625F-40B0-8B69-78B2937E7711"),
                    Name = "自我认知",
                    Description = "认识自我，探索内心世界",
                    IconUrl = "/public/icon/自我认知.png",
                    SortOrder = 1,
                    ParentId = Guid.Parse("4E0512B8-8851-455B-87F1-F415546E97EA"),
                    CreateTime = DateTime.UtcNow
                },
                new ForumSection
                {
                    Id = Guid.Parse("20428129-0E40-4544-8866-34D9F3032CBE"),
                    Name = "情绪管理",
                    Description = "学习调节情绪的方法和技巧",
                    IconUrl = "/public/icon/情绪管理.png",
                    SortOrder = 2,
                    ParentId = Guid.Parse("4E0512B8-8851-455B-87F1-F415546E97EA"),
                    CreateTime = DateTime.UtcNow
                },
                new ForumSection
                {
                    Id = Guid.Parse("8171FD86-261C-4E9A-A381-0D0AA3B2C3C4"),
                    Name = "心理咨询",
                    Description = "专业心理咨询交流与分享",
                    IconUrl = "/public/icon/心理咨询.png",
                    SortOrder = 3,
                    ParentId = Guid.Parse("4E0512B8-8851-455B-87F1-F415546E97EA"),
                    CreateTime = DateTime.UtcNow
                },
                new ForumSection
                {
                    Id = Guid.Parse("CE2CB9E2-FE29-422A-8DAF-F1E00DC2A35F"),
                    Name = "恋爱关系",
                    Description = "恋爱中的困惑与建议",
                    IconUrl = "/public/icon/恋爱关系.png",
                    SortOrder = 1,
                    ParentId = Guid.Parse("04A19B9F-6C96-434D-A889-58529DE09573"),
                    CreateTime = DateTime.UtcNow
                },
                new ForumSection
                {
                    Id = Guid.Parse("680D0ECF-CE09-45C6-9DE7-4935D113AECE"),
                    Name = "人际交往",
                    Description = "社交困扰与人际关系探讨",
                    IconUrl = "/public/icon/人际交往.png",
                    SortOrder = 2,
                    ParentId = Guid.Parse("04A19B9F-6C96-434D-A889-58529DE09573"),
                    CreateTime = DateTime.UtcNow
                },
                 new ForumSection
                {
                    Id = Guid.Parse("8CBFD613-DC74-495F-A102-1996D6D50109"),
                    Name = "考试焦虑",
                    Description = "考试压力与应对方法",
                    IconUrl = "/public/icon/考试焦虑.png",
                    SortOrder = 1,
                    ParentId = Guid.Parse("D8BF6C0F-514F-4174-ABBD-E14A212DB705"),
                    CreateTime = DateTime.UtcNow
                },
                new ForumSection
                {
                    Id = Guid.Parse("034271DA-5A0D-435C-91A5-9F9BCA1F86DE"),
                    Name = "学习困扰",
                    Description = "学习方法与学习动力",
                    IconUrl = "/public/icon/学习困扰.png",
                    SortOrder = 2,
                    ParentId = Guid.Parse("D8BF6C0F-514F-4174-ABBD-E14A212DB705"),
                    CreateTime = DateTime.UtcNow
                }
            };

            context.AddRange(forumSections);
            context.SaveChanges();
        }
    }
}
