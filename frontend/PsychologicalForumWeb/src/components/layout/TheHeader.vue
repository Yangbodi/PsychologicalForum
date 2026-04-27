<template>
  <header class="header" v-if="!route.meta.hideHeader">
    <div class="header-left">
      <router-link to="/" class="logo" @click="router.push('/')">
        <img src="/logo/wunsun-cms.png" alt="Logo" />
        <span class="logo-text">心灵港湾</span>
      </router-link>
    </div>
    <nav class="header-nav">
      <router-link
        v-for="item in navItems"
        :key="item.path"
        :to="item.path"
        class="nav-item"
        active-class="active"
      >
        {{ item.name }}
      </router-link>
    </nav>
    <div class="header-right">
      <template v-if="!token">
        <router-link to="/login" class="login-btn">登录</router-link>
        <router-link to="/register" class="register-btn">注册</router-link>
      </template>
      <template v-else>
        <UserAvatar />
      </template>
    </div>
  </header>
</template>

<script setup>
import { ref } from "vue";
import { useRouter, useRoute } from "vue-router";
import UserAvatar from "@/components/UserAvatar.vue";

const router = useRouter();
const route = useRoute();
const token = ref(localStorage.getItem("token"));

// 监听登录状态变化
window.addEventListener("storage", (e) => {
  if (e.key === "token") {
    token.value = e.newValue;
  }
});

const navItems = [
  {
    path: "/home",
    name: "首页",
  },
  {
    path: "/forums",
    name: "论坛",
  },
  {
    path: "/resources",
    name: "资源",
  },
  {
    path: "/mood-tracker",
    name: "心情记录",
  },
  {
    path: "/chat",
    name: "在线聊天",
  },
  // ... 其他导航项
];
</script>

<style scoped>
.header {
  height: 60px;
  /* background: linear-gradient(90deg, #4b6cb7 0%, #182848 100%); */
  background: linear-gradient(135deg, #bfddb1, #badbaa, #b5cea8);
  display: flex;
  align-items: center;
  padding: 0 20px;
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  z-index: 100;
}

.header-left {
  display: flex;
  align-items: center;
}

.logo {
  display: flex;
  align-items: center;
  gap: 10px;
  text-decoration: none;
}

.logo img {
  height: 32px;
}

.logo-text {
  font-size: 20px;
  font-weight: bold;
  color: white;
}

.header-nav {
  flex: 1;
  display: flex;
  justify-content: center;
  gap: 30px;
}

.header-nav a {
  color: rgba(255, 255, 255, 0.9);
  text-decoration: none;
  font-size: 16px;
  padding: 8px 12px;
  border-radius: 4px;
  transition: all 0.3s;
}

.header-nav a:hover,
.header-nav a.router-link-active {
  color: white;
  background-color: rgba(255, 255, 255, 0.1);
}

.header-right {
  display: flex;
  align-items: center;
  gap: 16px;
}

.login-btn,
.register-btn {
  padding: 6px 16px;
  border-radius: 4px;
  text-decoration: none;
  font-size: 14px;
  transition: all 0.3s;
  color: white;
}

.login-btn {
  border: 1px solid rgba(255, 255, 255, 0.8);
}

.login-btn:hover {
  background-color: rgba(255, 255, 255, 0.1);
}

.register-btn {
  background-color: #00a0e9;
}

.register-btn:hover {
  background-color: #0086c3;
}

.actions {
  display: flex;
  align-items: center;
  gap: 16px;
}
</style> 