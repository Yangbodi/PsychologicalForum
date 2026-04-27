using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Domain.Entities
{
    /// <summary>
    /// 视频资源
    /// </summary>
    public class Video : BaseEntity
    {
        /// <summary>
        /// 视频标题
        /// </summary>
        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        /// <summary>
        /// 视频描述
        /// </summary>
        [StringLength(500)]
        public string Description { get; set; }

        /// <summary>
        /// 视频URL
        /// </summary>
        [Required]
        public string VideoUrl { get; set; }

        /// <summary>
        /// 视频封面图URL
        /// </summary>
        public string CoverUrl { get; set; }

        /// <summary>
        /// 上传者ID
        /// </summary>
        public Guid UploaderId { get; set; }

        /// <summary>
        /// 上传者
        /// </summary>
        public virtual User Uploader { get; set; }

        /// <summary>
        /// 播放次数
        /// </summary>
        public int PlayCount { get; set; }
    }
}
