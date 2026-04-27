namespace PsychologicalForumManager.Application.Models
{
    public class ApiResponse<T>
    {
        /// <summary>
        /// 状态码
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// 消息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 数据
        /// </summary>
        public T Data { get; set; }

        /// <summary>
        /// 错误详情
        /// </summary>
        public object Errors { get; set; }

        /// <summary>
        /// 成功
        /// </summary>
        public static ApiResponse<T> Success(T data, string message = "操作成功")
        {
            return new ApiResponse<T>
            {
                Code = 200,
                Message = message,
                Data = data
            };
        }

        /// <summary>
        /// 失败
        /// </summary>
        public static ApiResponse<T> Fail(string message, int code, object errors = null)
        {
            return new ApiResponse<T>
            {
                Code = code,
                Message = message,
                Data = default,
                Errors = errors
            };
        }
    }
}