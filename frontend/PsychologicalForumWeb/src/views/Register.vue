<template>
  <div class="register-page">
    <div class="back-home">
      <el-button link @click="router.push('/')" class="back-btn">
        <el-icon><ArrowLeft /></el-icon>
        返回首页
      </el-button>
    </div>
    <div class="register-container">
      <div class="register-header">
        <img src="/logo/wunsun-cms.png" alt="Logo" class="logo" />
        <h2>创建账号</h2>
        <p>加入我们的社区</p>
      </div>

      <el-form
        ref="registerForm"
        :model="registerData"
        :rules="rules"
        class="register-form"
      >
        <el-form-item prop="userName">
          <el-input
            v-model="registerData.userName"
            placeholder="请输入用户名"
            prefix-icon="User"
          />
        </el-form-item>

        <el-form-item prop="nickName">
          <el-input
            v-model="registerData.nickName"
            placeholder="请输入昵称"
            prefix-icon="UserFilled"
          />
        </el-form-item>

        <el-form-item prop="email">
          <el-input
            v-model="registerData.email"
            placeholder="请输入邮箱"
            prefix-icon="Message"
          />
        </el-form-item>

        <el-form-item prop="password">
          <el-input
            v-model="registerData.password"
            type="password"
            placeholder="请输入密码"
            prefix-icon="Lock"
            show-password
          />
        </el-form-item>

        <el-form-item prop="confirmPassword">
          <el-input
            v-model="registerData.confirmPassword"
            type="password"
            placeholder="请确认密码"
            prefix-icon="Lock"
            show-password
          />
        </el-form-item>

        <el-button
          type="primary"
          class="register-button"
          :loading="loading"
          @click="handleRegister"
        >
          注册
        </el-button>

        <div class="login-link">
          已有账号？
          <router-link to="/login">立即登录</router-link>
        </div>
      </el-form>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive } from "vue";
import { useRouter } from "vue-router";
import { ElMessage } from "element-plus";
import { ArrowLeft } from "@element-plus/icons-vue";
import { register } from "@/api/auth";

const router = useRouter();
const loading = ref(false);

const registerData = reactive({
  userName: "",
  nickName: "",
  email: "",
  password: "",
  confirmPassword: "",
});

const validatePass2 = (rule, value, callback) => {
  if (value === "") {
    callback(new Error("请再次输入密码"));
  } else if (value !== registerData.password) {
    callback(new Error("两次输入密码不一致!"));
  } else {
    callback();
  }
};

const rules = {
  userName: [
    { required: true, message: "请输入用户名", trigger: "blur" },
    { min: 2, max: 20, message: "长度在 2 到 20 个字符", trigger: "blur" },
  ],
  nickName: [
    { required: true, message: "请输入昵称", trigger: "blur" },
    { min: 2, max: 20, message: "长度在 2 到 20 个字符", trigger: "blur" },
  ],
  email: [
    { required: true, message: "请输入邮箱地址", trigger: "blur" },
    { type: "email", message: "请输入正确的邮箱地址", trigger: "blur" },
  ],
  password: [
    { required: true, message: "请输入密码", trigger: "blur" },
    { min: 6, message: "密码长度不能小于6位", trigger: "blur" },
  ],
  confirmPassword: [
    { required: true, message: "请再次输入密码", trigger: "blur" },
    { validator: validatePass2, trigger: "blur" },
  ],
};

const registerForm = ref(null);

const handleRegister = async () => {
  if (!registerForm.value) return;

  await registerForm.value.validate(async (valid) => {
    if (valid) {
      try {
        loading.value = true;
        const res = await register(registerData);
        console.log("====================================");
        console.log(res);
        console.log("====================================");

        await router.push({
          name: "RegisterSuccess",
          query: {
            email: registerData.email,
            message: res.message,
          },
        });
      } catch (error) {
        console.error("====================================");
        console.error("Register error:", error);
        console.error("====================================");
        ElMessage.error(
          error.response?.data?.Message || "注册失败，请稍后重试"
        );
      } finally {
        loading.value = false;
      }
    }
  });
};
</script>

<style scoped>
.register-page {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background: linear-gradient(135deg, #bfddb1, #badbaa, #b5cea8);
}

.register-container {
  width: 100%;
  max-width: 400px;
  padding: 40px;
  background: white;
  border-radius: 16px;
  box-shadow: 0 8px 24px rgba(0, 0, 0, 0.1);
}

.register-header {
  text-align: center;
  margin-bottom: 30px;
}

.logo {
  width: 64px;
  margin-bottom: 16px;
}

.register-header h2 {
  font-size: 24px;
  color: var(--text-primary);
  margin-bottom: 8px;
}

.register-header p {
  color: var(--text-secondary);
  font-size: 14px;
}

.register-form {
  margin-top: 30px;
}

.register-button {
  width: 100%;
  padding: 12px;
  font-size: 16px;
}

.login-link {
  text-align: center;
  margin-top: 24px;
  font-size: 14px;
  color: var(--text-secondary);
}

.login-link a {
  color: var(--primary-color);
  text-decoration: none;
  margin-left: 4px;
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