<template>
  <div class="card">
    <div class="card-header">
      <p class="card-header-title">Sales Over Time</p>
      <div class="card-header-icon">
        <div class="select is-small">
          <select v-model="selectedPeriod" @change="periodChanged">
            <option value="week">Last Week</option>
            <option value="month">Last Month</option>
            <option value="year">Last Year</option>
          </select>
        </div>
      </div>
    </div>
    <div class="card-content">
      <canvas ref="chartCanvas" height="300"></canvas>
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
const chart = ref(null);
const selectedPeriod = ref('month');

const emit = defineEmits(['period-changed']);

const periodChanged = () => {
  emit('period-changed', selectedPeriod.value);
};

const initChart = () => {
  if (chart.value) {
    chart.value.destroy();
  }

  const ctx = chartCanvas.value.getContext('2d');
  
  chart.value = new Chart(ctx, {
    type: 'line',
    data: {
      labels: props.data.map(item => item.label),
      datasets: [{
        label: 'Sales',
        data: props.data.map(item => item.value),
        backgroundColor: 'rgba(75, 192, 192, 0.2)',
        borderColor: 'rgba(75, 192, 192, 1)',
        borderWidth: 2,
        tension: 0.4,
        fill: true
      }]
    },
    options: {
      responsive: true,
      maintainAspectRatio: false,
      plugins: {
        legend: {
          display: false
        },
        tooltip: {
          mode: 'index',
          intersect: false
        }
      },
      scales: {
        y: {
          beginAtZero: true,
          grid: {
            color: 'rgba(200, 200, 200, 0.1)'
          },
          ticks: {
            color: '#f5f5f5'
          }
        },
        x: {
          grid: {
            display: false
          },
          ticks: {
            color: '#f5f5f5'
          }
        }
      }
    }
  });
};

watch(() => props.data, () => {
  initChart();
}, { deep: true });

onMounted(() => {
  if (props.data.length > 0) {
    initChart();
  }
});
</script>

<style scoped>
.card {
  margin-bottom: 1.5rem;
}

.card-header-icon {
  padding: 0.75rem;
}
</style>
