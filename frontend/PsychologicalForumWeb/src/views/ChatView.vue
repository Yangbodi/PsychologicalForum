<template>
  <div class="chat-view">
    <div class="container">
      <bread-crumb :breadcrumbs="breadcrumbs" />

      <div class="chat-container">
        <!-- 左侧聊天室列表 -->
        <div class="rooms-sidebar">
          <div class="rooms-header">
            <h2>聊天室</h2>
          </div>

          <!-- 聊天室分类 -->
          <div class="room-categories">
            <div
              v-for="category in categories"
              :key="category.id"
              class="category-section"
            >
              <div class="category-title">
                <el-icon><component :is="category.icon" /></el-icon>
                {{ category.name }}
                <span class="room-count">({{ category.rooms.length }})</span>
              </div>
              <div class="room-list">
                <div
                  v-for="room in category.rooms"
                  :key="room.id"
                  :class="[
                    'room-item',
                    { active: currentRoom?.id === room.id },
                  ]"
                  @click="selectRoom(room)"
                >
                  <div class="room-icon">
                    <el-avatar :size="40" :src="room.icon">
                      {{ room.name.substring(0, 2) }}
                    </el-avatar>
                    <span v-if="room.online" class="online-badge">
                      {{ room.online }}
                    </span>
                  </div>
                  <div class="room-info">
                    <div class="room-name">
                      {{ room.name }}
                    </div>
                    <div class="room-desc">{{ room.description }}</div>
                    <div class="room-meta">
                      <span class="creator"
                        >创建者: {{ room.creatorNickName }}</span
                      >
                      <!-- <span class="total-count"
                        >总人数: {{ room.totalCount }}</span
                      > -->
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- 右侧聊天区域 -->
        <div class="chat-main" v-if="currentRoom">
          <div class="chat-header">
            <div class="room-title">
              <h2>{{ currentRoom.name }}</h2>
              <span class="online-count">{{ currentRoom.online }} 人在线</span>
            </div>
          </div>

          <!-- 聊天消息区域 -->
          <div
            class="messages-container"
            ref="messagesContainer"
            @scroll="handleScroll"
          >
            <!-- 加载更多按钮 -->
            <div v-if="hasMoreMessages && !loading" class="load-more">
              <el-button text @click="loadMoreMessages">
                加载更多消息
              </el-button>
            </div>

            <!-- 加载中提示 -->
            <div v-if="loading" class="loading-messages">
              <el-spinner size="small" />
              <span>加载中...</span>
            </div>

            <!-- 消息列表 - 反转容器 -->
            <div class="messages-wrapper">
              <div
                v-for="msg in reversedMessages"
                :key="msg.id"
                :class="[
                  'message-item',
                  { 'message-self': isSelfMessage(msg) },
                ]"
              >
                <div class="message-avatar">
                  <el-avatar :size="36" :src="msg.senderAvatar">
                    {{ msg.senderNickName?.substring(0, 2) || "?" }}
                  </el-avatar>
                </div>
                <div class="message-content">
                  <div class="message-info">
                    <span class="user-name">{{ msg.senderNickName }}</span>
                    <span class="message-time">
                      {{ formatMessageTime(msg.sendTime) }}
                    </span>
                  </div>
                  <!-- 文本消息 -->
                  <div class="message-text" v-if="msg.messageType === 'text'">
                    {{ msg.content }}
                  </div>
                  <!-- 图片消息 -->
                  <div
                    class="message-image"
                    v-else-if="msg.messageType === 'image'"
                  >
                    <el-image
                      :src="msg.content"
                      :preview-src-list="[msg.content]"
                      :initial-index="0"
                      preview-teleported
                      fit="cover"
                      loading="lazy"
                      hide-on-click-modal
                    />
                  </div>
                </div>
              </div>
            </div>
          </div>

          <!-- 输入框区域 -->
          <div class="chat-input">
            <div class="input-toolbar">
              <!-- 图片上传 -->
              <el-upload
                class="image-upload"
                action="#"
                :auto-upload="false"
                :show-file-list="false"
                accept="image/*"
                :on-change="handleImageSelect"
                :disabled="loading"
              >
                <el-button text>
                  <el-icon><PictureFilled /></el-icon>
                </el-button>
              </el-upload>
              <el-button
                text
                class="emoji-btn"
                @click="showEmojiPicker = !showEmojiPicker"
              >
                <img src="/icon/高兴表情.png" alt="emoji" class="emoji-icon" />
              </el-button>
              <!-- 表情选择器 -->
              <div v-if="showEmojiPicker" class="emoji-picker-container">
                <EmojiPicker @select="onEmojiSelect" />
              </div>
            </div>
            <div class="input-area">
              <el-input
                v-model="messageText"
                type="textarea"
                :rows="3"
                placeholder="输入消息..."
                resize="none"
                @keyup.enter.exact="sendTextMessage"
              />
              <el-button type="primary" @click="sendTextMessage"
                >发送</el-button
              >
            </div>
          </div>
        </div>

        <!-- 未选择聊天室时的提示 -->
        <div v-else class="no-room-selected">
          <el-empty description="请选择一个聊天室开始交谈" />
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, nextTick, onMounted, onUnmounted } from "vue";
import EmojiPicker from "vue3-emoji-picker";
import "vue3-emoji-picker/css";
import { Star, Coffee, PictureFilled } from "@element-plus/icons-vue";
import BreadCrumb from "@/components/common/BreadCrumb.vue";
import { getChatRooms, getChatRoomMessages } from "@/api/chat";
import { chatService } from "@/utils/signalr";
import { ElMessage } from "element-plus";
import { format } from "date-fns";
import { uploadFile } from "@/api/file";

