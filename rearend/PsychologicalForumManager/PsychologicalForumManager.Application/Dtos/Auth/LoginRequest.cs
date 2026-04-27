namespace PsychologicalForumManagerManager.Application.Dtos.Auth
{
    public class LoginRequest
    {
        /// <summary>
        /// 用户名或邮箱
        /// </summary>
        public string Account { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string Password { get; set; }
    }
}