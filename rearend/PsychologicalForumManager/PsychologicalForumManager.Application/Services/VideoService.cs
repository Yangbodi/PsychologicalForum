using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using PsychologicalForumManager.Application.Dtos.Video;
using PsychologicalForumManager.Application.Interfaces;
using PsychologicalForumManager.Application.Models;
using PsychologicalForumManager.Domain.Entities;
using PsychologicalForumManager.Domain.Exceptions;
using PsychologicalForumManager.Infrastructure.Data;
using PsychologicalForumManager.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Services
{
    public class VideoService : IVideoService
    {
        private readonly ApplicationDbContext _context;
        private readonly IFtpService _ftpService;
        private readonly ICurrentUserService _currentUserService;

        public VideoService(
            ApplicationDbContext context,
            IFtpService ftpService,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _ftpService = ftpService;
            _currentUserService = currentUserService;
        }

        public async Task<PagedList<VideoDto>> GetVideosAsync(int pageIndex = 1, int pageSize = 10)
        {
            var query = _context.Videos
                .Include(v => v.Uploader)
                .Where(v => !v.IsDeleted)
                .OrderByDescending(v => v.CreateTime);

            var totalCount = await query.CountAsync();

            var videos = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .Select(v => new VideoDto
                {
                    Id = v.Id,
                    Title = v.Title,
                    Description = v.Description,
                    VideoUrl = v.VideoUrl,
                    CoverUrl = v.CoverUrl,
                    UploaderNickName = v.Uploader.NickName,
                    PlayCount = v.PlayCount,
                    CreateTime = v.CreateTime
                })
                .ToListAsync();

            return new PagedList<VideoDto>(videos, totalCount, pageIndex, pageSize);
        }

        public async Task<VideoDto> GetVideoAsync(Guid id)
        {
            var video = await _context.Videos
                .Include(v => v.Uploader)
                .FirstOrDefaultAsync(v => v.Id == id && !v.IsDeleted);

            if (video == null)
                throw new BusinessException("视频不存在");

            return new VideoDto
            {
                Id = video.Id,
                Title = video.Title,
                Description = video.Description,
                VideoUrl = video.VideoUrl,
                CoverUrl = video.CoverUrl,
                UploaderNickName = video.Uploader.NickName,
                PlayCount = video.PlayCount,
                CreateTime = video.CreateTime
            };
        }

        public async Task<VideoDto> UploadVideoAsync(UploadVideoRequest request)
        {
            if (request.videoFile == null || request.videoFile.Length == 0)
                throw new BusinessException("请选择要上传的视频文件");

            // 验证视频文件类型
            var allowedVideoTypes = new[] { ".mp4", ".webm" };
            var videoExtension = Path.GetExtension(request.videoFile.FileName).ToLowerInvariant();
            if (!allowedVideoTypes.Contains(videoExtension))
                throw new BusinessException("只支持mp4、webm格式的视频");

            // 上传视频文件
            var videoFileName = $"videos/{Guid.NewGuid()}{videoExtension}";
            var videoUrl = await _ftpService.UploadFileAsync(request.videoFile.OpenReadStream(), videoFileName);

            // 上传封面图
            string coverUrl = null;
            if (request.coverFile != null && request.coverFile.Length > 0)
            {
                var allowedImageTypes = new[] { ".jpg", ".jpeg", ".png" };
                var imageExtension = Path.GetExtension(request.coverFile.FileName).ToLowerInvariant();
                if (!allowedImageTypes.Contains(imageExtension))
                    throw new BusinessException("封面图只支持jpg、jpeg、png格式");

                var coverFileName = $"videos/covers/{Guid.NewGuid()}{imageExtension}";
                coverUrl = await _ftpService.UploadFileAsync(request.coverFile.OpenReadStream(), coverFileName);
            }

            var video = new Video
            {
                Title = request.title.Trim(),
                Description = request.description?.Trim(),
                VideoUrl = videoUrl,
                CoverUrl = coverUrl,
                UploaderId = (Guid)_currentUserService.UserId,
                PlayCount = 0
            };

            _context.Videos.Add(video);
            await _context.SaveChangesAsync();

            return await GetVideoAsync(video.Id);
        }
        public async Task<VideoDto> CompleteVideoUploadAsync(
            string title,
            string description,
            string videoUrl,
            string coverUrl)
        {
            var video = new Video
            {
                Title = title.Trim(),
                Description = description?.Trim(),
                VideoUrl = videoUrl,
                CoverUrl = coverUrl,
                UploaderId = (Guid)_currentUserService.UserId,
                PlayCount = 0
            };

            _context.Videos.Add(video);
            await _context.SaveChangesAsync();

            return await GetVideoAsync(video.Id);
        }
        public async Task DeleteVideoAsync(Guid id)
        {
            var video = await _context.Videos.FindAsync(id);
            if (video == null)
                throw new BusinessException("视频不存在");

            var userId = _currentUserService.UserId;
            if (video.UploaderId != userId)
                throw new BusinessException("只能删除自己上传的视频");

            video.IsDeleted = true;
            await _context.SaveChangesAsync();
        }

        public async Task IncrementPlayCountAsync(Guid id)
        {
            var video = await _context.Videos.FindAsync(id);
            if (video == null)
                throw new BusinessException("视频不存在");

            video.PlayCount++;
            await _context.SaveChangesAsync();
        }


        public async Task<PagedList<VideoDto>> QueryVideosAsync(VideoQueryDto query)
        {
            var queryable = _context.Videos
                .Include(v => v.Uploader)
                .Where(v => !v.IsDeleted);

            // 关键词搜索
            if (!string.IsNullOrWhiteSpace(query.Keyword))
            {
                queryable = queryable.Where(v =>
                    v.Title.Contains(query.Keyword) ||
                    v.Description.Contains(query.Keyword));
            }

            // 排序
            queryable = query.SortBy switch
            {
                1 => queryable.OrderByDescending(v => v.PlayCount), // 最热
                _ => queryable.OrderByDescending(v => v.CreateTime) // 最新
            };

            var totalCount = await queryable.CountAsync();

            var videos = await queryable
                .Skip((query.PageIndex - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(v => new VideoDto
                {
                    Id = v.Id,
                    Title = v.Title,
                    Description = v.Description,
                    VideoUrl = v.VideoUrl,
                    CoverUrl = v.CoverUrl,
                    UploaderNickName = v.Uploader.NickName,
                    PlayCount = v.PlayCount,
                    CreateTime = v.CreateTime
                })
                .ToListAsync();

            return new PagedList<VideoDto>(videos, totalCount, query.PageIndex, query.PageSize);
        }
    }
}
