using PsychologicalForumManager.Application.Dtos.Forum;
using PsychologicalForumManager.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Interfaces
{
    public interface IForumService
    {
        /// <summary>
        /// 获取所有板块（树形结构）
        /// </summary>
        Task<List<ForumSectionDto>> GetAllSectionsAsync();

        /// <summary>
        /// 获取指定板块的信息
        /// </summary>
        /// <param name="name">板块名称</param>
        Task<ForumSectionDto> GetSectionByIdAsync(string name);

        /// <summary>
        /// 发布帖子
        /// </summary>
        /// <param name="request">发帖请求</param>
        /// <param name="userId">发帖用户ID</param>
        /// <returns>帖子ID</returns>
        Task<Guid> CreatePostAsync(CreatePostRequest request);

        /// <summary>
        /// 获取帖子类型列表
        /// </summary>
        Task<List<PostTypeDto>> GetPostTypesAsync();
        /// <summary>
        /// 获取板块层级数据（用于选择）
        /// </summary>
        Task<List<SectionSelectDto>> GetSectionSelectsAsync();
        /// <summary>
        /// 获取帖子列表
        /// </summary>
        Task<PagedList<PostListItemDto>> GetPostListAsync(PostQueryParams queryParams);

        /// <summary>
        /// 获取帖子详情
        /// </summary>
        Task<PostDetailDto> GetPostDetailAsync(Guid postId);

        /// <summary>
        /// 创建评论
        /// </summary>
        Task<CommentDto> CreateCommentAsync(CreateCommentRequest request);

        /// <summary>
        /// 删除评论
        /// </summary>
        Task DeleteCommentAsync(Guid commentId);

        /// <summary>
        /// 点赞/取消点赞帖子
        /// </summary>
        Task LikePostAsync(PostLikeRequest request);

        /// <summary>
        /// 检查用户是否已点赞帖子
        /// </summary>
        Task<bool> HasLikedPostAsync(Guid postId);


        /// <summary>
        /// 点赞/取消点赞评论
        /// </summary>
        Task LikeCommentAsync(CommentLikeRequest request);

        /// <summary>
        /// 检查用户是否已点赞评论
        /// </summary>
        Task<bool> HasLikedCommentAsync(Guid commentId);

        /// <summary>
        /// 获取推荐板块（随机三个子板块）
        /// </summary>
        Task<List<ForumSectionDto>> GetRecommendedSectionsAsync();

        Task<GetSectionRespon> GetSectionAsync(Guid id);

        /// <summary>
        /// 获取最新回复的帖子列表
        /// </summary>
        Task<PagedList<RecentPostDto>> GetRecentPostsAsync(int pageIndex = 1, int pageSize = 10);

        /// <summary>
        /// 获取热门主题帖子列表
        /// </summary>
        Task<PagedList<RecentPostDto>> GetHotPostsAsync(int pageIndex = 1, int pageSize = 10);

        /// <summary>
        /// 获取论坛统计数据
        /// </summary>
        Task<ForumStatsDto> GetForumStatsAsync();

        /// <summary>
        /// 获取活跃用户列表
        /// </summary>
        Task<List<ActiveUserDto>> GetActiveUsersAsync(int count = 5);

        /// <summary>
        /// 获取论坛公告列表
        /// </summary>
        Task<List<AnnouncementDto>> GetAnnouncementsAsync(int count = 5);
    }
}
