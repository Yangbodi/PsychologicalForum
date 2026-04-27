using Microsoft.EntityFrameworkCore;
using PsychologicalForumManager.Domain.Constants;
using PsychologicalForumManager.Domain.Entities;


namespace PsychologicalForumManager.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<ForumSection> ForumSections { get; set; }
        public DbSet<MoodRecord> MoodRecords { get; set; }
        public DbSet<ChatRoom> ChatRooms { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<ChatRoomMember> ChatRoomMembers { get; set; }
        public DbSet<SystemLog> SystemLogs { get; set; }
        public DbSet<ErrorLog> ErrorLogs { get; set; }
        public DbSet<PostLike> PostLikes { get; set; }
        public DbSet<CommentLike> CommentLikes { get; set; }
        public DbSet<Announcement> Announcements { get; set; }
        public DbSet<Video> Videos { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // 公告实体配置
            modelBuilder.Entity<Announcement>(entity =>
            {
                entity.ToTable("Announcements");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Content)
                    .IsRequired();

                // 配置与发布者的关系
                entity.HasOne(e => e.Publisher)
                    .WithMany()
                    .HasForeignKey(e => e.PublisherId)
                    .OnDelete(DeleteBehavior.Restrict);

                // 添加索引
                entity.HasIndex(e => e.IsTop);
                entity.HasIndex(e => e.SortOrder);
                entity.HasIndex(e => e.CreateTime);

                // 配置软删除过滤器
                entity.HasQueryFilter(e => !e.IsDeleted);
            });
            // 用户实体配置
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.UserName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Password)
                    .IsRequired();

                entity.Property(e => e.Email)
                    .IsRequired();

                entity.Property(e => e.NickName)
                    .HasMaxLength(50);

                entity.Property(e => e.Status)
                    .HasDefaultValue(UserStatus.Normal);

                entity.Property(e => e.Role)
                    .HasDefaultValue(UserRole.User);

                entity.Property(e => e.IsOnline)
                    .HasDefaultValue(false);

                entity.Property(e => e.CreateTime)
                    .HasDefaultValueSql("GETDATE()");


                // 添加唯一索引
                entity.HasIndex(e => e.UserName).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();

                // 普通索引
                entity.HasIndex(e => e.Level);
                entity.HasIndex(e => e.Experience);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.IsOnline);
            });

            // 帖子实体配置
            modelBuilder.Entity<Post>(entity =>
            {
                entity.ToTable("Posts");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.Content)
                    .IsRequired();


                // 设置匿名发布默认值
                entity.Property(e => e.IsAnonymous)
                    .HasDefaultValue(false);

                // 配置与User的关系
                entity.HasOne(e => e.Author)
                    .WithMany(e => e.Posts)
                    .HasForeignKey(e => e.AuthorId)
                    .OnDelete(DeleteBehavior.Restrict);

                // 配置与ForumSection的关系
                entity.HasOne(e => e.Section)
                    .WithMany(e => e.Posts)
                    .HasForeignKey(e => e.SectionId)
                    .OnDelete(DeleteBehavior.Cascade);  // 级联删除，删除板块时自动删除帖子

                // 索引
                entity.HasIndex(e => e.Title);
                entity.HasIndex(e => e.Type);
                entity.HasIndex(e => e.CreateTime);
                entity.HasIndex(e => e.IsSticky);
                entity.HasIndex(e => e.IsEssence);
            });

            // 评论实体配置
            modelBuilder.Entity<Comment>(entity =>
            {
                entity.ToTable("Comments");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Content)
                    .IsRequired();

                // 配置与帖子的关系
                entity.HasOne(e => e.Post)
                    .WithMany(p => p.Comments)
                    .HasForeignKey(e => e.PostId)
                    .OnDelete(DeleteBehavior.Cascade);

                // 配置与作者的关系
                entity.HasOne(e => e.Author)
                    .WithMany()
                    .HasForeignKey(e => e.AuthorId)
                    .OnDelete(DeleteBehavior.Restrict);

                // 配置与父评论的关系
                entity.HasOne(e => e.Parent)
                    .WithMany(c => c.Children)
                    .HasForeignKey(e => e.ParentId)
                    .OnDelete(DeleteBehavior.Restrict);

                // 配置与被回复用户的关系
                entity.HasOne(e => e.ReplyToUser)
                    .WithMany()
                    .HasForeignKey(e => e.ReplyToUserId)
                    .OnDelete(DeleteBehavior.Restrict);

                // 添加全局查询过滤器（软删除）
                entity.HasQueryFilter(e => !e.IsDeleted);

                // 索引
                entity.HasIndex(e => e.CreateTime);
            });

            // 心情记录实体配置
            modelBuilder.Entity<MoodRecord>(entity =>
            {
                entity.ToTable("MoodRecords");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.MoodType)
                    .IsRequired()
                    .HasConversion<int>();  // 将枚举存储为整数

                entity.Property(e => e.Description)
                    .HasMaxLength(500);


                entity.Property(e => e.RecordDate)
                    .IsRequired();


                // 添加索引以优化查询
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.RecordDate);
                entity.HasIndex(e => e.MoodType);  // 添加心情类型索引，方便统计分析
            });

            // 聊天室实体配置
            modelBuilder.Entity<ChatRoom>(entity =>
            {
                entity.ToTable("ChatRooms");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Description)
                    .HasMaxLength(200);

                entity.Property(e => e.Type)
                    .IsRequired()
                    .HasConversion<int>();

                entity.Property(e => e.OnlineCount)
                    .HasDefaultValue(0);

                entity.Property(e => e.MaxCapacity)
                    .HasDefaultValue(100);

                entity.Property(e => e.RequireApproval)
                    .HasDefaultValue(false);

                // 配置与创建者的关系
                entity.HasOne(e => e.Creator)
                    .WithMany()
                    .HasForeignKey(e => e.CreatorId)
                    .OnDelete(DeleteBehavior.Restrict);

                // 配置软删除过滤器
                entity.HasQueryFilter(e => !e.IsDeleted);

                // 添加索引
                entity.HasIndex(e => e.Type);
            });

            // 聊天消息实体配置
            modelBuilder.Entity<ChatMessage>(entity =>
            {
                entity.ToTable("ChatMessages");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Content)
                    .IsRequired();

                entity.Property(e => e.MessageType)
                    .HasMaxLength(50);

                entity.Property(e => e.IsSystem)
                    .HasDefaultValue(false);

                entity.Property(e => e.IsRead)
                    .HasDefaultValue(false);

                // 配置与聊天室的关系
                entity.HasOne(e => e.ChatRoom)
                    .WithMany(r => r.Messages)
                    .HasForeignKey(e => e.ChatRoomId)
                    .OnDelete(DeleteBehavior.Cascade);

                // 配置与发送者的关系
                entity.HasOne(e => e.Sender)
                    .WithMany()
                    .HasForeignKey(e => e.SenderId)
                    .OnDelete(DeleteBehavior.Restrict);

                // 配置软删除过滤器
                entity.HasQueryFilter(e => !e.IsDeleted);

                // 添加索引
                entity.HasIndex(e => e.ChatRoomId);
                entity.HasIndex(e => e.SenderId);
                entity.HasIndex(e => e.CreateTime);
            });

            // 聊天室成员实体配置
            modelBuilder.Entity<ChatRoomMember>(entity =>
            {
                entity.ToTable("ChatRoomMembers");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.IsAdmin)
                    .HasDefaultValue(false);

                entity.Property(e => e.LastReadTime)
                    .HasDefaultValueSql("GETDATE()");

                // 配置与聊天室的关系
                entity.HasOne(e => e.ChatRoom)
                    .WithMany(r => r.Members)
                    .HasForeignKey(e => e.ChatRoomId)
                    .OnDelete(DeleteBehavior.Cascade);

                // 配置与用户的关系
                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                // 添加唯一索引防止重复加入
                entity.HasIndex(e => new { e.ChatRoomId, e.UserId }).IsUnique();
            });

            // 系统日志实体配置
            modelBuilder.Entity<SystemLog>(entity =>
            {
                entity.ToTable("SystemLogs");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Level)
                    .IsRequired()
                    .HasConversion<int>();

                entity.Property(e => e.Category)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(e => e.Message)
                    .IsRequired();

                entity.Property(e => e.Exception)
                    .HasColumnType("ntext");

                entity.Property(e => e.RequestPath)
                    .HasMaxLength(200);

                entity.Property(e => e.RequestMethod)
                    .HasMaxLength(10);

                entity.Property(e => e.RequestParams)
                    .HasColumnType("ntext");

                entity.Property(e => e.IpAddress)
                    .HasMaxLength(50);

                entity.Property(e => e.UserAgent)
                    .HasMaxLength(500);

                // 添加索引
                entity.HasIndex(e => e.Level);
                entity.HasIndex(e => e.Category);
                entity.HasIndex(e => e.CreateTime);
                entity.HasIndex(e => e.UserId);
            });

            // ForumSection 配置
            modelBuilder.Entity<ForumSection>(entity =>
            {
                // 配置自引用关系（父子板块）
                entity.HasOne(e => e.Parent)
                    .WithMany(e => e.Children)
                    .HasForeignKey(e => e.ParentId)
                    .OnDelete(DeleteBehavior.Restrict);  // 防止误删除

                // 索引
                entity.HasIndex(e => e.Name);
                entity.HasIndex(e => e.SortOrder);
            });
            // 点赞记录实体配置
            modelBuilder.Entity<PostLike>(entity =>
            {
                entity.ToTable("PostLikes");

                entity.HasKey(e => e.Id);

                // 配置与帖子的关系
                entity.HasOne(e => e.Post)
                    .WithMany(p => p.Likes)
                    .HasForeignKey(e => e.PostId)
                    .OnDelete(DeleteBehavior.Cascade);

                // 配置与用户的关系
                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                // 添加唯一索引，确保用户不能重复点赞同一帖子
                entity.HasIndex(e => new { e.PostId, e.UserId }).IsUnique();
            });

            // 评论点赞记录实体配置
            modelBuilder.Entity<CommentLike>(entity =>
            {
                entity.ToTable("CommentLikes");

                entity.HasKey(e => e.Id);

                // 配置与评论的关系，忽略全局过滤器
                entity.HasOne(e => e.Comment)
                    .WithMany(c => c.Likes)
                    .HasForeignKey(e => e.CommentId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired(false);  // 设置为可选关系

                // 配置与用户的关系
                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                // 添加唯一索引，确保用户不能重复点赞同一评论
                entity.HasIndex(e => new { e.CommentId, e.UserId }).IsUnique();
            });

            // 视频实体配置
            modelBuilder.Entity<Video>(entity =>
            {
                entity.ToTable("Videos");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Description)
                    .HasMaxLength(500);

                entity.Property(e => e.VideoUrl)
                    .IsRequired();

                // 配置与上传者的关系
                entity.HasOne(e => e.Uploader)
                    .WithMany()
                    .HasForeignKey(e => e.UploaderId)
                    .OnDelete(DeleteBehavior.Restrict);

                // 配置软删除过滤器
                entity.HasQueryFilter(e => !e.IsDeleted);
            });
        }
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries<BaseEntity>()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreateTime = DateTime.Now;
                    entry.Entity.IsDeleted = false;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdateTime = DateTime.Now;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }
    }
}