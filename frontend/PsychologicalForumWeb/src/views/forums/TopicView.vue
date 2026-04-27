<template>
  <div class="topic-view">
    <div class="container">
      <bread-crumb :breadcrumbs="breadcrumbs" />

      <div class="topic-container">
        <!-- 帖子标题区 -->
        <div class="topic-header-section">
          <div class="topic-header">
            <div class="topic-title">
              <span class="topic-type" :class="getPostTypeClass(topic?.type)">
                <el-icon>
                  <component :is="getPostTypeIcon(topic?.type)"></component>
                </el-icon>
                {{ getPostTypeText(topic?.type) }}
              </span>
              <h1>{{ topic?.title }}</h1>
            </div>
          </div>
        </div>

        <!-- 作者信息和帖子内容区 -->
        <div class="topic-main">
          <div class="author-card">
            <div class="author-info">
              <el-avatar :src="topic?.authorAvatar" :size="40" />
              <div class="author-detail">
                <span class="author-name">{{ topic?.authorNickName }}</span>
                <div class="author-tags">
                  <span class="author-level">Lv.{{ topic?.level || 1 }}</span>
                  <span
                    v-for="tag in topic?.authorTags"
                    :key="tag"
                    class="author-tag"
                    >{{ tag }}</span
                  >
                </div>
                <span class="post-time"
                  >发布于 {{ formatDate(topic?.createTime) }}</span
                >
              </div>
            </div>
            <div class="post-stats">
              <span class="stat-item">
                <el-icon><View /></el-icon>
                {{ topic?.viewCount }} 浏览
              </span>
              <span class="stat-item">
                <el-icon><ChatRound /></el-icon>
                {{ topic?.commentCount }} 评论
              </span>
              <span class="stat-item">
                <el-icon><Timer /></el-icon>
                {{ formatDate(topic?.createTime) }}
              </span>
            </div>
          </div>

          <div class="topic-content-wrapper">
            <div class="topic-content" v-html="topic?.content"></div>

            <div class="topic-actions">
              <el-button
                type="primary"
                plain
                :class="{ 'is-liked': hasLiked }"
                @click="handleLike"
              >
                <img
                  :src="hasLiked ? '/icon/已点赞.png' : '/icon/未点赞.png'"
                  class="like-icon"
                  alt="点赞"
                />
                <span>{{ topic?.likeCount }}</span>
              </el-button>
              <el-button type="primary" :icon="Share" plain @click="handleShare"
                >分享</el-button
              >
            </div>
          </div>
        </div>

        <!-- 回复区域分割线 -->
        <div class="replies-divider">
          <span class="divider-text">全部回复</span>
        </div>

        <!-- 回复列表 -->
        <div class="replies-section">
          <div class="replies-header">
            <div class="reply-count">
              <span class="count-number">{{ topic?.commentCount }}</span>
              <span class="count-text">条回复</span>
            </div>
          </div>

          <div class="reply-list">
            <div
              v-for="(comment, index) in displayedComments"
              :key="comment.id"
              class="reply-item"
            >
              <div
                class="reply-wrapper"
                :class="{
                  'is-collapsed': !expandedComments.includes(comment.id),
                }"
              >
                <div class="reply-header">
                  <div class="floor-info">
                    <span class="floor-number">{{ index + 1 }}楼</span>
                  </div>
                  <div class="author-info">
                    <el-avatar :src="comment.authorAvatar" :size="36" />
                    <div class="author-detail">
                      <span class="author-name">{{
                        comment.authorNickName
                      }}</span>
                      <span class="reply-time">{{
                        formatDate(comment.createTime)
                      }}</span>
                    </div>
                  </div>
                </div>

                <div class="reply-content" v-html="comment.content"></div>

                <div class="reply-actions">
                  <div class="action-left">
                    <!-- <el-button text :icon="ThumbsUp" size="small">
                      赞同 {{ comment.likeCount }}
                    </el-button> -->
                    <el-button
                      text
                      :icon="ChatDotRound"
                      size="small"
                      @click="
                        showReplyInput(
                          comment.id,
                          comment.authorId,
                          comment.authorNickName
                        )
                      "
                    >
                      回复
                    </el-button>
                  </div>
                  <div class="action-right">
                    <!-- <el-button text :icon="Warning" size="small"
                      >举报</el-button
                    > -->
                  </div>
                </div>

                <!-- 楼中楼回复 -->
                <div v-if="comment.children?.length" class="sub-replies">
                  <div
                    v-for="subReply in comment.children"
                    :key="subReply.id"
                    class="sub-reply-item"
                  >
                    <div class="sub-reply-header">
                      <div class="author-info">
                        <el-avatar :src="subReply.authorAvatar" :size="32" />
                        <div class="author-detail">
                          <span class="author-name">{{
                            subReply.authorNickName
                          }}</span>
                          <template v-if="subReply.replyToUserNickName">
                            <el-icon><Right /></el-icon>
                            <span class="reply-to">{{
                              subReply.replyToUserNickName
                            }}</span>
                          </template>
                        </div>
                      </div>
                      <span class="reply-time">{{
                        formatDate(subReply.createTime)
                      }}</span>
                    </div>
                    <div
                      class="sub-reply-content"
                      v-html="subReply.content"
                    ></div>
                    <div class="sub-reply-actions">
                      <el-button text :icon="ThumbsUp" size="small">
                        赞同 {{ subReply.likeCount }}
                      </el-button>
                      <el-button
                        text
                        :icon="ChatDotRound"
                        size="small"
                        @click="
                          showReplyInput(
                            comment.id,
                            subReply.authorId,
                            subReply.authorNickName
                          )
                        "
                      >
                        回复
                      </el-button>
                    </div>
                  </div>
                </div>

                <!-- 回复输入框 -->
                <div v-if="activeReplyId === comment.id" class="reply-input">
                  <div class="editor-container">
                    <Toolbar
                      :editor="editorRef"
                      :defaultConfig="toolbarConfig"
                      mode="default"
                      style="border-bottom: 1px solid #ccc"
                    />
                    <Editor
                      :defaultConfig="editorConfig"
                      v-model="replyContent"
                      mode="default"
                      @onCreated="handleCreated"
                      style="height: 150px"
                    />
                  </div>
                  <div class="reply-input-actions">
                    <el-button type="primary" @click="submitReply">
                      发表回复
                    </el-button>
                    <el-button @click="cancelReply">取消</el-button>
                  </div>
                </div>

                <div
                  v-if="
                    comment.content.length > 200 || comment.children?.length > 0
                  "
                  class="expand-button"
                  @click="toggleComment(comment.id)"
                >
                  {{ expandedComments.includes(comment.id) ? "收起" : "展开" }}
                  <el-icon
                    :class="{
                      'is-expanded': expandedComments.includes(comment.id),
                    }"
                  >
                    <ArrowDown />
                  </el-icon>
                </div>
              </div>
            </div>
          </div>

          <!-- 分页 -->
          <div v-if="hasMoreComments" class="load-more">
            <el-button text @click="loadMoreComments">加载更多</el-button>
          </div>
          <div
            v-if="!hasMoreComments && displayedComments.length > 0"
            class="no-more"
          >
            没有更多评论了
          </div>

          <!-- 发表回复 -->
          <div class="post-reply">
            <template v-if="isLoggedIn">
              <h3>发表回复</h3>
              <div class="editor-container">
                <Toolbar
                  :editor="mainEditorRef"
                  :defaultConfig="toolbarConfig"
                  mode="default"
                  style="border-bottom: 1px solid #ccc"
                />
                <Editor
                  :defaultConfig="editorConfig"
                  v-model="mainReplyContent"
                  mode="default"
                  @onCreated="handleMainEditorCreated"
                  style="height: 200px"
                />
              </div>
              <div class="post-reply-actions">
                <el-button type="primary" @click="submitMainReply"
                  >发表回复</el-button
                >
              </div>
            </template>
            <template v-else>
              <div class="login-tip">
                <el-link type="primary" @click="$router.push('/login')"
                  >登录</el-link
                >
                后参与评论
              </div>
            </template>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import {
  ref,
  shallowRef,
  onMounted,
  onBeforeUnmount,
  computed,
  watchEffect,
} from "vue";
import { useRoute } from "vue-router";
import { Editor, Toolbar } from "@wangeditor/editor-for-vue";
import "@wangeditor/editor/dist/css/style.css";
import {
  View,
  ChatRound,
  Star,
  StarFilled,
  Share,
  Warning,
  Right,
  ChatDotRound,
  Timer,
  QuestionFilled,
  DataLine,
  Calendar,
  Bell,
  ArrowDown,
} from "@element-plus/icons-vue";
import BreadCrumb from "@/components/common/BreadCrumb.vue";
import {
  getPostDetail,
  createComment,
  checkHasLiked,
  toggleLike,
  getSectionDetail,
} from "@/api/forum";
import { ElMessage } from "element-plus";
import { formatDistanceToNow } from "date-fns";
import { zhCN } from "date-fns/locale";
import { useClipboard } from "@vueuse/core";
import { useUserStore } from "@/stores/user";

