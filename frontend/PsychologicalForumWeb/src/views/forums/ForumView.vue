<template>
  <div class="forum-view">
    <div class="container">
      <bread-crumb :breadcrumbs="breadcrumbs" />

      <div class="forum-header">
        <div class="forum-info">
          <h2>{{ currentSection?.name }}</h2>
          <p class="description">{{ currentSection?.description }}</p>
        </div>
        <el-button type="primary" @click="showCreatePost" v-if="token">
          发布帖子
        </el-button>
      </div>

      <div class="forum-content">
        <div class="filter-bar">
          <div class="filter-left">
            <el-input
              v-model="keyword"
              placeholder="搜索帖子..."
              clearable
              @input="handleSearch"
            >
              <template #prefix>
                <el-icon><Search /></el-icon>
              </template>
            </el-input>
          </div>
          <div class="filter-right">
            <el-select
              v-model="sortBy"
              placeholder="排序方式"
              class="sort-select"
              @change="handleSortChange"
            >
              <el-option label="最新发布" :value="0" />
              <el-option label="最多评论" :value="1" />
              <el-option label="最多浏览" :value="2" />
            </el-select>
          </div>
        </div>

        <div
          class="topic-list"
          v-infinite-scroll="loadMore"
          :infinite-scroll-disabled="loading || noMore"
          :infinite-scroll-distance="10"
        >
          <div v-for="topic in topics" :key="topic.id" class="topic-card">
            <div class="topic-author">
              <el-avatar :src="topic.authorAvatar" :size="48" />
              <span class="author-name">{{ topic.authorNickName }}</span>
            </div>
            <div class="topic-content">
              <div class="topic-header">
                <span class="topic-type" :class="getPostTypeClass(topic.type)">
                  <el-icon>
                    <component :is="getPostTypeIcon(topic.type)"></component>
                  </el-icon>
                  {{ getPostTypeText(topic.type) }}
                </span>
                <template v-if="currentSection">
                  <router-link
                    :to="`/forums/${route.params.id}/topics/${topic.id}`"
                    class="topic-title"
                  >
                    {{ topic.title }}
                  </router-link>
                </template>
              </div>
              <p class="topic-excerpt">{{ formatSummary(topic.summary) }}</p>
              <div class="topic-meta">
                <span class="meta-item">
                  <el-icon><View /></el-icon>
                  {{ topic.viewCount }} 浏览
                </span>
                <span class="meta-item">
                  <el-icon><ChatRound /></el-icon>
                  {{ topic.commentCount }} 评论
                </span>
                <span class="meta-item">
                  <el-icon><Timer /></el-icon>
                  {{ formatDate(topic.createTime) }}
                </span>
                <span class="topic-tags" v-if="topic.tags && topic.tags.length">
                  <el-tag
                    v-for="tag in topic.tags"
                    :key="tag"
                    size="small"
                    class="tag-item"
                  >
                    {{ tag }}
                  </el-tag>
                </span>
              </div>
            </div>
          </div>
          <div v-if="loading" class="loading-more">
            <el-icon class="is-loading"><Loading /></el-icon>
            <span>加载中...</span>
          </div>
          <div v-if="noMore" class="no-more">没有更多内容了</div>
        </div>
      </div>
    </div>

    <CreatePost
      v-model:visible="createPostVisible"
      :sectionId="currentSection?.id"
      @success="handlePostSuccess"
    />
  </div>
</template>

<script setup>
import { ref, onMounted, computed, watchEffect } from "vue";
import { useRoute, useRouter } from "vue-router";
import { debounce } from "lodash-es";
import {
  Edit,
  View,
  ChatRound,
  Timer,
  QuestionFilled,
  Share,
  ChatDotRound,
  Memo,
  Search,
  Loading,
  DataLine,
  Calendar,
  Bell,
} from "@element-plus/icons-vue";
import BreadCrumb from "@/components/common/BreadCrumb.vue";
import CreatePost from "@/components/forums/CreatePost.vue";
import { getSectionDetail, getPosts } from "@/api/forum";
import { ElMessage } from "element-plus";
import { formatDistanceToNow } from "date-fns";
import { zhCN } from "date-fns/locale";

