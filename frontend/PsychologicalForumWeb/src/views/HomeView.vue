<script setup>
import { ref, onMounted, computed } from "vue";
import { useRouter } from "vue-router";
import {
  getRecommendedSections,
  getRecentPosts,
  getHotPosts,
  getPosts,
  getForumStats,
  getActiveUsers,
  getAnnouncements,
} from "@/api/forum";
import { formatDistanceToNow } from "date-fns";
import { zhCN } from "date-fns/locale";
import { Search } from "@element-plus/icons-vue";

const router = useRouter();
const recommendedSections = ref([]);
const recentPosts = ref([]);
const hotPosts = ref([]);
const recentTotal = ref(0);
const hotTotal = ref(0);
const currentRecentPage = ref(1);
const currentHotPage = ref(1);
const pageSize = ref(10);
const searchKeyword = ref("");
const hotSearchPosts = computed(() => hotPosts.value.slice(0, 5));
const searchResults = ref([]);
const searchTotal = ref(0);
const currentSearchPage = ref(1);
const showSearchResults = ref(false);
const forumStats = ref({});
const activeUsers = ref([]);
const announcements = ref([]);

const formatDate = (date) => {
  if (!date) return "未知时间";
  try {
    return formatDistanceToNow(new Date(date), {
      addSuffix: true,
      locale: zhCN,
    });
  } catch (error) {
    console.error("Invalid date format:", date);
    return "未知时间";
  }
};

const loadRecentPosts = async (page = 1) => {
  try {
    const res = await getRecentPosts({
      pageIndex: page,
      pageSize: pageSize.value,
    });
    if (res.code === 200) {
      recentPosts.value = res.data.items;
      recentTotal.value = res.data.totalCount;
      currentRecentPage.value = page;
    }
  } catch (error) {
    console.error("Load recent posts error:", error);
  }
};

const loadHotPosts = async (page = 1) => {
  try {
    const res = await getHotPosts({
      pageIndex: page,
      pageSize: pageSize.value,
    });
    if (res.code === 200) {
      hotPosts.value = res.data.items;
      hotTotal.value = res.data.totalCount;
      currentHotPage.value = page;
    }
  } catch (error) {
    console.error("Load hot posts error:", error);
  }
};

const loadSearchResults = async (page = 1) => {
  if (!searchKeyword.value.trim()) return;

  try {
    const res = await getPosts({
      keyword: searchKeyword.value,
      pageIndex: page,
      pageSize: pageSize.value,
    });

    if (res.code === 200) {
      searchResults.value = res.data.items;
      searchTotal.value = res.data.totalCount;
      currentSearchPage.value = page;
      showSearchResults.value = true;
    }
  } catch (error) {
    console.error("Search error:", error);
  }
};

const loadData = async () => {
  try {
    // 加载推荐板块
    const sectionsRes = await getRecommendedSections();
    if (sectionsRes.code === 200) {
      recommendedSections.value = sectionsRes.data;
    }

    await Promise.all([loadRecentPosts(), loadHotPosts()]);

    // 加载右侧边栏数据
    const [statsRes, usersRes, announcementsRes] = await Promise.all([
      getForumStats(),
      getActiveUsers(),
      getAnnouncements(),
    ]);

    if (statsRes.code === 200) {
      forumStats.value = statsRes.data;
    }
    if (usersRes.code === 200) {
      activeUsers.value = usersRes.data;
    }
    if (announcementsRes.code === 200) {
      announcements.value = announcementsRes.data;
    }
  } catch (error) {
    console.error("Load data error:", error);
  }
};

const handleSearch = async () => {
  loadSearchResults(1);
};

const goToPost = (post) => {
  router.push({
    path: `/forums/${post.sectionId}/topics/${post.id}`,
  });
};

const goToSection = (section) => {
  router.push({
    path: `/forums/${section.id}`,
  });
};

onMounted(loadData);
</script>

