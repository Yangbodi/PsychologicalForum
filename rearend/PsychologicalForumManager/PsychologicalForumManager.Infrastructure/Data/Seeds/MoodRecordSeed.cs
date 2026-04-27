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
    public static class MoodRecordSeed
    {
        public static async void Initialize(ApplicationDbContext context)
        {
            if (context.MoodRecords.Any())
            {
                return; // 数据库中已经有数据，不需要初始化
            }
            // 添加心情记录种子数据
            var userId = Guid.Parse("86C04F7A-B3DE-490C-B86C-F97E29A869F2"); // 使用一个测试用户ID
            var random = new Random();
            var today = DateTime.Today;

            var moodRecords = Enumerable.Range(0, 7)
                .Select(i => new MoodRecord
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    MoodType = (MoodType)random.Next(1, 6),
                    Description = "测试心情记录",
                    RecordDate = today.AddDays(-i),
                    CreateTime = DateTime.Now,
                    IsDeleted = false
                }).ToList();

            context.AddRange(moodRecords);
            context.SaveChanges();
        }
    }
}
