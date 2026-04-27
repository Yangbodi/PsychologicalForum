using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PsychologicalForumManager.Application.Interfaces;
using PsychologicalForumManager.Application.Models;
using PsychologicalForumManager.Infrastructure.Interfaces;
using PsychologicalForumManager.Infrastructure.Services;

namespace PsychologicalForumManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors]
    public class EmailController : ControllerBase
    {
        private readonly Infrastructure.Interfaces.IEmailService _emailService;
        public EmailController(Infrastructure.Interfaces.IEmailService emailService)
        {
            _emailService = emailService;
        }

        /// <summary>
        /// 发送邮件
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<ApiResponse<bool>> ResendConfirmationEmail(string email, bool isResetPassword)
        {
            var result = await _emailService.ResendEmailAsync(
                 email, isResetPassword);
            return ApiResponse<bool>.Success(result, "邮箱已重新发送，请查收！");
        }
    }
}
