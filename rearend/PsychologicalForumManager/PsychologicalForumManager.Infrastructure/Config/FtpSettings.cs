using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Infrastructure.Config
{
    public class FtpSettings
    {
        public string Server { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string UploadPath { get; set; }
        public string AllowedFileExtensions { get; set; }
        public int MaxFileSizeInMB { get; set; }
        public string WebHttp { get; set; }
    }
}
