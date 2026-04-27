<template>
  <div class="login-page">
    <div class="back-home">
      <el-button link @click="router.push('/')" class="back-btn">
        <el-icon><ArrowLeft /></el-icon>
        返回首页
      </el-button>
    </div>
    <div class="login-container">
      <div class="login-header">
        <img src="/logo/wunsun-cms.png" alt="Logo" class="logo" />
        <h2>欢迎回来</h2>
        <p>登录您的账号以继续</p>
      </div>

      <el-form
        ref="loginForm"
        :model="loginData"
        :rules="rules"
        class="login-form"
      >
        <el-form-item prop="account">
          <el-input
            v-model="loginData.account"
            placeholder="请输入账号"
            prefix-icon="User"
          />
        </el-form-item>

        <el-form-item prop="password">
          <el-input
            v-model="loginData.password"
            type="password"
            placeholder="请输入密码"
            prefix-icon="Lock"
            show-password
          />
        </el-form-item>

        <div class="form-actions">
          <el-checkbox v-model="rememberMe">记住我</el-checkbox>
          <router-link to="/forgot-password" class="forgot-password"
            >忘记密码？</router-link
          >
        </div>

        <el-button
          type="primary"
          class="login-button"
          :loading="loading"
          @click="handleLogin"
        >
          登录
        </el-button>

        <div class="register-link">
          还没有账号？
          <router-link to="/register">立即注册</router-link>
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
import { login, getUserInfo } from "@/api/auth";

const router = useRouter();
const loading = ref(false);
const rememberMe = ref(false);

const loginData = reactive({
  account: "",
  password: "",
});

const rules = {
  account: [{ required: true, message: "请输入账号", trigger: "blur" }],
  password: [
    { required: true, message: "请输入密码", trigger: "blur" },
    { min: 6, message: "密码长度不能小于6位", trigger: "blur" },
  ],
};

const loginForm = ref(null);

const handleLogin = async () => {
  if (!loginForm.value) return;

  await loginForm.value.validate(async (valid) => {
    if (valid) {
      try {
        loading.value = true;
        const { data } = await login(loginData);
        localStorage.setItem("token", data);
        const userInfoRes = await getUserInfo();
        if (userInfoRes.code === 200) {
          localStorage.setItem("userInfo", JSON.stringify(userInfoRes.data));
        }
        ElMessage.success("登录成功");
        router.push("/home");
      } catch (error) {
        console.error("Login error:", error);
      } finally {
        loading.value = false;
      }
    }
  });
};
</script>

<style scoped>
.login-page {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background: linear-gradient(135deg, #bfddb1, #badbaa, #b5cea8);
}

.login-container {
  width: 100%;
  max-width: 400px;
  padding: 40px;
  background: white;
  border-radius: 16px;
  box-shadow: 0 8px 24px rgba(0, 0, 0, 0.1);
}

.login-header {
  text-align: center;
  margin-bottom: 30px;
}

.logo {
  width: 64px;
  margin-bottom: 16px;
}

.login-header h2 {
  font-size: 24px;
  color: var(--text-primary);
  margin-bottom: 8px;
}

.login-header p {
  color: var(--text-secondary);
  font-size: 14px;
}

.login-form {
  margin-top: 30px;
}

.form-actions {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 24px;
}

.forgot-password {
  color: var(--primary-color);
  text-decoration: none;
  font-size: 14px;
}

.login-button {
  width: 100%;
  padding: 12px;
  font-size: 16px;
}

.register-link {
  text-align: center;
  margin-top: 24px;
  font-size: 14px;
  color: var(--text-secondary);
}

.register-link a {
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