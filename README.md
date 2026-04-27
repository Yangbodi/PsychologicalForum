<div align="center">

# 🍃 论坛社区系统

基于 **.NET 8 + Vue3** 的前后端分离论坛，包含实时聊天室、心情记录、资源分享等模块。

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Vue](https://img.shields.io/badge/Vue-3.x-4FC08D?logo=vue.js)](https://vuejs.org/)
[![EF Core](https://img.shields.io/badge/ORM-EF_Core-9b4993)](https://learn.microsoft.com/ef/)
[![SignalR](https://img.shields.io/badge/Realtime-SignalR-5C2D91)](https://dotnet.microsoft.com/apps/aspnet/signalr)
[![Vite](https://img.shields.io/badge/Build-Vite-646CFF?logo=vite)](https://vitejs.dev/)
[![License](https://img.shields.io/badge/license-MIT-green)](./LICENSE)

[功能一览](#-功能模块) •
[技术栈](#-技术栈) •
[快速开始](#-快速开始) •
[项目结构](#-项目结构) •
[截图预览](#-截图预览)

</div>

---

## 📌 项目简介

一个全栈 Web 论坛社区，集成了用户邮箱验证、帖子发布与敏感词过滤、**SignalR 实时群聊**、个人心情日记、视频资源分享等功能。
后端采用 **ASP.NET Core 8 + EF Core (Code First)**，前端使用 **Vue 3 + Vite**，项目结构清晰，适合二次开发与学习参考。

---

## ✨ 功能模块

### 👤 用户模块

- 用户注册、登录、忘记密码
- 基于邮箱的验证码验证（注册 / 找回密码）
- JWT 身份认证与角色管理

### 📝 论坛板块

- 板块列表、发帖 （富文本编辑器）/ 编辑 / 删除帖子
- 帖子详情页、评论、点赞、取消赞
- **敏感词自动过滤**（输入时实时拦截 & 存储时过滤）
- 帖子搜索与分页

### 💬 实时聊天室

- 基于 **SignalR** 的多房间群聊
- 实时显示当前房间在线人数
- 用户进入 / 离开房间的全员广播提示
- 支持发送 **表情包** 和 **图片**
- 聊天消息敏感词过滤

### 📔 心情记录

- 个人心情的增删改查（CRUD）
- 按日期查看历史心情
- 简单的卡片展示，记录每天的点滴

### 🎬 资源模块

- 管理员上传视频（普通用户无上传入口）
- 前端 **大文件分片上传**，后端合并后上传至 **FTP 服务器**
- 资源列表页支持视频在线播放
- 管理员身份通过数据库 `Role` 字段手动指定（无注册入口）

---

## 部分页面截图

1 页面首页：

![1777282581554](image/README/1777282581554.png)

2 板块页面：

![1777282625341](image/README/1777282625341.png)

3 板块详情

![1777282641906](image/README/1777282641906.png)

4 帖子详情

![1777282690796](image/README/1777282690796.png)

5 发帖

![1777282789970](image/README/1777282789970.png)

6 视频资源

![1777282823546](image/README/1777282823546.png)

7 心情记录

![1777282847440](image/README/1777282847440.png)

8 聊天室

![1777282919376](image/README/1777282919376.png)

## 🧰 技术栈

| 层级     | 技术                                     | 说明                          |
| -------- | ---------------------------------------- | ----------------------------- |
| 前端     | Vue 3, Vite, Axios, Pinia                | SPA 单页应用，组合式 API      |
| 后端     | .NET 8, ASP.NET Core Web API             | RESTful 接口，JWT 鉴权        |
| 实时通信 | SignalR (WebSocket)                      | 聊天室在线人数、消息推送      |
| 数据库   | SQL Server / MySQL                       | EF Core (Code First) 自动迁移 |
| 文件存储 | FTP 服务器                               | 视频、图片、表情包上传        |
| 其他     | MailKit (邮箱验证)、SensitiveWordsFilter | 敏感词库过滤                  |

---

## 🚀 快速开始

### 环境要求

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js &gt;= 16](https://nodejs.org/)
- SQL Server 或 MySQL（可根据配置切换）
- FTP 服务（用于资源上传，可选本地存储调试）

### 后端启动

1. 克隆仓库
   ```bash
   git clone https://github.com/Yangbodi/PsychologicalForum.git
   ```

![1777281478247](image/README/1777281478247.png)

2.进入后端在PsychologicalForumManager.API和PsychologicalForumManager.Infrastructure中的appsettings.json修改数据库连接字符串。

3.在appsettings.json中修改自己的邮箱配置：

```
"EmailSettings": {
    // QQ邮箱SMTP服务器
    "SmtpServer": "smtp.qq.com",
    // SSL端口
    "SmtpPort": 465,
    // 你的QQ邮箱
    "SmtpUsername": "2674890751@qq.com",
    // QQ邮箱授权码
    "SmtpPassword": "", // 去QQ邮箱的安全中心，生成授权码即可
    // 发件人邮箱（同SmtpUsername）
    "FromEmail": "2674890751@qq.com",
    // 发件人显示名称
    "FromName": "心理论坛"
  },
```

4.启动后端，启动项为PsychologicalForumManager.API，如果使用visual studio,直接选择为启动项即可，或者使用命令行在项目根目录打开cmd或者PowerShell，这里使用PowerShell：

```
cd .\rearend\
cd .\PsychologicalForumManager\
cd .\PsychologicalForumManager.API\
dotnet run
```

启动成功后会得到对应的地址可以打开swagger的接口文档进行查看：

```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5079
```

访问该地址：[http://localhost:5079/swagger/index.html](http://localhost:5079/swagger/index.html)

### 前端启动

1.前端就很简单了，只需要进入到前端的目录即可（根后端一样这里不做赘述了）

```
npm install  //安装依赖包
npm run dev //启动
```

> 这里需要注意，前端的request.js，signalr.js文件的请求后端baseurl记得改成刚刚启动后端的对应的url放进去
