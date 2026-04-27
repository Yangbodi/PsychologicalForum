<template>
  <div class="reset-sent">
    <div class="sent-container">
      <div class="sent-header">
        <img src="/logo/wunsun-cms.png" alt="Logo" class="logo" />
        <h2>邮件已发送</h2>
      </div>

      <div class="sent-content">
        <el-icon class="sent-icon"><Message /></el-icon>
        <h3>重置密码邮件已发送</h3>
        <p>
          我们已向您的邮箱
          <span class="email">{{ email }}</span> 发送了重置密码的链接
        </p>
        <p class="tip">请前往邮箱点击链接重置密码</p>

        <el-button
          type="primary"
          class="verify-button"
          @click="goToEmail"
          :disabled="!emailUrl"
        >
          前往邮箱
          <el-icon class="el-icon--right"><Right /></el-icon>
        </el-button>

        <div class="other-actions">
          <el-button link :loading="loading" @click="resendEmail">
            重新发送邮件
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
import { Message, Right } from "@element-plus/icons-vue";
import { resendResetPasswordEmail } from "@/api/email";
import { getEmailProvider } from "@/utils/emailRedirect";

const router = useRouter();
const route = useRoute();
const email = ref("");
const loading = ref(false);

onMounted(() => {
  if (route.query.email) {
    email.value = route.query.email;
  } else {
    router.replace("/forgot-password");
  }
});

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
    await resendResetPasswordEmail(email.value);
    ElMessage.success("重置密码邮件已重新发送");
  } catch (error) {
    console.error("Resend reset email error:", error);
    ElMessage.error(error.response?.data?.Message || "发送失败，请稍后重试");
  } finally {
    loading.value = false;
  }
};
</script>

<style scoped>
/* 样式与 RegisterSuccess.vue 类似 */
.reset-sent {
  height: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
}

.sent-container {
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

.sent-content {
  margin-top: 30px;
}

.sent-icon {
  font-size: 48px;
  color: var(--primary-color);
  margin-bottom: 16px;
}

.email {
  color: var(--primary-color);
  font-weight: 500;
}

.tip {
  color: #e6a23c;
  font-size: 14px;
  margin: 16px 0 24px;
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