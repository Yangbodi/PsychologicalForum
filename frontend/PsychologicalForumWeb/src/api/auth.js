import request from '@/utils/request'

export const login = (data) => {
    return request.post('/api/Auth/login', data)
}

export const register = (data) => {
    return request.post('/api/Auth/register', data)
}

export const confirmEmail = (token) => {
    return request.get('/api/Auth/confirm-email', {
        params: {
            token: token
        }
    })
}

export const resendVerificationEmail = (email) => {
    return request.get('/api/Email', {
        params: {
            email: email,
            isResetPassword: true
        }
    })
}

export const forgotPassword = (email) => {
    return request.get('/api/Auth/forgot-password', {
        params: {
            email: email
        }
    })
}

// 获取用户统计信息
export const getUserStats = () => {
    return request.get('/api/Auth/stats')
}
// 重置密码
export const resetPassword = (data) => {
    return request.post('/api/Auth/reset-password', data)
}

// 获取用户信息
export const getUserInfo = () => {
    return request.get('/api/Auth/userinfo')
} 