<template>
  <div class="editor-container">
    <div style="border: 1px solid #ccc">
      <Toolbar
        style="border-bottom: 1px solid #ccc"
        :editor="editorRef"
        :defaultConfig="toolbarConfig"
        mode="default"
      />
      <Editor
        style="height: 300px; overflow-y: hidden"
        v-model="content"
        :defaultConfig="editorConfig"
        mode="default"
        @onCreated="handleCreated"
        @onChange="handleChange"
        :min-height="minHeight"
        :placeholder="placeholder"
      />
    </div>
  </div>
</template>

<script setup>
import { ref, shallowRef, onBeforeUnmount, watch } from "vue";
import { Editor, Toolbar } from "@wangeditor/editor-for-vue";
import "@wangeditor/editor/dist/css/style.css";
import request from "@/utils/request";
import { ElMessage } from "element-plus";

const props = defineProps({
  modelValue: {
    type: String,
    default: "",
  },
  minHeight: {
    type: Number,
    default: 300,
  },
  placeholder: {
    type: String,
    default: "请输入内容...",
  },
});

const emit = defineEmits(["update:modelValue"]);
const content = ref(props.modelValue);
const editorRef = shallowRef();

// 编辑器配置
const editorConfig = {
  placeholder: props.placeholder,
  autoFocus: false,
  MENU_CONF: {
    uploadImage: {
      server: "https://localhost:7269/api/File/upload",
      fieldName: "file",
      headers: {
        Authorization: `Bearer ${localStorage.getItem("token")}`,
      },
      // 自定义上传参数
      meta: {
        // 可以添加自定义参数
      },
      // 上传之前触发
      onBeforeUpload(file) {
        return file;
      },
      // 上传进度的回调函数
      onProgress(progress) {
        console.log("progress", progress);
      },
      // 单个文件上传成功之后
      onSuccess(file, res) {
        console.log("success", file, res);
        if (res.code !== 200) {
          ElMessage.error(res.message || "上传失败");
        }
      },
      // 单个文件上传失败
      onFailed(file, res) {
        console.log("failed", file, res);
        ElMessage.error("上传失败");
      },
      // 上传错误，或者触发 timeout 超时
      onError(file, err, res) {
        console.log("error", file, err, res);
        ElMessage.error("上传出错");
      },
      // 自定义插入图片
      customInsert(res, insertFn) {
        // res 即服务端的返回结果
        if (res.code === 200) {
          const url = res.data.url;
          // 如果是 ftp 链接，可能需要转换为 http 链接
          const httpUrl = url.replace("ftp://", "http://");
          insertFn(httpUrl);
        }
      },
    },
  },
};

// 工具栏配置
const toolbarConfig = {
  toolbarKeys: [
    "headerSelect",
    "blockquote",
    "|",
    "bold",
    "underline",
    "italic",
    {
      key: "group-more-style",
      title: "更多",
      menuKeys: ["through", "code", "sup", "sub", "clearStyle"],
    },
    "|",
    "color",
    "bgColor",
    "|",
    "fontSize",
    "fontFamily",
    "lineHeight",
    "|",
    "bulletedList",
    "numberedList",
    "todo",
    {
      key: "group-justify",
      title: "对齐",
      menuKeys: [
        "justifyLeft",
        "justifyRight",
        "justifyCenter",
        "justifyJustify",
      ],
    },
    {
      key: "group-indent",
      title: "缩进",
      menuKeys: ["indent", "delIndent"],
    },
    "|",
    "emotion",
    "insertLink",
    {
      key: "group-image",
      title: "图片",
      menuKeys: ["insertImage", "uploadImage"],
    },
    {
      key: "group-video",
      title: "视频",
      menuKeys: ["insertVideo", "uploadVideo"],
    },
    "|",
    "insertTable",
    "codeBlock",
    "divider",
    "|",
    "undo",
    "redo",
    "|",
    "fullScreen",
  ],
};

watch(
  () => props.modelValue,
  (newVal) => {
    content.value = newVal;
  }
);

const handleChange = () => {
  emit("update:modelValue", content.value);
};

const handleCreated = (editor) => {
  editorRef.value = editor;
};

onBeforeUnmount(() => {
  const editor = editorRef.value;
  if (editor == null) return;
  editor.destroy();
});
</script>

<style scoped>
.editor-container {
  border: 1px solid var(--border-color);
  border-radius: 4px;
}

:deep(.w-e-text-container) {
  min-height: 300px !important;
}

:deep(.w-e-toolbar) {
  border-bottom: 1px solid var(--border-color) !important;
}

:deep(.w-e-bar-item button) {
  color: var(--text-primary) !important;
}

:deep(.w-e-bar-item button:hover) {
  background-color: var(--background-hover) !important;
}
</style> 