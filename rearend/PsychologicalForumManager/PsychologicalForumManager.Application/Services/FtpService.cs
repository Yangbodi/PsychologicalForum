using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PsychologicalForumManager.Application.Interfaces;
using PsychologicalForumManager.Domain.Exceptions;
using PsychologicalForumManager.Infrastructure.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Services
{
    public class FtpService : IFtpService
    {
        private readonly FtpSettings _ftpSettings;
        private readonly ILogger<FtpService> _logger;

        public FtpService(
            IOptions<FtpSettings> ftpSettings,
            ILogger<FtpService> logger)
        {
            _ftpSettings = ftpSettings.Value;
            _logger = logger;
        }

        public async Task<string> UploadFileAsync(Stream fileStream, string fileName)
        {
            try
            {
                // 生成唯一文件名
                var uniqueFileName = $"{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid()}{Path.GetExtension(fileName)}";
                var monthFolder = DateTime.Now.ToString("yyyyMM");
                var uploadPath = $"{_ftpSettings.UploadPath}/{monthFolder}";

                // 确保目录存在（递归创建）
                await CreateDirectoryRecursiveAsync(uploadPath);

                var fullPath = $"{uploadPath}/{uniqueFileName}";
                var ftpUrl = $"{_ftpSettings.Server}{fullPath}";
                var resUrl = $"{_ftpSettings.WebHttp}{fullPath}";
                // 创建FTP请求
                var request = CreateFtpRequest(ftpUrl, WebRequestMethods.Ftp.UploadFile);

                try
                {
                    // 上传文件
                    using (var ftpStream = await request.GetRequestStreamAsync())
                    {
                        await fileStream.CopyToAsync(ftpStream);
                    }

                    // 验证文件是否上传成功
                    var verifyRequest = CreateFtpRequest(ftpUrl, WebRequestMethods.Ftp.GetFileSize);
                    using (var response = (FtpWebResponse)await verifyRequest.GetResponseAsync())
                    {
                        _logger.LogInformation($"File uploaded successfully: {ftpUrl}");
                    }

                    return resUrl;
                }
                catch (WebException ex)
                {
                    var response = ex.Response as FtpWebResponse;
                    _logger.LogError($"FTP Error: {response?.StatusDescription}, Status: {response?.StatusCode}");
                    throw new BusinessException($"上传文件失败: {response?.StatusDescription}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "上传文件失败");
                throw new BusinessException("上传文件失败，请稍后重试");
            }
        }

        public async Task DeleteFileAsync(string fileUrl)
        {
            try
            {
                if (string.IsNullOrEmpty(fileUrl))
                    return;

                var request = CreateFtpRequest(fileUrl, WebRequestMethods.Ftp.DeleteFile);
                using var response = (FtpWebResponse)await request.GetResponseAsync();
                _logger.LogInformation($"File deleted: {fileUrl}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "删除文件失败");
            }
        }

        private FtpWebRequest CreateFtpRequest(string url, string method)
        {
            var request = (FtpWebRequest)WebRequest.Create(url);
            request.Method = method;

            // 设置凭据（即使是匿名访问，有些FTP服务器也需要设置）
            if (!string.IsNullOrEmpty(_ftpSettings.Username))
            {
                request.Credentials = new NetworkCredential(_ftpSettings.Username, _ftpSettings.Password);
            }
            else
            {
                // 匿名访问
                request.Credentials = new NetworkCredential("anonymous", "anonymous@domain.com");
            }

            request.UsePassive = true;
            request.UseBinary = true;
            request.KeepAlive = false;
            request.EnableSsl = false; // 如果需要SSL，设置为true

            return request;
        }

        private async Task CreateDirectoryRecursiveAsync(string path)
        {
            string[] directories = path.Split('/');
            string currentPath = "";

            foreach (string dir in directories)
            {
                if (string.IsNullOrEmpty(dir))
                    continue;

                currentPath += "/" + dir;
                try
                {
                    var ftpUrl = $"{_ftpSettings.Server}{currentPath}";
                    var request = CreateFtpRequest(ftpUrl, WebRequestMethods.Ftp.MakeDirectory);

                    try
                    {
                        using var response = (FtpWebResponse)await request.GetResponseAsync();
                        _logger.LogInformation($"Directory created: {currentPath}");
                    }
                    catch (WebException ex)
                    {
                        var response = ex.Response as FtpWebResponse;
                        // 如果目录已存在（状态码550），继续处理
                        if (response?.StatusCode != FtpStatusCode.ActionNotTakenFileUnavailable)
                        {
                            throw;
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, $"Error creating directory {currentPath}, might already exist");
                }
            }
        }

        private async Task<bool> DirectoryExistsAsync(string path)
        {
            try
            {
                var ftpUrl = $"{_ftpSettings.Server}{path}";
                var request = CreateFtpRequest(ftpUrl, WebRequestMethods.Ftp.ListDirectory);
                using var response = (FtpWebResponse)await request.GetResponseAsync();
                return true;
            }
            catch (WebException)
            {
                return false;
            }
        }
    }
}