// 面包屑
const breadcrumbs = ref([{ path: "/chat", title: "在线聊天" }]);

// 从 localStorage 获取用户信息
const userInfo = computed(() => {
  const userStr = localStorage.getItem("userInfo");
  return userStr ? JSON.parse(userStr) : null;
});

// 聊天室分类数据
const categories = ref([
  {
    id: 1,
    name: "心理互助",
    icon: "Star",
    rooms: [],
  },
  {
    id: 2,
    name: "生活闲聊",
    icon: "Coffee",
    rooms: [],
  },
]);

// 当前选中的聊天室
const currentRoom = ref(null);

// 聊天消息
const messages = ref([]);

// 表情选择器显示状态
const showEmojiPicker = ref(false);

// 消息相关
const messageText = ref("");
const messagesContainer = ref(null);

// 分页相关
const currentPage = ref(1);
const pageSize = ref(10);
const totalMessages = ref(0);
const loading = ref(false);

// 判断是否是自己发送的消息
const isSelfMessage = (message) => {
  if (message.senderId === userInfo.value?.userId) {
    console.log("自己发生的消息！");
    return true;
  } else {
    console.log("别人发生的消息！");
    return false;
  }
};

// 是否有更多消息
const hasMoreMessages = computed(() => {
  return messages.value.length < totalMessages.value;
});

// 消息列表 - 反转顺序显示
const reversedMessages = computed(() => {
  return [...messages.value].reverse();
});

// 选择聊天室
const selectRoom = async (room) => {
  try {
    loading.value = true;

    // 如果已经在某个聊天室，先离开
    if (currentRoom.value) {
      await leaveRoom();
    }

    // 更新当前房间的引用
    categories.value.forEach((category) => {
      const foundRoom = category.rooms.find((r) => r.id === room.id);
      if (foundRoom) {
        currentRoom.value = foundRoom; // 使用响应式数据中的引用
      }
    });

    messages.value = [];
    currentPage.value = 1;

    await loadHistoryMessages(room.id);
    await chatService.joinRoom(room.id);

    await nextTick();
    scrollToBottom();
  } catch (error) {
    console.error("Enter room error:", error);
    ElMessage.error("进入聊天室失败");
  } finally {
    loading.value = false;
  }
};

// 加载历史消息
const loadHistoryMessages = async (roomId, page = 1) => {
  try {
    loading.value = true;
    const res = await getChatRoomMessages(roomId, {
      pageIndex: page,
      pageSize: pageSize.value,
    });

    if (res.code === 200) {
      const { items, totalCount } = res.data;
      if (page === 1) {
        messages.value = [...items].reverse();
      } else {
        messages.value = [...items.reverse(), ...messages.value];
      }
      totalMessages.value = totalCount;
      currentPage.value = page;

      // 如果是第一页，滚动到底部
      if (page === 1) {
        await nextTick();
        scrollToBottom();
      }
    }
  } catch (error) {
    console.error("Load messages error:", error);
    ElMessage.error("加载消息失败");
  } finally {
    loading.value = false;
  }
};

