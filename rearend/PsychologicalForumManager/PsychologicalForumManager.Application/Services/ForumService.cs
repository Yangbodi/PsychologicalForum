using Microsoft.EntityFrameworkCore;
using PsychologicalForumManager.Application.Dtos.Forum;
using PsychologicalForumManager.Application.Interfaces;
using PsychologicalForumManager.Application.Models;
using PsychologicalForumManager.Domain.Constants;
using PsychologicalForumManager.Domain.Entities;
using PsychologicalForumManager.Domain.Enums;
using PsychologicalForumManager.Domain.Exceptions;
using PsychologicalForumManager.Domain.Extensions;
using PsychologicalForumManager.Infrastructure.Data;
using PsychologicalForumManager.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Services
{
    public class ForumService : IForumService
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public ForumService(ApplicationDbContext context, ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public ForumService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 获取所有板块（树形结构）
        /// </summary>
        public async Task<List<ForumSectionDto>> GetAllSectionsAsync()
        {
            // 获取所有板块
            var sections = await _context.ForumSections
                .Include(s => s.Posts)
                .OrderBy(s => s.SortOrder)
                .ToListAsync();

            // 获取今天的日期（用于统计今日帖子）
            var today = DateTime.UtcNow.Date;

            // 先构建子板块的DTO
            var childSectionDtos = sections
                .Where(s => s.ParentId != null)
                .Select(c => new ForumSectionDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    IconUrl = c.IconUrl,
                    SortOrder = c.SortOrder,
                    ParentId = c.ParentId,
                    PostCount = c.Posts.Count,
                    TodayPostCount = c.Posts.Count(p => p.CreateTime.Date == today),
                    Children = new List<ForumSectionDto>()
                })
                .ToDictionary(c => c.Id);

            // 构建父板块的DTO，并计算总数
            var sectionDtos = sections
                .Where(s => s.ParentId == null)  // 获取一级板块
                .Select(s =>
                {
                    // 获取该父板块的所有子板块
                    var children = childSectionDtos
                        .Values
                        .Where(c => c.ParentId == s.Id)
                        .OrderBy(c => c.SortOrder)
                        .ToList();

                    // 计算总帖子数（自身的帖子数 + 所有子板块的帖子数）
                    var totalPostCount = s.Posts.Count + children.Sum(c => c.PostCount);

                    // 计算今日帖子数（自身的今日帖子数 + 所有子板块的今日帖子数）
                    var totalTodayPostCount = s.Posts.Count(p => p.CreateTime.Date == today)
                        + children.Sum(c => c.TodayPostCount);

                    return new ForumSectionDto
                    {
                        Id = s.Id,
                        Name = s.Name,
                        Description = s.Description,
                        IconUrl = s.IconUrl,
                        SortOrder = s.SortOrder,
                        ParentId = s.ParentId,
                        PostCount = totalPostCount,
                        TodayPostCount = totalTodayPostCount,
                        Children = children
                    };
                })
                .OrderBy(s => s.SortOrder)
                .ToList();

            return sectionDtos;
        }

        /// <summary>
        /// 获取指定板块的信息
        /// </summary>
        public async Task<ForumSectionDto> GetSectionByIdAsync(string name)
        {
            // 修改查询，确保加载所有需要的关联数据
            var section = await _context.ForumSections
                .Include(s => s.Posts)
                .Include(s => s.Parent)  // 加载父板块
                .Include(s => s.Children)
                    .ThenInclude(c => c.Posts)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Name.Contains(name));

            if (section == null)
                throw new BusinessException("板块不存在");

            var today = DateTime.UtcNow.Date;

            // 初始化集合，避免空引用
            section.Posts ??= new List<Post>();
            section.Children ??= new List<ForumSection>();

            // 如果是子板块（有父级），则返回父级板块信息
            if (section.ParentId.HasValue && section.Parent != null)
            {
                return new ForumSectionDto
                {
                    // 父级板块信息
                    Id = section.Parent.Id,
                    Name = section.Parent.Name ?? string.Empty,
                    Description = section.Parent.Description ?? string.Empty,
                    IconUrl = section.Parent.IconUrl ?? string.Empty,
                    SortOrder = section.Parent.SortOrder,
                    ParentId = section.Parent.ParentId,
                    PostCount = section.Parent.Posts?.Count ?? 0,
                    TodayPostCount = section.Parent.Posts?.Count(p => p.CreateTime.Date == today) ?? 0,
                    // 子板块列表（包括当前查询的板块和其兄弟板块）
                    Children = _context.ForumSections
                        .Where(s => s.ParentId == section.Parent.Id)
                        .OrderBy(s => s.SortOrder)
                        .Select(c => new ForumSectionDto
                        {
                            Id = c.Id,
                            Name = c.Name ?? string.Empty,
                            Description = c.Description ?? string.Empty,
                            IconUrl = c.IconUrl ?? string.Empty,
                            SortOrder = c.SortOrder,
                            ParentId = c.ParentId,
                            PostCount = c.Posts.Count,
                            TodayPostCount = c.Posts.Count(p => p.CreateTime.Date == today),
                            Children = new List<ForumSectionDto>()
                        })
                        .ToList()
                };
            }

            // 如果是父板块，返回原来的逻辑
            return new ForumSectionDto
            {
                Id = section.Id,
                Name = section.Name ?? string.Empty,
                Description = section.Description ?? string.Empty,
                IconUrl = section.IconUrl ?? string.Empty,
                SortOrder = section.SortOrder,
                ParentId = section.ParentId,
                PostCount = section.Posts.Count,
                TodayPostCount = section.Posts.Count(p => p.CreateTime.Date == today),
                Children = section.Children.Select(c => new ForumSectionDto
                {
                    Id = c.Id,
                    Name = c.Name ?? string.Empty,
                    Description = c.Description ?? string.Empty,
                    IconUrl = c.IconUrl ?? string.Empty,
                    SortOrder = c.SortOrder,
                    ParentId = c.ParentId,
                    PostCount = c.Posts?.Count ?? 0,
                    TodayPostCount = c.Posts?.Count(p => p.CreateTime.Date == today) ?? 0,
                    Children = new List<ForumSectionDto>()
                })
                .OrderBy(c => c.SortOrder)
                .ToList()
            };
        }



        /// <summary>
        /// 发布帖子
        /// </summary>
        public async Task<Guid> CreatePostAsync(CreatePostRequest request)
        {
            if (!_currentUserService.IsAuthenticated)
                throw new UnauthorizedException();

            // 验证板块是否存在
            var section = await _context.ForumSections
                .FirstOrDefaultAsync(s => s.Id == request.SectionId);

            if (section == null)
                throw new BusinessException("所选板块不存在");

            // 验证用户是否存在
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == _currentUserService.UserId);

            if (user == null)
                throw new BusinessException("用户不存在");

            // 处理标签（去重、过滤空值）
            var tags = request.Tags?
                .Split(',')
                .Select(t => t.Trim())
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .Distinct()
                .Take(5)  // 最多5个标签
                .ToList();

            // 创建帖子
            var post = new Post
            {
                Title = request.Title.Trim(),
                Content = request.Content.Trim(),
                SectionId = request.SectionId,
                Type = request.Type,
                AuthorId = (Guid)_currentUserService.UserId,
                IsAnonymous = request.IsAnonymous,
                Tags = tags != null && tags.Any()
                    ? string.Join(",", tags)
                    : null,
                ViewCount = 0,
                LikeCount = 0,
                CommentCount = 0
            };

            _context.Posts.Add(post);

            // 更新用户发帖数和经验值
            user.PostCount++;
            user.AddExperience(UserLevelConstants.ExperiencePoints.CreatePost);

            await _context.SaveChangesAsync();

            return post.Id;
        }


        /// <summary>
        /// 获取帖子类型列表
        /// </summary>
        public async Task<List<PostTypeDto>> GetPostTypesAsync()
        {
            // 从枚举获取所有帖子类型
            return Enum.GetValues<PostType>()
                .Select(t => new PostTypeDto
                {
                    Value = (int)t,
                    Name = t.ToString(),
                    Description = GetPostTypeDescription(t)
                })
                .ToList();
        }

        private string GetPostTypeDescription(PostType type)
        {
            return type switch
            {
                PostType.Normal => "普通帖子",
                PostType.Question => "提问求助",
                PostType.Experience => "经验分享",
                PostType.Test => "心理测试",
                PostType.Activity => "活动",
                PostType.Announcement => "公告",
                _ => string.Empty
            };
        }

        /// <summary>
        /// 获取板块层级数据（用于选择）
        /// </summary>
        public async Task<List<SectionSelectDto>> GetSectionSelectsAsync()
        {
            // 获取所有板块
            var sections = await _context.ForumSections
                .OrderBy(s => s.SortOrder)
                .AsNoTracking()
                .ToListAsync();

            // 构建树形结构
            var sectionDtos = sections
                .Where(s => s.ParentId == null)  // 获取一级板块
                .Select(s => new SectionSelectDto
                {
                    Value = s.Id,
                    Label = s.Name,
                    Children = sections
                        .Where(c => c.ParentId == s.Id)
                        .Select(c => new SectionSelectDto
                        {
                            Value = c.Id,
                            Label = c.Name,
                            Children = new List<SectionSelectDto>()
                        })
                        .OrderBy(c => c.Label)
                        .ToList()
                })
                .OrderBy(s => s.Label)
                .ToList();

            return sectionDtos;
        }


        /// <summary>
        /// 获取帖子列表
        /// </summary>
        public async Task<PagedList<PostListItemDto>> GetPostListAsync(PostQueryParams queryParams)
        {
            var query = _context.Posts
                .Include(p => p.Author)
                .AsNoTracking()
                .Where(p => !p.IsDeleted);

            // 按板块筛选
            if (queryParams.SectionId.HasValue)
            {
                query = query.Where(p => p.SectionId == queryParams.SectionId);
            }

            // 按标题关键词搜索
            if (!string.IsNullOrWhiteSpace(queryParams.Keyword))
            {
                query = query.Where(p => p.Title.Contains(queryParams.Keyword));
            }

            // 排序
            query = queryParams.SortBy switch
            {
                PostSortBy.CommentCount => query.OrderByDescending(p => p.CommentCount),
                PostSortBy.ViewCount => query.OrderByDescending(p => p.ViewCount),
                _ => query.OrderByDescending(p => p.CreateTime)
            };

            // 执行分页查询
            var totalCount = await query.CountAsync();
            var posts = await query
                .Skip((queryParams.PageIndex - 1) * queryParams.PageSize)
                .Take(queryParams.PageSize)
                .Select(p => new
                {
                    p.Id,
                    p.Title,
                    p.Content,
                    p.Type,
                    p.Tags,
                    p.ViewCount,
                    p.CommentCount,
                    p.LikeCount,
                    p.CreateTime,
                    p.AuthorId,
                    p.IsAnonymous,
                    AuthorNickName = p.Author.NickName,
                    AuthorAvatar = p.Author.AvatarUrl
                })
                .ToListAsync();

            // 在内存中进行转换
            var items = posts.Select(p => new PostListItemDto
            {
                Id = p.Id,
                Title = p.Title,
                Summary = p.Content.Length > 200 ? p.Content.Substring(0, 200) + "..." : p.Content,
                Type = p.Type,
                Tags = string.IsNullOrEmpty(p.Tags) ? new List<string>() : p.Tags.Split(',').ToList(),
                ViewCount = p.ViewCount,
                CommentCount = p.CommentCount,
                LikeCount = p.LikeCount,
                CreateTime = p.CreateTime,
                AuthorId = p.AuthorId,
                AuthorNickName = p.IsAnonymous ? "匿名用户" : p.AuthorNickName,
                AuthorAvatar = p.IsAnonymous ? "http://localhost:4399/avatar/匿名.png" : p.AuthorAvatar,
                IsAnonymous = p.IsAnonymous
            }).ToList();

            return new PagedList<PostListItemDto>(items, totalCount, queryParams.PageIndex, queryParams.PageSize);
        }


        /// <summary>
        /// 获取帖子详情
        /// </summary>
        public async Task<PostDetailDto> GetPostDetailAsync(Guid postId)
        {
            // 首先获取帖子基本信息
            var post = await _context.Posts
                .Include(p => p.Author)
                .Include(p => p.Section)
                .Include(p => p.Comments.Where(c => !c.IsDeleted)) // 只加载未删除的评论
                    .ThenInclude(c => c.Author)
                .Include(p => p.Comments.Where(c => !c.IsDeleted)) // 再次包含评论以加载回复用户
                    .ThenInclude(c => c.ReplyToUser)
                .FirstOrDefaultAsync(p => p.Id == postId && !p.IsDeleted);

            if (post == null)
                throw new BusinessException("帖子不存在");

            // 增加浏览次数
            post.ViewCount++;
            await _context.SaveChangesAsync();

            // 在内存中构建评论树
            var comments = post.Comments.ToList(); // 将评论加载到内存中
            var commentDtos = comments
                .Where(c => c.ParentId == null) // 筛选一级评论
                .OrderByDescending(c => c.CreateTime)
                .Select(c => MapToCommentDto(c, comments))
                .ToList();

            return new PostDetailDto
            {
                Id = post.Id,
                Title = post.Title,
                Level = post.Author.Level,
                Content = post.Content,
                Type = post.Type,
                Tags = string.IsNullOrEmpty(post.Tags) ? new List<string>() : post.Tags.Split(',').ToList(),
                ViewCount = post.ViewCount,
                CommentCount = post.CommentCount,
                LikeCount = post.LikeCount,
                CreateTime = post.CreateTime,
                AuthorId = post.AuthorId,
                AuthorNickName = post.IsAnonymous ? "匿名用户" : post.Author.NickName,
                AuthorAvatar = post.IsAnonymous ? "http://localhost:4399/avatar/匿名.png" : post.Author.AvatarUrl,
                IsAnonymous = post.IsAnonymous,
                Section = new SectionSelectDto
                {
                    Value = post.Section.Id,
                    Label = post.Section.Name
                },
                Comments = commentDtos
            };
        }

        private CommentDto MapToCommentDto(Comment comment, IEnumerable<Comment> allComments)
        {
            var dto = new CommentDto
            {
                Id = comment.Id,
                Content = comment.Content,
                CreateTime = comment.CreateTime,
                AuthorId = comment.AuthorId,
                AuthorNickName = comment.Author.NickName,
                AuthorAvatar = comment.Author.AvatarUrl,
                LikeCount = comment.LikeCount,
                ParentId = comment.ParentId,
                ReplyToUserId = comment.ReplyToUserId,
                ReplyToUserNickName = comment.ReplyToUser?.NickName,
                Children = allComments
                    .Where(c => c.ParentId == comment.Id)
                    .OrderByDescending(c => c.CreateTime)
                    .Select(c => MapToCommentDto(c, allComments))
                    .ToList()
            };

            return dto;
        }

        /// <summary>
        /// 创建评论
        /// </summary>
        public async Task<CommentDto> CreateCommentAsync(CreateCommentRequest request)
        {
            var userId = _currentUserService.UserId;
            var post = await _context.Posts
                .Include(p => p.Author)
                .FirstOrDefaultAsync(p => p.Id == request.PostId);

            if (post == null)
                throw new BusinessException("帖子不存在");

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                throw new BusinessException("用户不存在");

            // 如果是回复评论，验证父评论是否存在
            if (request.ParentId.HasValue)
            {
                var parentComment = await _context.Comments
                    .FirstOrDefaultAsync(c => c.Id == request.ParentId && !c.IsDeleted);

                if (parentComment == null)
                    throw new BusinessException("回复的评论不存在");

                // 验证回复的用户是否存在
                if (request.ReplyToUserId.HasValue)
                {
                    var replyToUser = await _context.Users
                        .FirstOrDefaultAsync(u => u.Id == request.ReplyToUserId);

                    if (replyToUser == null)
                        throw new BusinessException("回复的用户不存在");
                }
            }

            var comment = new Comment
            {
                PostId = request.PostId,
                Content = request.Content.Trim(),
                AuthorId = (Guid)userId,
                ParentId = request.ParentId,
                ReplyToUserId = request.ReplyToUserId
            };

            _context.Comments.Add(comment);

            // 增加帖子评论数
            post.CommentCount++;

            // 给评论者加经验值
            user.AddExperience(UserLevelConstants.ExperiencePoints.CreateComment);

            await _context.SaveChangesAsync();

            // 返回新创建的评论
            return MapToCommentDto(comment, new List<Comment>());
        }

        /// <summary>
        /// 删除评论
        /// </summary>
        public async Task DeleteCommentAsync(Guid commentId)
        {
            var userId = _currentUserService.UserId;
            var comment = await _context.Comments
                .Include(c => c.Post)
                .FirstOrDefaultAsync(c => c.Id == commentId && !c.IsDeleted);

            if (comment == null)
                throw new BusinessException("评论不存在");

            // 只能删除自己的评论
            if (comment.AuthorId != userId)
                throw new BusinessException("无权删除此评论");

            // 软删除评论
            comment.IsDeleted = true;

            // 减少帖子评论数
            comment.Post.CommentCount--;

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// 点赞/取消点赞帖子
        /// </summary>
        public async Task LikePostAsync(PostLikeRequest request)
        {
            var userId = _currentUserService.UserId;
            var post = await _context.Posts
                .Include(p => p.Author)
                .FirstOrDefaultAsync(p => p.Id == request.PostId);

            if (post == null)
                throw new BusinessException("帖子不存在");

            var existingLike = await _context.PostLikes
                .FirstOrDefaultAsync(l => l.PostId == request.PostId && l.UserId == userId);

            if (request.IsLike)
            {
                // 点赞
                if (existingLike == null)
                {
                    _context.PostLikes.Add(new PostLike
                    {
                        PostId = request.PostId,
                        UserId = (Guid)userId
                    });

                    post.LikeCount++;

                    // 给帖子作者加经验值
                    if (post.AuthorId != userId) // 不给自己点赞加经验
                    {
                        var author = await _context.Users.FindAsync(post.AuthorId);
                        author?.AddExperience(UserLevelConstants.ExperiencePoints.ReceiveLike);
                    }
                }
            }
            else
            {
                // 取消点赞
                if (existingLike != null)
                {
                    _context.PostLikes.Remove(existingLike);
                    post.LikeCount = Math.Max(0, post.LikeCount - 1);
                }
            }

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// 检查用户是否已点赞帖子
        /// </summary>
        public async Task<bool> HasLikedPostAsync(Guid postId)
        {
            var userId = _currentUserService.UserId;
            return await _context.PostLikes
                .AnyAsync(l => l.PostId == postId && l.UserId == userId);
        }


        /// <summary>
        /// 点赞/取消点赞评论
        /// </summary>
        public async Task LikeCommentAsync(CommentLikeRequest request)
        {
            var userId = _currentUserService.UserId;
            // 使用 IgnoreQueryFilters 来查询被软删除的评论
            var comment = await _context.Comments
                .IgnoreQueryFilters()  // 忽略全局过滤器
                .Include(c => c.Author)
                .FirstOrDefaultAsync(c => c.Id == request.CommentId);

            if (comment == null)
                throw new BusinessException("评论不存在");

            if (comment.IsDeleted)
                throw new BusinessException("该评论已被删除");

            var existingLike = await _context.CommentLikes
                .FirstOrDefaultAsync(l => l.CommentId == request.CommentId && l.UserId == userId);

            if (request.IsLike)
            {
                // 点赞
                if (existingLike == null)
                {
                    _context.CommentLikes.Add(new CommentLike
                    {
                        CommentId = request.CommentId,
                        UserId = (Guid)userId
                    });

                    comment.LikeCount++;

                    // 给评论作者加经验值
                    if (comment.AuthorId != userId) // 不给自己点赞加经验
                    {
                        var author = await _context.Users.FindAsync(comment.AuthorId);
                        author?.AddExperience(UserLevelConstants.ExperiencePoints.ReceiveLike);
                    }
                }
            }
            else
            {
                // 取消点赞
                if (existingLike != null)
                {
                    _context.CommentLikes.Remove(existingLike);
                    comment.LikeCount = Math.Max(0, comment.LikeCount - 1);
                }
            }

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// 检查用户是否已点赞评论
        /// </summary>
        public async Task<bool> HasLikedCommentAsync(Guid commentId)
        {
            var userId = _currentUserService.UserId;
            // 先检查评论是否存在且未删除
            var comment = await _context.Comments
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(c => c.Id == commentId);

            if (comment == null || comment.IsDeleted)
                return false;

            return await _context.CommentLikes
                .AnyAsync(l => l.CommentId == commentId && l.UserId == userId);
        }

        /// <summary>
        /// 获取推荐板块（按活跃度排序取前三个子板块）
        /// </summary>
        public async Task<List<ForumSectionDto>> GetRecommendedSectionsAsync()
        {
            var today = DateTime.Today;

            // 获取所有子板块，按今日发帖数降序，总帖数降序排序
            var subSections = await _context.ForumSections
                .Where(s => s.ParentId.HasValue && !s.IsDeleted)
                .Include(s => s.Posts.Where(p => !p.IsDeleted))
                .Select(s => new ForumSectionDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Description = s.Description,
                    IconUrl = s.IconUrl,
                    PostCount = s.Posts.Count,
                    TodayPostCount = s.Posts.Count(p => p.CreateTime.Date == today)
                })
                .OrderByDescending(s => s.TodayPostCount) // 首先按今日发帖数降序
                .ThenByDescending(s => s.PostCount)       // 然后按总帖数降序
                .Take(3)
                .ToListAsync();

            return subSections;
        }

        /// <summary>
        /// 获取最新回复的帖子列表
        /// </summary>
        public async Task<PagedList<RecentPostDto>> GetRecentPostsAsync(int pageIndex = 1, int pageSize = 10)
        {
            var query = _context.Posts
                .Include(p => p.Section)
                .Include(p => p.Author)
                .Where(p => !p.IsDeleted)
                .OrderByDescending(p => p.UpdateTime ?? p.CreateTime); // 按最后回复时间排序

            var totalCount = await query.CountAsync();

            var posts = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new RecentPostDto
                {
                    SectionId = p.Section.Id,
                    Id = p.Id,
                    Title = p.Title,
                    SectionName = p.Section.Name,
                    AuthorNickName = p.IsAnonymous ? "匿名用户" : p.Author.NickName,
                    CreateTime = p.CreateTime
                })
                .ToListAsync();

            return new PagedList<RecentPostDto>(posts, totalCount, pageIndex, pageSize);
        }

        /// <summary>
        /// 获取热门主题帖子列表
        /// </summary>
        public async Task<PagedList<RecentPostDto>> GetHotPostsAsync(int pageIndex = 1, int pageSize = 10)
        {
            // 获取最近7天的热门帖子
            var sevenDaysAgo = DateTime.Now.AddDays(-7);

            var query = _context.Posts
                .Include(p => p.Section)
                .Include(p => p.Author)
                .Where(p => !p.IsDeleted && p.CreateTime >= sevenDaysAgo)
                .OrderByDescending(p => p.ViewCount + p.CommentCount * 2 + p.LikeCount * 3); // 热度计算公式

            var totalCount = await query.CountAsync();

            var posts = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new RecentPostDto
                {
                    SectionId = p.Section.Id,
                    Id = p.Id,
                    Title = p.Title,
                    SectionName = p.Section.Name,
                    AuthorNickName = p.IsAnonymous ? "匿名用户" : p.Author.NickName,
                    CreateTime = p.CreateTime
                })
                .ToListAsync();

            return new PagedList<RecentPostDto>(posts, totalCount, pageIndex, pageSize);
        }

        /// <summary>
        /// 获取论坛统计数据
        /// </summary>
        public async Task<ForumStatsDto> GetForumStatsAsync()
        {
            var today = DateTime.Today;

            return new ForumStatsDto
            {
                TodayPostCount = await _context.Posts
                    .CountAsync(p => !p.IsDeleted && p.CreateTime.Date == today),

                TotalPostCount = await _context.Posts
                    .CountAsync(p => !p.IsDeleted),

                MemberCount = await _context.Users
                    .CountAsync(u => !u.IsDeleted),

                OnlineCount = await _context.Users
                    .CountAsync(u => !u.IsDeleted && u.IsOnline)
            };
        }

        /// <summary>
        /// 获取活跃用户列表
        /// </summary>
        public async Task<List<ActiveUserDto>> GetActiveUsersAsync(int count = 5)
        {
            return await _context.Users
                .Where(u => !u.IsDeleted)
                .OrderByDescending(u => u.PostCount)
                .Take(count)
                .Select(u => new ActiveUserDto
                {
                    Id = u.Id,
                    NickName = u.NickName,
                    AvatarUrl = u.AvatarUrl,
                    PostCount = u.PostCount
                })
                .ToListAsync();
        }

        /// <summary>
        /// 获取论坛公告列表
        /// </summary>
        public async Task<List<AnnouncementDto>> GetAnnouncementsAsync(int count = 5)
        {
            return await _context.Announcements
                .Where(a => !a.IsDeleted)
                .OrderByDescending(a => a.IsTop)
                .ThenBy(a => a.SortOrder)
                .ThenByDescending(a => a.CreateTime)
                .Take(count)
                .Select(a => new AnnouncementDto
                {
                    Id = a.Id,
                    Title = a.Title,
                    Content = a.Content,
                    CreateTime = a.CreateTime
                })
                .ToListAsync();
        }

        public async Task<GetSectionRespon> GetSectionAsync(Guid id)
        {
            return await _context.ForumSections
                .Where(s => s.Id == id)
                .Select(s => new GetSectionRespon
                {
                    SectionId = s.Id,
                    Name = s.Name,
                    Description = s.Description
                })
                .FirstOrDefaultAsync();
        }
    }
}
