<template>
  <div class="reset-password">
    <div class="reset-container">
      <div class="reset-header">
        <img src="/logo/wunsun-cms.png" alt="Logo" class="logo" />
        <h2>重置密码</h2>
        <p>请设置您的新密码</p>
      </div>

      <el-form
        ref="resetForm"
        :model="formData"
        :rules="rules"
        class="reset-form"
      >
        <el-form-item prop="newPassword">
          <el-input
            v-model="formData.newPassword"
            type="password"
            placeholder="请输入新密码"
            prefix-icon="Lock"
            show-password
          />
        </el-form-item>

        <el-form-item prop="confirmPassword">
          <el-input
            v-model="formData.confirmPassword"
            type="password"
            placeholder="请确认新密码"
            prefix-icon="Lock"
            show-password
          />
        </el-form-item>

        <el-button
          type="primary"
          class="submit-button"
          :loading="loading"
          @click="handleSubmit"
        >
          确认重置
        </el-button>
      </el-form>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from "vue";
import { useRouter, useRoute } from "vue-router";
import { ElMessage } from "element-plus";
import { resetPassword } from "@/api/auth";

const router = useRouter();
const route = useRoute();
const loading = ref(false);
const resetForm = ref(null);

const formData = reactive({
  token: "",
  newPassword: "",
  confirmPassword: "",
});

const validatePass2 = (rule, value, callback) => {
  if (value === "") {
    callback(new Error("请再次输入密码"));
  } else if (value !== formData.newPassword) {
    callback(new Error("两次输入密码不一致!"));
  } else {
    callback();
  }
};

const rules = {
  newPassword: [
    { required: true, message: "请输入新密码", trigger: "blur" },
    { min: 6, message: "密码长度不能小于6位", trigger: "blur" },
  ],
  confirmPassword: [
    { required: true, message: "请再次输入密码", trigger: "blur" },
    { validator: validatePass2, trigger: "blur" },
  ],
};

onMounted(() => {
  const token = route.query.token;
  if (!token) {
    ElMessage.error("重置链接无效");
    router.replace("/login");
    return;
  }
  formData.token = token;
});

const handleSubmit = async () => {
  if (!resetForm.value) return;

  await resetForm.value.validate(async (valid) => {
    if (valid) {
      try {
        loading.value = true;
        await resetPassword(formData);
        ElMessage.success("密码重置成功");
        router.push("/login");
      } catch (error) {
        console.error("Reset password error:", error);
        ElMessage.error(
          error.response?.data?.Message || "重置失败，请稍后重试"
        );
      } finally {
        loading.value = false;
      }
    }
  });
};
</script>

<style scoped>
.reset-password {
  height: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
}

.reset-container {
  width: 100%;
  max-width: 400px;
  padding: 40px;
  background: white;
  border-radius: 16px;
  box-shadow: 0 8px 24px rgba(0, 0, 0, 0.1);
  background: linear-gradient(135deg, #bfddb1, #badbaa, #b5cea8);
  text-align: center;
}

.reset-header {
  text-align: center;
  margin-bottom: 30px;
}

.logo {
  width: 64px;
  margin-bottom: 16px;
}

.reset-header h2 {
  font-size: 24px;
  color: var(--text-primary);
  margin-bottom: 8px;
}

.reset-header p {
  color: var(--text-secondary);
  font-size: 14px;
}

.reset-form {
  margin-top: 30px;
}

.submit-button {
  width: 100%;
  padding: 12px;
  font-size: 16px;
}
</style> 