const route = useRoute();
const { forumId, topicId } = route.params;
const hasLiked = ref(false);
const { copy } = useClipboard();

const userStore = useUserStore();
const isLoggedIn = computed(() => userStore.isLoggedIn);

const topic = ref(null);
const sectionInfo = ref(null);

// 加载版块信息
const loadSectionInfo = async () => {
  try {
    const res = await getSectionDetail(route.params.sectionId);
    if (res.code === 200) {
      sectionInfo.value = res.data;
    }
  } catch (error) {
    console.error("Load section info error:", error);
  }
};

// 面包屑导航
const breadcrumbs = computed(() =>
  [
    { path: "/forums", title: "论坛" },
    sectionInfo.value && {
      path: `/forums/${route.params.sectionId}`,
      title: sectionInfo.value.name,
    },
    {
      path: route.path,
      title: topic.value?.title || "加载中...",
    },
  ].filter(Boolean)
);

const loadTopicDetail = async () => {
  try {
    const res = await getPostDetail(route.params.id);
    if (res.code === 200) {
      topic.value = res.data;
    }

    // 如果用户已登录，获取点赞状态
    if (isLoggedIn.value) {
      try {
        const likeRes = await checkHasLiked(route.params.id);
        if (likeRes.code === 200) {
          hasLiked.value = likeRes.data;
        }
      } catch (error) {
        console.error("Check like status error:", error);
      }
    }
  } catch (error) {
    console.error("Load topic error:", error);
    ElMessage.error("加载帖子详情失败");
  }
};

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

