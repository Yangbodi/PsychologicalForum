using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Domain.Entities
{
    /// <summary>
    /// 错误日志实体
    /// </summary>
    public class ErrorLog : BaseEntity
    {
        /// <summary>
        /// 错误消息
        /// </summary>
        public string? Message { get; set; }

        /// <summary>
        /// 堆栈跟踪
        /// </summary>
        public string? StackTrace { get; set; }

        /// <summary>
        /// 错误来源
        /// </summary>
        public string? Source { get; set; }

        /// <summary>
        /// 异常类型
        /// </summary>
        public string? ExceptionType { get; set; }

        /// <summary>
        /// 请求路径
        /// </summary>
        public string? RequestPath { get; set; }

        /// <summary>
        /// 请求方法（GET、POST等）
        /// </summary>
        public string? RequestMethod { get; set; }

        /// <summary>
        /// 用户代理（浏览器信息）
        /// </summary>
        public string? UserAgent { get; set; }

        /// <summary>
        /// 用户IP地址
        /// </summary>
        public string? UserIp { get; set; }

        /// <summary>
        /// 关联的用户ID
        /// </summary>
        public string? UserId { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
