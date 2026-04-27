using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PsychologicalForumManager.Application.Dtos.Video;
using PsychologicalForumManager.Application.Interfaces;
using PsychologicalForumManager.Application.Models;
using PsychologicalForumManager.Application.Services;

namespace PsychologicalForumManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors]
    public class VideoController : ControllerBase
    {
        private readonly IVideoService _videoService;
        private readonly IFtpService _ftpService;

        public VideoController(IVideoService videoService, IFtpService ftpService)
        {
            _videoService = videoService;
            _ftpService = ftpService;
        }

        /// <summary>
        /// 获取视频列表
        /// </summary>
        [HttpGet]
        public async Task<ApiResponse<PagedList<VideoDto>>> GetVideos(
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10)
        {
            var videos = await _videoService.GetVideosAsync(pageIndex, pageSize);
            return ApiResponse<PagedList<VideoDto>>.Success(videos);
        }

        /// <summary>
        /// 获取视频详情
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ApiResponse<VideoDto>> GetVideo(Guid id)
        {
            var video = await _videoService.GetVideoAsync(id);
            return ApiResponse<VideoDto>.Success(video);
        }

        /// <summary>
        /// 上传视频
        /// </summary>
        [HttpPost]
        public async Task<ApiResponse<VideoDto>> UploadVideo(
           [FromForm] UploadVideoRequest request)
        {
            var video = await _videoService.UploadVideoAsync(request);
            return ApiResponse<VideoDto>.Success(video);
        }
        /// <summary>
        /// 分片上传
        /// </summary>
        [HttpPost("chunk-upload")]
        public async Task<ApiResponse<string>> UploadChunk(
            [FromForm] IFormFile chunk,
            [FromForm] string fileId,
            [FromForm] int chunkNumber,
            [FromForm] int totalChunks,
            [FromForm] int chunkSize,
            [FromForm] long totalSize,
            [FromForm] string fileName)
        {
            var tempDir = Path.Combine(Path.GetTempPath(), "video_chunks", fileId);
            Directory.CreateDirectory(tempDir);

            // 保存分片
            var chunkPath = Path.Combine(tempDir, $"chunk_{chunkNumber}");
            using (var stream = new FileStream(chunkPath, FileMode.Create))
            {
                await chunk.CopyToAsync(stream);
            }

            // 检查是否所有分片都已上传
            var uploadedChunks = Directory.GetFiles(tempDir).Length;
            if (uploadedChunks == totalChunks)
            {
                string videoUrl = null;
                var mergedFilePath = Path.Combine(Path.GetTempPath(), $"{fileId}{Path.GetExtension(fileName)}");

                try
                {
                    // 合并所有分片
                    await MergeChunksAsync(tempDir, mergedFilePath, totalChunks);

                    // 上传到FTP服务器
                    using (var fileStream = new FileStream(mergedFilePath, FileMode.Open, FileAccess.Read, FileShare.None))
                    {
                        var videoFileName = $"videos/{fileId}{Path.GetExtension(fileName)}";
                        videoUrl = await _ftpService.UploadFileAsync(fileStream, videoFileName);
                    }

                    return ApiResponse<string>.Success(videoUrl);
                }
                finally
                {
                    // 确保在finally块中清理文件
                    try
                    {
                        if (Directory.Exists(tempDir))
                        {
                            // 等待一小段时间确保所有文件流都已关闭
                            await Task.Delay(100);
                            Directory.Delete(tempDir, true);
                        }

                        if (System.IO.File.Exists(mergedFilePath))
                        {
                            System.IO.File.Delete(mergedFilePath);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("清理临时文件失败");
                        // 记录清理错误但不影响上传结果
                        //_logger.LogError(ex, "清理临时文件失败");
                    }
                }
            }

            return ApiResponse<string>.Success("分片上传成功");
        }

        private async Task MergeChunksAsync(string chunksDir, string targetPath, int totalChunks)
        {
            using (var targetStream = new FileStream(targetPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                for (int i = 1; i <= totalChunks; i++)
                {
                    var chunkPath = Path.Combine(chunksDir, $"chunk_{i}");
                    using (var sourceStream = new FileStream(chunkPath, FileMode.Open, FileAccess.Read, FileShare.None))
                    {
                        await sourceStream.CopyToAsync(targetStream);
                        await sourceStream.FlushAsync();
                    }
                }
                await targetStream.FlushAsync();
            }
        }

        /// <summary>
        /// 完成视频上传
        /// </summary>
        [HttpPost("complete-upload")]
        public async Task<ApiResponse<VideoDto>> CompleteVideoUpload(CompleteVideoUploadDto dto)
        {
            var video = await _videoService.CompleteVideoUploadAsync(
                dto.Title,
                dto.Description,
                dto.VideoUrl,
                dto.CoverUrl
            );
            return ApiResponse<VideoDto>.Success(video);
        }
        /// <summary>
        /// 查询视频
        /// </summary>
        [HttpGet("query")]
        public async Task<ApiResponse<PagedList<VideoDto>>> QueryVideos([FromQuery] VideoQueryDto query)
        {
            var videos = await _videoService.QueryVideosAsync(query);
            return ApiResponse<PagedList<VideoDto>>.Success(videos);
        }
        ///// <summary>
        ///// 删除视频
        ///// </summary>
        //[HttpDelete("{id}")]
        //public async Task<ApiResponse<string>> DeleteVideo(Guid id)
        //{
        //    await _videoService.DeleteVideoAsync(id);
        //    return ApiResponse<string>.Success("删除成功");
        //}

        /// <summary>
        /// 增加播放次数
        /// </summary>
        [HttpPost("{id}/increment-play-count")]
        public async Task<ApiResponse<string>> IncrementPlayCount(Guid id)
        {
            await _videoService.IncrementPlayCountAsync(id);
            return ApiResponse<string>.Success("操作成功");
        }
    }
}
