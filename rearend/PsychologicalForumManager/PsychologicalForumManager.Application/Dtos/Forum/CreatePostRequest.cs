using PsychologicalForumManager.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Dtos.Forum
{
    /// <summary>
    /// 发帖请求
    /// </summary>
    public class CreatePostRequest
    {
        /// <summary>
        /// 标题
        /// </summary>
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Title { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        [Required]
        public string Content { get; set; }

        /// <summary>
        /// 所属板块ID
        /// </summary>
        [Required]
        public Guid SectionId { get; set; }

        /// <summary>
        /// 帖子类型
        /// </summary>
        [Required]
        public PostType Type { get; set; }

        /// <summary>
        /// 是否匿名发布
        /// </summary>
        public bool IsAnonymous { get; set; }

        /// <summary>
        /// 标签（用逗号分隔）
        /// 例如："压力,学习,考试"
        /// </summary>
        [StringLength(200)]
        public string Tags { get; set; }
    }
}
