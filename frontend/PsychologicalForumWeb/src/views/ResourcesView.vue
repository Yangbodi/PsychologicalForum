<template>
  <div class="resources-view">
    <div class="container">
      <bread-crumb :breadcrumbs="breadcrumbs" />

      <!-- 搜索和排序 -->
      <div class="filter-bar">
        <el-input
          v-model="keyword"
          placeholder="搜索视频"
          class="search-input"
          clearable
          @input="handleSearch"
        >
          <template #prefix>
            <el-icon><Search /></el-icon>
          </template>
        </el-input>

        <el-radio-group v-model="sortBy" @change="handleSortChange">
          <el-radio-button :label="0">最新发布</el-radio-button>
          <el-radio-button :label="1">最热视频</el-radio-button>
        </el-radio-group>
      </div>

      <!-- 管理员上传按钮 -->
      <div class="action-bar" v-if="isAdmin">
        <el-button type="primary" @click="showUploadDialog">
          <el-icon><Plus /></el-icon>上传视频
        </el-button>
      </div>

      <!-- 视频列表 -->
      <div class="video-grid">
        <el-card v-for="video in videos" :key="video.id" class="video-card">
          <div class="video-cover" @click="playVideo(video)">
            <el-image :src="video.coverUrl" fit="cover">
              <template #error>
                <div class="image-placeholder">
                  <el-icon><VideoCamera /></el-icon>
                </div>
              </template>
            </el-image>
            <div class="play-icon">
              <el-icon><VideoPlay /></el-icon>
            </div>
          </div>
          <div class="video-info">
            <h3 class="video-title">{{ video.title }}</h3>
            <p class="video-desc">{{ video.description }}</p>
            <div class="video-meta">
              <span class="uploader">
                <el-icon><User /></el-icon>
                {{ video.uploaderNickName }}
              </span>
              <span class="play-count">
                <el-icon><View /></el-icon>
                {{ video.playCount }}次播放
              </span>
              <span class="upload-time">
                {{ formatDate(video.createTime) }}
              </span>
            </div>
          </div>
        </el-card>
      </div>

      <!-- 分页 -->
      <div class="pagination">
        <el-pagination
          v-model:current-page="currentPage"
          v-model:page-size="pageSize"
          :total="total"
          :page-sizes="[10, 20, 30, 50]"
          layout="total, sizes, prev, pager, next"
          @size-change="handleSizeChange"
          @current-change="handleCurrentChange"
        />
      </div>

      <!-- 视频播放对话框 -->
      <el-dialog
        v-model="dialogVisible"
        :title="currentVideo?.title"
        width="80%"
        destroy-on-close
      >
        <video
          v-if="currentVideo"
          :src="currentVideo.videoUrl"
          controls
          class="video-player"
        ></video>
      </el-dialog>

      <!-- 上传对话框 -->
      <upload-dialog
        v-model:visible="uploadDialogVisible"
        @success="handleUploadSuccess"
      />
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from "vue";
import { format } from "date-fns";
import { ElMessage } from "element-plus";
import {
  Plus,
  VideoCamera,
  VideoPlay,
  User,
  View,
  Search,
} from "@element-plus/icons-vue";
import BreadCrumb from "@/components/common/BreadCrumb.vue";
import UploadDialog from "@/components/video/UploadDialog.vue";
import { queryVideos, incrementPlayCount } from "@/api/video";

// 面包屑
const breadcrumbs = ref([{ path: "/resources", title: "视频资源" }]);

// 视频列表数据
const videos = ref([]);
const currentPage = ref(1);
const pageSize = ref(10);
const total = ref(0);

// 对话框控制
const dialogVisible = ref(false);
const currentVideo = ref(null);

// 上传对话框显示状态
const uploadDialogVisible = ref(false);

// 判断是否为管理员
const isAdmin = computed(() => {
  const userInfo = localStorage.getItem("userInfo");
  if (!userInfo) return false;
  return JSON.parse(userInfo).role === "Admin";
});

