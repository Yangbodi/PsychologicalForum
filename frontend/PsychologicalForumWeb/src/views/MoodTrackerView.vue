<template>
  <div class="mood-tracker">
    <div class="container">
      <bread-crumb :breadcrumbs="breadcrumbs" />

      <div class="mood-container">
        <!-- 今日心情记录 -->
        <div class="mood-record-card">
          <h2>今日心情</h2>
          <!-- 今日已记录状态 -->
          <div v-if="todayRecord" class="today-record">
            <div class="today-record-header">
              <div class="mood-display">
                <img
                  :src="getMoodIcon(todayRecord.moodType)"
                  :alt="getMoodName(todayRecord.moodType)"
                  class="mood-icon"
                />
                <span class="mood-name">{{
                  getMoodName(todayRecord.moodType)
                }}</span>
              </div>
              <el-button type="primary" link @click="showEditMode"
                >修改记录</el-button
              >
            </div>
            <div class="today-record-content">
              <p class="description">{{ todayRecord.description }}</p>
            </div>
          </div>

          <!-- 记录表单 -->
          <div v-if="!todayRecord || isEditing" class="record-form">
            <div class="mood-selector">
              <div
                v-for="mood in moods"
                :key="mood.type"
                :class="['mood-item', { active: selectedMood === mood.type }]"
                @click="selectedMood = mood.type"
              >
                <img :src="mood.icon" :alt="mood.name" class="mood-icon" />
                <span>{{ mood.name }}</span>
              </div>
            </div>
            <div class="mood-description">
              <el-input
                v-model="description"
                type="textarea"
                :rows="3"
                placeholder="记录一下今天的心情吧..."
                maxlength="200"
                show-word-limit
              />
            </div>
            <div class="record-actions">
              <el-button v-if="isEditing" @click="isEditing = false"
                >取消</el-button
              >
              <el-button
                type="primary"
                @click="handleSubmit"
                :loading="submitting"
              >
                {{ isEditing ? "保存修改" : "记录心情" }}
              </el-button>
            </div>
          </div>
        </div>

        <!-- 心情统计图表 -->
        <div class="mood-stats-card">
          <div class="stats-header">
            <h2>心情趋势</h2>
            <el-radio-group v-model="chartDays" @change="loadChartData">
              <el-radio-button :label="7">近7天</el-radio-button>
              <el-radio-button :label="30">近30天</el-radio-button>
            </el-radio-group>
          </div>
          <div class="chart-container" ref="chartRef"></div>
        </div>

        <!-- 历史记录 -->
        <div class="mood-history-card">
          <h2>历史记录</h2>
          <div class="history-list">
            <div
              v-for="record in historyRecords"
              :key="record.id"
              class="history-item"
            >
              <div class="history-mood">
                <img
                  :src="getMoodIcon(record.moodType)"
                  :alt="getMoodName(record.moodType)"
                  class="mood-icon"
                />
                <span class="mood-name">{{
                  getMoodName(record.moodType)
                }}</span>
              </div>
              <div class="history-content">
                <p class="description">{{ record.description }}</p>
                <span class="date">{{ formatDate(record.recordDate) }}</span>
              </div>
            </div>
          </div>
          <div class="pagination-container">
            <el-pagination
              v-model:current-page="currentPage"
              :page-size="pageSize"
              :total="total"
              :background="true"
              layout="prev, pager, next"
              @current-change="loadHistoryData"
            />
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from "vue";
import BreadCrumb from "@/components/common/BreadCrumb.vue";
import { graphic } from "echarts";
import {
  recordMood,
  getMoodHistory,
  getMoodChart,
  updateTodayMood,
} from "@/api/mood";
import { ElMessage } from "element-plus";
import * as echarts from "echarts";
import { format } from "date-fns";

// 面包屑
const breadcrumbs = ref([{ path: "/mood-tracker", title: "心情记录" }]);

