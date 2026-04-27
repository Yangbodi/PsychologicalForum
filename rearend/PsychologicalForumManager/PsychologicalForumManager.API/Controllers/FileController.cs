using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using PsychologicalForumManager.Application.Common;
using PsychologicalForumManager.Application.Interfaces;
using PsychologicalForumManager.Application.Models;
using PsychologicalForumManager.Domain.Exceptions;
using PsychologicalForumManager.Infrastructure.Config;

namespace PsychologicalForumManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors]
    public class FileController : ControllerBase
    {
        private readonly IFtpService _ftpService;
        private readonly FtpSettings _ftpSettings;

        public FileController(
            IFtpService ftpService,
            IOptions<FtpSettings> ftpSettings)
        {
            _ftpService = ftpService;
            _ftpSettings = ftpSettings.Value;
        }

        /// <summary>
        /// 上传文件
        /// </summary>
        [HttpPost("upload")]
        [Authorize]
        public async Task<ApiResponse<FileUploadResult>> UploadFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new BusinessException("请选择文件");

            // 检查文件大小
            if (file.Length > _ftpSettings.MaxFileSizeInMB * 1024 * 1024)
                throw new BusinessException($"文件大小不能超过{_ftpSettings.MaxFileSizeInMB}MB");

            // 检查文件类型
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var allowedExtensions = _ftpSettings.AllowedFileExtensions.Split(',');
            if (!allowedExtensions.Contains(extension))
                throw new BusinessException("不支持的文件类型");

            using var stream = file.OpenReadStream();
            var fileUrl = await _ftpService.UploadFileAsync(stream, file.FileName);

            return ApiResponse<FileUploadResult>.Success(new FileUploadResult
            {
                Url = fileUrl,
                OriginalFileName = file.FileName
            });
        }
    }
}