// 编辑器相关
const editorRef = shallowRef();
const mainEditorRef = shallowRef();
const replyContent = ref("");
const mainReplyContent = ref("");
const activeReplyId = ref(null);
const replyToUserId = ref(null);

const toolbarConfig = {
  excludeKeys: ["uploadImage", "uploadVideo"],
};

const editorConfig = {
  placeholder: "请输入回复内容...",
  MENU_CONF: {},
};

const handleCreated = (editor) => {
  editorRef.value = editor;
};

const showReplyInput = (commentId, userId, nickName) => {
  if (!isLoggedIn.value) {
    ElMessage.warning("请先登录后再进行操作");
    return;
  }
  activeReplyId.value = commentId;
  replyToUserId.value = userId;
  replyContent.value = "";
};

const cancelReply = () => {
  activeReplyId.value = null;
  replyToUserId.value = null;
  replyContent.value = "";
};

const submitReply = async () => {
  if (!replyContent.value) {
    ElMessage.warning("请输入回复内容");
    return;
  }

  try {
    const res = await createComment({
      postId: route.params.id,
      content: replyContent.value,
      parentId: activeReplyId.value,
      replyToUserId: replyToUserId.value,
    });

    if (res.code === 200) {
      ElMessage.success("回复成功");
      // 重新加载帖子详情以获取最新评论
      await loadTopicDetail();
      cancelReply();
    }
  } catch (error) {
    console.error("Submit reply error:", error);
    ElMessage.error(error.response?.data?.message || "回复失败");
  }
};

// 提交主回复（一楼）
const submitMainReply = async () => {
  if (!isLoggedIn.value) {
    ElMessage.warning("请先登录后再进行操作");
    return;
  }
  if (!mainReplyContent.value) {
    ElMessage.warning("请输入回复内容");
    return;
  }

  try {
    const res = await createComment({
      postId: route.params.id,
      content: mainReplyContent.value,
      parentId: null,
      replyToUserId: null,
    });

    if (res.code === 200) {
      ElMessage.success("回复成功");
      mainReplyContent.value = "";
      // 重新加载帖子详情以获取最新评论
      await loadTopicDetail();
    }
  } catch (error) {
    console.error("Submit main reply error:", error);
    ElMessage.error(error.response?.data?.message || "回复失败");
  }
};

// 评论相关状态
const pageSize = 10; // 每页显示的评论数
const currentPage = ref(1);
const displayedComments = computed(() => {
  if (!topic.value?.comments) return [];
  const start = 0;
  const end = currentPage.value * pageSize;
  return topic.value.comments.slice(start, end);
});

// 是否还有更多评论
const hasMoreComments = computed(() => {
  if (!topic.value?.comments) return false;
  return currentPage.value * pageSize < topic.value.comments.length;
});

// 加载更多评论
const loadMoreComments = () => {
  currentPage.value++;
};

