using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Dtos.Forum
{
    /// <summary>
    /// 论坛板块DTO
    /// </summary>
    public class ForumSectionDto
    {
        /// <summary>
        /// 板块ID
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 板块名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 板块描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 板块图标
        /// </summary>
        public string IconUrl { get; set; }

        /// <summary>
        /// 排序号
        /// </summary>
        public int SortOrder { get; set; }

        /// <summary>
        /// 父级板块ID
        /// </summary>
        public Guid? ParentId { get; set; }

        /// <summary>
        /// 子板块列表
        /// </summary>
        public List<ForumSectionDto> Children { get; set; }

        /// <summary>
        /// 帖子数量
        /// </summary>
        public int PostCount { get; set; }

        /// <summary>
        /// 今日帖子数量
        /// </summary>
        public int TodayPostCount { get; set; }
    }
}
