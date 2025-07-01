<template>
  <div class="report-filters">
    <div class="filters-header">
      <h3 class="filters-title">
        <i class="fas fa-filter"></i>
        Report Filters
      </h3>
      <button 
        @click="resetFilters"
        class="reset-btn"
        title="Reset to defaults"
      >
        <i class="fas fa-undo"></i>
        Reset
      </button>
    </div>

    <div class="filters-content">
      <!-- Report Type (if enabled) -->
      <div v-if="showReportType" class="filter-group">
        <label class="filter-label">Report Type</label>
        <select 
          v-model="localFilters.reportType"
          @change="emitFiltersChanged"
          class="filter-select"
        >
          <option value="financial">Financial</option>
          <option value="sales">Sales</option>
          <option value="products">Products</option>
          <option value="users">Users</option>
          <option value="orders">Orders</option>
        </select>
      </div>

      <!-- Date Range -->
      <div class="filter-group">
        <label class="filter-label">Date Range</label>
        <div class="date-range-container">
          <!-- Quick Presets -->
          <div class="date-presets">
            <button
              v-for="preset in datePresets"
              :key="preset.value"
              @click="selectDatePreset(preset.value)"
              :class="['preset-btn', { active: selectedPreset === preset.value }]"
            >
              {{ preset.label }}
            </button>
          </div>
          
          <!-- Custom Date Inputs -->
          <div class="date-inputs">
            <div class="date-input-group">
              <label class="date-label">From</label>
              <input
                v-model="localFilters.startDate"
                @change="handleDateChange"
                type="date"
                class="date-input"
                :max="localFilters.endDate"
              />
            </div>
            <div class="date-input-group">
              <label class="date-label">To</label>
              <input
                v-model="localFilters.endDate"
                @change="handleDateChange"
                type="date"
                class="date-input"
                :min="localFilters.startDate"
                :max="maxDate"
              />
            </div>
          </div>
        </div>
      </div>

      <!-- Additional Filters (dynamic based on report type) -->
      <div v-if="additionalFilters.length > 0" class="additional-filters">
        <div 
          v-for="filter in additionalFilters"
          :key="filter.key"
          class="filter-group"
        >
          <label class="filter-label">{{ filter.label }}</label>
          
          <!-- Select Filter -->
          <select
            v-if="filter.type === 'select'"
            v-model="localFilters[filter.key]"
            @change="emitFiltersChanged"
            class="filter-select"
          >
            <option value="">All {{ filter.label }}</option>
            <option
              v-for="option in filter.options"
              :key="option.value"
              :value="option.value"
            >
              {{ option.label }}
            </option>
          </select>

          <!-- Number Range Filter -->
          <div v-else-if="filter.type === 'range'" class="range-inputs">
            <input
              v-model="localFilters[filter.key + '_min']"
              @input="emitFiltersChanged"
              type="number"
              :placeholder="`Min ${filter.label}`"
              class="range-input"
              :min="filter.min"
              :max="filter.max"
            />
            <span class="range-separator">to</span>
            <input
              v-model="localFilters[filter.key + '_max']"
              @input="emitFiltersChanged"
              type="number"
              :placeholder="`Max ${filter.label}`"
              class="range-input"
              :min="filter.min"
              :max="filter.max"
            />
          </div>

          <!-- Text Filter -->
          <input
            v-else-if="filter.type === 'text'"
            v-model="localFilters[filter.key]"
            @input="emitFiltersChanged"
            type="text"
            :placeholder="filter.placeholder"
            class="filter-input"
          />
        </div>
      </div>

      <!-- Apply Button -->
      <div class="filter-actions">
        <button 
          @click="applyFilters"
          :disabled="!hasChanges"
          class="apply-btn"
        >
          <i class="fas fa-search"></i>
          Apply Filters
        </button>
        
        <div class="filter-info">
          <span class="date-range-display">
            {{ formatDateRange(localFilters.startDate, localFilters.endDate) }}
          </span>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { ref, computed, watch, onMounted } from 'vue'
import { useReportsStore } from '../../stores/reportsStore.js'

