using PsychologicalForumManager.Domain.Enums;

namespace PsychologicalForumManager.Domain.Entities
{
    public class SystemLog : BaseEntity
    {
        /// <summary>
        /// 日志级别
        /// </summary>
        public LogLevel Level { get; set; }

        /// <summary>
        /// 日志类别
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// 日志内容
        /// </summary>
        public string? Message { get; set; }

        /// <summary>
        /// 异常信息
        /// </summary>
        public string? Exception { get; set; }

        /// <summary>
        /// 请求路径
        /// </summary>
        public string? RequestPath { get; set; }

        /// <summary>
        /// 请求方法
        /// </summary>
        public string? RequestMethod { get; set; }

        /// <summary>
        /// 请求参数
        /// </summary>
        public string? RequestParams { get; set; }

        /// <summary>
        /// IP地址
        /// </summary>
        public string? IpAddress { get; set; }

        /// <summary>
        /// 浏览器信息
        /// </summary>
        public string? UserAgent { get; set; }

        /// <summary>
        /// 操作用户ID
        /// </summary>
        public Guid? UserId { get; set; }
    }
}