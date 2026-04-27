using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Domain.Constants
{
    public static class AvatarConstants
    {
        //private const string AvatarBaseUrl = "https://psychological-forum.oss-cn-guangzhou.aliyuncs.com/avatars/avatar{0}.png";
        private const string AvatarBaseUrl = "http://localhost:4399/avatar/avatar{0}.webp";

        public static string GetRandomAvatar()
        {
            int randomNumber = Random.Shared.Next(1, 11); // 生成1-10的随机数
            return string.Format(AvatarBaseUrl, randomNumber);
        }

        public static string GetDefaultAvatar()
        {
            return string.Format(AvatarBaseUrl, 1); // 默认使用第一个头像
        }
    }
}
