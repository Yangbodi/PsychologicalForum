<template>
  <div class="forgot-password">
    <div class="back-home">
      <el-button link @click="router.push('/login')" class="back-btn">
        <el-icon><ArrowLeft /></el-icon>
        返回登录
      </el-button>
    </div>

    <div class="forgot-container">
      <div class="forgot-header">
        <img src="/logo/wunsun-cms.png" alt="Logo" class="logo" />
        <h2>找回密码</h2>
        <p>我们将向您的邮箱发送重置密码的链接</p>
      </div>

      <el-form
        ref="forgotForm"
        :model="formData"
        :rules="rules"
        class="forgot-form"
      >
        <el-form-item prop="email">
          <el-input
            v-model="formData.email"
            placeholder="请输入注册邮箱"
            prefix-icon="Message"
          />
        </el-form-item>

        <el-button
          type="primary"
          class="submit-button"
          :loading="loading"
          @click="handleSubmit"
        >
          发送重置链接
        </el-button>
      </el-form>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive } from "vue";
import { useRouter } from "vue-router";
import { ElMessage } from "element-plus";
import { ArrowLeft } from "@element-plus/icons-vue";
import { forgotPassword } from "@/api/auth";

const router = useRouter();
const loading = ref(false);
const forgotForm = ref(null);

const formData = reactive({
  email: "",
});

const rules = {
  email: [
    { required: true, message: "请输入邮箱地址", trigger: "blur" },
    { type: "email", message: "请输入正确的邮箱地址", trigger: "blur" },
  ],
};

const handleSubmit = async () => {
  if (!forgotForm.value) return;

  await forgotForm.value.validate(async (valid) => {
    if (valid) {
      try {
        loading.value = true;
        const res = await forgotPassword(formData.email);
        router.push({
          name: "ResetPasswordSent",
          query: {
            email: formData.email,
            message: res.message,
          },
        });
      } catch (error) {
        console.error("Forgot password error:", error);
        ElMessage.error(
          error.response?.data?.Message || "发送失败，请稍后重试"
        );
      } finally {
        loading.value = false;
      }
    }
  });
};
</script>

<style scoped>
.forgot-password {
  height: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
}

.forgot-container {
  width: 100%;
  max-width: 400px;
  padding: 40px;
  background: white;
  border-radius: 16px;
  box-shadow: 0 8px 24px rgba(0, 0, 0, 0.1);
  background: linear-gradient(135deg, #bfddb1, #badbaa, #b5cea8);
  text-align: center;
}

.forgot-header {
  text-align: center;
  margin-bottom: 30px;
}

.logo {
  width: 64px;
  margin-bottom: 16px;
}

.forgot-header h2 {
  font-size: 24px;
  color: var(--text-primary);
  margin-bottom: 8px;
}

.forgot-header p {
  color: var(--text-secondary);
  font-size: 14px;
}

.forgot-form {
  margin-top: 30px;
}

.submit-button {
  width: 100%;
  padding: 12px;
  font-size: 16px;
}

.back-home {
  position: fixed;
  top: 20px;
  left: 20px;
}

.back-btn {
  color: white;
  font-size: 16px;
}

.back-btn:hover {
  color: rgba(255, 255, 255, 0.8);
}
</style> 