export default {
  name: 'ReportFilters',
  props: {
    showReportType: {
      type: Boolean,
      default: true
    },
    reportType: {
      type: String,
      default: 'sales'
    }
  },
  emits: ['filters-changed'],
  setup(props, { emit }) {
    const reportsStore = useReportsStore()
    
    const localFilters = ref({ ...reportsStore.filters })
    const selectedPreset = ref('')
    const hasChanges = ref(false)

    const maxDate = computed(() => {
      return new Date().toISOString().split('T')[0]
    })

    const datePresets = ref([
      { value: 'today', label: 'Today' },
      { value: 'yesterday', label: 'Yesterday' },
      { value: 'last7days', label: 'Last 7 Days' },
      { value: 'last30days', label: 'Last 30 Days' },
      { value: 'thisMonth', label: 'This Month' },
      { value: 'lastMonth', label: 'Last Month' },
      { value: 'thisYear', label: 'This Year' },
      { value: 'lastYear', label: 'Last Year' }
    ])

    const additionalFilters = computed(() => {
      const reportType = props.reportType || localFilters.value.reportType
      
      switch (reportType) {
        case 'financial':
          return [
            {
              key: 'amount',
              label: 'Transaction Amount',
              type: 'range',
              min: 0,
              max: 100000
            },
            {
              key: 'transactionType',
              label: 'Transaction Type',
              type: 'select',
              options: [
                { value: 'sale', label: 'Sales' },
                { value: 'refund', label: 'Refunds' },
                { value: 'commission', label: 'Commission' }
              ]
            }
          ]
        
        case 'sales':
          return [
            {
              key: 'category',
              label: 'Product Category',
              type: 'select',
              options: [
                { value: 'electronics', label: 'Electronics' },
                { value: 'clothing', label: 'Clothing' },
                { value: 'books', label: 'Books' },
                { value: 'home', label: 'Home & Garden' }
              ]
            },
            {
              key: 'price',
              label: 'Product Price',
              type: 'range',
              min: 0,
              max: 10000
            }
          ]
        
        case 'products':
          return [
            {
              key: 'status',
              label: 'Product Status',
              type: 'select',
              options: [
                { value: 'active', label: 'Active' },
                { value: 'inactive', label: 'Inactive' },
                { value: 'draft', label: 'Draft' }
              ]
            },
            {
              key: 'rating',
              label: 'Rating',
              type: 'range',
              min: 1,
              max: 5
            }
          ]
        
        case 'users':
          return [
            {
              key: 'role',
              label: 'User Role',
              type: 'select',
              options: [
                { value: 'buyer', label: 'Buyers' },
                { value: 'seller', label: 'Sellers' },
                { value: 'admin', label: 'Admins' }
              ]
            },
            {
              key: 'orderCount',
              label: 'Order Count',
              type: 'range',
              min: 0,
              max: 100
            }
          ]
        
        case 'orders':
          return [
            {
              key: 'status',
              label: 'Order Status',
              type: 'select',
              options: [
                { value: 'pending', label: 'Pending' },
                { value: 'processing', label: 'Processing' },
                { value: 'shipped', label: 'Shipped' },
                { value: 'delivered', label: 'Delivered' },
                { value: 'cancelled', label: 'Cancelled' }
              ]
            },
            {
              key: 'total',
              label: 'Order Total',
              type: 'range',
              min: 0,
              max: 5000
            }
          ]
        
        default:
          return []
      }
    })

    const selectDatePreset = (preset) => {
      selectedPreset.value = preset
      reportsStore.setDateRange(preset)
      localFilters.value.startDate = reportsStore.filters.startDate
      localFilters.value.endDate = reportsStore.filters.endDate
      emitFiltersChanged()
    }

    const handleDateChange = () => {
      selectedPreset.value = ''
      emitFiltersChanged()
    }

    const emitFiltersChanged = () => {
      hasChanges.value = true
      emit('filters-changed', { ...localFilters.value })
    }

    const applyFilters = () => {
      reportsStore.updateFilters(localFilters.value)
      hasChanges.value = false
      emitFiltersChanged()
    }

    const resetFilters = () => {
      localFilters.value = {
        startDate: new Date(new Date().getFullYear(), 0, 1).toISOString().split('T')[0],
        endDate: new Date().toISOString().split('T')[0],
        reportType: props.reportType || 'sales'
      }
      selectedPreset.value = ''
      hasChanges.value = true
      emitFiltersChanged()
    }

    const formatDateRange = (startDate, endDate) => {
      const start = new Date(startDate).toLocaleDateString()
      const end = new Date(endDate).toLocaleDateString()
      return `${start} - ${end}`
    }

    // Watch for external filter changes
    watch(() => reportsStore.filters, (newFilters) => {
      localFilters.value = { ...newFilters }
    }, { deep: true })

    onMounted(() => {
      if (!props.showReportType) {
        localFilters.value.reportType = props.reportType
      }
    })

    return {
      localFilters,
      selectedPreset,
      hasChanges,
      maxDate,
      datePresets,
      additionalFilters,
      selectDatePreset,
      handleDateChange,
      emitFiltersChanged,
      applyFilters,
      resetFilters,
      formatDateRange
    }
  }
}
</script>

