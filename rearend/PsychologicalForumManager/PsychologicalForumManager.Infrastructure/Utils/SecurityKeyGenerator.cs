using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Infrastructure.Utils
{
    /// <summary>
    /// 安全密钥生成器
    /// </summary>
    public static class SecurityKeyGenerator
    {
        /// <summary>
        /// 生成密码学安全的随机密钥
        /// </summary>
        /// <param name="keyLength">密钥长度（字节数），默认64字节(512位)</param>
        /// <returns>Base64编码的密钥字符串</returns>
        public static string GenerateSecureKey(int keyLength = 64)
        {
            // 使用加密安全的随机数生成器
            using var rng = new RNGCryptoServiceProvider();
            var randomBytes = new byte[keyLength];

            // 生成随机字节
            rng.GetBytes(randomBytes);

            // 将随机字节转换为Base64字符串
            return Convert.ToBase64String(randomBytes);
        }

        /// <summary>
        /// 生成随机令牌
        /// 用于生成邮箱验证和密码重置的令牌
        /// </summary>
        /// <returns>生成的令牌字符串</returns>
        public static string GenerateToken()
        {
            // 使用GUID生成随机令牌，并替换URL不安全的字符
            return Convert.ToBase64String(Guid.NewGuid().ToByteArray())
                .Replace("/", "_")  // 替换斜杠
                .Replace("+", "-")  // 替换加号
                .Replace("=", "");  // 移除等号
        }
    }
}
