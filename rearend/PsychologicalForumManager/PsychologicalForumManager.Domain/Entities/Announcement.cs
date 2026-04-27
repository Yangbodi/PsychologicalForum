using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Domain.Entities
{
    /// <summary>
    /// 论坛公告
    /// </summary>
    public class Announcement : BaseEntity
    {
        /// <summary>
        /// 标题
        /// </summary>
        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        [Required]
        public string Content { get; set; }

        /// <summary>
        /// 排序号（值越小越靠前）
        /// </summary>
        public int SortOrder { get; set; }

        /// <summary>
        /// 是否置顶
        /// </summary>
        public bool IsTop { get; set; }

        /// <summary>
        /// 发布者ID
        /// </summary>
        public Guid PublisherId { get; set; }

        /// <summary>
        /// 发布者
        /// </summary>
        public User Publisher { get; set; }
    }
}
