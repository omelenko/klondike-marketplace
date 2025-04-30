<template>
  <div class="card">
    <div class="card-header">
      <p class="card-header-title">Orders by Status</p>
    </div>
    <div class="card-content">
      <div class="chart-container">
        <canvas ref="chartCanvas"></canvas>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, watch } from 'vue';
import Chart from 'chart.js/auto';

const props = defineProps({
  data: {
    type: Array,
    required: true
  }
});

const chartCanvas = ref(null);
let chart = null;

const createChart = () => {
  if (!chartCanvas.value) return;
  
  const ctx = chartCanvas.value.getContext('2d');
  
  // Extract labels and data from props
  const labels = props.data.map(item => item.status);
  const data = props.data.map(item => item.count);
  const colors = [
    '#3B82F6', // blue
    '#10B981', // green
    '#F59E0B', // yellow
    '#EF4444', // red
    '#8B5CF6'  // purple
  ];
  
  // Create chart
  chart = new Chart(ctx, {
    type: 'doughnut',
    data: {
      labels: labels,
      datasets: [{
        data: data,
        backgroundColor: colors,
        borderWidth: 1
      }]
    },
    options: {
      responsive: true,
      maintainAspectRatio: false,
      plugins: {
        legend: {
          position: 'right',
          labels: {
            color: '#f3f4f6'
          }
        }
      }
    }
  });
};

const updateChart = () => {
  if (!chart) return;
  
  // Update chart data
  chart.data.labels = props.data.map(item => item.status);
  chart.data.datasets[0].data = props.data.map(item => item.count);
  chart.update();
};

// Watch for data changes
watch(() => props.data, () => {
  if (chart) {
    updateChart();
  } else {
    createChart();
  }
}, { deep: true });

onMounted(() => {
  if (props.data.length > 0) {
    createChart();
  }
});
</script>

<style scoped>
.chart-container {
  height: 300px;
  position: relative;
}
</style>
