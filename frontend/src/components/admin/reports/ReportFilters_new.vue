<template>
  <div class="report-filters">
    <div class="filters-header">
      <h3 class="filters-title">
        <i class="fas fa-filter"></i>
        Report Filters
      </h3>
      <button @click="resetFilters" class="reset-btn">
        <i class="fas fa-undo"></i>
        Reset
      </button>
    </div>

    <div class="filters-grid">
      <!-- Report Type Filter -->
      <div class="filter-group" v-if="showReportType">
        <label class="filter-label">Report Type</label>
        <select 
          v-model="localReportType" 
          @change="handleReportTypeChange"
          class="filter-select"
        >
          <option value="">Select Report Type</option>
          <option value="financial">Financial Reports</option>
          <option value="sales">Sales Reports</option>
          <option value="products">Product Reports</option>
          <option value="users">User Reports</option>
          <option value="orders">Order Reports</option>
        </select>
      </div>

      <!-- Date Range Filter -->
      <div class="filter-group">
        <label class="filter-label">Date Range</label>
        <div class="date-range-container">
          <input 
            type="date" 
            v-model="localDateRange.startDate"
            @change="handleDateChange"
            class="filter-input date-input"
            placeholder="Start Date"
          />
          <span class="date-separator">to</span>
          <input 
            type="date" 
            v-model="localDateRange.endDate"
            @change="handleDateChange"
            class="filter-input date-input"
            placeholder="End Date"
          />
        </div>
      </div>

      <!-- Quick Date Presets -->
      <div class="filter-group">
        <label class="filter-label">Quick Presets</label>
        <div class="preset-buttons">
          <button 
            v-for="preset in datePresets" 
            :key="preset.key"
            @click="applyDatePreset(preset)"
            class="preset-btn"
            :class="{ active: activePreset === preset.key }"
          >
            {{ preset.label }}
          </button>
        </div>
      </div>
    </div>

    <!-- Apply Filters Button -->
    <div class="filters-actions">
      <button @click="applyFilters" class="apply-btn" :disabled="!canApplyFilters">
        <i class="fas fa-search"></i>
        Generate Report
      </button>
      <div class="filters-summary" v-if="activeFiltersCount > 0">
        {{ activeFiltersCount }} filter{{ activeFiltersCount > 1 ? 's' : '' }} applied
      </div>
    </div>
  </div>
</template>

<script>
import { ref, reactive, computed, watch, onMounted } from 'vue'

export default {
  name: 'ReportFilters',
  props: {
    reportType: {
      type: String,
      default: ''
    },
    showReportType: {
      type: Boolean,
      default: true
    },
    dateRange: {
      type: Object,
      default: () => ({
        startDate: '',
        endDate: ''
      })
    },
    additionalFilters: {
      type: Object,
      default: () => ({})
    }
  },
  emits: ['filters-changed', 'report-type-changed'],
  setup(props, { emit }) {
    // Local state
    const localReportType = ref(props.reportType)
    const localDateRange = reactive({
      startDate: props.dateRange.startDate || '',
      endDate: props.dateRange.endDate || ''
    })
    const localAdditionalFilters = reactive({ ...props.additionalFilters })
    const activePreset = ref('')

    // Date presets
    const datePresets = ref([
      {
        key: 'today',
        label: 'Today',
        startDate: new Date().toISOString().split('T')[0],
        endDate: new Date().toISOString().split('T')[0]
      },
      {
        key: 'yesterday',
        label: 'Yesterday',
        startDate: new Date(Date.now() - 86400000).toISOString().split('T')[0],
        endDate: new Date(Date.now() - 86400000).toISOString().split('T')[0]
      },
      {
        key: 'last7days',
        label: 'Last 7 Days',
        startDate: new Date(Date.now() - 7 * 86400000).toISOString().split('T')[0],
        endDate: new Date().toISOString().split('T')[0]
      },
      {
        key: 'last30days',
        label: 'Last 30 Days',
        startDate: new Date(Date.now() - 30 * 86400000).toISOString().split('T')[0],
        endDate: new Date().toISOString().split('T')[0]
      },
      {
        key: 'thismonth',
        label: 'This Month',
        startDate: new Date(new Date().getFullYear(), new Date().getMonth(), 1).toISOString().split('T')[0],
        endDate: new Date().toISOString().split('T')[0]
      },
      {
        key: 'lastmonth',
        label: 'Last Month',
        startDate: new Date(new Date().getFullYear(), new Date().getMonth() - 1, 1).toISOString().split('T')[0],
        endDate: new Date(new Date().getFullYear(), new Date().getMonth(), 0).toISOString().split('T')[0]
      }
    ])

    // Computed properties
    const canApplyFilters = computed(() => {
      return localDateRange.startDate && localDateRange.endDate
    })

    const activeFiltersCount = computed(() => {
      let count = 0
      if (localReportType.value) count++
      if (localDateRange.startDate && localDateRange.endDate) count++
      return count
    })

    // Methods
    const handleReportTypeChange = () => {
      emit('report-type-changed', localReportType.value)
      emitFiltersChanged()
    }

    const handleDateChange = () => {
      activePreset.value = ''
      emitFiltersChanged()
    }

    const applyDatePreset = (preset) => {
      localDateRange.startDate = preset.startDate
      localDateRange.endDate = preset.endDate
      activePreset.value = preset.key
      emitFiltersChanged()
    }

    const resetFilters = () => {
      localReportType.value = ''
      localDateRange.startDate = ''
      localDateRange.endDate = ''
      Object.keys(localAdditionalFilters).forEach(key => {
        delete localAdditionalFilters[key]
      })
      activePreset.value = ''
      emitFiltersChanged()
    }

    const applyFilters = () => {
      emitFiltersChanged()
    }

    const emitFiltersChanged = () => {
      const filters = {
        reportType: localReportType.value,
        startDate: localDateRange.startDate,
        endDate: localDateRange.endDate,
        ...localAdditionalFilters
      }
      emit('filters-changed', filters)
    }

    // Initialize with default date range if not provided
    onMounted(() => {
      if (!localDateRange.startDate || !localDateRange.endDate) {
        const thirtyDaysAgo = new Date(Date.now() - 30 * 86400000).toISOString().split('T')[0]
        const today = new Date().toISOString().split('T')[0]
        
        localDateRange.startDate = thirtyDaysAgo
        localDateRange.endDate = today
        activePreset.value = 'last30days'
      }
    })

    // Watch for prop changes
    watch(() => props.reportType, (newValue) => {
      localReportType.value = newValue
    })

    watch(() => props.dateRange, (newValue) => {
      localDateRange.startDate = newValue.startDate || ''
      localDateRange.endDate = newValue.endDate || ''
    }, { deep: true })

    return {
      localReportType,
      localDateRange,
      localAdditionalFilters,
      activePreset,
      datePresets,
      canApplyFilters,
      activeFiltersCount,
      handleReportTypeChange,
      handleDateChange,
      applyDatePreset,
      resetFilters,
      applyFilters
    }
  }
}
</script>