<style scoped>
.report-filters {
  background: #f8fafc;
  border: 1px solid #e2e8f0;
  border-radius: 12px;
  overflow: hidden;
}

.filters-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 1rem 1.5rem;
  background: white;
  border-bottom: 1px solid #e2e8f0;
}

.filters-title {
  font-size: 1.1rem;
  font-weight: 600;
  color: #1f2937;
  margin: 0;
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.reset-btn {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  padding: 0.5rem 1rem;
  background: #f3f4f6;
  border: 1px solid #d1d5db;
  border-radius: 6px;
  color: #6b7280;
  font-size: 0.875rem;
  cursor: pointer;
  transition: all 0.2s ease;
}

.reset-btn:hover {
  background: #e5e7eb;
  color: #374151;
}

.filters-content {
  padding: 1.5rem;
}

.filter-group {
  margin-bottom: 1.5rem;
}

.filter-label {
  display: block;
  font-weight: 500;
  color: #374151;
  margin-bottom: 0.5rem;
}

.filter-select,
.filter-input {
  width: 100%;
  padding: 0.75rem;
  border: 1px solid #d1d5db;
  border-radius: 6px;
  font-size: 0.875rem;
  transition: border-color 0.2s ease;
}

.filter-select:focus,
.filter-input:focus {
  outline: none;
  border-color: #3b82f6;
  box-shadow: 0 0 0 3px rgba(59, 130, 246, 0.1);
}

.date-range-container {
  space-y: 1rem;
}

.date-presets {
  display: flex;
  flex-wrap: wrap;
  gap: 0.5rem;
  margin-bottom: 1rem;
}

.preset-btn {
  padding: 0.5rem 1rem;
  background: white;
  border: 1px solid #d1d5db;
  border-radius: 6px;
  font-size: 0.875rem;
  cursor: pointer;
  transition: all 0.2s ease;
}

.preset-btn:hover {
  background: #f3f4f6;
}

.preset-btn.active {
  background: #3b82f6;
  color: white;
  border-color: #3b82f6;
}

.date-inputs {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 1rem;
}

.date-input-group {
  display: flex;
  flex-direction: column;
}

.date-label {
  font-size: 0.875rem;
  color: #6b7280;
  margin-bottom: 0.25rem;
}

.date-input {
  padding: 0.75rem;
  border: 1px solid #d1d5db;
  border-radius: 6px;
  font-size: 0.875rem;
}

.range-inputs {
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.range-input {
  flex: 1;
  padding: 0.75rem;
  border: 1px solid #d1d5db;
  border-radius: 6px;
  font-size: 0.875rem;
}

.range-separator {
  color: #6b7280;
  font-size: 0.875rem;
}

.additional-filters {
  border-top: 1px solid #e2e8f0;
  padding-top: 1.5rem;
  margin-top: 1.5rem;
}

.filter-actions {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-top: 1.5rem;
  padding-top: 1.5rem;
  border-top: 1px solid #e2e8f0;
}

.apply-btn {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  padding: 0.75rem 1.5rem;
  background: #3b82f6;
  color: white;
  border: none;
  border-radius: 6px;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s ease;
}

.apply-btn:hover:not(:disabled) {
  background: #2563eb;
}

.apply-btn:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.filter-info {
  text-align: right;
}

.date-range-display {
  font-size: 0.875rem;
  color: #6b7280;
}

@media (max-width: 768px) {
  .date-inputs {
    grid-template-columns: 1fr;
  }
  
  .filter-actions {
    flex-direction: column;
    gap: 1rem;
    align-items: stretch;
  }
  
  .filter-info {
    text-align: center;
  }
}
</style>