<template>
  <div class="home">
    <!-- 搜索区域 -->
    <div class="search-section">
      <div class="search-container">
        <div class="search-box">
          <el-input
            v-model="searchKeyword"
            placeholder="搜索你感兴趣的内容..."
            clearable
            @keyup.enter="handleSearch"
          >
            <template #prefix>
              <el-icon><Search /></el-icon>
            </template>
            <template #append>
              <el-button type="primary" @click="handleSearch">搜索</el-button>
            </template>
          </el-input>
        </div>
        <div class="hot-tags">
          <span class="tag-label">热门推荐：</span>
          <div class="tag-list">
            <el-tag
              v-for="post in hotSearchPosts"
              :key="post.id"
              @click="goToPost(post)"
              class="hot-tag"
              effect="plain"
            >
              {{ post.title }}
            </el-tag>
          </div>
        </div>
      </div>
    </div>

    <div class="home-layout">
      <!-- 左侧主要内容 -->
      <div class="main-content">
        <!-- 搜索结果 -->
        <div v-if="showSearchResults" class="section-block search-results">
          <div class="section-header">
            <h2>
              <el-icon><Search /></el-icon>
              搜索结果
            </h2>
            <el-button text @click="showSearchResults = false">返回</el-button>
          </div>
          <div class="section-content">
            <div v-if="searchResults.length > 0" class="post-list">
              <div
                v-for="post in searchResults"
                :key="post.id"
                class="post-item search-item"
                @click="goToPost(post)"
              >
                <div class="post-title">{{ post.title }}</div>
                <div class="post-summary" v-html="post.summary"></div>
                <div class="post-meta">
                  <span class="section-name">{{ post.sectionName }}</span>
                  <span class="author">{{ post.authorNickName }}</span>
                  <span class="time">{{ formatDate(post.createTime) }}</span>
                  <div class="post-stats">
                    <span
                      ><el-icon><View /></el-icon> {{ post.viewCount }}</span
                    >
                    <span
                      ><el-icon><ChatRound /></el-icon>
                      {{ post.commentCount }}</span
                    >
                    <span
                      ><el-icon><Star /></el-icon> {{ post.likeCount }}</span
                    >
                  </div>
                </div>
              </div>
              <div class="pagination-wrapper">
                <el-pagination
                  v-model:current-page="currentSearchPage"
                  :page-size="pageSize"
                  :total="searchTotal"
                  :background="true"
                  layout="prev, pager, next"
                  @current-change="loadSearchResults"
                />
              </div>
            </div>
            <div v-else class="no-results">
              <el-empty description="没有找到相关内容" />
            </div>
          </div>
        </div>

        <!-- 推荐板块 -->
        <div class="section-block recommended">
          <div class="section-header">
            <h2>
              <el-icon><Star /></el-icon>
              推荐板块
            </h2>
            <el-button text @click="$router.push('/forums')">更多</el-button>
          </div>
          <div class="section-content">
            <div class="recommended-sections">
              <div
                v-for="section in recommendedSections"
                :key="section.id"
                class="section-card"
                @click="goToSection(section)"
              >
                <img
                  :src="section.iconUrl"
                  :alt="section.name"
                  class="section-icon"
                />
                <div class="section-info">
                  <h3>{{ section.name }}</h3>
                  <p>{{ section.description }}</p>
                  <div class="section-stats">
                    <span>今日: {{ section.todayPostCount }}</span>
                    <span>总帖: {{ section.postCount }}</span>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- 最新回复 -->
        <div class="section-block latest">
          <div class="section-header">
            <h2>
              <el-icon><Timer /></el-icon>
              最新回复
            </h2>
            <el-button text @click="$router.push('/forums')">更多</el-button>
          </div>
          <div class="section-content">
            <div class="post-list">
              <div
                v-for="post in recentPosts"
                :key="post.id"
                class="post-item"
                @click="goToPost(post)"
              >
                <div class="post-title">{{ post.title }}</div>
                <div class="post-meta">
                  <span class="section-name">{{ post.sectionName }}</span>
                  <span class="author">{{ post.authorNickName }}</span>
                  <span class="time">{{ formatDate(post.createTime) }}</span>
                </div>
              </div>
            </div>
            <div class="pagination-wrapper">
              <el-pagination
                v-model:current-page="currentRecentPage"
                :page-size="pageSize"
                :total="recentTotal"
                :background="true"
                layout="prev, pager, next"
                @current-change="loadRecentPosts"
              />
            </div>
          </div>
        </div>

        <!-- 热门主题 -->
        <div class="section-block hot">
          <div class="section-header">
            <h2>
              <el-icon><TrendCharts /></el-icon>
              热门主题
            </h2>
            <el-button text @click="$router.push('/forums')">更多</el-button>
          </div>
          <div class="section-content">
            <div class="post-list">
              <div
                v-for="post in hotPosts"
                :key="post.id"
                class="post-item"
                @click="goToPost(post)"
              >
                <div class="post-title">{{ post.title }}</div>
                <div class="post-meta">
                  <span class="section-name">{{ post.sectionName }}</span>
                  <span class="author">{{ post.authorNickName }}</span>
                  <span class="time">{{ formatDate(post.createTime) }}</span>
                </div>
              </div>
            </div>
            <div class="pagination-wrapper">
              <el-pagination
                v-model:current-page="currentHotPage"
                :page-size="pageSize"
                :total="hotTotal"
                :background="true"
                layout="prev, pager, next"
                @current-change="loadHotPosts"
              />
            </div>
          </div>
        </div>
      </div>

      <!-- 右侧边栏 -->
      <div class="sidebar">
        <!-- 论坛数据统计 -->
        <div class="stats-card">
          <h3>论坛统计</h3>
          <div class="stats-grid">
            <div class="stat-item">
              <div class="stat-value">{{ forumStats.todayPostCount }}</div>
              <div class="stat-label">今日发帖</div>
            </div>
            <div class="stat-item">
              <div class="stat-value">{{ forumStats.totalPostCount }}</div>
              <div class="stat-label">总帖数</div>
            </div>
            <div class="stat-item">
              <div class="stat-value">{{ forumStats.memberCount }}</div>
              <div class="stat-label">会员数</div>
            </div>
            <div class="stat-item">
              <div class="stat-value">{{ forumStats.onlineCount }}</div>
              <div class="stat-label">在线人数</div>
            </div>
          </div>
        </div>

        <!-- 论坛日历 -->
        <div class="calendar-card">
          <h3>论坛日历</h3>
          <el-calendar class="forum-calendar" />
        </div>

        <!-- 活跃用户 -->
        <div class="active-users-card">
          <h3>活跃用户</h3>
          <div class="user-list">
            <div v-for="user in activeUsers" :key="user.id" class="user-item">
              <el-avatar :size="40" :src="user.avatarUrl" />
              <div class="user-info">
                <div class="user-name">{{ user.nickName }}</div>
                <div class="user-stats">发帖 {{ user.postCount }}</div>
              </div>
            </div>
          </div>
        </div>

        <!-- 论坛公告 -->
        <div class="announcement-card">
          <h3>论坛公告</h3>
          <div class="announcement-list">
            <div
              v-for="announcement in announcements"
              :key="announcement.id"
              class="announcement-item"
            >
              <el-icon><Bell /></el-icon>
              <div class="announcement-content">
                <div class="announcement-title">{{ announcement.title }}</div>
                <div class="announcement-text">{{ announcement.content }}</div>
                <div class="announcement-time">
                  {{ formatDate(announcement.createTime) }}
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.home-layout {
  display: grid;
  grid-template-columns: minmax(0, 1fr) 320px;
  gap: 24px;
  max-width: 1280px;
  margin: 0 auto;
  padding: 24px;
}

