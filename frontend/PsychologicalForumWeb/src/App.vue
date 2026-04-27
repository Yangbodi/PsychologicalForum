<script setup>
import { RouterView, useRoute } from "vue-router";
import TheHeader from "@/components/layout/TheHeader.vue";
import { computed, onMounted } from "vue";
import { getUserInfo } from "@/api/auth";

const route = useRoute();
const showHeader = computed(() => {
  // 在登录和注册页面不显示头部
  return !["Login", "Register"].includes(route.name);
});

// 检查并更新用户信息
const updateUserInfo = async () => {
  const token = localStorage.getItem("token");
  if (token) {
    try {
      const res = await getUserInfo();
      if (res.code === 200) {
        localStorage.setItem("userInfo", JSON.stringify(res.data));
      }
    } catch (error) {
      console.error("Get user info error:", error);
      // 如果获取用户信息失败，可能是 token 过期
      localStorage.removeItem("token");
      localStorage.removeItem("userInfo");
    }
  }
};

onMounted(() => {
  updateUserInfo();
});
</script>

<template>
  <div class="app-container">
    <TheHeader v-if="showHeader" />
    <main :class="{ 'main-content': showHeader, 'auth-content': !showHeader }">
      <router-view></router-view>
    </main>
  </div>
</template>

<style>
:root {
  --primary-color: #409eff;
  --text-primary: #2c3e50;
  --text-secondary: #606266;
  --gradient-start: #ebf4ff;
  --gradient-middle: #f5f7ff;
  --gradient-end: #f8f9ff;
}

body {
  margin: 0;
  padding: 0;
  min-height: 100vh;
  background: linear-gradient(
    135deg,
    var(--gradient-start) 0%,
    var(--gradient-middle) 40%,
    var(--gradient-end) 100%
  );
  background-attachment: fixed;
}

/* 为了让内容区域更加突出，给白色背景增加一点透明度 */
.section-block,
.sidebar > *,
.el-card {
  background-color: rgba(255, 255, 255, 0.9) !important;
  backdrop-filter: blur(10px);
  border: 1px solid rgba(255, 255, 255, 0.5);
}

/* 优化卡片悬浮效果 */
.section-card:hover,
.post-item:hover {
  background-color: rgba(255, 255, 255, 0.95) !important;
  box-shadow: 0 8px 24px rgba(149, 157, 165, 0.1);
  transform: translateY(-2px);
}

/* 优化整体阴影效果 */
.section-block,
.sidebar > * {
  box-shadow: 0 4px 16px rgba(149, 157, 165, 0.1);
}

.app-container {
  width: 100%;
  height: 100%;
  display: flex;
  flex-direction: column;
  background-color: var(--background-color);
}

.main-content {
  margin-top: 60px;
  flex: 1;
  padding: 20px;
  width: 100%;
  max-width: 1200px;
  margin-left: auto;
  margin-right: auto;
}

.auth-content {
  width: 100%;
  height: 100%;
  /* display: flex; */
  justify-content: center;
  align-items: center;
}
</style>
