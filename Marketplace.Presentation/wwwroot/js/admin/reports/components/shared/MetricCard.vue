<template>
  <div class="metric-card" :class="{ loading: loading }">
    <div v-if="loading" class="metric-skeleton">
      <div class="skeleton-icon"></div>
      <div class="skeleton-content">
        <div class="skeleton-line skeleton-title"></div>
        <div class="skeleton-line skeleton-value"></div>
        <div class="skeleton-line skeleton-change"></div>
      </div>
    </div>
    
    <div v-else class="metric-content">
      <!-- Icon -->
      <div class="metric-icon" :style="{ backgroundColor: iconColor }">
        <i :class="metric.icon || 'fas fa-chart-line'"></i>
      </div>
      
      <!-- Main Content -->
      <div class="metric-info">
        <h3 class="metric-label">{{ metric.label }}</h3>
        <div class="metric-value">
          {{ formattedValue }}
        </div>
        
        <!-- Change Indicator -->
        <div v-if="hasChange" class="metric-change" :class="changeClass">
          <i :class="changeIcon"></i>
          <span>{{ formattedChange }}</span>
          <span class="change-period">vs previous period</span>
        </div>
        
        <!-- Additional Info -->
        <div v-if="metric.description" class="metric-description">
          {{ metric.description }}
        </div>
      </div>
      
      <!-- Trend Indicator -->
      <div v-if="metric.trend" class="metric-trend">
        <div class="trend-chart">
          <svg width="60" height="30" viewBox="0 0 60 30">
            <path
              :d="trendPath"
              :stroke="trendColor"
              stroke-width="2"
              fill="none"
            />
          </svg>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { computed } from 'vue'

