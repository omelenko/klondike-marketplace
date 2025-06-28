<template>
  <div class="dashboard-container">
    <!-- Filters Section -->
    <div class="filters-section">
      <ReportFilters 
        @filters-changed="handleFiltersChanged"
        :show-report-type="false"
      />
    </div>

    <!-- Key Metrics Overview -->
    <div class="metrics-overview">
      <h2 class="section-title">
        <i class="fas fa-tachometer-alt"></i>
        Key Performance Indicators
      </h2>
      
      <div class="metrics-grid">
        <MetricCard
          v-for="metric in keyMetrics"
          :key="metric.key"
          :metric="metric"
          :loading="isLoading"
        />
      </div>
    </div>

    <!-- Quick Reports Grid -->
    <div class="quick-reports">
      <h2 class="section-title">
        <i class="fas fa-chart-line"></i>
        Quick Reports Overview
      </h2>
      
      <div class="reports-grid">
        <QuickReportCard
          v-for="report in quickReports"
          :key="report.type"
          :report="report"
          :loading="isLoading"
          @view-details="navigateToReport"
        />
      </div>
    </div>

    <!-- Recent Activity -->
    <div class="recent-activity">
      <h2 class="section-title">
        <i class="fas fa-clock"></i>
        Recent Activity Summary
      </h2>
      
      <div class="activity-cards">
        <div class="activity-card">
          <h3>Latest Orders</h3>
          <div class="activity-content">
            <div v-if="recentOrders.length > 0" class="activity-list">
              <div 
                v-for="order in recentOrders.slice(0, 5)" 
                :key="order.id"
                class="activity-item"
              >
                <span class="activity-time">{{ formatTime(order.createdAt) }}</span>
                <span class="activity-description">
                  Order #{{ order.id }} - {{ formatCurrency(order.totalPrice) }}
                </span>
                <span :class="['activity-status', order.status.toLowerCase()]">
                  {{ order.status }}
                </span>
              </div>
            </div>
            <div v-else class="no-data">
              No recent orders
            </div>
          </div>
        </div>

        <div class="activity-card">
          <h3>Top Products Today</h3>
          <div class="activity-content">
            <div v-if="topProducts.length > 0" class="activity-list">
              <div 
                v-for="product in topProducts.slice(0, 5)" 
                :key="product.id"
                class="activity-item"
              >
                <span class="activity-description">{{ product.name }}</span>
                <span class="activity-value">{{ product.salesCount }} sales</span>
              </div>
            </div>
            <div v-else class="no-data">
              No sales data available
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Export Section -->
    <div class="export-section">
      <h2 class="section-title">
        <i class="fas fa-download"></i>
        Quick Export
      </h2>
      
      <div class="export-buttons">
        <button 
          v-for="exportType in exportTypes"
          :key="exportType.type"
          @click="handleQuickExport(exportType.type)"
          :disabled="isExporting"
          class="export-btn"
        >
          <i :class="exportType.icon"></i>
          {{ exportType.label }}
        </button>
      </div>
    </div>
  </div>
</template>

<script>
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useReportsStore } from '../stores/reportsStore.js'
import ReportFilters from './shared/ReportFilters.vue'
import MetricCard from './shared/MetricCard.vue'
import QuickReportCard from './shared/QuickReportCard.vue'

