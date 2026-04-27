<template>
  <el-dialog
    v-model="dialogVisible"
    title="上传视频"
    width="500px"
    :close-on-click-modal="false"
    :close-on-press-escape="false"
  >
    <el-form ref="formRef" :model="form" :rules="rules" label-width="80px">
      <el-form-item label="标题" prop="title">
        <el-input v-model="form.title" placeholder="请输入视频标题" />
      </el-form-item>

      <el-form-item label="描述" prop="description">
        <el-input
          v-model="form.description"
          type="textarea"
          :rows="3"
          placeholder="请输入视频描述"
        />
      </el-form-item>

      <el-form-item label="视频文件" prop="videoFile">
        <el-upload
          ref="videoUploadRef"
          class="video-uploader"
          action="#"
          :auto-upload="false"
          :show-file-list="true"
          :on-change="handleVideoChange"
          :limit="1"
          accept="video/*"
        >
          <el-button type="primary">选择视频</el-button>
          <template #tip>
            <div class="el-upload__tip">请选择视频文件，支持mp4格式</div>
          </template>
        </el-upload>
      </el-form-item>

      <el-form-item label="封面图" prop="coverFile">
        <el-upload
          ref="coverUploadRef"
          class="cover-uploader"
          action="#"
          :auto-upload="false"
          :show-file-list="false"
          :on-change="handleCoverChange"
          :limit="1"
          accept="image/*"
        >
          <img v-if="coverUrl" :src="coverUrl" class="cover-preview" />
          <el-icon v-else class="cover-uploader-icon"><Plus /></el-icon>
        </el-upload>
      </el-form-item>

      <!-- 上传进度 -->
      <div v-if="uploading" class="upload-progress">
        <el-progress
          :percentage="uploadProgress"
          :status="uploadProgress === 100 ? 'success' : ''"
        />
        <div class="progress-text">
          {{ uploadProgressText || `正在上传 ${uploadProgress}%` }}
        </div>
      </div>
    </el-form>

    <template #footer>
      <span class="dialog-footer">
        <el-button @click="handleCancel">取消</el-button>
        <el-button
          type="primary"
          @click="handleUpload"
          :loading="uploading"
          :disabled="!form.videoFile || !form.coverFile"
        >
          上传
        </el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script setup>
import { ref, computed, watch, defineEmits, defineProps } from "vue";
import { ElMessage } from "element-plus";
import { Plus } from "@element-plus/icons-vue";
import ChunkUploader from "@/utils/upload";
import { uploadFile } from "@/api/file";
import { completeVideoUpload } from "@/api/video";

const props = defineProps({
  visible: Boolean,
});

const emit = defineEmits(["update:visible", "success"]);

const dialogVisible = computed({
  get: () => props.visible,
  set: (val) => emit("update:visible", val),
});

const form = ref({
  title: "",
  description: "",
  videoFile: null,
  coverFile: null,
});

const rules = {
  title: [{ required: true, message: "请输入标题", trigger: "blur" }],
  description: [{ required: true, message: "请输入描述", trigger: "blur" }],
  videoFile: [{ required: true, message: "请选择视频文件", trigger: "change" }],
  coverFile: [{ required: true, message: "请选择封面图", trigger: "change" }],
};

const formRef = ref(null);
const uploading = ref(false);
const uploadProgress = ref(0);
const coverUrl = ref("");
const uploadProgressText = ref("");

const videoUploadRef = ref(null);
const coverUploadRef = ref(null);

const handleVideoChange = (file) => {
  if (file) {
    // 检查文件类型
    if (!file.raw.type.startsWith("video/")) {
      ElMessage.error("请选择视频文件");
      return;
    }
    form.value.videoFile = file.raw;
  }
};

const handleCoverChange = async (file) => {
  if (file) {
    // 检查文件类型
    if (!file.raw.type.startsWith("image/")) {
      ElMessage.error("请选择图片文件");
      return;
    }
    form.value.coverFile = file.raw;
    coverUrl.value = URL.createObjectURL(file.raw);
  }
};

const handleUpload = async () => {
  if (!formRef.value) return;

  try {
    await formRef.value.validate();
    uploading.value = true;

    // 1. 上传视频
    uploadProgressText.value = "正在上传视频...";
    const uploader = new ChunkUploader(form.value.videoFile);
    const videoUrl = await uploader.start((progress) => {
      uploadProgress.value = progress;
    });

    console.log("videoUrl:", videoUrl);

    // 2. 上传封面图
    uploadProgressText.value = "正在上传封面图...";
    const coverFormData = new FormData();
    coverFormData.append("file", form.value.coverFile);
    const coverRes = await uploadFile(form.value.coverFile);

    if (coverRes.code !== 200) {
      throw new Error("封面图上传失败");
    }

    // 3. 完成上传
    uploadProgressText.value = "正在保存视频信息...";
    const res = await completeVideoUpload({
      title: form.value.title,
      description: form.value.description,
      videoUrl: videoUrl,
      coverUrl: coverRes.data.url,
    });

    if (res.code === 200) {
      handleSuccess();
    }
  } catch (error) {
    console.error("Upload error:", error);
    ElMessage.error(error.message || "上传失败");
  } finally {
    uploading.value = false;
    uploadProgress.value = 0;
    uploadProgressText.value = "";
  }
};

const handleCancel = () => {
  resetForm();
  dialogVisible.value = false;
};

// 重置表单
const resetForm = () => {
  if (formRef.value) {
    formRef.value.resetFields();
  }
  form.value = {
    title: "",
    description: "",
    videoFile: null,
    coverFile: null,
  };

  // 如果有预览的封面图URL，需要释放
  if (coverUrl.value) {
    URL.revokeObjectURL(coverUrl.value);
    coverUrl.value = "";
  }

  uploadProgress.value = 0;
  uploadProgressText.value = "";

  // 重置上传组件
  if (videoUploadRef.value) {
    videoUploadRef.value.clearFiles();
  }
  if (coverUploadRef.value) {
    coverUploadRef.value.clearFiles();
  }
};

// 监听对话框关闭
watch(dialogVisible, (val) => {
  if (!val) {
    resetForm();
  }
});

// 上传成功后的处理
const handleSuccess = () => {
  resetForm();
  dialogVisible.value = false;
  emit("success");
};
</script>

<style scoped>
.cover-uploader {
  width: 178px;
  height: 100px;
  border: 1px dashed var(--el-border-color);
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
  transition: var(--el-transition-duration-fast);
}

.cover-uploader:hover {
  border-color: var(--el-color-primary);
}

.cover-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 178px;
  height: 100px;
  text-align: center;
  line-height: 100px;
}

.cover-preview {
  width: 178px;
  height: 100px;
  object-fit: cover;
}

.upload-progress {
  margin: 20px 0;
}

.progress-text {
  margin-top: 8px;
  text-align: center;
  color: var(--el-text-color-secondary);
}
</style> 