using Microsoft.AspNetCore.Http;
using PsychologicalForumManager.Application.Dtos.Video;
using PsychologicalForumManager.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Interfaces
{
    public interface IVideoService
    {
        /// <summary>
        /// 获取视频列表
        /// </summary>
        Task<PagedList<VideoDto>> GetVideosAsync(int pageIndex = 1, int pageSize = 10);

        /// <summary>
        /// 获取视频详情
        /// </summary>
        Task<VideoDto> GetVideoAsync(Guid id);

        /// <summary>
        /// 上传视频
        /// </summary>
        Task<VideoDto> UploadVideoAsync(UploadVideoRequest request);

        /// <summary>
        /// 删除视频
        /// </summary>
        Task DeleteVideoAsync(Guid id);

        /// <summary>
        /// 增加播放次数
        /// </summary>
        Task IncrementPlayCountAsync(Guid id);


        Task<VideoDto> CompleteVideoUploadAsync(
            string title,
            string description,
            string videoUrl,
            string coverUrl);

        /// <summary>
        /// 查询视频
        /// </summary>
        Task<PagedList<VideoDto>> QueryVideosAsync(VideoQueryDto query);
    }
}
