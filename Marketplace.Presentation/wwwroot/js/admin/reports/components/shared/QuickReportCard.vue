<template>
  <div class="quick-report-card" :class="{ loading: loading }">
    <div v-if="loading" class="report-skeleton">
      <div class="skeleton-header">
        <div class="skeleton-icon"></div>
        <div class="skeleton-title"></div>
      </div>
      <div class="skeleton-content">
        <div class="skeleton-chart"></div>
        <div class="skeleton-metrics">
          <div class="skeleton-metric" v-for="i in 3" :key="i"></div>
        </div>
      </div>
    </div>
    
    <div v-else class="report-content">
      <!-- Header -->
      <div class="report-header">
        <div class="header-left">
          <div class="report-icon" :style="{ backgroundColor: report.color }">
            <i :class="report.icon"></i>
          </div>
          <div class="header-info">
            <h3 class="report-title">{{ report.title }}</h3>
            <p class="report-description">{{ report.description }}</p>
          </div>
        </div>
        
        <button 
          @click="$emit('view-details', report.type)"
          class="view-details-btn"
          title="View detailed report"
        >
          <i class="fas fa-external-link-alt"></i>
        </button>
      </div>
      
      <!-- Quick Metrics -->
      <div v-if="quickMetrics.length > 0" class="quick-metrics">
        <div 
          v-for="metric in quickMetrics"
          :key="metric.key"
          class="quick-metric"
        >
          <div class="metric-value">{{ formatMetricValue(metric) }}</div>
          <div class="metric-label">{{ metric.label }}</div>
        </div>
      </div>
      
      <!-- Mini Chart -->
      <div v-if="hasChartData" class="mini-chart">
        <canvas 
          :ref="`chart-${report.type}`"
          :id="`mini-chart-${report.type}`"
          width="300"
          height="120"
        ></canvas>
      </div>
      
      <!-- No Data State -->
      <div v-else class="no-data">
        <i class="fas fa-chart-line"></i>
        <p>No data available for the selected period</p>
      </div>
      
      <!-- Summary Stats -->
      <div v-if="summaryStats" class="summary-stats">
        <div class="stat-item">
          <span class="stat-label">Total Records:</span>
          <span class="stat-value">{{ summaryStats.totalRecords || 0 }}</span>
        </div>
        <div class="stat-item">
          <span class="stat-label">Last Updated:</span>
          <span class="stat-value">{{ formatLastUpdated(summaryStats.lastUpdated) }}</span>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { computed, onMounted, nextTick, ref, watchEffect } from 'vue'
import { Chart } from 'chart.js'

export default {
  name: 'QuickReportCard',
  props: {
    report: {
      type: Object,
      required: true,
      default: () => ({})
    },
    loading: {
      type: Boolean,
      default: false
    }
  },
  emits: ['view-details'],
  setup(props) {
    const chartInstance = ref(null)

    const quickMetrics = computed(() => {
      if (!props.report.data?.metrics?.items) return []
      return props.report.data.metrics.items.slice(0, 3)
    })

    const hasChartData = computed(() => {
      const chartData = props.report.data?.charts?.primary?.data
      return chartData && chartData.labels && chartData.labels.length > 0
    })

    const summaryStats = computed(() => {
      const summary = props.report.data?.summary
      if (!summary) return null
      
      return {
        totalRecords: summary.metadata?.totalRecords || 
                     summary.metadata?.totalOrders ||
                     summary.metadata?.totalProducts ||
                     summary.metadata?.totalUsers ||
                     0,
        lastUpdated: summary.generatedAt
      }
    })

    const formatMetricValue = (metric) => {
      if (!metric.value && metric.value !== 0) return '-'
      
      const value = metric.value
      const type = metric.type || 'number'
      
      switch (type) {
        case 'currency':
          if (value >= 1000000) {
            return `$${(value / 1000000).toFixed(1)}M`
          } else if (value >= 1000) {
            return `$${(value / 1000).toFixed(1)}K`
          }
          return new Intl.NumberFormat('en-US', {
            style: 'currency',
            currency: 'USD',
            minimumFractionDigits: 0,
            maximumFractionDigits: 0
          }).format(value)
        
        case 'percentage':
          return `${value.toFixed(1)}%`
        
        case 'number':
          if (value >= 1000000) {
            return `${(value / 1000000).toFixed(1)}M`
          } else if (value >= 1000) {
            return `${(value / 1000).toFixed(1)}K`
          }
          return value.toLocaleString()
        
        default:
          return value.toString()
      }
    }

    const formatLastUpdated = (dateString) => {
      if (!dateString) return 'Unknown'
      
      const date = new Date(dateString)
      const now = new Date()
      const diffMs = now - date
      const diffMins = Math.floor(diffMs / 60000)
      
      if (diffMins < 1) return 'Just now'
      if (diffMins < 60) return `${diffMins}m ago`
      
      const diffHours = Math.floor(diffMins / 60)
      if (diffHours < 24) return `${diffHours}h ago`
      
      const diffDays = Math.floor(diffHours / 24)
      if (diffDays < 7) return `${diffDays}d ago`
      
      return date.toLocaleDateString()
    }

    const createMiniChart = async () => {
      if (!hasChartData.value) return
      
      await nextTick()
      
      const canvas = document.getElementById(`mini-chart-${props.report.type}`)
      if (!canvas) return
      
      // Destroy existing chart
      if (chartInstance.value) {
        chartInstance.value.destroy()
      }
      
      const ctx = canvas.getContext('2d')
      const chartData = props.report.data.charts.primary.data
      
      // Determine chart type based on data
      const chartType = props.report.data.charts.primary.type || 'line'
      
      const config = {
        type: chartType === 'bar' ? 'bar' : 'line',
        data: {
          labels: chartData.labels.slice(0, 10), // Limit to 10 points for mini chart
          datasets: [{
            data: chartData.datasets[0]?.data?.slice(0, 10) || [],
            backgroundColor: chartType === 'bar' ? 
              `${props.report.color}40` : 
              `${props.report.color}20`,
            borderColor: props.report.color,
            borderWidth: 2,
            fill: chartType !== 'bar',
            tension: 0.4,
            pointRadius: 0,
            pointHoverRadius: 4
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
              enabled: true,
              mode: 'index',
              intersect: false,
              backgroundColor: 'rgba(0, 0, 0, 0.8)',
              titleColor: 'white',
              bodyColor: 'white',
              borderColor: props.report.color,
              borderWidth: 1
            }
          },
          scales: {
            x: {
              display: false,
              grid: {
                display: false
              }
            },
            y: {
              display: false,
              grid: {
                display: false
              }
            }
          },
          elements: {
            point: {
              radius: 0
            }
          },
          interaction: {
            intersect: false,
            mode: 'index'
          }
        }
      }
      
      chartInstance.value = new Chart(ctx, config)
    }

    onMounted(() => {
      if (hasChartData.value) {
        createMiniChart()
      }
    })

    // Watch for data changes
    watchEffect(() => {
      if (hasChartData.value && !props.loading) {
        createMiniChart()
      }
    })

    return {
      quickMetrics,
      hasChartData,
      summaryStats,
      formatMetricValue,
      formatLastUpdated
    }
  }
}
</script>

