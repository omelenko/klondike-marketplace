<template>
  <div class="admin-dashboard">
    <div class="level">
      <div class="level-left">
        <div class="level-item">
          <h1 class="title">Dashboard</h1>
        </div>
      </div>
      <div class="level-right">
        <div class="level-item">
          <button class="button is-primary" @click="fetchDashboardData" :class="{ 'is-loading': loading }">
            <span class="icon"><i class="fas fa-sync-alt"></i></span>
            <span>Refresh</span>
          </button>
        </div>
      </div>
    </div>

    <!-- Error Message -->
    <div class="notification is-danger" v-if="error">
      <button class="delete" @click="error = null"></button>
      {{ error }}
    </div>

    <!-- Loading Indicator -->
    <div class="has-text-centered" v-if="loading && !stats.products">
      <span class="icon is-large">
        <i class="fas fa-spinner fa-pulse fa-3x"></i>
      </span>
      <p class="mt-3">Loading dashboard data...</p>
    </div>

    <div v-else>
      <!-- Stats Cards -->
      <div class="columns is-multiline">
        <div class="column is-3">
          <admin-stat-card
            title="Products"
            :value="stats.products"
            icon="box"
            color="is-info" />
        </div>
        <div class="column is-3">
          <admin-stat-card
            title="Users"
            :value="stats.users"
            icon="users"
            color="is-success" />
        </div>
        <div class="column is-3">
          <admin-stat-card
            title="Orders"
            :value="stats.orders"
            icon="shopping-cart"
            color="is-warning" />
        </div>
        <div class="column is-3">
          <admin-stat-card
            title="Revenue"
            :value="formatCurrency(stats.revenue)"
            icon="hryvnia"
            color="is-primary" />
        </div>
      </div>

      <!-- Charts -->
      <div class="columns">
        <div class="column is-8">
          <sales-chart
            :data="salesData"
            @period-changed="handlePeriodChange" />
        </div>
        <div class="column is-4">
          <orders-by-status-chart :data="ordersByStatus" />
        </div>
      </div>

      <!-- Recent Activity -->
      <div class="columns">
        <div class="column is-6">
          <recent-orders :orders="recentOrders" />
        </div>
        <div class="column is-6">
          <pending-seller-requests :requests="sellerRequests" />

          <!-- Quick Actions Card -->
          <div class="card mt-4">
            <div class="card-header">
              <p class="card-header-title">Quick Actions</p>
            </div>
            <div class="card-content">
              <div class="buttons">
                <router-link to="/admin/products/create" class="button is-info">
                  <span class="icon"><i class="fas fa-plus"></i></span>
                  <span>Add Product</span>
                </router-link>
                <router-link to="/admin/categories/create" class="button is-success">
                  <span class="icon"><i class="fas fa-folder-plus"></i></span>
                  <span>Add Category</span>
                </router-link>
                <router-link to="/admin/users" class="button is-warning">
                  <span class="icon"><i class="fas fa-user-cog"></i></span>
                  <span>Manage Users</span>
                </router-link>
                <router-link to="/admin/orders" class="button is-primary">
                  <span class="icon"><i class="fas fa-shipping-fast"></i></span>
                  <span>Process Orders</span>
                </router-link>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, onUnmounted, computed } from 'vue';
import AdminStatCard from '@/admin/components/common/AdminStatCard.vue';
import SalesChart from '@/admin/components/dashboard/SalesChart.vue';
import OrdersByStatusChart from '@/admin/components/dashboard/OrdersByStatusChart.vue';
import RecentOrders from '@/admin/components/dashboard/RecentOrders.vue';
import PendingSellerRequests from '@/admin/components/dashboard/PendingSellerRequests.vue';
import { dashboardService } from '@/admin/services/dashboard';

// Loading state
const loading = ref(true);
const error = ref(null);

// Stats data
const stats = ref({
  products: 0,
  users: 0,
  orders: 0,
  revenue: 0
});

// Chart data
const salesData = ref([]);
const ordersByStatus = ref([]);
const selectedPeriod = ref('month');

// Table data
const recentOrders = ref([]);
const sellerRequests = ref([]);

// Format currency
const formatCurrency = (value) => {
  return new Intl.NumberFormat('en-US', {
    style: 'currency',
    currency: 'UAH'
  }).format(value);
};

// Computed properties
const hasSellerRequests = computed(() => sellerRequests.value.length > 0);
const pendingSellerRequestsCount = computed(() => sellerRequests.value.length);

// Fetch dashboard data
// Fetch dashboard data with debounce
let fetchDataTimeout = null;
const fetchDashboardData = async () => {
  // Clear any existing timeout
  if (fetchDataTimeout) {
    clearTimeout(fetchDataTimeout);
  }

  // Set loading state immediately
  loading.value = true;
  error.value = null;

  // Use a small timeout to debounce rapid calls
  fetchDataTimeout = setTimeout(async () => {
    try {
      const data = await dashboardService.getDashboardData();
      stats.value = data.stats;
      salesData.value = data.salesData;
      ordersByStatus.value = data.ordersByStatus;
      recentOrders.value = data.recentOrders;
      sellerRequests.value = data.sellerRequests;
    } catch (err) {
      // Only show error if it's not a cancelled request
      if (!err.message?.includes('canceled') && !err.message?.includes('aborted')) {
        console.error('Error fetching dashboard data:', err);
        error.value = 'Failed to load dashboard data. Please try again later.';
      }
    } finally {
      loading.value = false;
      fetchDataTimeout = null;
    }
  }, 100); // Small delay to prevent multiple rapid calls
};

// Handle period change for sales chart with debounce
let periodChangeTimeout = null;
const handlePeriodChange = async (period) => {
  // Clear any existing timeout
  if (periodChangeTimeout) {
    clearTimeout(periodChangeTimeout);
  }

  selectedPeriod.value = period;

  // Use a small timeout to debounce rapid calls
  periodChangeTimeout = setTimeout(async () => {
    try {
      const data = await dashboardService.getSalesData(period);
      salesData.value = data;
    } catch (err) {
      // Only show error if it's not a cancelled request
      if (!err.message?.includes('canceled') && !err.message?.includes('aborted')) {
        console.error('Error fetching sales data:', err);
        error.value = err.message || `Failed to load sales data for period: ${period}`;
      }
    } finally {
      periodChangeTimeout = null;
    }
  }, 100); // Small delay to prevent multiple rapid calls
};

onMounted(() => {
  fetchDashboardData();
});

// Clean up resources when component is unmounted
onUnmounted(() => {
  // Cancel any pending timeouts
  if (fetchDataTimeout) {
    clearTimeout(fetchDataTimeout);
  }
  if (periodChangeTimeout) {
    clearTimeout(periodChangeTimeout);
  }
});
</script>

<style scoped>
.admin-dashboard {
  padding: 1rem;
}

.title {
  margin-bottom: 1.5rem;
}

.card {
  margin-bottom: 1.5rem;
  box-shadow: 0 2px 3px rgba(0, 0, 0, 0.1);
  transition: box-shadow 0.3s;
}

.card:hover {
  box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
}

.mt-3 {
  margin-top: 0.75rem;
}

.mt-4 {
  margin-top: 1rem;
}

.buttons {
  display: flex;
  flex-wrap: wrap;
  gap: 0.5rem;
}

.notification {
  margin-bottom: 1.5rem;
}

@media screen and (max-width: 768px) {
  .columns {
    margin-left: 0;
    margin-right: 0;
  }

  .column {
    padding: 0.5rem;
  }

  .buttons {
    justify-content: center;
  }
}
</style>
