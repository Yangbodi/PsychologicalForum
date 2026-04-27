using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Interfaces
{
    public interface IFtpService
    {
        /// <summary>
        /// 上传文件
        /// </summary>
        /// <param name="fileStream">文件流</param>
        /// <param name="fileName">文件名</param>
        /// <returns>文件访问URL</returns>
        Task<string> UploadFileAsync(Stream fileStream, string fileName);

        /// <summary>
        /// 删除文件
        /// </summary>
        /// <param name="fileUrl">文件URL</param>
        Task DeleteFileAsync(string fileUrl);
    }
}