// 心情选项
const moods = [
  { type: 5, name: "开心", icon: "/icon/开心表情.png" },
  { type: 4, name: "平静", icon: "/icon/退款成功.png" },
  { type: 3, name: "一般", icon: "/icon/平静表情.png" },
  { type: 2, name: "低落", icon: "/icon/低落.png" },
  { type: 1, name: "焦虑", icon: "/icon/伤心.png" },
];

// 当前选择的心情
const selectedMood = ref(null);
const description = ref("");
const submitting = ref(false);
const chartDays = ref(7);
const historyRecords = ref([]);
const currentPage = ref(1);
const pageSize = ref(10);
const total = ref(0);
const chartRef = ref(null);
let chart = null;
const isEditing = ref(false);

// 加载历史记录
const loadHistoryData = async (page = 1) => {
  try {
    const res = await getMoodHistory({
      pageIndex: page,
      pageSize: pageSize.value,
    });

    if (res.code === 200) {
      historyRecords.value = res.data.items;
      total.value = res.data.totalCount;
      currentPage.value = page;
    }
  } catch (error) {
    console.error("Load history error:", error);
  }
};

// 加载图表数据
const loadChartData = async () => {
  try {
    const res = await getMoodChart(chartDays.value);
    if (res.code === 200) {
      initChart(res.data);
    }
  } catch (error) {
    console.error("Load chart data error:", error);
  }
};

// 初始化图表
const initChart = (data) => {
  if (!chartRef.value) return;

  if (!chart) {
    chart = echarts.init(chartRef.value);
  }

  const option = {
    tooltip: {
      trigger: "axis",
      formatter: function (params) {
        const mood = moods.find((m) => m.type === params[0].value);
        return `${params[0].axisValue}<br/>${mood?.name || "未知"}`;
      },
    },
    xAxis: {
      type: "category",
      data: data.dates,
      axisLine: {
        lineStyle: {
          color: "#909399",
        },
      },
    },
    yAxis: {
      type: "value",
      min: 1,
      max: 5,
      interval: 1,
      axisLabel: {
        formatter: (value) => {
          const mood = moods.find((m) => m.type === value);
          return mood ? mood.name : value;
        },
      },
    },
    series: [
      {
        data: data.moodValues,
        type: "line",
        smooth: true,
        symbolSize: 8,
        lineStyle: {
          width: 3,
        },
        areaStyle: {
          opacity: 0.1,
        },
      },
    ],
  };

  chart.setOption(option);
};

// 获取心情图标和文字
const getMoodIcon = (type) => {
  const mood = moods.find((m) => m.type === type);
  return mood ? mood.icon : "";
};

const getMoodName = (type) => {
  const mood = moods.find((m) => m.type === type);
  return mood ? mood.name : "未知";
};

const formatDate = (date) => {
  return format(new Date(date), "yyyy-MM-dd");
};

// 提交心情记录
const handleSubmit = async () => {
  if (!selectedMood.value) {
    ElMessage.warning("请选择心情");
    return;
  }

  try {
    submitting.value = true;
    const data = {
      moodType: selectedMood.value,
      description: description.value,
    };

    const res = isEditing.value
      ? await updateTodayMood(data) // 使用修改接口
      : await recordMood(data); // 使用新增接口

    if (res.code === 200) {
      ElMessage.success(isEditing.value ? "修改成功" : "记录成功");
      selectedMood.value = null;
      description.value = "";
      isEditing.value = false;
      await Promise.all([loadHistoryData(), loadChartData()]);
    }
  } catch (error) {
    console.error("Record mood error:", error);
    ElMessage.error(
      error.response?.data?.message ||
        (isEditing.value ? "修改失败" : "记录失败")
    );
  } finally {
    submitting.value = false;
  }
};

// 获取今日记录
const todayRecord = computed(() => {
  const today = new Date().toISOString().split("T")[0];
  return historyRecords.value.find((record) =>
    record.recordDate.startsWith(today)
  );
});

