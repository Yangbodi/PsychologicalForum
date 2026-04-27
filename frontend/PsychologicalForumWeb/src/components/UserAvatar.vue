<template>
  <el-dropdown trigger="click" @command="handleCommand">
    <div class="avatar-container">
      <el-avatar :size="32" :src="userInfo?.avatarUrl" />
      <span class="nickname">{{ userInfo?.nickName }}</span>
    </div>
    <template #dropdown>
      <el-dropdown-menu>
        <el-dropdown-item command="profile">
          <el-icon><User /></el-icon>个人中心
        </el-dropdown-item>
        <el-dropdown-item divided command="logout">
          <el-icon><SwitchButton /></el-icon>退出登录
        </el-dropdown-item>
      </el-dropdown-menu>
    </template>
  </el-dropdown>
</template>

<script setup>
import { ref, onMounted } from "vue";
import { useRouter } from "vue-router";
import { ElMessage } from "element-plus";
import { User, SwitchButton } from "@element-plus/icons-vue";

const router = useRouter();
const userInfo = ref(null);

const loadUserInfo = async () => {
  userInfo.value = JSON.parse(localStorage.getItem("userInfo"));
};

const handleCommand = (command) => {
  switch (command) {
    case "profile":
      router.push("/profile");
      break;
    case "logout":
      localStorage.removeItem("token");
      localStorage.removeItem("userInfo");
      ElMessage.success("已退出登录");
      router.push("/login");
      break;
  }
};

onMounted(() => {
  loadUserInfo();
});
</script>

<style scoped>
.avatar-container {
  display: flex;
  align-items: center;
  cursor: pointer;
}

.nickname {
  margin-left: 8px;
  color: var(--text-primary);
}

.el-dropdown-menu__item {
  display: flex;
  align-items: center;
  gap: 8px;
}
</style> 