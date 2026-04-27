<template>
  <div class="profile-page">
    <div class="profile-container">
      <div class="profile-header">
        <div class="cover-image"></div>
        <div class="avatar-wrapper">
          <el-avatar :size="100" :src="userInfo?.avatarUrl" />
          <h2 class="nickname">{{ userInfo?.nickName }}</h2>
          <div class="user-status">
            <el-tag
              :type="userInfo?.isOnline ? 'success' : 'info'"
              size="small"
            >
              {{ userInfo?.isOnline ? "在线" : "离线" }}
            </el-tag>
          </div>
        </div>
      </div>

      <div class="profile-content">
        <div class="info-section">
          <h3 class="section-title">基本信息</h3>
          <el-descriptions :column="1" border>
            <el-descriptions-item label="用户名">
              {{ userInfo?.userName }}
            </el-descriptions-item>
            <el-descriptions-item label="邮箱">
              {{ userInfo?.email }}
            </el-descriptions-item>
            <el-descriptions-item label="角色">
              <el-tag type="primary" effect="plain">{{
                userInfo?.role
              }}</el-tag>
            </el-descriptions-item>
            <el-descriptions-item label="最后登录时间">
              {{ formatDate(userInfo?.lastLoginTime) }}
            </el-descriptions-item>
          </el-descriptions>
        </div>

        <div class="stats-section">
          <h3 class="section-title">活动统计</h3>
          <div class="stats-grid">
            <div class="stat-item">
              <div class="stat-value">{{ userStats?.postCount || 0 }}</div>
              <div class="stat-label">发帖数</div>
            </div>
            <div class="stat-item">
              <div class="stat-value">{{ userStats?.replyCount || 0 }}</div>
              <div class="stat-label">回复数</div>
            </div>
            <div class="stat-item">
              <div class="stat-value">{{ userStats?.likeCount || 0 }}</div>
              <div class="stat-label">获赞数</div>
            </div>
            <div class="stat-item">
              <div class="stat-value">{{ userStats?.experience || 0 }}</div>
              <div class="stat-label">经验值</div>
            </div>
          </div>
          <div class="level-info">
            <div class="level-text">
              <span class="current-level"
                >当前等级: Lv.{{ userStats?.level || 1 }}</span
              >
              <span class="next-level"
                >距离下一级还需:
                {{ userStats?.nextLevelExperience || 0 }} 经验</span
              >
            </div>
            <el-progress
              :percentage="calculateProgress"
              :format="() => ''"
              :stroke-width="10"
              class="level-progress"
            />
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from "vue";
import { getUserStats } from "@/api/auth";

const userInfo = ref(null);
const userStats = ref(null);

const loadUserInfo = async () => {
  userInfo.value = JSON.parse(localStorage.getItem("userInfo"));
};

const loadUserStats = async () => {
  try {
    const res = await getUserStats();
    if (res.code === 200) {
      userStats.value = res.data;
    }
  } catch (error) {
    console.error("Get user stats error:", error);
  }
};

const formatDate = (dateString) => {
  if (!dateString) return "";
  const date = new Date(dateString);
  return date.toLocaleString("zh-CN", {
    year: "numeric",
    month: "2-digit",
    day: "2-digit",
    hour: "2-digit",
    minute: "2-digit",
    second: "2-digit",
  });
};

onMounted(() => {
  loadUserInfo();
  loadUserStats();
});
</script>

<style scoped>
.profile-page {
  padding: 24px;
  min-height: calc(100vh - 60px);
  background-color: var(--background-color);
}

.profile-container {
  max-width: 800px;
  margin: 0 auto;
  background: white;
  border-radius: 8px;
  box-shadow: var(--box-shadow);
  overflow: hidden;
}

.profile-header {
  text-align: center;
  position: relative;
}

.cover-image {
  height: 200px;
  background: linear-gradient(135deg, #bfddb1, #badbaa, #b5cea8);
}

.avatar-wrapper {
  position: relative;
  margin-top: -50px;
  padding: 0 32px 32px;
}

.nickname {
  margin: 16px 0 8px;
  color: var(--text-primary);
  font-size: 24px;
}

.user-status {
  margin-top: 8px;
}

.profile-content {
  padding: 32px;
  display: grid;
  gap: 32px;
}

.section-title {
  color: var(--text-primary);
  font-size: 18px;
  margin-bottom: 16px;
  font-weight: 500;
}

.stats-grid {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 16px;
}

.stat-item {
  background: var(--background-light);
  padding: 16px;
  border-radius: 8px;
  text-align: center;
}

.stat-value {
  font-size: 24px;
  font-weight: 500;
  color: var(--primary-color);
}

.stat-label {
  margin-top: 8px;
  color: var(--text-secondary);
  font-size: 14px;
}

:deep(.el-descriptions) {
  padding: 16px;
  background: var(--background-light);
  border-radius: 8px;
}

:deep(.el-descriptions__cell) {
  padding: 16px 24px;
}

:deep(.el-descriptions__label) {
  color: var(--text-secondary);
  font-weight: normal;
}

:deep(.el-descriptions__content) {
  color: var(--text-primary);
}

.level-info {
  margin-top: 24px;
  padding: 16px;
  background: var(--background-light);
  border-radius: 8px;
}

.level-text {
  display: flex;
  justify-content: space-between;
  margin-bottom: 12px;
  color: var(--text-secondary);
  font-size: 14px;
}

.current-level {
  color: var(--primary-color);
  font-weight: 500;
}

.level-progress {
  margin-top: 8px;
}

:deep(.el-progress-bar__outer) {
  background-color: #e9ecef;
}

:deep(.el-progress-bar__inner) {
  background-color: var(--primary-color);
}
</style> 