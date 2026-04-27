using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Dtos.Video
{
    public class VideoQueryDto
    {
        /// <summary>
        /// 搜索关键词(标题)
        /// </summary>
        public string? Keyword { get; set; }


        /// <summary>
        /// 排序方式（0:最新, 1:最热）
        /// </summary>
        public int SortBy { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; } = 10;
    }
}
