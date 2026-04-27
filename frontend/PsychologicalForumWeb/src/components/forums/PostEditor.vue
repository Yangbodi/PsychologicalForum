<template>
  <div class="post-editor">
    <el-form :model="formData" :rules="rules" ref="formRef">
      <el-form-item prop="title" label="标题">
        <el-input v-model="formData.title" placeholder="请输入标题" />
      </el-form-item>

      <el-form-item prop="content" label="内容">
        <div class="editor-container">
          <Toolbar
            :editor="editorRef"
            :defaultConfig="toolbarConfig"
            mode="default"
            style="border-bottom: 1px solid #ccc"
          />
          <Editor
            :defaultConfig="editorConfig"
            v-model="formData.content"
            mode="default"
            @onCreated="handleCreated"
            style="height: 400px"
          />
        </div>
      </el-form-item>

      <el-form-item>
        <el-button type="primary" @click="handleSubmit">发布</el-button>
        <el-button @click="$emit('cancel')">取消</el-button>
      </el-form-item>
    </el-form>
  </div>
</template>

<script setup>
import { ref, shallowRef, onBeforeUnmount } from "vue";
import { Editor, Toolbar } from "@wangeditor/editor-for-vue";
import "@wangeditor/editor/dist/css/style.css";

const emit = defineEmits(["submit", "cancel"]);

// 编辑器实例
const editorRef = shallowRef();

// 表单数据
const formData = ref({
  title: "",
  content: "",
});

// 表单规则
const rules = {
  title: [{ required: true, message: "请输入标题", trigger: "blur" }],
  content: [{ required: true, message: "请输入内容", trigger: "blur" }],
};

// 编辑器配置
const toolbarConfig = {
  excludeKeys: [
    "uploadImage",
    "uploadVideo",
    // ... 可以配置需要排除的功能按钮
  ],
};

const editorConfig = {
  placeholder: "请输入内容...",
  MENU_CONF: {},
};

// 创建编辑器
const handleCreated = (editor) => {
  editorRef.value = editor;
};

// 提交表单
const handleSubmit = async () => {
  emit("submit", {
    title: formData.value.title,
    content: formData.value.content,
  });
};

// 组件销毁时销毁编辑器实例
onBeforeUnmount(() => {
  const editor = editorRef.value;
  if (editor == null) return;
  editor.destroy();
});
</script>

<style>
.post-editor {
  padding: 20px;
}

.editor-container {
  border: 1px solid #ccc;
  z-index: 100;
}
</style> 