// 加载更多消息
const loadMoreMessages = async () => {
  if (loading.value) return;

  const nextPage = currentPage.value + 1;
  const totalPages = Math.ceil(totalMessages.value / pageSize.value);

  if (nextPage <= totalPages) {
    await loadHistoryMessages(currentRoom.value.id, nextPage);
  }
};

// 监听消息列表滚动
const handleScroll = (e) => {
  const { scrollTop } = e.target;
  // 当滚动到顶部附近时加载更多消息
  if (scrollTop < 50 && !loading.value && hasMoreMessages.value) {
    loadMoreMessages();
  }
};

// 初始化 SignalR 连接和事件监听
const initSignalR = async () => {
  await chatService.init();

  chatService.onUserJoined((data) => {
    // 确保 data 存在且包含必要信息
    if (data && data.userName && data.roomId) {
      ElMessage.success(`${data.userName} 加入了聊天室`);
      categories.value.forEach((category) => {
        const room = category.rooms.find((r) => r.id === data.roomId);
        if (room) {
          room.online = data.onlineCount;
        }
      });
    }
  });

  chatService.onUserLeft((data) => {
    // 确保 data 存在且包含必要信息
    if (data && data.userName && data.roomId) {
      ElMessage.info(`${data.userName} 离开了聊天室`);
      categories.value.forEach((category) => {
        const room = category.rooms.find((r) => r.id === data.roomId);
        if (room) {
          room.online = data.onlineCount;
        }
      });
    }
  });

  chatService.onReceiveMessage((message) => {
    messages.value.push(message);
    // 只有在滚动条接近底部时才自动滚动
    const container = messagesContainer.value;
    if (container) {
      const isNearBottom =
        container.scrollHeight - container.scrollTop - container.clientHeight <
        100;
      if (isNearBottom) {
        nextTick(() => {
          scrollToBottom();
        });
      }
    }
  });
};

// 发送文本消息
const sendTextMessage = async () => {
  if (!messageText.value.trim()) {
    ElMessage.warning("请输入消息内容");
    return;
  }

  try {
    await chatService.sendMessage(
      currentRoom.value.id,
      messageText.value.trim(),
      "text"
    );
    messageText.value = "";
    showEmojiPicker.value = false;
    // 发送消息后总是滚动到底部
    nextTick(() => {
      scrollToBottom();
    });
  } catch (error) {
    console.error("Send message error:", error);
    ElMessage.error("发送消息失败");
  }
};

// 处理表情选择
const onEmojiSelect = async (emoji) => {
  try {
    await chatService.sendMessage(currentRoom.value.id, emoji.i, "text");
    showEmojiPicker.value = false;
    // 发送表情后总是滚动到底部
    nextTick(() => {
      scrollToBottom();
    });
  } catch (error) {
    console.error("Send emoji error:", error);
    ElMessage.error("发送表情失败");
  }
};

// 处理图片上传
const handleImageSelect = async (file) => {
  if (!file || !file.raw) return;

  // 检查文件类型和大小
  const isImage = file.raw.type.startsWith("image/");
  const isLt2M = file.raw.size / 1024 / 1024 < 2;

  if (!isImage) {
    ElMessage.error("只能上传图片文件!");
    return;
  }
  if (!isLt2M) {
    ElMessage.error("图片大小不能超过 2MB!");
    return;
  }

  try {
    loading.value = true;
    // 先上传图片到服务器
    const uploadRes = await uploadFile(file.raw);

    if (uploadRes.code === 200) {
      // 发送图片消息，使用服务器返回的URL
      await chatService.sendMessage(
        currentRoom.value.id,
        uploadRes.data.url,
        "image"
      );
      // 发送图片后总是滚动到底部
      nextTick(() => {
        scrollToBottom();
      });
    } else {
      throw new Error(uploadRes.message || "上传失败");
    }
  } catch (error) {
    console.error("Send image error:", error);
    ElMessage.error(error.message || "发送图片失败");
  } finally {
    loading.value = false;
  }
};

// 滚动到底部
const scrollToBottom = () => {
  if (messagesContainer.value) {
    messagesContainer.value.scrollTop = messagesContainer.value.scrollHeight;
  }
};

// 根据房间名称分配到不同分类
const categorizeRooms = (rooms) => {
  const psychologyRooms = [
    "抑郁焦虑互助室",
    "情感困扰交流室",
    "家庭关系咨询室",
  ];

  rooms.forEach((room) => {
    const category = psychologyRooms.includes(room.name)
      ? categories.value[0]
      : categories.value[1];
    category.rooms.push({
      id: room.id,
      name: room.name,
      description: room.description,
      icon: `/img/chat/${room.id}.jpg`,
      online: room.onlineCount || 0, // 确保有默认值
      totalCount: room.totalCount,
      creatorNickName: room.creatorNickName,
      createTime: room.createTime,
    });
  });
};

