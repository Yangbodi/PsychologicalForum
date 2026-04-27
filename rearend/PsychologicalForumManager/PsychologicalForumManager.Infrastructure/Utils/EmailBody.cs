using PsychologicalForumManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Infrastructure.Utils
{
    public static class EmailBody
    {
        private static string _registerBodyUrl = "http://localhost:5173/confirm-email?token=";
        private static string _resetPasswordBodyUrl = "http://localhost:5173/reset-password?token=";
        /// <summary>
        /// 注册主题内容
        /// </summary>
        /// <param name="UserName"></param>
        /// <param name="emailConfirmationToken"></param>
        /// <returns></returns>
        public static string RegisterBody(string UserName, string emailConfirmationToken)
        {
            // 发送验证邮件
            var confirmationLink = $"{_registerBodyUrl}{emailConfirmationToken}";
            var emailBody = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px;'>
                    <h2 style='color: #333; text-align: center;'>验证您的邮箱</h2>
                    <div style='background-color: #f8f9fa; padding: 20px; border-radius: 5px;'>
                        <p>亲爱的 {UserName}：</p>
                        <p>感谢您注册心理论坛！请点击下面的按钮验证您的邮箱地址：</p>
                        <div style='text-align: center; margin: 30px 0;'>
                            <a href='{confirmationLink}' 
                               style='background-color: #007bff; 
                                      color: white; 
                                      padding: 12px 25px; 
                                      text-decoration: none; 
                                      border-radius: 5px;
                                      display: inline-block;'>
                                验证邮箱
                            </a>
                        </div>
                        <p>或者复制以下链接到浏览器地址栏：</p>
                        <p style='background-color: #fff; padding: 10px; border-radius: 3px;'>
                            {confirmationLink}
                        </p>
                        <p>此链接将在24小时后过期。</p>
                        <p style='color: #666; font-size: 0.9em;'>
                            如果这不是您的操作，请忽略此邮件。<br>
                            这是一封自动发送的邮件，请勿回复。
                        </p>
                    </div>
                    <div style='text-align: center; margin-top: 20px; color: #666;'>
                        <p>心理论坛团队</p>
                    </div>
                </div>";
            return emailBody;
        }

        /// <summary>
        /// 重置密码主题内容
        /// </summary>
        /// <param name="UserName"></param>
        /// <param name="emailConfirmationToken"></param>
        /// <returns></returns>
        public static string ResetPasswordBody(string UserName, string emailConfirmationToken)
        {
            var resetLink = $"{_resetPasswordBodyUrl}{emailConfirmationToken}";
            var emailBody = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px;'>
                    <h2 style='color: #333; text-align: center;'>重置密码</h2>
                    <div style='background-color: #f8f9fa; padding: 20px; border-radius: 5px;'>
                        <p>亲爱的 {UserName}：</p>
                        <p>我们收到了您重置密码的请求。请点击下面的按钮重置您的密码：</p>
                        <div style='text-align: center; margin: 30px 0;'>
                            <a href='{resetLink}' 
                               style='background-color: #007bff; 
                                      color: white; 
                                      padding: 12px 25px; 
                                      text-decoration: none; 
                                      border-radius: 5px;
                                      display: inline-block;'>
                                重置密码
                            </a>
                        </div>
                        <p>或者复制以下链接到浏览器地址栏：</p>
                        <p style='background-color: #fff; padding: 10px; border-radius: 3px;'>
                            {resetLink}
                        </p>
                        <p>此链接将在24小时后过期。</p>
                        <p style='color: #666; font-size: 0.9em;'>
                            如果这不是您的操作，请忽略此邮件。<br>
                            这是一封自动发送的邮件，请勿回复。
                        </p>
                    </div>
                    <div style='text-align: center; margin-top: 20px; color: #666;'>
                        <p>心理论坛团队</p>
                    </div>
                </div>";
            return emailBody;
        }
    }
}
