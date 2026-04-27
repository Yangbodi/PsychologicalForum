

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using PsychologicalForumManager.Application.Dtos.Auth;
using PsychologicalForumManager.Application.Interfaces;
using PsychologicalForumManager.Application.Models;
using PsychologicalForumManagerManager.Application.Dtos.Auth;

namespace PsychologicalForumManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }


        // 删除用户
        [HttpDelete("delete-user")]
        public async Task<ApiResponse<bool>> DeleteUser(Guid UserId)
        {
            await _authService.DeleteUserAsync(UserId);
            return ApiResponse<bool>.Success(true, "用户删除成功");
        }

        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="request">登录请求</param>
        /// <returns>包含JWT令牌的响应</returns>
        [HttpPost("login")]
        public async Task<ApiResponse<string>> Login(LoginRequest request)
        {
            var token = await _authService.LoginAsync(request);
            return ApiResponse<string>.Success(token, "登录成功");
        }

        /// <summary>
        /// 用户注册
        /// </summary>
        /// <param name="request">注册请求</param>
        /// <returns>注册结果</returns>
        [HttpPost("register")]
        public async Task<ApiResponse<bool>> Register(RegisterRequest request)
        {
            var result = await _authService.RegisterAsync(request);
            return ApiResponse<bool>.Success(result, $"我们已将激活码发至您的邮箱{request.Email},请尽快在24小时内完成激活！");
        }

        /// <summary>
        /// 获取当前登录用户信息
        /// </summary>
        /// <returns>用户详细信息</returns>
        [HttpGet("userinfo")]
        [Authorize]
        public async Task<ApiResponse<UserInfoResponse>> GetUserInfo()
        {
            var userInfo = await _authService.GetCurrentUserInfoAsync();
            return ApiResponse<UserInfoResponse>.Success(userInfo);
        }

        /// <summary>
        /// 发送重置密码邮件
        /// </summary>
        /// <param name="email">用户邮箱</param>
        /// <returns>发送结果</returns>
        [HttpGet("forgot-password")]
        public async Task<ApiResponse<bool>> ForgotPassword(string email)
        {
            var result = await _authService.ResetPasswordAsync(email);
            return ApiResponse<bool>.Success(result, "重置密码邮件已发送，请查收");
        }

        /// <summary>
        /// 验证用户邮箱
        /// </summary>
        /// <param name="token">邮箱验证令牌</param>
        /// <returns>验证结果</returns>
        [HttpGet("confirm-email")]
        public async Task<ApiResponse<bool>> ConfirmEmail(string token)
        {
            var result = await _authService.ConfirmEmailAsync(token);
            return ApiResponse<bool>.Success(result, "邮箱验证成功");
        }


        /// <summary>
        /// 执行重置密码
        /// </summary>
        /// <param name="request">重置密码请求</param>
        /// <returns>重置结果</returns>
        [HttpPost("reset-password")]
        public async Task<ApiResponse<bool>> ResetPassword(ResetPasswordRequest request)
        {
            var result = await _authService.ExecuteResetPasswordAsync(request);
            return ApiResponse<bool>.Success(result, "密码重置成功");
        }


        /// <summary>
        /// 获取当前用户统计信息
        /// </summary>
        [HttpGet("stats")]
        [Authorize]
        public async Task<ApiResponse<UserStatsDto>> GetCurrentUserStats()
        {
            var stats = await _authService.GetUserStatsAsync();
            return ApiResponse<UserStatsDto>.Success(stats);
        }
    }
}
