<template>
  <div class="email-confirmation">
    <div class="confirmation-container">
      <div class="confirmation-header">
        <img src="/logo/wunsun-cms.png" alt="Logo" class="logo" />
        <h2>邮箱验证</h2>
      </div>

      <div class="confirmation-content">
        <div v-if="loading" class="loading-state">
          <el-icon class="loading-icon"><Loading /></el-icon>
          <p>正在验证邮箱...</p>
        </div>
        <div v-else-if="success" class="success-state">
          <el-icon class="success-icon"><CircleCheckFilled /></el-icon>
          <h3>邮箱验证成功！</h3>
          <p>您的邮箱已成功验证，现在可以使用所有功能了。</p>
          <el-button type="primary" @click="router.push('/login')">
            去登录
          </el-button>
        </div>
        <div v-else class="error-state">
          <el-icon class="error-icon"><CircleCloseFilled /></el-icon>
          <h3>验证失败</h3>
          <p>{{ errorMessage || "邮箱验证链接无效或已过期" }}</p>
          <el-button @click="retryVerification">重试</el-button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from "vue";
import { useRoute, useRouter } from "vue-router";
import { ElMessage } from "element-plus";
import {
  Loading,
  CircleCheckFilled,
  CircleCloseFilled,
} from "@element-plus/icons-vue";
import { confirmEmail } from "@/api/auth";

const route = useRoute();
const router = useRouter();
const loading = ref(true);
const success = ref(false);
const errorMessage = ref("");

const verifyEmail = async () => {
  const token = route.query.token;
  if (!token) {
    loading.value = false;
    errorMessage.value = "验证链接无效";
    return;
  }

  try {
    loading.value = true;
    await confirmEmail(token);
    success.value = true;
  } catch (error) {
    errorMessage.value = error.response?.data?.Message || "验证失败，请重试";
    success.value = false;
  } finally {
    loading.value = false;
  }
};

const retryVerification = () => {
  verifyEmail();
};

onMounted(() => {
  verifyEmail();
});
</script>

<style scoped>
.email-confirmation {
  width: 100%;
  height: 100%;
  /* min-height: 100vh; */
  display: flex;
  align-items: center;
  justify-content: center;
  /* background: linear-gradient(135deg, #bfddb1, #badbaa, #b5cea8); */
}

.confirmation-container {
  width: 100%;
  max-width: 400px;
  padding: 40px;
  background: white;
  border-radius: 16px;
  box-shadow: 0 8px 24px rgba(0, 0, 0, 0.1);
  background: linear-gradient(135deg, #bfddb1, #badbaa, #b5cea8);
  text-align: center;
}

.logo {
  width: 64px;
  margin-bottom: 16px;
}

.confirmation-content {
  margin-top: 30px;
}

.loading-icon {
  font-size: 48px;
  color: var(--primary-color);
  animation: rotate 1s linear infinite;
}

.success-icon {
  font-size: 48px;
  color: #67c23a;
}

.error-icon {
  font-size: 48px;
  color: #f56c6c;
}

h3 {
  margin: 16px 0;
  color: var(--text-primary);
}

p {
  color: var(--text-secondary);
  margin-bottom: 24px;
}

@keyframes rotate {
  from {
    transform: rotate(0deg);
  }
  to {
    transform: rotate(360deg);
  }
}
</style> 