// 处理点赞
const handleLike = async () => {
  if (!isLoggedIn.value) {
    ElMessage.warning("请先登录后再进行操作");
    return;
  }
  try {
    const res = await toggleLike(route.params.id, !hasLiked.value);
    if (res.code === 200) {
      hasLiked.value = !hasLiked.value;
      // 更新点赞数
      topic.value.likeCount += hasLiked.value ? 1 : -1;
      ElMessage.success(hasLiked.value ? "点赞成功" : "已取消点赞");
    }
  } catch (error) {
    ElMessage.error("操作失败");
  }
};

// 分享帖子
const handleShare = async () => {
  try {
    await copy(window.location.href);
    ElMessage.success("链接已复制到剪贴板");
  } catch (error) {
    ElMessage.error("复制失败");
  }
};

const expandedComments = ref([]);

const toggleComment = (commentId) => {
  const index = expandedComments.value.indexOf(commentId);
  if (index > -1) {
    expandedComments.value.splice(index, 1);
  } else {
    expandedComments.value.push(commentId);
  }
};

onMounted(() => {
  loadTopicDetail();
  loadSectionInfo();
});

onBeforeUnmount(() => {
  const editor = editorRef.value;
  const mainEditor = mainEditorRef.value;
  if (editor) editor.destroy();
  if (mainEditor) mainEditor.destroy();
});
</script>

<style scoped>
.topic-view {
  padding: 30px 0 60px;
}

.topic-container {
  background: white;
  border-radius: 12px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
  border: 1px solid #ebeef5;
}

