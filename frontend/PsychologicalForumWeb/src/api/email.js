import request from '@/utils/request'

// 重新发送验证邮件
export const resendVerificationEmail = (email) => {
    return request.get('/api/Email', {
        params: {
            email,
            isResetPassword: true
        }
    })
}

// 重新发送重置密码邮件
export const resendResetPasswordEmail = (email) => {
    return request.get('/api/Email', {
        params: {
            email,
            isResetPassword: false
        }
    })
} 