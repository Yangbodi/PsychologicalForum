using PsychologicalForumManager.Domain.Entities;
using PsychologicalForumManager.Domain.Enums;

namespace PsychologicalForumManager.Infrastructure.Data.Seeds
{
    public static class ChatRoomSeed
    {
        public static void Initialize(ApplicationDbContext context)
        {
            if (context.ChatRooms.Any())
            {
                return; // 数据库中已经有数据，不需要初始化
            }


            var user = new User
            {
                Id = Guid.Parse("86C04F7A-B3DE-490C-B86C-F97E29A869F2"),
                UserName = "admin",
                Password = "123456", //123456
                Email = "2674890751@qq.com",
                NickName = "admin",
                AvatarUrl = "http://localhost:4399/avatar/avatar2.webp",
                Status = 0,
                IsOnline = false,
                Role = UserRole.Admin,
                CreateTime = DateTime.Now,
                IsDeleted = false,
                EmailConfirmed = true,
                CommentCount = 0,
                Experience = 0,
                Level = 1,
                PostCount = 0,
                ReceivedLikes = 0
            };
            context.Users.AddRange(user);
            context.SaveChanges();

            var chatRooms = new List<ChatRoom>
            {
                new ChatRoom
                {
                    Id = Guid.NewGuid(),
                    Name = "学生压力互助室",
                    Description = "为学生提供一个分享学习压力、考试焦虑等问题的空间，互相支持和鼓励。",
                    Type = ChatRoomType.StudentStress,
                    OnlineCount = 0,
                    MaxCapacity = 200,
                    CreatorId = Guid.Parse("86C04F7A-B3DE-490C-B86C-F97E29A869F2"),
                    RequireApproval = false,
                    CreateTime = DateTime.Now,
                    IsDeleted = false
                },
                new ChatRoom
                {
                    Id = Guid.NewGuid(),
                    Name = "情感困扰交流室",
                    Description = "关于恋爱、友情、家庭关系等情感问题的交流空间。",
                    Type = ChatRoomType.EmotionalTrouble,
                    MaxCapacity = 150,
                    OnlineCount = 0,
                    CreatorId = Guid.Parse("86C04F7A-B3DE-490C-B86C-F97E29A869F2"),
                    RequireApproval = false,
                    CreateTime = DateTime.Now,
                    IsDeleted = false
                },
                new ChatRoom
                {
                    Id = Guid.NewGuid(),
                    Name = "职场压力减压室",
                    Description = "为职场人士提供压力分享和经验交流的平台。",
                    Type = ChatRoomType.WorkPressure,
                    OnlineCount = 0,
                    CreatorId = Guid.Parse("86C04F7A-B3DE-490C-B86C-F97E29A869F2"),
                    MaxCapacity = 150,
                    RequireApproval = false,
                    CreateTime = DateTime.Now,
                    IsDeleted = false
                },
                new ChatRoom
                {
                    Id = Guid.NewGuid(),
                    Name = "家庭关系咨询室",
                    Description = "专注于家庭关系问题的交流和建议分享。",
                    Type = ChatRoomType.FamilyRelations,
                    OnlineCount = 0,
                    CreatorId = Guid.Parse("86C04F7A-B3DE-490C-B86C-F97E29A869F2"),
                    MaxCapacity = 100,
                    RequireApproval = true,  // 需要审核
                    CreateTime = DateTime.Now,
                    IsDeleted = false
                },
                new ChatRoom
                {
                    Id = Guid.NewGuid(),
                    Name = "抑郁焦虑互助室",
                    Description = "为抑郁焦虑人群提供温暖的交流空间，专业咨询师在线。",
                    Type = ChatRoomType.Depression,
                    MaxCapacity = 100,
                    RequireApproval = true,  // 需要审核
                    OnlineCount = 0,
                    CreatorId = Guid.Parse("86C04F7A-B3DE-490C-B86C-F97E29A869F2"),
                    CreateTime = DateTime.Now,
                    IsDeleted = false
                },
                new ChatRoom
                {
                    Id = Guid.NewGuid(),
                    Name = "轻松闲聊室",
                    Description = "用于日常话题交流的轻松空间。",
                    Type = ChatRoomType.Others,
                    MaxCapacity = 300,
                    RequireApproval = false,
                    OnlineCount = 0,
                    CreatorId = Guid.Parse("86C04F7A-B3DE-490C-B86C-F97E29A869F2"),
                    CreateTime = DateTime.Now,
                    IsDeleted = false
                }
            };

            context.ChatRooms.AddRange(chatRooms);
            context.SaveChanges();
        }
    }
}