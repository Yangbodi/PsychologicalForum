using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Dtos.Video
{
    public class CompleteVideoUploadDto
    {
        /// <summary>
        /// 视频标题
        /// </summary>
        [Required]
        public string Title { get; set; }

        /// <summary>
        /// 视频描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 视频URL
        /// </summary>
        [Required]
        public string VideoUrl { get; set; }

        /// <summary>
        /// 封面图URL
        /// </summary>
        public string CoverUrl { get; set; }
    }
}