.sidebar > * {
  background: white;
  border-radius: 12px;
  padding: 20px;
  margin-bottom: 24px;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.08);
}

.sidebar h3 {
  font-size: 16px;
  font-weight: 600;
  margin-bottom: 16px;
  color: #2c3e50;
  border-bottom: 1px solid #ebeef5;
  padding-bottom: 12px;
}

.stats-grid {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 16px;
}

.stat-item {
  text-align: center;
  padding: 12px;
  background: #f8f9fa;
  border-radius: 6px;
}

.stat-value {
  font-size: 20px;
  font-weight: 600;
  color: var(--primary-color);
}

.stat-label {
  font-size: 13px;
  color: #606266;
  margin-top: 4px;
}

.forum-calendar {
  :deep(.el-calendar__body) {
    padding: 8px;
  }
}

.user-list {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.user-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 8px;
  border-radius: 6px;
  transition: background-color 0.3s;
}

.user-item:hover {
  background: #f5f7fa;
}

.user-info {
  flex: 1;
}

.user-name {
  font-weight: 500;
  color: #2c3e50;
}

.user-stats {
  font-size: 12px;
  color: #909399;
}

.announcement-list {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.announcement-item {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 8px;
  font-size: 14px;
  color: #606266;
}

.announcement-item .el-icon {
  color: var(--primary-color);
}

.section-block {
  background: white;
  border-radius: 12px;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.08);
  margin-bottom: 24px;
  overflow: hidden;
}