<style scoped>
.report-filters {
  background: white;
  border-radius: 8px;
  border: 1px solid #e5e7eb;
  padding: 24px;
  margin-bottom: 24px;
}

.filters-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

.filters-title {
  font-size: 1.125rem;
  font-weight: 600;
  color: #111827;
  margin: 0;
  display: flex;
  align-items: center;
  gap: 8px;
}

.filters-title i {
  color: #667eea;
}

.reset-btn {
  padding: 8px 16px;
  background: #f3f4f6;
  border: 1px solid #d1d5db;
  border-radius: 6px;
  color: #6b7280;
  cursor: pointer;
  font-size: 0.875rem;
  display: flex;
  align-items: center;
  gap: 6px;
  transition: all 0.2s;
}

.reset-btn:hover {
  background: #e5e7eb;
  color: #374151;
}

.filters-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 20px;
  margin-bottom: 24px;
}

.filter-group {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.filter-label {
  font-weight: 600;
  color: #374151;
  font-size: 0.875rem;
}

.filter-select,
.filter-input {
  padding: 8px 12px;
  border: 1px solid #d1d5db;
  border-radius: 6px;
  font-size: 0.875rem;
  background: white;
  transition: border-color 0.2s;
}

.filter-select:focus,
.filter-input:focus {
  outline: none;
  border-color: #667eea;
  box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1);
}

.date-range-container {
  display: flex;
  align-items: center;
  gap: 12px;
}

.date-separator {
  color: #6b7280;
  font-size: 0.875rem;
}

.date-input {
  flex: 1;
}

.preset-buttons {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
}

.preset-btn {
  padding: 6px 12px;
  background: #f9fafb;
  border: 1px solid #e5e7eb;
  border-radius: 6px;
  color: #6b7280;
  cursor: pointer;
  font-size: 0.75rem;
  transition: all 0.2s;
}

.preset-btn:hover {
  background: #f3f4f6;
  color: #374151;
}

.preset-btn.active {
  background: #667eea;
  color: white;
  border-color: #667eea;
}

.filters-actions {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding-top: 20px;
  border-top: 1px solid #e5e7eb;
}

.apply-btn {
  padding: 10px 20px;
  background: #667eea;
  color: white;
  border: none;
  border-radius: 6px;
  font-weight: 600;
  cursor: pointer;
  display: flex;
  align-items: center;
  gap: 8px;
  transition: all 0.2s;
}

.apply-btn:hover:not(:disabled) {
  background: #5a67d8;
}

.apply-btn:disabled {
  background: #9ca3af;
  cursor: not-allowed;
}

.filters-summary {
  color: #6b7280;
  font-size: 0.875rem;
}

@media (max-width: 768px) {
  .filters-grid {
    grid-template-columns: 1fr;
  }

  .date-range-container {
    flex-direction: column;
    align-items: stretch;
  }

  .preset-buttons {
    justify-content: center;
  }

  .filters-actions {
    flex-direction: column;
    gap: 12px;
    align-items: stretch;
  }
}
</style>