<style scoped>
.quick-report-card {
  background: white;
  border-radius: 12px;
  padding: 1.5rem;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
  transition: all 0.3s ease;
  border: 1px solid #f1f5f9;
  height: 100%;
  display: flex;
  flex-direction: column;
}

.quick-report-card:hover {
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
  transform: translateY(-2px);
}

.quick-report-card.loading {
  pointer-events: none;
}

.report-skeleton {
  animation: pulse 1.5s ease-in-out infinite;
}

.skeleton-header {
  display: flex;
  align-items: center;
  gap: 1rem;
  margin-bottom: 1.5rem;
}

.skeleton-icon {
  width: 40px;
  height: 40px;
  background: #e2e8f0;
  border-radius: 8px;
}

.skeleton-title {
  flex: 1;
  height: 20px;
  background: #e2e8f0;
  border-radius: 4px;
}

.skeleton-content {
  space-y: 1rem;
}

.skeleton-chart {
  height: 120px;
  background: #e2e8f0;
  border-radius: 8px;
  margin-bottom: 1rem;
}

.skeleton-metrics {
  display: flex;
  gap: 1rem;
}

.skeleton-metric {
  flex: 1;
  height: 60px;
  background: #e2e8f0;
  border-radius: 8px;
}

.report-content {
  display: flex;
  flex-direction: column;
  height: 100%;
}

.report-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 1.5rem;
}

.header-left {
  display: flex;
  align-items: center;
  gap: 1rem;
  flex: 1;
}

.report-icon {
  width: 40px;
  height: 40px;
  border-radius: 8px;
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
  font-size: 1.125rem;
  flex-shrink: 0;
}

.header-info {
  flex: 1;
  min-width: 0;
}

.report-title {
  font-size: 1.125rem;
  font-weight: 600;
  color: #1f2937;
  margin: 0 0 0.25rem 0;
  line-height: 1.2;
}

.report-description {
  font-size: 0.875rem;
  color: #6b7280;
  margin: 0;
  line-height: 1.3;
}

.view-details-btn {
  padding: 0.5rem;
  background: #f3f4f6;
  border: 1px solid #e5e7eb;
  border-radius: 6px;
  color: #6b7280;
  cursor: pointer;
  transition: all 0.2s ease;
  flex-shrink: 0;
}

.view-details-btn:hover {
  background: #e5e7eb;
  color: #374151;
}

.quick-metrics {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(80px, 1fr));
  gap: 1rem;
  margin-bottom: 1.5rem;
}

.quick-metric {
  text-align: center;
  padding: 0.75rem;
  background: #f8fafc;
  border-radius: 8px;
}

.metric-value {
  font-size: 1.25rem;
  font-weight: 700;
  color: #1f2937;
  line-height: 1.2;
}

.metric-label {
  font-size: 0.75rem;
  color: #6b7280;
  margin-top: 0.25rem;
  line-height: 1.2;
}

.mini-chart {
  flex: 1;
  min-height: 120px;
  margin-bottom: 1rem;
  position: relative;
}

.no-data {
  flex: 1;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  color: #9ca3af;
  text-align: center;
  padding: 2rem 0;
}

.no-data i {
  font-size: 2rem;
  margin-bottom: 0.5rem;
  opacity: 0.5;
}

.no-data p {
  margin: 0;
  font-size: 0.875rem;
}

.summary-stats {
  border-top: 1px solid #f3f4f6;
  padding-top: 1rem;
  margin-top: auto;
}

.stat-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 0.5rem;
}

.stat-item:last-child {
  margin-bottom: 0;
}

.stat-label {
  font-size: 0.75rem;
  color: #6b7280;
}

.stat-value {
  font-size: 0.75rem;
  font-weight: 500;
  color: #1f2937;
}

@keyframes pulse {
  0%, 100% {
    opacity: 1;
  }
  50% {
    opacity: 0.5;
  }
}

@media (max-width: 640px) {
  .quick-report-card {
    padding: 1rem;
  }
  
  .header-left {
    gap: 0.75rem;
  }
  
  .report-icon {
    width: 32px;
    height: 32px;
    font-size: 1rem;
  }
  
  .quick-metrics {
    grid-template-columns: repeat(2, 1fr);
  }
}
</style>
