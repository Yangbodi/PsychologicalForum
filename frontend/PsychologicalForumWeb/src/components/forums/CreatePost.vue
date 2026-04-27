<template>
  <el-dialog
    v-model="dialogVisible"
    title="发布帖子"
    width="60%"
    :before-close="handleClose"
  >
    <el-form
      ref="postForm"
      :model="formData"
      :rules="rules"
      label-width="100px"
      class="post-form"
    >
      <el-form-item label="选择板块" prop="sectionId">
        <el-cascader
          v-model="formData.sectionId"
          :options="sectionOptions"
          :props="{
            value: 'value',
            label: 'label',
            children: 'children',
            checkStrictly: false,
            emitPath: false,
          }"
          placeholder="请选择板块"
          clearable
        />
      </el-form-item>

      <el-form-item label="帖子类型" prop="type">
        <el-select v-model="formData.type" placeholder="请选择帖子类型">
          <el-option
            v-for="type in postTypes"
            :key="type.value"
            :label="type.description"
            :value="type.value"
          />
        </el-select>
      </el-form-item>

      <el-form-item label="标题" prop="title">
        <el-input v-model="formData.title" placeholder="请输入标题" />
      </el-form-item>

      <el-form-item label="内容" prop="content">
        <RichTextEditor
          v-model="formData.content"
          :min-height="300"
          placeholder="请输入内容..."
        />
      </el-form-item>

      <el-form-item label="标签">
        <el-tag
          v-for="tag in tags"
          :key="tag"
          class="tag-item"
          closable
          @close="handleRemoveTag(tag)"
        >
          {{ tag }}
        </el-tag>
        <el-input
          v-if="inputVisible"
          ref="tagInput"
          v-model="inputValue"
          class="tag-input"
          size="small"
          @keyup.enter="handleInputConfirm"
          @blur="handleInputConfirm"
        />
        <el-button
          v-else
          class="button-new-tag"
          size="small"
          @click="showInput"
          :disabled="tags.length >= 5"
        >
          + 添加标签
        </el-button>
      </el-form-item>

      <el-form-item>
        <el-checkbox v-model="formData.isAnonymous">匿名发布</el-checkbox>
      </el-form-item>
    </el-form>

    <template #footer>
      <span class="dialog-footer">
        <el-button @click="handleClose">取消</el-button>
        <el-button type="primary" @click="handleSubmit" :loading="loading">
          发布
        </el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script setup>
import { ref, reactive, computed, onMounted, nextTick } from "vue";
import { ElMessage } from "element-plus";
import { getSectionSelects, getPostTypes, createPost } from "@/api/forum";
import RichTextEditor from "@/components/common/RichTextEditor.vue";

const props = defineProps({
  visible: {
    type: Boolean,
    default: false,
  },
  sectionId: {
    type: String,
    required: true,
  },
});

const emit = defineEmits(["update:visible", "success"]);

const dialogVisible = computed({
  get: () => props.visible,
  set: (val) => emit("update:visible", val),
});

const postForm = ref(null);
const loading = ref(false);
const sectionOptions = ref([]);
const postTypes = ref([]);
const tags = ref([]);
const inputVisible = ref(false);
const inputValue = ref("");
const tagInput = ref(null);

const formData = reactive({
  title: "",
  content: "",
  sectionId: props.sectionId,
  type: 0,
  isAnonymous: false,
  tags: "",
});

const rules = {
  sectionId: [{ required: true, message: "请选择板块", trigger: "change" }],
  type: [{ required: true, message: "请选择帖子类型", trigger: "change" }],
  title: [
    { required: true, message: "请输入标题", trigger: "blur" },
    { min: 2, max: 100, message: "标题长度在2-100个字符之间", trigger: "blur" },
  ],
  content: [
    { required: true, message: "请输入内容", trigger: "blur" },
    { min: 10, message: "内容不能少于10个字符", trigger: "blur" },
  ],
};

// 加载板块和帖子类型数据
const loadData = async () => {
  try {
    const [sectionsRes, typesRes] = await Promise.all([
      getSectionSelects(),
      getPostTypes(),
    ]);
    sectionOptions.value = sectionsRes.data;
    postTypes.value = typesRes.data;
  } catch (error) {
    console.error("Load data error:", error);
  }
};

// 标签相关方法
const handleRemoveTag = (tag) => {
  tags.value = tags.value.filter((t) => t !== tag);
};

const showInput = () => {
  inputVisible.value = true;
  nextTick(() => {
    tagInput.value.focus();
  });
};

const handleInputConfirm = () => {
  if (inputValue.value && !tags.value.includes(inputValue.value)) {
    if (tags.value.length < 5) {
      tags.value.push(inputValue.value);
    }
  }
  inputVisible.value = false;
  inputValue.value = "";
};

// 提交表单
const handleSubmit = async () => {
  if (!postForm.value) return;

  await postForm.value.validate(async (valid) => {
    if (valid) {
      try {
        loading.value = true;
        formData.tags = tags.value.join(",");
        const res = await createPost(formData);
        ElMessage.success("发布成功");
        emit("success", res.data);
        handleClose();
      } catch (error) {
        console.error("Create post error:", error);
        ElMessage.error(error.response?.data?.message || "发布失败");
      } finally {
        loading.value = false;
      }
    }
  });
};

const handleClose = () => {
  postForm.value?.resetFields();
  tags.value = [];
  dialogVisible.value = false;
};

onMounted(() => {
  loadData();
});
</script>

<style scoped>
.post-form {
  padding: 20px;
}

.tag-item {
  margin-right: 8px;
  margin-bottom: 8px;
}

.tag-input {
  width: 100px;
  margin-right: 8px;
  vertical-align: bottom;
}

.button-new-tag {
  margin-left: 8px;
  height: 32px;
  padding-top: 0;
  padding-bottom: 0;
}

:deep(.el-cascader) {
  width: 100%;
}

:deep(.el-select) {
  width: 100%;
}
</style> 