export default {
  name: 'ReportsDashboard',
  components: {
    ReportFilters,
    MetricCard,
    QuickReportCard
  },
  setup() {
    const router = useRouter()
    const reportsStore = useReportsStore()
    
    const dashboardData = ref({})
    const recentOrders = ref([])
    const topProducts = ref([])

    const isLoading = computed(() => reportsStore.isLoading)
    const isExporting = computed(() => reportsStore.isExporting)

    const keyMetrics = computed(() => {
      if (!dashboardData.value.sales) return []
      
      const salesMetrics = dashboardData.value.sales.metrics?.items || []
      const userMetrics = dashboardData.value.users?.metrics?.items || []
      const orderMetrics = dashboardData.value.orders?.metrics?.items || []
      
      return [
        ...salesMetrics.slice(0, 2),
        ...userMetrics.slice(0, 1),
        ...orderMetrics.slice(0, 1)
      ]
    })

    const quickReports = computed(() => [
      {
        type: 'financial',
        title: 'Financial Overview',
        description: 'Revenue, profit, and financial metrics',
        icon: 'fas fa-dollar-sign',
        color: '#10b981',
        data: dashboardData.value.financial
      },
      {
        type: 'sales',
        title: 'Sales Performance',
        description: 'Sales trends and top products',
        icon: 'fas fa-shopping-cart',
        color: '#3b82f6',
        data: dashboardData.value.sales
      },
      {
        type: 'products',
        title: 'Product Analytics',
        description: 'Product performance and inventory',
        icon: 'fas fa-box',
        color: '#f59e0b',
        data: dashboardData.value.products
      },
      {
        type: 'users',
        title: 'User Insights',
        description: 'User activity and engagement',
        icon: 'fas fa-users',
        color: '#8b5cf6',
        data: dashboardData.value.users
      }
    ])

    const exportTypes = ref([
      { type: 'excel', label: 'Excel Report', icon: 'fas fa-file-excel' },
      { type: 'pdf', label: 'PDF Summary', icon: 'fas fa-file-pdf' },
      { type: 'csv', label: 'CSV Data', icon: 'fas fa-file-csv' }
    ])

    const loadDashboardData = async () => {
      try {
        const data = await reportsStore.reportsService?.getDashboardSummary(reportsStore.filters)
        dashboardData.value = data || {}
        
        // Extract recent orders and top products from the data
        if (data.orders?.table?.data) {
          recentOrders.value = data.orders.table.data
        }
        
        if (data.products?.table?.data) {
          topProducts.value = data.products.table.data
        }
      } catch (error) {
        console.error('Failed to load dashboard data:', error)
      }
    }

    const handleFiltersChanged = async (newFilters) => {
      reportsStore.updateFilters(newFilters)
      await loadDashboardData()
    }

    const navigateToReport = (reportType) => {
      router.push(`/${reportType}`)
    }

    const handleQuickExport = async (format) => {
      try {
        await reportsStore.exportReport('sales', format)
      } catch (error) {
        console.error('Export failed:', error)
      }
    }

    const formatTime = (dateString) => {
      return new Date(dateString).toLocaleString()
    }

    const formatCurrency = (amount) => {
      return new Intl.NumberFormat('en-US', {
        style: 'currency',
        currency: 'USD'
      }).format(amount)
    }

    onMounted(() => {
      loadDashboardData()
    })

    return {
      isLoading,
      isExporting,
      keyMetrics,
      quickReports,
      recentOrders,
      topProducts,
      exportTypes,
      handleFiltersChanged,
      navigateToReport,
      handleQuickExport,
      formatTime,
      formatCurrency
    }
  }
}
</script>

<style scoped>
.dashboard-container {
  padding: 0;
}

.filters-section {
  background: white;
  border-radius: 12px;
  padding: 1.5rem;
  margin-bottom: 2rem;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
}

.section-title {
  font-size: 1.5rem;
  font-weight: 600;
  color: #1f2937;
  margin-bottom: 1.5rem;
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.metrics-overview {
  margin-bottom: 2rem;
}

.metrics-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 1.5rem;
}

.quick-reports {
  margin-bottom: 2rem;
}

.reports-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
  gap: 1.5rem;
}

.recent-activity {
  margin-bottom: 2rem;
}

.activity-cards {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(400px, 1fr));
  gap: 1.5rem;
}

.activity-card {
  background: white;
  border-radius: 12px;
  padding: 1.5rem;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
}

.activity-card h3 {
  font-size: 1.1rem;
  font-weight: 600;
  color: #1f2937;
  margin-bottom: 1rem;
}

.activity-list {
  space-y: 0.75rem;
}

.activity-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 0.75rem 0;
  border-bottom: 1px solid #f3f4f6;
}

.activity-item:last-child {
  border-bottom: none;
}

.activity-time {
  font-size: 0.875rem;
  color: #6b7280;
  min-width: 120px;
}

.activity-description {
  flex: 1;
  margin: 0 1rem;
}

.activity-status {
  padding: 0.25rem 0.75rem;
  border-radius: 9999px;
  font-size: 0.75rem;
  font-weight: 500;
  text-transform: uppercase;
}

.activity-status.pending {
  background: #fef3c7;
  color: #92400e;
}

.activity-status.completed {
  background: #d1fae5;
  color: #065f46;
}

.activity-status.cancelled {
  background: #fee2e2;
  color: #991b1b;
}

.activity-value {
  font-weight: 600;
  color: #1f2937;
}

.no-data {
  text-align: center;
  color: #6b7280;
  font-style: italic;
  padding: 2rem 0;
}

.export-section {
  background: white;
  border-radius: 12px;
  padding: 1.5rem;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
}

.export-buttons {
  display: flex;
  gap: 1rem;
  flex-wrap: wrap;
}

.export-btn {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  padding: 0.75rem 1.5rem;
  background: #3b82f6;
  color: white;
  border: none;
  border-radius: 8px;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s ease;
}

.export-btn:hover:not(:disabled) {
  background: #2563eb;
  transform: translateY(-1px);
}

.export-btn:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}
</style>
