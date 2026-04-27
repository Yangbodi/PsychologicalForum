<template>
  <div class="breadcrumb">
    <el-breadcrumb separator="/">
      <el-breadcrumb-item :to="{ path: '/' }">首页</el-breadcrumb-item>
      <el-breadcrumb-item
        v-for="item in breadcrumbs"
        :key="item.path"
        :to="item.path"
      >
        {{ item.title }}
      </el-breadcrumb-item>
    </el-breadcrumb>
  </div>
</template>

<script setup>
defineProps({
  breadcrumbs: {
    type: Array,
    required: true,
  },
});
</script>

<style scoped>
.breadcrumb {
  padding: 16px 0;
  color: var(--text-secondary);
}

:deep(.el-breadcrumb__item) {
  .el-breadcrumb__inner {
    color: var(--text-secondary);
    &.is-link:hover {
      color: var(--primary-color);
    }
  }
  &:last-child .el-breadcrumb__inner {
    color: var(--text-primary);
  }
}
</style> 