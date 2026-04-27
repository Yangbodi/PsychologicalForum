using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using PsychologicalForumManager.Domain.Entities;
using PsychologicalForumManager.Domain.Exceptions;
using PsychologicalForumManager.Infrastructure.Config;
using PsychologicalForumManager.Infrastructure.Data;
using PsychologicalForumManager.Infrastructure.Interfaces;
using PsychologicalForumManager.Infrastructure.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;
        private readonly ILogger<EmailService> _logger;
        private readonly ApplicationDbContext _context;

        public EmailService(
            IOptions<EmailSettings> emailSettings,
            ILogger<EmailService> logger,
            ApplicationDbContext context
            )
        {
            _emailSettings = emailSettings.Value;
            _logger = logger;
            _context = context;
        }


        /// <summary>
        /// 重新发送邮件
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        /// <exception cref="BusinessException"></exception>
        public async Task<bool> ResendEmailAsync(string email, bool isResetPassword)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == email);
            if (user == null)
            {
                throw new BusinessException("邮箱不存在！");
            }

            // 为true表示发送激活邮件，为false表示发送重置密码邮件
            if (isResetPassword)
            {
                DateTime now = DateTime.Now;

                user.EmailConfirmationToken = now < user.EmailConfirmationTokenExpires ? user.EmailConfirmationToken : SecurityKeyGenerator.GenerateToken();
                user.EmailConfirmationTokenExpires = DateTime.UtcNow.AddHours(24);
                var emailBody = EmailBody.RegisterBody(user.UserName, user.EmailConfirmationToken);

                await SendEmailAsync(email, "【心理论坛】请验证您的邮箱", emailBody);
            }
            else
            {
                DateTime now = DateTime.Now;
                user.ResetPasswordToken = now < user.ResetPasswordTokenExpires ? user.ResetPasswordToken : SecurityKeyGenerator.GenerateToken();
                user.ResetPasswordTokenExpires = DateTime.UtcNow.AddHours(24);
                var emailBody = EmailBody.ResetPasswordBody(user.UserName, user.ResetPasswordToken);
                await SendEmailAsync(
               email,
               "【心理论坛】重置密码",
               emailBody);
            }
            return true;
        }


        /// <summary>
        /// 发送邮件
        /// </summary>
        /// <param name="to">收件人邮箱</param>
        /// <param name="subject">邮件主题</param>
        /// <param name="body">邮件内容（HTML格式）</param>
        public async Task SendEmailAsync(string to, string subject, string body)
        {
            try
            {
                // 1. 创建邮件消息
                var email = new MimeMessage();

                // 2. 设置发件人信息
                email.From.Add(new MailboxAddress(_emailSettings.FromName, _emailSettings.FromEmail));

                // 3. 设置收件人信息
                email.To.Add(MailboxAddress.Parse(to));

                // 4. 设置邮件主题
                email.Subject = subject;

                // 5. 设置邮件内容（HTML格式）
                var builder = new BodyBuilder { HtmlBody = body };
                email.Body = builder.ToMessageBody();

                // 6. 连接SMTP服务器
                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(
                    _emailSettings.SmtpServer,
                    _emailSettings.SmtpPort,
                    SecureSocketOptions.SslOnConnect  // QQ邮箱使用SSL而不是TLS
                );

                // 7. 登录SMTP服务器
                await smtp.AuthenticateAsync(
                    _emailSettings.SmtpUsername,
                    _emailSettings.SmtpPassword
                );

                // 8. 发送邮件
                await smtp.SendAsync(email);

                // 9. 断开连接
                await smtp.DisconnectAsync(true);

                _logger.LogInformation("Successfully sent email to {To}", to);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {To}", to);
                throw new BusinessException("发送邮件失败，请稍后重试");
            }
        }
    }
}
