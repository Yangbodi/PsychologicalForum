import request from '@/utils/request'

// 获取所有板块数据
export const getForumSections = () => {
    return request.get('/api/Forum/sections')
}

// 根据板块名称获取板块数据
export const getForumSectionByName = (name) => {
    return request.get(`/api/Forum/sections/${encodeURIComponent(name)}`)
}

// 获取板块选择数据（用于发帖选择）
export const getSectionSelects = () => {
    return request.get('/api/Forum/section-selects')
}

// 获取帖子类型
export const getPostTypes = () => {
    return request.get('/api/Forum/post-types')
}

// 发布帖子
export const createPost = (data) => {
    return request.post('/api/Forum/posts', data)
}

// 获取帖子列表
export const getPosts = (params) => {
    return request.get('/api/Forum/posts', {
        params: {
            SectionId: params.sectionId,
            Keyword: params.keyword,
            SortBy: params.sortBy,
            PageIndex: params.pageIndex,
            PageSize: params.pageSize
        }
    })
}

// 获取帖子详情
export const getPostDetail = (id) => {
    return request.get(`/api/Forum/posts/${id}`)
}

// 检查是否已点赞
export const checkHasLiked = (postId) => {
    return request.get(`/api/Forum/posts/${postId}/has-liked`)
}

// 点赞/取消点赞
export const toggleLike = (postId, isLike) => {
    return request.post('/api/Forum/posts/like', {
        postId,
        isLike
    })
}

// 创建评论
export const createComment = (data) => {
    return request.post('/api/Forum/comments', {
        postId: data.postId,
        content: data.content,
        parentId: data.parentId,
        replyToUserId: data.replyToUserId
    })
}

// 获取推荐板块
export const getRecommendedSections = () => {
    return request.get('/api/Forum/sections/recommended')
}

// 获取最新回复
export const getRecentPosts = (params) => {
    return request.get('/api/Forum/posts/recent', {
        params: {
            pageIndex: params.pageIndex,
            pageSize: params.pageSize
        }
    })
}

// 获取热门主题
export const getHotPosts = (params) => {
    return request.get('/api/Forum/posts/hot', {
        params: {
            pageIndex: params.pageIndex,
            pageSize: params.pageSize
        }
    })
}

// 获取论坛统计数据
export const getForumStats = () => {
    return request.get('/api/Forum/stats')
}

// 获取活跃用户
export const getActiveUsers = (count = 5) => {
    return request.get('/api/Forum/active-users', {
        params: { count }
    })
}

// 获取论坛公告
export const getAnnouncements = (count = 5) => {
    return request.get('/api/Forum/announcements', {
        params: { count }
    })
}

// 获取版块详情
export const getSectionDetail = (sectionId) => {
    return request.get(`/api/Forum/Getsections/${sectionId}`)
} 