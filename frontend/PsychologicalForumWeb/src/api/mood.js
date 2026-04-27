import request from '@/utils/request'

// 记录心情
export const recordMood = (data) => {
    return request.post('/api/Mood', data)
}

// 获取历史记录
export const getMoodHistory = (params) => {
    return request.get('/api/Mood/history', {
        params: {
            pageIndex: params.pageIndex,
            pageSize: params.pageSize
        }
    })
}

// 获取心情图表数据
export const getMoodChart = (days) => {
    return request.get('/api/Mood/chart', {
        params: { days }
    })
}

// 获取心情图表数据
export const updateTodayMood = (data) => {
    return request.put('/api/Mood/today', data)
}