// 搜索和排序参数
const keyword = ref("");
const sortBy = ref(0);
let searchTimer = null;

// 加载视频列表
const loadVideos = async () => {
  try {
    const res = await queryVideos({
      keyword: keyword.value,
      sortBy: sortBy.value,
      pageIndex: currentPage.value,
      pageSize: pageSize.value,
    });

    if (res.code === 200) {
      videos.value = res.data.items;
      total.value = res.data.totalCount;
    }
  } catch (error) {
    console.error("Load videos error:", error);
    ElMessage.error("加载视频列表失败");
  }
};

// 播放视频
const playVideo = async (video) => {
  currentVideo.value = video;
  dialogVisible.value = true;

  // 增加播放次数
  try {
    await incrementPlayCount(video.id);
    // 更新本地播放次数
    video.playCount++;
  } catch (error) {
    console.error("Increment play count error:", error);
  }
};

// 格式化日期
const formatDate = (date) => {
  return format(new Date(date), "yyyy-MM-dd HH:mm");
};

// 分页处理
const handleSizeChange = (val) => {
  pageSize.value = val;
  loadVideos();
};

const handleCurrentChange = (val) => {
  currentPage.value = val;
  loadVideos();
};

// 显示上传对话框
const showUploadDialog = () => {
  uploadDialogVisible.value = true;
};

// 上传成功处理
const handleUploadSuccess = () => {
  loadVideos();
};

// 搜索处理（防抖）
const handleSearch = () => {
  if (searchTimer) {
    clearTimeout(searchTimer);
  }
  searchTimer = setTimeout(() => {
    currentPage.value = 1;
    loadVideos();
  }, 300);
};

// 排序方式改变
const handleSortChange = () => {
  currentPage.value = 1;
  loadVideos();
};

onMounted(() => {
  loadVideos();
});
</script>

<style scoped>
.resources-view {
  padding: 30px 0 60px;
}

.container {
  max-width: 1200px;
  margin: 0 auto;
  padding: 0 20px;
}

.action-bar {
  margin: 20px 0;
  display: flex;
  justify-content: flex-end;
}

.video-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
  gap: 20px;
  margin: 20px 0;
}

.video-card {
  transition: transform 0.3s;
}

.video-card:hover {
  transform: translateY(-5px);
}

.video-cover {
  position: relative;
  aspect-ratio: 16/9;
  cursor: pointer;
  overflow: hidden;
  border-radius: 8px;
}

.video-cover .el-image {
  width: 100%;
  height: 100%;
}

.image-placeholder {
  width: 100%;
  height: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
  background: #f5f7fa;
  color: #909399;
  font-size: 24px;
}

.play-icon {
  position: absolute;
  top: 50%;
  left: 50%;
  transform: translate(-50%, -50%);
  width: 48px;
  height: 48px;
  background: rgba(0, 0, 0, 0.5);
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
  font-size: 24px;
  opacity: 0;
  transition: opacity 0.3s;
}

.video-cover:hover .play-icon {
  opacity: 1;
}

.video-info {
  padding: 12px;
}

.video-title {
  font-size: 16px;
  font-weight: 500;
  margin: 0 0 8px;
  color: var(--text-primary);
}

.video-desc {
  font-size: 14px;
  color: var(--text-secondary);
  margin: 0 0 12px;
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

.video-meta {
  display: flex;
  align-items: center;
  gap: 16px;
  font-size: 13px;
  color: var(--text-secondary);
}

.video-meta span {
  display: flex;
  align-items: center;
  gap: 4px;
}

.pagination {
  margin-top: 40px;
  display: flex;
  justify-content: center;
}

.video-player {
  width: 100%;
  aspect-ratio: 16/9;
  background: black;
}

.filter-bar {
  display: flex;
  align-items: center;
  gap: 20px;
  margin: 20px 0;
}

.search-input {
  width: 300px;
}
</style> 