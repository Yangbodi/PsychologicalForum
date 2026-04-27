<template>
  <div class="post-detail">
    <div class="container">
      <bread-crumb :breadcrumbs="breadcrumbs" />

      <div class="post-container">
        <div class="post-header">
          <div class="post-title">
            <span class="post-type" :class="getPostTypeClass(post?.type)">
              <el-icon>
                <component :is="getPostTypeIcon(post?.type)"></component>
              </el-icon>
              {{ getPostTypeText(post?.type) }}
            </span>
            <h1>{{ post?.title }}</h1>
          </div>
          <div class="post-meta">
            <div class="author-info">
              <el-avatar :src="post?.authorAvatar" :size="40" />
              <span class="author-name">{{ post?.authorNickName }}</span>
            </div>
            <div class="post-stats">
              <span class="stat-item">
                <el-icon><View /></el-icon>
                {{ post?.viewCount }} 浏览
              </span>
              <span class="stat-item">
                <el-icon><ChatRound /></el-icon>
                {{ post?.commentCount }} 评论
              </span>
              <span class="stat-item">
                <el-icon><Timer /></el-icon>
                {{ formatDate(post?.createTime) }}
              </span>
            </div>
          </div>
          <div class="post-tags" v-if="post?.tags?.length">
            <el-tag
              v-for="tag in post.tags"
              :key="tag"
              size="small"
              class="tag-item"
            >
              {{ tag }}
            </el-tag>
          </div>
        </div>

        <div class="post-content" v-html="post?.content"></div>

        <div class="post-actions">
          <el-button type="primary" plain>
            <el-icon><ThumbsUp /></el-icon>
            点赞 {{ post?.likeCount }}
          </el-button>
          <el-button type="primary" plain>
            <el-icon><Share /></el-icon>
            分享
          </el-button>
        </div>

        <div class="comments-section">
          <h3 class="comments-title">评论 ({{ post?.commentCount }})</h3>
          <div v-if="post?.comments?.length" class="comments-list">
            <!-- 评论列表 -->
          </div>
          <div v-else class="no-comments">暂无评论，来说两句吧~</div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from "vue";
import { useRoute } from "vue-router";
import BreadCrumb from "@/components/common/BreadCrumb.vue";
import { getPostDetail } from "@/api/forum";
import { ElMessage } from "element-plus";
import { formatDistanceToNow } from "date-fns";
import { zhCN } from "date-fns/locale";
import {
  View,
  ChatRound,
  Timer,
  ThumbsUp,
  Share,
  QuestionFilled,
  ChatDotRound,
  DataLine,
  Calendar,
  Bell,
} from "@element-plus/icons-vue";

const route = useRoute();
const post = ref(null);

// 面包屑数据
const breadcrumbs = ref([
  { path: "/forums", title: "社区论坛" },
  { path: "", title: "加载中..." },
  { path: "", title: "加载中..." },
]);

const loadPostDetail = async () => {
  try {
    const res = await getPostDetail(route.params.id);
    post.value = res.data;

    // 更新面包屑
    breadcrumbs.value[1] = {
      path: `/forums/${route.params.name}`,
      title: post.value.section.label,
    };
    breadcrumbs.value[2] = {
      path: route.fullPath,
      title: post.value.title,
    };
  } catch (error) {
    console.error("Load post detail error:", error);
    ElMessage.error("加载帖子详情失败");
  }
};

const formatDate = (date) => {
  return formatDistanceToNow(new Date(date), {
    addSuffix: true,
    locale: zhCN,
  });
};

const getPostTypeClass = (type) => {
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
    0: ChatDotRound, // 普通帖子
    1: QuestionFilled, // 提问求助
    2: Share, // 经验分享
    3: DataLine, // 心理测试
    4: Calendar, // 活动
    5: Bell, // 公告
  };
  return iconMap[type] || ChatDotRound;
};

onMounted(() => {
  loadPostDetail();
});
</script>

<style scoped>
.post-detail {
  padding: 30px 0 60px;
}

.post-container {
  background: white;
  padding: 40px;
  border-radius: 12px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
  border: 1px solid #ebeef5;
}

.post-header {
  margin-bottom: 30px;
  padding-bottom: 20px;
  border-bottom: 1px solid #ebeef5;
}

.post-title {
  margin-bottom: 20px;
}

.post-title h1 {
  font-size: 24px;
  color: var(--text-primary);
  margin-top: 12px;
}

.post-type {
  padding: 4px 12px;
  border-radius: 20px;
  font-size: 13px;
  font-weight: 500;
  display: inline-flex;
  align-items: center;
  gap: 4px;
}

/* 复用帖子类型样式 */
.post-type.normal {
  background-color: #f4f4f5;
  color: #909399;
  border: 1px solid #e9e9eb;
}

.post-type.question {
  background-color: #fef0f0;
  color: #f56c6c;
  border: 1px solid #fde2e2;
}

.post-type.experience {
  background-color: #f0f9eb;
  color: #67c23a;
  border: 1px solid #e1f3d8;
}

.post-type.test {
  background-color: #fdf6ec;
  color: #e6a23c;
  border: 1px solid #faecd8;
}

.post-type.activity {
  background-color: #ecf5ff;
  color: #409eff;
  border: 1px solid #d9ecff;
}

.post-type.announcement {
  background-color: #f4f4f5;
  color: #909399;
  border: 1px solid #e9e9eb;
  font-weight: bold;
}

.post-meta {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 16px;
}

.author-info {
  display: flex;
  align-items: center;
  gap: 12px;
}

.author-name {
  font-size: 15px;
  color: var(--text-primary);
}

.post-stats {
  display: flex;
  gap: 24px;
}

.stat-item {
  display: flex;
  align-items: center;
  gap: 6px;
  color: var(--text-secondary);
  font-size: 14px;
}

.post-tags {
  display: flex;
  gap: 8px;
}

.post-content {
  font-size: 16px;
  line-height: 1.8;
  color: var(--text-primary);
  margin-bottom: 40px;
}

.post-actions {
  display: flex;
  gap: 16px;
  justify-content: center;
  margin-bottom: 40px;
  padding-bottom: 30px;
  border-bottom: 1px solid #ebeef5;
}

.comments-title {
  font-size: 18px;
  color: var(--text-primary);
  margin-bottom: 24px;
}

.no-comments {
  text-align: center;
  color: var(--text-secondary);
  padding: 40px 0;
  font-size: 14px;
}
</style> 