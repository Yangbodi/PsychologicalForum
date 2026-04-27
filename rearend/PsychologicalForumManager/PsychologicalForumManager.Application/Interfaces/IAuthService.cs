

using PsychologicalForumManager.Application.Dtos.Auth;
using PsychologicalForumManagerManager.Application.Dtos.Auth;

namespace PsychologicalForumManager.Application.Interfaces
{
    public interface IAuthService
    {
        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="request">登录请求</param>
        /// <returns>JWT令牌</returns>
        Task<string> LoginAsync(LoginRequest request);

        /// <summary>
        /// 用户注册
        /// </summary>
        /// <param name="request">注册请求</param>
        /// <returns>注册是否成功</returns>
        Task<bool> RegisterAsync(RegisterRequest request);

        /// <summary>
        /// 获取当前登录用户信息
        /// </summary>
        /// <returns>用户详细信息</returns>
        Task<UserInfoResponse> GetCurrentUserInfoAsync();

        /// <summary>
        /// 重置用户密码
        /// </summary>
        /// <param name="email">用户邮箱</param>
        /// <returns>重置密码邮件是否发送成功</returns>
        Task<bool> ResetPasswordAsync(string email);

        /// <summary>
        /// 验证用户邮箱
        /// </summary>
        /// <param name="token">邮箱验证令牌</param>
        /// <returns>验证是否成功</returns>
        Task<bool> ConfirmEmailAsync(string token);

        /// <summary>
        /// 执行重置密码
        /// </summary>
        /// <param name="request">重置密码请求</param>
        /// <returns>重置是否成功</returns>
        Task<bool> ExecuteResetPasswordAsync(ResetPasswordRequest request);

        Task DeleteUserAsync(Guid userId);


        /// <summary>

        /// 获取用户统计信息

        /// </summary>

        Task<UserStatsDto> GetUserStatsAsync();
    }
}