const route = useRoute();
const router = useRouter();
const currentSection = ref(null);
const parentSection = ref(null);
const token = ref(localStorage.getItem("token"));
const createPostVisible = ref(false);

// 从路由状态获取版块信息
watchEffect(() => {
  const state = router.currentRoute.value.state;
  if (state) {
    currentSection.value = state.currentSection;
    parentSection.value = state.parentSection;
  }
});

// 面包屑导航
const breadcrumbs = computed(() =>
  [
    { path: "/forums", title: "论坛" },
    currentSection.value && {
      path: `/forums/${route.params.id}`,
      title: currentSection.value.name,
    },
  ].filter(Boolean)
);

// 新增帖子类型
const postType = ref("discussion");

// 修改帖子数据结构
const topics = ref([]);
const loading = ref(false);
const noMore = ref(false);
const pageIndex = ref(1);
const pageSize = ref(10);
const keyword = ref("");
const sortBy = ref(0);
const postTypes = ref([]);

// 加载帖子列表
const loadPosts = async (reset = false) => {
  if (loading.value) return;

  try {
    loading.value = true;
    if (reset) {
      pageIndex.value = 1;
      topics.value = [];
      noMore.value = false;
    }

    const res = await getPosts({
      sectionId: route.params.id,
      keyword: keyword.value,
      sortBy: sortBy.value,
      pageIndex: pageIndex.value,
      pageSize: pageSize.value,
    });

    if (res.code === 200) {
      if (res.data.items.length < pageSize.value) {
        noMore.value = true;
      }

      topics.value.push(...res.data.items);
      pageIndex.value++;
    }
  } catch (error) {
    console.error("Load posts error:", error);
    ElMessage.error("加载帖子列表失败");
  } finally {
    loading.value = false;
  }
};

const loadMore = () => {
  if (!noMore.value) {
    loadPosts();
  }
};

const handleSearch = debounce(() => {
  loadPosts(true);
}, 300);

const handleSortChange = () => {
  loadPosts(true);
};

const formatDate = (date) => {
  return formatDistanceToNow(new Date(date), {
    addSuffix: true,
    locale: zhCN,
  });
};

const getPostTypeClass = (type) => {
  console.log(type);
  const typeMap = {
    0: "normal",
    1: "question",
    2: "experience",
    3: "test",
    4: "activity",
    5: "announcement",
  };
  return typeMap[type] || "normal";
};

const getPostTypeText = (type) => {
  const typeMap = {
    0: "普通帖子",
    1: "提问求助",
    2: "经验分享",
    3: "心理测试",
    4: "活动",
    5: "公告",
  };
  return typeMap[type] || "普通帖子";
};

const getPostTypeIcon = (type) => {
  const iconMap = {
    0: ChatRound, // 普通帖子
    1: QuestionFilled, // 提问求助
    2: Share, // 经验分享
    3: DataLine, // 心理测试
    4: Calendar, // 活动
    5: Bell, // 公告
  };
  return iconMap[type] || ChatRound;
};

// 处理发帖提交
const handlePostSubmit = (postData) => {
  console.log("提交帖子:", postData);
  // 提交帖子逻辑
};

const showCreatePost = () => {
  createPostVisible.value = true;
};

const handlePostSuccess = () => {
  // 重置并重新加载帖子列表
  pageIndex.value = 1;
  topics.value = [];
  noMore.value = false;
  loadPosts();
  ElMessage.success("发布成功");
};

// 加载板块数据
const loadSectionData = async () => {
  try {
    const res = await getSectionDetail(route.params.id);
    if (res.code === 200) {
      currentSection.value = res.data;
    }
  } catch (error) {
    console.error("Load section data error:", error);
    ElMessage.error("加载板块信息失败");
  }
};