.section-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 16px 20px;
  border-bottom: 1px solid #ebeef5;
  background: #f8f9fa;
}

.section-header h2 {
  font-size: 18px;
  font-weight: 600;
  color: #2c3e50;
  margin: 0;
  display: flex;
  align-items: center;
  gap: 8px;
}

.section-header .el-icon {
  font-size: 20px;
  color: var(--primary-color);
}

.section-content {
  padding: 20px;
}

.recommended-sections {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 20px;
  padding: 20px;
}

.section-card {
  display: flex;
  flex-direction: column;
  align-items: center;
  text-align: center;
  gap: 16px;
  padding: 24px;
  border-radius: 12px;
  background: white;
  border: 1px solid #ebeef5;
  cursor: pointer;
  transition: all 0.3s ease;
}

.section-card:hover {
  transform: translateY(-2px);
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
  border-color: var(--primary-color);
}

.section-icon {
  width: 64px;
  height: 64px;
  object-fit: cover;
}

.section-info {
  width: 100%;
}

.section-info h3 {
  font-size: 18px;
  font-weight: 600;
  color: #2c3e50;
  margin: 0 0 8px;
}

.section-info p {
  font-size: 14px;
  color: #606266;
  margin: 0 0 16px;
  line-height: 1.5;
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

.section-stats {
  display: flex;
  justify-content: center;
  gap: 16px;
  font-size: 13px;
  color: #909399;
}

.section-stats span {
  background: #f8f9fa;
  padding: 4px 12px;
  border-radius: 12px;
}

.post-item {
  padding: 16px;
  border-radius: 8px;
  border: 1px solid #ebeef5;
  transition: all 0.3s ease;
  cursor: pointer;
  margin-bottom: 12px;
  background-color: #fff;
}

.post-item:hover {
  background: #f0f7ff;
  border-color: #c6e2ff;
  transform: translateY(-2px);
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.05);
}

.post-title {
  font-size: 16px;
  font-weight: 500;
  color: #2c3e50;
  margin-bottom: 8px;
  line-height: 1.5;
}

.post-meta {
  display: flex;
  align-items: center;
  gap: 16px;
  color: #909399;
  font-size: 13px;
  padding-top: 8px;
  border-top: 1px dashed #ebeef5;
}

.section-name {
  color: var(--primary-color);
  font-weight: 500;
}

.pagination-wrapper {
  margin-top: 20px;
  display: flex;
  justify-content: center;
  padding-top: 20px;
  border-top: 1px solid #ebeef5;
}

.search-section {
  background: rgba(255, 255, 255, 0.9);
  padding: 24px 0;
  margin-bottom: 24px;
  border-bottom: 1px solid #ebeef5;
  backdrop-filter: blur(10px);
}

.search-container {
  max-width: 1280px;
  margin: 0 auto;
  padding: 0 24px;
}

.search-box {
  max-width: 600px;
  margin: 0 auto 16px;
}

.hot-tags {
  max-width: 800px;
  margin: 0 auto;
  display: flex;
  align-items: center;
  gap: 12px;
}

.tag-label {
  color: #909399;
  font-size: 14px;
  white-space: nowrap;
}

.tag-list {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
}

.hot-tag {
  cursor: pointer;
  transition: all 0.3s ease;
}

.hot-tag:hover {
  transform: translateY(-2px);
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

:deep(.el-input-group__append) {
  padding: 0;
  .el-button {
    margin: 0;
    border: none;
    height: 32px;
    padding: 0 20px;
  }
}

:deep(.el-input__wrapper) {
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.04);
}

.search-item {
  background: #fff;
  padding: 20px;
}

.post-summary {
  color: #606266;
  font-size: 14px;
  line-height: 1.6;
  margin: 12px 0;
  overflow: hidden;
  text-overflow: ellipsis;
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
}

.post-stats {
  display: flex;
  gap: 16px;
  color: #909399;
}

.post-stats span {
  display: flex;
  align-items: center;
  gap: 4px;
}

.no-results {
  padding: 40px 0;
}

.announcement-content {
  flex: 1;
}

.announcement-title {
  font-weight: 500;
  color: #2c3e50;
  margin-bottom: 4px;
}

.announcement-text {
  font-size: 13px;
  color: #606266;
  line-height: 1.5;
}

.announcement-time {
  font-size: 12px;
  color: #909399;
  margin-top: 4px;
}
</style>

