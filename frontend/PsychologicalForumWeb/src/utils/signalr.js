import * as signalR from '@microsoft/signalr'

class ChatService {
    constructor() {
        this.connection = null
        this.connected = false
    }

    // 初始化连接
    async init() {
        this.connection = new signalR.HubConnectionBuilder()
            .withUrl("https://localhost:7269/chatHub", {
                accessTokenFactory: () => {
                    const token = localStorage.getItem('token');
                    console.log('提供token:', token);
                    return token;
                },
                transport: signalR.HttpTransportType.WebSockets,  // 指定传输方式
                skipNegotiation: true  // 跳过协商
            })
            .withAutomaticReconnect()
            .build()

        // 连接断开处理
        this.connection.onclose(async () => {
            this.connected = false
            console.log('连接已断开，尝试重新连接...')
            try {
                await this.start()
            } catch (err) {
                console.error('重新连接失败:', err)
            }
        })

        await this.start()
    }

    // 启动连接
    async start() {
        try {
            await this.connection.start()
            this.connected = true
            console.log('SignalR 连接成功')
        } catch (err) {
            console.error('SignalR 连接失败:', err)
            setTimeout(() => this.start(), 5000)
        }
    }

    // 加入聊天室
    async joinRoom(roomId) {
        if (!this.connected) await this.start()
        await this.connection.invoke("JoinRoom", roomId)
    }

    // 离开聊天室
    async leaveRoom(roomId) {
        if (this.connected) {
            await this.connection.invoke("LeaveRoom", roomId)
        }
    }

    // 发送消息
    async sendMessage(roomId, content, messageType = 'text') {
        if (!this.connected) await this.start()
        await this.connection.invoke("SendMessage", roomId, content, messageType)
    }

    // 注册事件监听
    onUserJoined(callback) {
        this.connection.on("UserJoined", callback)
    }

    onUserLeft(callback) {
        this.connection.on("UserLeft", callback)
    }

    onReceiveMessage(callback) {
        this.connection.on("ReceiveMessage", callback)
    }

    // 移除事件监听
    offUserJoined() {
        this.connection.off("UserJoined")
    }

    offUserLeft() {
        this.connection.off("UserLeft")
    }

    offReceiveMessage() {
        this.connection.off("ReceiveMessage")
    }

    // 断开连接
    async disconnect() {
        if (this.connection) {
            await this.connection.stop()
            this.connected = false
        }
    }
}

export const chatService = new ChatService() 