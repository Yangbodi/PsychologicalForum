using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Dtos.Video
{
    public class UploadVideoRequest
    {
        public string title { get; set; }
        public string description { get; set; }
        public IFormFile videoFile { get; set; }
        public IFormFile coverFile { get; set; }
    }
}
