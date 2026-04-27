namespace PsychologicalForumManager.Domain.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string message = null)
            : base(message ?? "请求的资源不存在")
        {
        }
    }
}