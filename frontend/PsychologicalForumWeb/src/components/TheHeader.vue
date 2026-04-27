<template>
  <header class="header">
    <div class="logo">
      <img src="/logo/wunsun-cms.png" alt="Logo" />
      <span>心灵港湾</span>
    </div>
    <nav class="nav">
      <!-- ... 其他导航项 ... -->
    </nav>
    <div class="actions">
      <template v-if="!token">
        <el-button type="primary" @click="router.push('/login')">
          登录
        </el-button>
      </template>
      <template v-else>
        <UserAvatar />
      </template>
    </div>
  </header>
</template>

<script setup>
import { ref, onMounted } from "vue";
import { useRouter } from "vue-router";
import UserAvatar from "./UserAvatar.vue";

const router = useRouter();
const token = ref(localStorage.getItem("token"));

// 监听登录状态变化
window.addEventListener("storage", (e) => {
  if (e.key === "token") {
    token.value = e.newValue;
  }
});
</script> 