// 显示编辑模式
const showEditMode = () => {
  if (todayRecord.value) {
    selectedMood.value = todayRecord.value.moodType;
    description.value = todayRecord.value.description;
    isEditing.value = true;
  }
};

// 格式化时间
const formatTime = (date) => {
  return format(new Date(date), "HH:mm");
};

onMounted(() => {
  loadHistoryData();
  loadChartData();

  // 监听窗口大小变化，调整图表大小
  window.addEventListener("resize", () => {
    chart?.resize();
  });
});
</script>

<style scoped>
.mood-tracker {
  padding: 30px 0 60px;
}

.container {
  max-width: 1200px;
  margin: 0 auto;
  padding: 0 20px;
}

.mood-container {
  margin-top: 24px;
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 24px;
}

.mood-record-card,
.mood-stats-card,
.mood-history-card {
  background: white;
  border-radius: 12px;
  border: 1px solid #ebeef5;
  padding: 24px;
}

.mood-history-card {
  grid-column: span 2;
}

h2 {
  font-size: 18px;
  color: var(--text-primary);
  margin-bottom: 20px;
}

.mood-selector {
  display: flex;
  gap: 20px;
  margin-bottom: 24px;
}

.mood-item {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 8px;
  cursor: pointer;
  padding: 12px;
  border-radius: 8px;
  transition: all 0.3s;
  border: 2px solid transparent;
  min-width: 80px;
}

.mood-item:hover {
  background: #f5f7fa;
  transform: translateY(-2px);
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.mood-item.active {
  background: rgba(155, 126, 222, 0.1);
  border-color: var(--primary-color);
  color: var(--primary-color);
  transform: translateY(-2px);
  box-shadow: 0 2px 12px rgba(155, 126, 222, 0.2);
}

.mood-icon {
  width: 40px;
  height: 40px;
  transition: transform 0.3s;
}

.mood-item.active .mood-icon {
  transform: scale(1.1);
}

.mood-item span {
  font-weight: 500;
}

.record-actions {
  margin-top: 16px;
  display: flex;
  justify-content: flex-end;
  gap: 12px;
}

.stats-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

.chart-container {
  height: 300px;
}

.history-list {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.history-item {
  display: flex;
  gap: 20px;
  padding: 16px;
  border-radius: 8px;
  background: #f5f7fa;
}

.history-date {
  text-align: center;
  min-width: 60px;
}

.date-day {
  font-size: 24px;
  font-weight: 500;
  color: var(--text-primary);
}

.date-month {
  font-size: 14px;
  color: var(--text-secondary);
}

.history-content {
  flex: 1;
}

.history-mood {
  display: flex;
  align-items: center;
  gap: 8px;
  margin-bottom: 8px;
  font-weight: 500;
}

.history-note {
  color: var(--text-secondary);
  font-size: 14px;
  line-height: 1.6;
}

.mood-icon-small {
  width: 24px;
  height: 24px;
}

.pagination-container {
  margin-top: 20px;
  display: flex;
  justify-content: center;
}

.today-record {
  background: #f8f9fa;
  border-radius: 12px;
  padding: 20px;
}

.today-record-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 16px;
}

.mood-display {
  display: flex;
  align-items: center;
  gap: 12px;
}

.mood-display .mood-icon {
  width: 48px;
  height: 48px;
}

.mood-display .mood-name {
  font-size: 18px;
  font-weight: 500;
  color: var(--text-primary);
}

.today-record-content {
  color: var(--text-secondary);
}

.today-record-content .description {
  font-size: 15px;
  line-height: 1.6;
  margin-bottom: 12px;
}

.record-form {
  animation: fadeIn 0.3s ease;
}

@keyframes fadeIn {
  from {
    opacity: 0;
    transform: translateY(10px);
  }
  to {
    opacity: 1;
    transform: translateY(0);
  }
}

@media (max-width: 768px) {
  .mood-container {
    grid-template-columns: 1fr;
  }

  .mood-history-card {
    grid-column: span 1;
  }
}
</style> 