// 处理摘要，去除 HTML 标签
const formatSummary = (html) => {
  if (!html) return "";
  // 先将 HTML 转换为纯文本
  const div = document.createElement("div");
  div.innerHTML = html;
  const text = div.textContent || div.innerText || "";
  // 限制长度，保留前 200 个字符
  return text.length > 200 ? text.slice(0, 200) + "..." : text;
};

onMounted(() => {
  loadSectionData();
  loadPosts();
});
</script>

<style scoped>
.forum-view {
  padding: 30px 0 60px;
}

.forum-header {
  background: white;
  padding: 30px;
  border-radius: 12px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
  margin-bottom: 24px;
  border: 1px solid #ebeef5;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.forum-info h2 {
  margin-bottom: 8px;
  color: var(--text-primary);
}

.description {
  color: var(--text-secondary);
}

.filter-bar {
  background: white;
  padding: 20px;
  border-radius: 12px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
  margin-bottom: 24px;
  display: flex;
  justify-content: space-between;
  align-items: center;
  border: 1px solid #ebeef5;
}

.sort-select {
  width: 140px;
}

.topic-card {
  background: white;
  padding: 24px;
  border-radius: 12px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
  margin-bottom: 20px;
  display: flex;
  gap: 24px;
  transition: all 0.3s ease;
  border: 1px solid #ebeef5;
}

.topic-card:hover {
  transform: translateY(-2px);
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
}

.topic-author {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 8px;
}

.author-name {
  font-size: 14px;
  color: #5e6d82;
}

.topic-content {
  flex: 1;
}

.topic-header {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-bottom: 12px;
}

.topic-type {
  padding: 4px 12px;
  border-radius: 20px;
  font-size: 13px;
  font-weight: 500;
  display: inline-flex;
  align-items: center;
  gap: 4px;
}

.topic-type.question {
  background-color: #fef0f0;
  color: #f56c6c;
  border: 1px solid #fde2e2;
}

.topic-type.normal {
  background-color: #f4f4f5;
  color: #909399;
  border: 1px solid #e9e9eb;
}

.topic-type.experience {
  background-color: #f0f9eb;
  color: #67c23a;
  border: 1px solid #e1f3d8;
}

.topic-type.test {
  background-color: #fdf6ec;
  color: #e6a23c;
  border: 1px solid #faecd8;
}

.topic-type.activity {
  background-color: #ecf5ff;
  color: #409eff;
  border: 1px solid #d9ecff;
}

.topic-type.announcement {
  background-color: #f4f4f5;
  color: #909399;
  border: 1px solid #e9e9eb;
  font-weight: bold;
}

.topic-title {
  font-size: 18px;
  color: #2c3e50;
  text-decoration: none;
  font-weight: 500;
}

.topic-title:hover {
  color: #409eff;
}

.topic-excerpt {
  color: #5e6d82;
  font-size: 14px;
  line-height: 1.6;
  margin: 12px 0;
  max-height: 66px;
  overflow: hidden;
  display: -webkit-box;
  -webkit-box-orient: vertical;
  -webkit-line-clamp: 3;
  text-overflow: ellipsis;
}

.topic-meta {
  display: flex;
  gap: 24px;
}

.meta-item {
  display: flex;
  align-items: center;
  gap: 6px;
  color: #909399;
  font-size: 13px;
}

.pagination-wrapper {
  background: white;
  padding: 20px;
  border-radius: 12px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
  margin-top: 24px;
  display: flex;
  justify-content: center;
  border: 1px solid #ebeef5;
}

.topic-tags {
  margin-left: auto;
}

.tag-item {
  margin-left: 8px;
}

.loading-more {
  text-align: center;
  padding: 20px 0;
  color: var(--text-secondary);
}

.no-more {
  text-align: center;
  padding: 20px 0;
  color: var(--text-secondary);
  font-size: 14px;
}
</style> 