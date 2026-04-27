using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Common
{
    public class FileUploadResult
    {
        /// <summary>
        /// 文件访问URL
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 原始文件名
        /// </summary>
        public string OriginalFileName { get; set; }
    }
}
