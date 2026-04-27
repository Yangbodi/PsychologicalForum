<template>
  <div class="forums-page">
    <div class="forums-header">
      <div class="search-bar">
        <el-input
          v-model="searchText"
          placeholder="可根据板块或主题查询..."
          prefix-icon="Search"
          clearable
          @input="handleSearch"
        />
      </div>
      <div class="view-mode">
        <el-radio-group v-model="viewMode" size="large">
          <el-radio-button label="card">
            <el-icon><Grid /></el-icon>
          </el-radio-button>
          <el-radio-button label="list">
            <el-icon><List /></el-icon>
          </el-radio-button>
        </el-radio-group>
      </div>
    </div>

    <div class="forums-container" :class="viewMode">
      <!-- 一级板块循环 -->
      <div
        v-for="section in filteredSections"
        :key="section.id"
        class="forum-section"
      >
        <div class="section-header">
          <div class="section-info">
            <img
              :src="section.iconUrl"
              :alt="section.name"
              class="section-icon"
            />
            <div class="section-title">
              <h2>{{ section.name }}</h2>
              <p class="description">{{ section.description }}</p>
            </div>
          </div>
          <div class="section-stats">
            <div class="stat-item">
              <span class="stat-value">{{ section.postCount }}</span>
              <span class="stat-label">总帖数</span>
            </div>
            <div class="stat-item">
              <span class="stat-value">{{ section.todayPostCount }}</span>
              <span class="stat-label">今日</span>
            </div>
          </div>
        </div>

        <!-- 二级板块循环 -->
        <div class="sub-sections">
          <div
            v-for="subSection in section.children"
            :key="subSection.id"
            class="sub-section"
            @click="goToSection(subSection.name, subSection.id)"
          >
            <div class="sub-section-info">
              <img
                :src="subSection.iconUrl"
                :alt="subSection.name"
                class="sub-section-icon"
              />
              <div class="sub-section-title">
                <h3>{{ subSection.name }}</h3>
                <p class="description">{{ subSection.description }}</p>
              </div>
            </div>
            <div class="sub-section-stats">
              <div class="stat-item">
                <span class="stat-value">{{ subSection.postCount }}</span>
                <span class="stat-label">总帖数</span>
              </div>
              <div class="stat-item">
                <span class="stat-value">{{ subSection.todayPostCount }}</span>
                <span class="stat-label">今日</span>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from "vue";
import { useRouter } from "vue-router";
import { Grid, List, Search } from "@element-plus/icons-vue";
import { getForumSections, getForumSectionByName } from "@/api/forum";

const router = useRouter();
const sections = ref([]);
const searchText = ref("");
const viewMode = ref("card");

// 根据搜索文本过滤板块
const filteredSections = computed(() => {
  if (!searchText.value) return sections.value;
  const keyword = searchText.value.toLowerCase();
  return sections.value.filter((section) => {
    // 搜索一级板块
    if (
      section.name.toLowerCase().includes(keyword) ||
      section.description.toLowerCase().includes(keyword)
    ) {
      return true;
    }
    // 搜索二级板块
    return section.children.some(
      (sub) =>
        sub.name.toLowerCase().includes(keyword) ||
        sub.description.toLowerCase().includes(keyword)
    );
  });
});

const loadSections = async () => {
  try {
    const res = await getForumSections();
    sections.value = res.data;
  } catch (error) {
    console.error("Load sections error:", error);
  }
};

const handleSearch = () => {
  if (searchText.value) {
    getForumSectionByName(searchText.value)
      .then((res) => {
        if (res.data) {
          sections.value = [res.data];
        }
      })
      .catch((error) => {
        console.error("Search section error:", error);
      });
  } else {
    loadSections();
  }
};

const goToSection = (sectionName, sectionId) => {
  router.push({
    path: `/forums/${sectionId}`,
  });
};

onMounted(() => {
  loadSections();
});
</script>

<style scoped>
.forums-page {
  padding: 24px;
  min-height: calc(100vh - 60px);
  background-color: var(--background-color);
}

.forums-header {
  max-width: 1200px;
  margin: 0 auto 24px;
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 16px;
}

.search-bar {
  flex: 1;
  max-width: 400px;
}

.forums-container {
  max-width: 1200px;
  margin: 0 auto;
}

.forums-container.list .sub-sections {
  display: flex;
  flex-direction: column;
}

.forum-section {
  background: white;
  border-radius: 8px;
  box-shadow: var(--box-shadow);
  margin-bottom: 24px;
  transition: all 0.3s;
}

.forum-section:hover {
  transform: translateY(-2px);
  box-shadow: var(--box-shadow-hover);
}

.section-header {
  padding: 20px;
  border-bottom: 1px solid var(--border-color);
  display: flex;
  justify-content: space-between;
  align-items: center;
  background: linear-gradient(135deg, #bfddb1, #badbaa, #b5cea8);
  border-radius: 8px 8px 0 0;
  color: white;
}

.section-info {
  display: flex;
  align-items: center;
  gap: 16px;
}

.section-icon {
  width: 48px;
  height: 48px;
  padding: 8px;
  background: rgba(255, 255, 255, 0.2);
  border-radius: 8px;
}

.section-title h2 {
  font-size: 20px;
  margin-bottom: 4px;
  color: white;
}

.section-header .description {
  color: rgba(255, 255, 255, 0.9);
  font-size: 14px;
}

.section-stats,
.sub-section-stats {
  display: flex;
  gap: 24px;
}

.section-header .stat-item {
  text-align: center;
  background: rgba(255, 255, 255, 0.1);
  padding: 8px 16px;
  border-radius: 8px;
}

.section-header .stat-value {
  color: white;
}

.section-header .stat-label {
  color: rgba(255, 255, 255, 0.9);
}

.stat-item {
  text-align: center;
}

.stat-value {
  display: block;
  font-size: 18px;
  font-weight: 500;
  color: var(--primary-color);
}

.stat-label {
  font-size: 12px;
  color: var(--text-secondary);
}

.sub-sections {
  padding: 16px;
  display: grid;
  gap: 16px;
  grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
}

.sub-section {
  padding: 16px;
  border-radius: 8px;
  background: var(--background-light);
  cursor: pointer;
  transition: all 0.3s;
  display: flex;
  justify-content: space-between;
  align-items: center;
  border: 1px solid var(--border-color);
}

.sub-section:hover {
  background: var(--background-lighter);
  transform: translateY(-2px);
  border-color: var(--primary-color);
}

.sub-section-info {
  display: flex;
  align-items: center;
  gap: 12px;
}

.sub-section-icon {
  width: 40px;
  height: 40px;
  padding: 6px;
  background: var(--background-lighter);
  border-radius: 8px;
}

.sub-section-title h3 {
  font-size: 16px;
  color: var(--text-primary);
  margin-bottom: 4px;
}

.sub-section .description {
  color: var(--text-secondary);
  font-size: 14px;
}

/* 列表模式样式 */
.forums-container.list .sub-section {
  margin-bottom: 8px;
}

.forums-container.list .sub-section:last-child {
  margin-bottom: 0;
}

/* 暗色主题适配 */
:deep(.dark) {
  .forum-section {
    background: var(--background-darker);
  }

  .sub-section {
    background: var(--background-dark);
  }

  .sub-section:hover {
    background: var(--background-darker);
  }
}
</style> 