// 加载聊天室列表
const loadRooms = async () => {
  try {
    const res = await getChatRooms();
    if (res.code === 200) {
      // 清空现有房间
      categories.value.forEach((category) => (category.rooms = []));
      // 对房间进行分类
      categorizeRooms(res.data);
      // 如果有当前房间，更新其引用
      if (currentRoom.value) {
        categories.value.forEach((category) => {
          const foundRoom = category.rooms.find(
            (r) => r.id === currentRoom.value.id
          );
          if (foundRoom) {
            currentRoom.value = foundRoom;
          }
        });
      }
    }
  } catch (error) {
    console.error("Load chat rooms error:", error);
    ElMessage.error("加载聊天室列表失败");
  }
};

// 离开聊天室
const leaveRoom = async () => {
  try {
    if (currentRoom.value) {
      await chatService.leaveRoom(currentRoom.value.id);
      // 更新当前房间的在线人数
      categories.value.forEach((category) => {
        const room = category.rooms.find((r) => r.id === currentRoom.value.id);
        if (room) {
          room.online = (room.online || 1) - 1; // 临时更新，等待服务器确认
        }
      });
      currentRoom.value = null;
    }
  } catch (error) {
    console.error("Leave room error:", error);
    ElMessage.error("离开聊天室失败");
  }
};

// 格式化消息时间
const formatMessageTime = (timeStr) => {
  try {
    if (!timeStr) return "";
    // 处理后端返回的时间格式
    const date = new Date(timeStr);
    if (isNaN(date.getTime())) {
      return timeStr; // 如果转换失败，返回原始字符串
    }
    return format(date, "HH:mm:ss");
  } catch (error) {
    console.error("Time format error:", error);
    return timeStr;
  }
};

// 处理页面刷新
const handleBeforeUnload = async () => {
  if (currentRoom.value) {
    await leaveRoom();
  }
};

onMounted(async () => {
  await loadRooms();
  await initSignalR();
  window.addEventListener("beforeunload", handleBeforeUnload);
});

onUnmounted(async () => {
  if (currentRoom.value) {
    await leaveRoom();
  }
  await chatService.disconnect();
  chatService.offUserJoined();
  chatService.offUserLeft();
  chatService.offReceiveMessage();
  window.removeEventListener("beforeunload", handleBeforeUnload);
});
</script>

<style scoped>
.chat-view {
  padding: 30px 0 60px;
}

.container {
  max-width: 1200px;
  margin: 0 auto;
  padding: 0 20px;
}

.chat-container {
  display: flex;
  gap: 20px;
  height: calc(100vh - 140px);
  min-height: 600px;
  margin-top: 20px;
}

/* 左侧聊天室列表样式 */
.rooms-sidebar {
  width: 300px;
  flex-shrink: 0;
  background: white;
  border-radius: 12px;
  border: 1px solid #ebeef5;
  height: 100%;
  display: flex;
  flex-direction: column;
}

.rooms-header {
  padding: 20px;
  border-bottom: 1px solid #ebeef5;
}

.rooms-header h2 {
  margin-bottom: 16px;
  font-size: 18px;
  color: var(--text-primary);
}

.room-categories {
  flex: 1;
  overflow-y: auto;
  padding: 20px;
}

.category-section {
  margin-bottom: 24px;
}

.category-title {
  display: flex;
  align-items: center;
  gap: 8px;
  font-size: 15px;
  font-weight: 500;
  color: var(--text-secondary);
  margin-bottom: 12px;
}

.room-count {
  font-size: 13px;
  color: #909399;
}

.room-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 12px;
  border-radius: 8px;
  cursor: pointer;
  transition: all 0.3s;
  margin-bottom: 8px;
}

.room-item:hover,
.room-item.active {
  background: #f5f7fa;
}

.room-icon {
  position: relative;
}

.online-badge {
  position: absolute;
  bottom: -2px;
  right: -2px;
  background: #67c23a;
  color: white;
  font-size: 12px;
  padding: 2px 6px;
  border-radius: 10px;
  border: 2px solid white;
}

.room-info {
  flex: 1;
  overflow: hidden;
}

