using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Domain.Entities
{
    /// <summary>
    /// 论坛板块
    /// </summary>
    public class ForumSection : BaseEntity
    {
        /// <summary>
        /// 板块名称
        /// </summary>
        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        /// <summary>
        /// 板块描述
        /// </summary>
        [StringLength(200)]
        public string Description { get; set; }

        /// <summary>
        /// 板块图标
        /// </summary>
        [StringLength(200)]
        public string? IconUrl { get; set; }

        /// <summary>
        /// 排序号（用于自定义显示顺序）
        /// </summary>
        public int SortOrder { get; set; }

        /// <summary>
        /// 父级板块ID
        /// </summary>
        public Guid? ParentId { get; set; }

        /// <summary>
        /// 父级板块
        /// </summary>
        public virtual ForumSection Parent { get; set; }

        /// <summary>
        /// 子板块集合
        /// </summary>
        public virtual ICollection<ForumSection> Children { get; set; }

        /// <summary>
        /// 该板块下的帖子
        /// </summary>
        public virtual ICollection<Post> Posts { get; set; }
    }
}
