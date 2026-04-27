<template>
  <div class="register-success">
    <div class="success-container">
      <div class="success-header">
        <img src="/logo/wunsun-cms.png" alt="Logo" class="logo" />
        <h2>注册成功</h2>
      </div>

      <div class="success-content">
        <el-icon class="success-icon"><CircleCheckFilled /></el-icon>
        <h3>账号注册成功！</h3>
        <p class="server-message">{{ message }}</p>
        <p class="tip">请前往邮箱完成验证，以使用完整功能</p>

        <el-button
          type="primary"
          class="verify-button"
          @click="goToEmail"
          :disabled="!emailUrl"
        >
          去验证邮箱
          <el-icon class="el-icon--right"><Right /></el-icon>
        </el-button>

        <div class="other-actions">
          <el-button link :loading="loading" @click="resendEmail">
            重新发送验证邮件
          </el-button>
          <el-button link @click="router.push('/login')">返回登录</el-button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from "vue";
import { useRouter, useRoute } from "vue-router";
import { ElMessage } from "element-plus";
import { CircleCheckFilled, Right } from "@element-plus/icons-vue";
import { resendVerificationEmail } from "@/api/email";
import { getEmailProvider } from "@/utils/emailRedirect";

const router = useRouter();
const route = useRoute();
const email = ref("");
const message = ref("");
const loading = ref(false);

onMounted(() => {
  console.log("RegisterSuccess mounted", route.query);
  if (route.query.email) {
    email.value = route.query.email;
    message.value = route.query.message;
  } else {
    console.log("No email in params, redirecting to register");
    router.replace("/register");
  }
});

// 获取邮箱服务商链接
const emailUrl = computed(() => getEmailProvider(email.value));

const goToEmail = () => {
  if (emailUrl.value) {
    window.open(emailUrl.value, "_blank");
  } else {
    ElMessage.warning("无法识别的邮箱服务商，请手动登录邮箱查看");
  }
};

const resendEmail = async () => {
  try {
    loading.value = true;
    await resendVerificationEmail(email.value);
    ElMessage.success("验证邮件已重新发送");
  } catch (error) {
    console.error("Resend email error:", error);
    ElMessage.error(error.response?.data?.Message || "发送失败，请稍后重试");
  } finally {
    loading.value = false;
  }
};
</script>

<style scoped>
.register-success {
  height: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
  /* background: linear-gradient(135deg, #bfddb1, #badbaa, #b5cea8); */
}

.success-container {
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

.success-content {
  margin-top: 30px;
}

.success-icon {
  font-size: 48px;
  color: #67c23a;
  margin-bottom: 16px;
}

.server-message {
  color: var(--text-primary);
  margin: 16px 0;
  line-height: 1.6;
}

.tip {
  color: #e6a23c;
  font-size: 14px;
  margin-bottom: 24px;
}

.verify-button {
  width: 100%;
  margin-bottom: 24px;
}

.other-actions {
  display: flex;
  justify-content: center;
  gap: 16px;
}
</style> 