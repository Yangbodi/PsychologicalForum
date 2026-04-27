using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Dtos.Auth
{
    public class UserInfoResponse
    {
        public Guid UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string AvatarUrl { get; set; }
        public string NickName { get; set; }
        public DateTime? LastLoginTime { get; set; }
        public bool IsOnline { get; set; }
    }
}
