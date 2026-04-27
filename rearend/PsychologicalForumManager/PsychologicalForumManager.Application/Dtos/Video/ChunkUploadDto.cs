using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Dtos.Video
{
    public class ChunkUploadDto
    {
        /// <summary>
        /// 文件唯一标识
        /// </summary>
        public string FileId { get; set; }

        /// <summary>
        /// 分片序号
        /// </summary>
        public int ChunkNumber { get; set; }

        /// <summary>
        /// 分片总数
        /// </summary>
        public int TotalChunks { get; set; }

        /// <summary>
        /// 分片大小
        /// </summary>
        public int ChunkSize { get; set; }

        /// <summary>
        /// 文件总大小
        /// </summary>
        public long TotalSize { get; set; }

        /// <summary>
        /// 文件名
        /// </summary>
        public string FileName { get; set; }
    }
}
