using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Dtos.Video
{
    public class VideoDto
    {
        /// <summary>
        /// 视频ID
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 视频标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 视频描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 视频URL
        /// </summary>
        public string VideoUrl { get; set; }

        /// <summary>
        /// 视频封面图URL
        /// </summary>
        public string CoverUrl { get; set; }

        /// <summary>
        /// 上传者昵称
        /// </summary>
        public string UploaderNickName { get; set; }

        /// <summary>
        /// 播放次数
        /// </summary>
        public int PlayCount { get; set; }

        /// <summary>
        /// 上传时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
