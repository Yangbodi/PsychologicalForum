using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PsychologicalForumManager.Application.Dtos.Forum;
using PsychologicalForumManager.Application.Interfaces;
using PsychologicalForumManager.Application.Models;
using PsychologicalForumManager.Infrastructure.Filters;
using PsychologicalForumManager.Infrastructure.Interfaces;
using PsychologicalForumManager.Infrastructure.Services;

namespace PsychologicalForumManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors]
    public class ForumController : ControllerBase
    {
        private readonly IForumService _forumService;


        public ForumController(IForumService forumService)
        {
            _forumService = forumService;
        }

        /// <summary>
        /// 获取所有板块
        /// </summary>
        [HttpGet("sections")]
        public async Task<ApiResponse<List<ForumSectionDto>>> GetAllSections()
        {
            var sections = await _forumService.GetAllSectionsAsync();
            return ApiResponse<List<ForumSectionDto>>.Success(sections);
        }

        /// <summary>
        /// 获取指定板块信息
        /// </summary>
        [HttpGet("sections/{name}")]
        public async Task<ApiResponse<ForumSectionDto>> GetSection(string name)
        {
            var section = await _forumService.GetSectionByIdAsync(name);
            return ApiResponse<ForumSectionDto>.Success(section);
        }



        /// <summary>
        /// 发布帖子
        /// </summary>
        [Authorize]
        [HttpPost("posts")]
        [SensitiveWordFilter("Content")]
        public async Task<ApiResponse<Guid>> CreatePost([FromBody] CreatePostRequest request)
        {
            var postId = await _forumService.CreatePostAsync(request);
            return ApiResponse<Guid>.Success(postId, "发布成功");
        }

        /// <summary>
        /// 获取帖子类型列表
        /// </summary>
        [HttpGet("post-types")]
        public async Task<ApiResponse<List<PostTypeDto>>> GetPostTypes()
        {
            var types = await _forumService.GetPostTypesAsync();
            return ApiResponse<List<PostTypeDto>>.Success(types);
        }


        /// <summary>
        /// 获取板块选择数据
        /// </summary>
        [HttpGet("section-selects")]
        public async Task<ApiResponse<List<SectionSelectDto>>> GetSectionSelects()
        {
            var sections = await _forumService.GetSectionSelectsAsync();
            return ApiResponse<List<SectionSelectDto>>.Success(sections);
        }


        /// <summary>
        /// 获取帖子列表
        /// </summary>
        [HttpGet("posts")]
        public async Task<ApiResponse<PagedList<PostListItemDto>>> GetPosts([FromQuery] PostQueryParams queryParams)
        {
            var posts = await _forumService.GetPostListAsync(queryParams);
            return ApiResponse<PagedList<PostListItemDto>>.Success(posts);
        }

        /// <summary>
        /// 获取帖子详情
        /// </summary>
        [HttpGet("posts/{id}")]
        public async Task<ApiResponse<PostDetailDto>> GetPost(Guid id)
        {
            var post = await _forumService.GetPostDetailAsync(id);
            return ApiResponse<PostDetailDto>.Success(post);
        }

        /// <summary>
        /// 创建评论
        /// </summary>
        [Authorize]
        [HttpPost("comments")]
        public async Task<ApiResponse<CommentDto>> CreateComment([FromBody] CreateCommentRequest request)
        {

            var comment = await _forumService.CreateCommentAsync(request);
            return ApiResponse<CommentDto>.Success(comment);
        }

        /// <summary>
        /// 删除评论
        /// </summary>
        [Authorize]
        [HttpDelete("comments/{id}")]
        public async Task<ApiResponse<bool>> DeleteComment(Guid id)
        {

            await _forumService.DeleteCommentAsync(id);
            return ApiResponse<bool>.Success(true, "删除成功");
        }

        /// <summary>
        /// 点赞/取消点赞帖子
        /// </summary>
        [Authorize]
        [HttpPost("posts/like")]
        public async Task<ApiResponse<bool>> LikePost([FromBody] PostLikeRequest request)
        {
            await _forumService.LikePostAsync(request);
            return ApiResponse<bool>.Success(true, request.IsLike ? "点赞成功" : "已取消点赞");
        }

        /// <summary>
        /// 检查是否已点赞
        /// </summary>
        [Authorize]
        [HttpGet("posts/{id}/has-liked")]
        public async Task<ApiResponse<bool>> HasLikedPost(Guid id)
        {
            var hasLiked = await _forumService.HasLikedPostAsync(id);
            return ApiResponse<bool>.Success(hasLiked);
        }

        /// <summary>
        /// 点赞/取消点赞评论
        /// </summary>
        [Authorize]
        [HttpPost("comments/like")]
        public async Task<ApiResponse<bool>> LikeComment([FromBody] CommentLikeRequest request)
        {
            await _forumService.LikeCommentAsync(request);
            return ApiResponse<bool>.Success(true, request.IsLike ? "点赞成功" : "已取消点赞");
        }

        /// <summary>
        /// 检查是否已点赞评论
        /// </summary>
        [Authorize]
        [HttpGet("comments/{id}/has-liked")]
        public async Task<ApiResponse<bool>> HasLikedComment(Guid id)
        {
            var hasLiked = await _forumService.HasLikedCommentAsync(id);
            return ApiResponse<bool>.Success(hasLiked);
        }

        /// <summary>
        /// 获取推荐板块
        /// </summary>
        [HttpGet("sections/recommended")]
        public async Task<ApiResponse<List<ForumSectionDto>>> GetRecommendedSections()
        {
            var sections = await _forumService.GetRecommendedSectionsAsync();
            return ApiResponse<List<ForumSectionDto>>.Success(sections);
        }
        [HttpGet("Getsections/{id}")]
        public async Task<ApiResponse<GetSectionRespon>> GetSectionAsync(Guid id)
        {
            var section = await _forumService.GetSectionAsync(id);
            return ApiResponse<GetSectionRespon>.Success(section);
        }

        /// <summary>
        /// 获取最新回复的帖子列表
        /// </summary>
        [HttpGet("posts/recent")]
        public async Task<ApiResponse<PagedList<RecentPostDto>>> GetRecentPosts(
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10)
        {
            var posts = await _forumService.GetRecentPostsAsync(pageIndex, pageSize);
            return ApiResponse<PagedList<RecentPostDto>>.Success(posts);
        }

        /// <summary>
        /// 获取热门主题帖子列表
        /// </summary>
        [HttpGet("posts/hot")]
        public async Task<ApiResponse<PagedList<RecentPostDto>>> GetHotPosts(
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10)
        {
            var posts = await _forumService.GetHotPostsAsync(pageIndex, pageSize);
            return ApiResponse<PagedList<RecentPostDto>>.Success(posts);
        }


        /// <summary>
        /// 获取论坛统计数据
        /// </summary>
        [HttpGet("stats")]
        public async Task<ApiResponse<ForumStatsDto>> GetForumStats()
        {
            var stats = await _forumService.GetForumStatsAsync();
            return ApiResponse<ForumStatsDto>.Success(stats);
        }

        /// <summary>
        /// 获取活跃用户列表
        /// </summary>
        [HttpGet("active-users")]
        public async Task<ApiResponse<List<ActiveUserDto>>> GetActiveUsers([FromQuery] int count = 5)
        {
            var users = await _forumService.GetActiveUsersAsync(count);
            return ApiResponse<List<ActiveUserDto>>.Success(users);
        }

        /// <summary>
        /// 获取论坛公告列表
        /// </summary>
        [HttpGet("announcements")]
        public async Task<ApiResponse<List<AnnouncementDto>>> GetAnnouncements([FromQuery] int count = 5)
        {
            var announcements = await _forumService.GetAnnouncementsAsync(count);
            return ApiResponse<List<AnnouncementDto>>.Success(announcements);
        }
    }
}
