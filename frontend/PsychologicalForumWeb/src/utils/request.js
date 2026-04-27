import axios from 'axios'
import { ElMessage } from 'element-plus'

const request = axios.create({
    baseURL: 'https://localhost:7269',
    // 禁用超时
    timeout: 0
})

// 请求拦截器
request.interceptors.request.use(
    config => {
        // 从 localStorage 获取 token
        const token = localStorage.getItem('token')
        if (token) {
            config.headers['Authorization'] = `Bearer ${token}`
        }
        // 只在没有设置 Content-Type 时设置默认值
        if (!config.headers['Content-Type']) {
            config.headers['Content-Type'] = 'application/json'
        }
        return config
    },
    error => {
        return Promise.reject(error)
    }
)

// 响应拦截器
request.interceptors.response.use(
    (response) => {
        const { code, message, data } = response.data

        // 成功
        if (code === 200) {
            return response.data
        }

        // 处理错误
        ElMessage.error(message || '操作失败')
        return Promise.reject(response.data)
    },
    (error) => {
        if (error.response) {
            // 服务器返回错误状态码
            const { code, Message } = error.response.data
            switch (code) {
                case 400:
                    ElMessage.error(Message || '请求参数错误')
                    break
                case 401:
                    ElMessage.error('未登录或登录过期')
                    // 清除过期的 token
                    localStorage.removeItem('token')
                    // 跳转到登录页
                    window.location.href = '/login'
                    break
                case 403:
                    ElMessage.error('没有操作权限')
                    break
                case 500:
                    ElMessage.error('服务器错误')
                    break
                default:
                    ElMessage.error(Message || '操作失败')
            }
        } else if (error.request) {
            // 请求发出但没有收到响应
            ElMessage.error('无法连接到服务器，请检查网络')
        } else {
            // 请求配置出错
            ElMessage.error('请求失败，请稍后重试')
        }
        return Promise.reject(error)
    }
)

export default request 