.room-name {
  display: flex;
  align-items: center;
  font-size: 14px;
  font-weight: 500;
  color: var(--text-primary);
  margin-bottom: 4px;
}

.room-desc {
  font-size: 12px;
  color: var(--text-secondary);
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

/* 右侧聊天区域样式 */
.chat-main {
  flex: 1;
  min-width: 0; /* 防止flex子项溢出 */
  background: white;
  border-radius: 12px;
  border: 1px solid #ebeef5;
  height: 100%;
  display: flex;
  flex-direction: column;
}

.chat-header {
  padding: 20px;
  border-bottom: 1px solid #ebeef5;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.room-title {
  display: flex;
  align-items: center;
  gap: 12px;
}

.room-title h2 {
  font-size: 18px;
  color: var(--text-primary);
}

.online-count {
  font-size: 13px;
  color: #67c23a;
}

/* 消息容器样式 */
.messages-container {
  flex: 1;
  overflow-y: auto;
  padding: 20px;
  display: flex;
  flex-direction: column;
  min-height: 0; /* 确保flex布局下可以正确滚动 */
}

/* 消息列表包装器 */
.messages-wrapper {
  display: flex;
  flex-direction: column-reverse;
  min-height: min-content;
  flex: 1; /* 占满剩余空间 */
}

/* 加载更多按钮 */
.load-more {
  text-align: center;
  padding: 10px 0;
  margin-bottom: 20px;
}

.message-item {
  display: flex;
  gap: 12px;
  margin-bottom: 24px;
  max-width: 80%;
}

.message-self {
  flex-direction: row-reverse;
  margin-left: auto;
}

.message-content {
  max-width: 100%;
}

.message-info {
  margin-bottom: 4px;
}

.user-name {
  font-size: 14px;
  font-weight: 500;
  color: var(--text-primary);
}

.message-time {
  font-size: 12px;
  color: var(--text-secondary);
  margin-left: 8px;
}

.message-text {
  background: #f5f7fa;
  padding: 12px 16px;
  border-radius: 12px;
  font-size: 14px;
  line-height: 1.6;
  text-align: left;
  display: inline-block;
  word-break: break-word;
  max-width: 100%;
}

.message-self .message-text {
  background: #e8f3ff;
  border: 1px solid #d1e9ff;
}

.chat-input {
  border-top: 1px solid #ebeef5;
  padding: 16px;
  background: white;
}

.input-toolbar {
  display: flex;
  gap: 8px;
  margin-bottom: 12px;
}

.input-area {
  display: flex;
  gap: 12px;
}

.input-area .el-button {
  align-self: flex-end;
}

.no-room-selected {
  background: white;
  border-radius: 12px;
  border: 1px solid #ebeef5;
  display: flex;
  align-items: center;
  justify-content: center;
  flex: 1;
  min-width: 0; /* 防止flex子项溢出 */
  height: 100%;
}

.message-image {
  max-width: 300px;
  border-radius: 12px;
  overflow: hidden;
  margin: 0;
}

.message-self .message-image {
  margin-left: auto;
}

.emoji-picker-container {
  position: absolute;
  bottom: 100%;
  left: 0;
  z-index: 1000;
}

.input-toolbar {
  position: relative;
}

.image-upload {
  display: inline-block;
}

/* 移动端适配 */
@media (max-width: 768px) {
  .chat-container {
    flex-direction: column;
  }

  .rooms-sidebar {
    display: none;
  }

  .message-image {
    max-width: 200px;
  }

  .emoji-picker-container {
    left: 50%;
    transform: translateX(-50%);
  }
}

.emoji-btn {
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 8px;
}

.emoji-icon {
  width: 20px;
  height: 20px;
  object-fit: contain;
}

/* 添加未读消息徽标样式 */
.unread-badge {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  background-color: #f56c6c;
  color: white;
  font-size: 12px;
  min-width: 16px;
  height: 16px;
  padding: 0 4px;
  border-radius: 8px;
  margin-left: 8px;
}

.room-meta {
  font-size: 12px;
  color: var(--text-secondary);
  margin-top: 4px;
  display: flex;
  gap: 12px;
}

.creator,
.total-count {
  display: flex;
  align-items: center;
  gap: 4px;
}

.loading-messages {
  padding: 12px;
  text-align: center;
  color: var(--text-secondary);
  position: sticky;
  top: 0;
  background: rgba(255, 255, 255, 0.9);
  z-index: 1;
}
</style> 