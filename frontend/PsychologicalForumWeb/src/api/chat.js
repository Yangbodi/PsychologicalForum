import request from '@/utils/request'

// 获取聊天室列表
export const getChatRooms = () => {
    return request.get('/api/chat/rooms')
}

// 获取聊天室历史消息
export const getChatRoomMessages = (roomId, params) => {
    return request.get(`/api/chat/rooms/${roomId}/messages`, {
        params: {
            pageIndex: params.pageIndex,
            pageSize: params.pageSize
        }
    })
} 