export default {
  name: 'MetricCard',
  props: {
    metric: {
      type: Object,
      required: true,
      default: () => ({})
    },
    loading: {
      type: Boolean,
      default: false
    }
  },
  setup(props) {
    const formattedValue = computed(() => {
      if (!props.metric.value && props.metric.value !== 0) return '-'
      
      const value = props.metric.value
      const type = props.metric.type || 'number'
      
      switch (type) {
        case 'currency':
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
    })

    const hasChange = computed(() => {
      return props.metric.changePercentage !== null && 
             props.metric.changePercentage !== undefined &&
             props.metric.previousValue !== null &&
             props.metric.previousValue !== undefined
    })

    const formattedChange = computed(() => {
      if (!hasChange.value) return ''
      
      const change = Math.abs(props.metric.changePercentage)
      return `${change.toFixed(1)}%`
    })

    const changeClass = computed(() => {
      if (!hasChange.value) return ''
      
      const change = props.metric.changePercentage
      if (change > 0) return 'positive'
      if (change < 0) return 'negative'
      return 'neutral'
    })

    const changeIcon = computed(() => {
      if (!hasChange.value) return ''
      
      const change = props.metric.changePercentage
      if (change > 0) return 'fas fa-arrow-up'
      if (change < 0) return 'fas fa-arrow-down'
      return 'fas fa-minus'
    })

    const iconColor = computed(() => {
      // Extract color from metric or use default based on type
      if (props.metric.color) return props.metric.color
      
      const type = props.metric.type || 'number'
      switch (type) {
        case 'currency':
          return '#10b981' // green
        case 'percentage':
          return '#3b82f6' // blue
        case 'number':
          return '#8b5cf6' // purple
        default:
          return '#6b7280' // gray
      }
    })

    const trendColor = computed(() => {
      if (!props.metric.trend) return '#6b7280'
      
      const trend = props.metric.trend
      if (trend === 'up') return '#10b981'
      if (trend === 'down') return '#ef4444'
      return '#6b7280'
    })

    const trendPath = computed(() => {
      if (!props.metric.trendData || !Array.isArray(props.metric.trendData)) {
        // Generate sample trend data if not provided
        const points = []
        const trend = props.metric.trend || 'neutral'
        
        for (let i = 0; i < 8; i++) {
          let y = 15 // middle
          if (trend === 'up') {
            y = 25 - (i * 2) + (Math.random() * 4 - 2)
          } else if (trend === 'down') {
            y = 5 + (i * 2) + (Math.random() * 4 - 2)
          } else {
            y = 15 + (Math.random() * 10 - 5)
          }
          
          points.push(`${i * 8.5},${Math.max(2, Math.min(28, y))}`)
        }
        
        return `M ${points.join(' L ')}`
      }
      
      // Use provided trend data
      const data = props.metric.trendData
      const maxValue = Math.max(...data)
      const minValue = Math.min(...data)
      const range = maxValue - minValue || 1
      
      const points = data.map((value, index) => {
        const x = (index / (data.length - 1)) * 55 + 2.5
        const y = 26 - ((value - minValue) / range) * 22
        return `${x},${y}`
      })
      
      return `M ${points.join(' L ')}`
    })

    return {
      formattedValue,
      hasChange,
      formattedChange,
      changeClass,
      changeIcon,
      iconColor,
      trendColor,
      trendPath
    }
  }
}
</script>

<style scoped>
.metric-card {
  background: white;
  border-radius: 12px;
  padding: 1.5rem;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
  transition: all 0.3s ease;
  border: 1px solid #f1f5f9;
}

.metric-card:hover {
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
  transform: translateY(-2px);
}

.metric-card.loading {
  pointer-events: none;
}

.metric-skeleton {
  display: flex;
  gap: 1rem;
  animation: pulse 1.5s ease-in-out infinite;
}

.skeleton-icon {
  width: 48px;
  height: 48px;
  background: #e2e8f0;
  border-radius: 12px;
  flex-shrink: 0;
}

.skeleton-content {
  flex: 1;
  space-y: 0.5rem;
}

.skeleton-line {
  height: 16px;
  background: #e2e8f0;
  border-radius: 4px;
}

.skeleton-title {
  width: 60%;
  margin-bottom: 0.5rem;
}

.skeleton-value {
  width: 80%;
  height: 24px;
  margin-bottom: 0.5rem;
}

.skeleton-change {
  width: 40%;
}

.metric-content {
  display: flex;
  align-items: flex-start;
  gap: 1rem;
}

.metric-icon {
  width: 48px;
  height: 48px;
  border-radius: 12px;
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
  font-size: 1.25rem;
  flex-shrink: 0;
}

.metric-info {
  flex: 1;
  min-width: 0;
}

.metric-label {
  font-size: 0.875rem;
  font-weight: 500;
  color: #6b7280;
  margin: 0 0 0.25rem 0;
  line-height: 1.2;
}

.metric-value {
  font-size: 1.875rem;
  font-weight: 700;
  color: #1f2937;
  line-height: 1.2;
  margin-bottom: 0.5rem;
}

.metric-change {
  display: flex;
  align-items: center;
  gap: 0.25rem;
  font-size: 0.75rem;
  font-weight: 500;
  margin-bottom: 0.5rem;
}

.metric-change.positive {
  color: #10b981;
}

.metric-change.negative {
  color: #ef4444;
}

.metric-change.neutral {
  color: #6b7280;
}

.change-period {
  color: #9ca3af;
  font-weight: 400;
}

.metric-description {
  font-size: 0.75rem;
  color: #9ca3af;
  line-height: 1.3;
}

.metric-trend {
  flex-shrink: 0;
  display: flex;
  align-items: center;
}

.trend-chart {
  opacity: 0.7;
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
  .metric-card {
    padding: 1rem;
  }
  
  .metric-content {
    gap: 0.75rem;
  }
  
  .metric-icon {
    width: 40px;
    height: 40px;
    font-size: 1rem;
  }
  
  .metric-value {
    font-size: 1.5rem;
  }
  
  .metric-trend {
    display: none;
  }
}
</style>
