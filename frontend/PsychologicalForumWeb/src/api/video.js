import request from '@/utils/request'

// 获取视频列表
export const getVideoList = (params) => {
    return request.get('/api/Video', { params })
}

// 查询视频列表
export const queryVideos = (params) => {
    return request.get('/api/Video/query', { params })
}

// 增加播放次数
export const incrementPlayCount = (videoId) => {
    return request.post(`/api/Video/${videoId}/increment-play-count`)
}

// 完成视频上传
export const completeVideoUpload = (data) => {
    return request({
        url: '/api/Video/complete-upload',
        method: 'POST',
        data: data
    })
}
