using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Dtos.Forum
{
    /// <summary>
    /// 帖子查询参数
    /// </summary>
    public class PostQueryParams
    {
        /// <summary>
        /// 板块ID
        /// </summary>
        public Guid? SectionId { get; set; }

        /// <summary>
        /// 标题关键词
        /// </summary>
        public string? Keyword { get; set; }

        /// <summary>
        /// 排序方式
        /// </summary>
        public PostSortBy SortBy { get; set; } = PostSortBy.CreateTime;

        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; } = 10;
    }

    public enum PostSortBy
    {
        CreateTime = 0,  // 最新发布
        CommentCount = 1,  // 最多评论
        ViewCount = 2,  // 最多浏览
    }
}