.topic-header-section {
  padding: 24px 30px;
  border-bottom: 1px solid #ebeef5;
  background: linear-gradient(to right, #f8f9fa, white);
}

.topic-header {
  margin-bottom: 24px;
}

.topic-title {
  margin-bottom: 24px;
}

.topic-title h1 {
  font-size: 26px;
  font-weight: 600;
  color: #2c3e50;
  margin: 12px 0 0 0;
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

.topic-type.normal {
  background-color: #f4f4f5;
  color: #909399;
  border: 1px solid #e9e9eb;
}

.topic-type.question {
  background-color: #fef0f0;
  color: #f56c6c;
  border: 1px solid #fde2e2;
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

.topic-meta {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.author-card {
  padding: 20px;
  background: #f8f9fa;
  border-radius: 8px;
  margin-bottom: 24px;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.author-info {
  display: flex;
  align-items: center;
  gap: 16px;
}

.author-detail {
  display: flex;
  flex-direction: column;
  gap: 6px;
}

.author-name {
  font-size: 15px;
  font-weight: 500;
  color: var(--text-primary);
}

.post-time {
  font-size: 13px;
  color: var(--text-secondary);
}

.author-tags {
  display: flex;
  align-items: center;
  gap: 8px;
  margin: 4px 0;
}

.author-level {
  background-color: var(--primary-color);
  color: white;
  padding: 2px 8px;
  border-radius: 12px;
  font-size: 12px;
  margin-right: 8px;
}

.author-tag {
  background-color: var(--background-light);
  color: var(--text-secondary);
  padding: 2px 8px;
  border-radius: 12px;
  font-size: 12px;
}

.post-stats {
  display: flex;
  gap: 16px;
  color: #909399;
  font-size: 13px;
}

.stat-item {
  display: flex;
  align-items: center;
  gap: 4px;
}

.topic-content-wrapper {
  padding: 32px;
  background: white;
  border-radius: 8px;
  border: 1px solid #ebeef5;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.03);
}

.topic-content {
  margin: 0 0 30px 0;
  font-size: 15px;
  line-height: 2;
  color: #2c3e50;
  letter-spacing: 0.5px;
}

.topic-content h2 {
  font-size: 20px;
  font-weight: 600;
  margin: 32px 0 20px;
  color: #1a1a1a;
  position: relative;
  padding-left: 12px;
}

.topic-content h2::before {
  content: "";
  position: absolute;
  left: 0;
  top: 50%;
  transform: translateY(-50%);
  width: 4px;
  height: 20px;
  background: var(--primary-color);
  border-radius: 2px;
}

.topic-content h3 {
  font-size: 18px;
  font-weight: 600;
  margin: 28px 0 16px;
  color: #2c3e50;
  position: relative;
  padding-left: 12px;
}

.topic-content h3::before {
  content: "";
  position: absolute;
  left: 0;
  top: 50%;
  transform: translateY(-50%);
  width: 3px;
  height: 16px;
  background: var(--primary-color);
  opacity: 0.7;
  border-radius: 2px;
}

.topic-content p {
  margin: 16px 0;
  color: #4a4a4a;
  text-align: justify;
  text-justify: inter-word;
}

.topic-content ul,
.topic-content ol {
  margin: 16px 0 16px 8px;
  padding-left: 24px;
  color: #4a4a4a;
}

.topic-content li {
  margin: 12px 0;
  padding-left: 8px;
  position: relative;
}

.topic-content ul li::marker {
  color: var(--primary-color);
}

.topic-content ol li::marker {
  color: var(--primary-color);
  font-weight: 600;
}

.topic-content strong {
  color: #2c3e50;
  font-weight: 600;
  padding: 0 2px;
}

.topic-actions {
  display: flex;
  gap: 12px;
  justify-content: flex-end;
}

.replies-section {
  padding: 30px;
}

.replies-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 30px;
}

.reply-count {
  display: flex;
  align-items: baseline;
  gap: 8px;
}

.count-number {
  font-size: 24px;
  font-weight: 600;
  color: #2c3e50;
}

.count-text {
  font-size: 16px;
  color: #909399;
}

.reply-item {
  padding: 24px 0;
  border-bottom: 1px solid #ebeef5;
}

.reply-item:last-child {
  border-bottom: none;
}

.reply-header {
  display: flex;
  justify-content: space-between;
  margin-bottom: 16px;
}

.floor-number {
  font-size: 14px;
  color: var(--text-secondary);
}

.reply-content {
  font-size: 15px;
  line-height: 1.8;
  color: var(--text-primary);
  margin: 20px 0;
  padding: 20px;
  background: #f8f9fa;
  border-radius: 8px;
  border-left: 4px solid var(--primary-color);
}

.reply-actions {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.sub-replies {
  margin: 16px 0 0 48px;
  padding: 16px;
  background: #f8f9fa;
  border-radius: 8px;
  border: 1px solid #ebeef5;
}

.sub-reply-item {
  padding: 16px;
  border-bottom: 1px solid #ebeef5;
}

.sub-reply-item:last-child {
  border-bottom: none;
}

.sub-reply-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 8px;
}

.reply-to {
  color: #409eff;
  margin-left: 4px;
}

.reply-input {
  margin-top: 16px;
  padding: 16px;
  background: #f8f9fa;
  border-radius: 8px;
}

.reply-input-actions {
  margin-top: 16px;
  display: flex;
  justify-content: flex-end;
  gap: 12px;
}

.post-reply {
  margin-top: 40px;
  padding: 24px;
  background: #f8f9fa;
  border-radius: 8px;
  border: 1px solid #ebeef5;
}

.post-reply h3 {
  font-size: 18px;
  color: #2c3e50;
  margin-bottom: 20px;
  display: flex;
  align-items: center;
  gap: 8px;
}

.post-reply h3::before {
  content: "";
  width: 4px;
  height: 16px;
  background: var(--primary-color);
  border-radius: 2px;
}

.post-reply-actions {
  margin-top: 16px;
  display: flex;
  justify-content: flex-end;
}

.load-more {
  text-align: center;
  margin: 20px 0;
}

.no-more {
  text-align: center;
  color: var(--text-secondary);
  padding: 20px 0;
}

.replies-divider {
  position: relative;
  text-align: center;
  margin: 40px 0;
  height: 1px;
  background: #ebeef5;
}

.divider-text {
  position: absolute;
  top: 50%;
  left: 50%;
  transform: translate(-50%, -50%);
  background: white;
  padding: 0 20px;
  color: #909399;
  font-size: 16px;
  font-weight: 500;
}

.topic-tags {
  display: flex;
  gap: 8px;
  margin-top: 12px;
}

.tag-item {
  padding: 4px 12px;
  border-radius: 20px;
  font-size: 13px;
  font-weight: 500;
}

.reply-wrapper {
  position: relative;
  overflow: hidden;
}

.reply-wrapper.is-collapsed .reply-content {
  max-height: 200px;
  overflow: hidden;
}

.reply-wrapper.is-collapsed .sub-replies {
  display: none;
}

.expand-button {
  display: flex;
  align-items: center;
  gap: 4px;
  color: var(--primary-color);
  cursor: pointer;
  padding: 8px 0;
}

.is-expanded {
  transform: rotate(180deg);
}

.topic-actions .el-button {
  display: flex;
  align-items: center;
  gap: 6px;
}

.is-liked {
  background-color: #ecf5ff;
  color: var(--primary-color);
  border-color: var(--primary-color);
}

.el-icon {
  font-size: 16px;
  color: var(--primary-color);
}

.login-tip {
  text-align: center;
  color: var(--text-secondary);
  padding: 20px;
}

.like-icon {
  width: 16px;
  height: 16px;
}
</style> 