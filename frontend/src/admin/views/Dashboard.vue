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

    <div v-else-if="error">
      <div class="notification is-danger">
        <p>{{ error }}</p>
        <button class="button is-danger is-light mt-3" @click="fetchDashboardData">
          <span class="icon"><i class="fas fa-sync-alt"></i></span>
          <span>Try Again</span>
        </button>
      </div>
    </div>

    <div v-else>
      <!-- Stats Cards -->
      <div class="columns is-multiline">
        <div class="column is-3">
          <admin-stat-card
            title="Products"
            :value="stats.products || 0"
            icon="box"
            color="is-info" />
        </div>
        <div class="column is-3">
          <admin-stat-card
            title="Users"
            :value="stats.users || 0"
            icon="users"
            color="is-success" />
        </div>
        <div class="column is-3">
          <admin-stat-card
            title="Orders"
            :value="stats.orders || 0"
            icon="shopping-cart"
            color="is-warning" />
        </div>
        <div class="column is-3">
          <admin-stat-card
            title="Revenue"
            :value="formatCurrency(stats.revenue || 0)"
            icon="hryvnia"
            color="is-primary" />
        </div>
      </div>

      <!-- Charts -->
      <div class="columns">
        <div class="column is-8">
          <sales-chart
            :data="salesData"
            :loading="salesChartLoading"
            @period-changed="handlePeriodChange" />
        </div>
        <div class="column is-4">
          <orders-by-status-chart
            :data="ordersByStatus"
            :loading="loading" />
        </div>
      </div>

      <!-- Recent Activity -->
      <div class="columns">
        <div class="column is-6">
          <recent-orders
            :orders="recentOrders"
            :loading="loadingOrders" />
        </div>
        <div class="column is-6">
          <pending-seller-requests
            :requests="sellerRequests"
            :loading="loadingSellerRequests"
            @approve="approveSellerRequest"
            @reject="rejectSellerRequest" />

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

// Loading states
const loading = ref(true);
const loadingSellerRequests = ref(false);
const loadingOrders = ref(false);
const salesChartLoading = ref(false);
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

// Fetch dashboard data with debounce
let fetchDataTimeout = null;
const fetchDashboardData = async () => {
  // Clear any existing timeout
  if (fetchDataTimeout) {
    clearTimeout(fetchDataTimeout);
  }

  // Set loading states immediately
  loading.value = true;
  loadingOrders.value = true;
  loadingSellerRequests.value = true;
  error.value = null;

  // Use a small timeout to debounce rapid calls
  fetchDataTimeout = setTimeout(async () => {
    try {
      // Fetch main dashboard data
      const data = await dashboardService.getDashboardData();

      // Update stats
      stats.value = data.stats || {
        products: 0,
        users: 0,
        orders: 0,
        revenue: 0
      };

      // Update sales data
      salesData.value = data.salesData || [];

      // Update orders by status
      ordersByStatus.value = data.ordersByStatus || [];

      // Update recent orders
      recentOrders.value = data.recentOrders || [];
      loadingOrders.value = false;

      // Update seller requests
      sellerRequests.value = data.sellerRequests || [];
      loadingSellerRequests.value = false;
    } catch (err) {
      // Only show error if it's not a cancelled request
      if (!err.message?.includes('canceled') && !err.message?.includes('aborted')) {
        console.error('Error fetching dashboard data:', err);

        // Set a user-friendly error message
        if (err.response) {
          // Server responded with an error status
          if (err.response.status === 401) {
            error.value = 'You are not authorized to view this data. Please log in again.';
          } else if (err.response.status === 403) {
            error.value = 'You do not have permission to access this data.';
          } else if (err.response.status === 404) {
            error.value = 'The requested data could not be found.';
          } else if (err.response.status >= 500) {
            error.value = 'A server error occurred. Please try again later.';
          } else {
            error.value = err.response.data?.message || 'Failed to load dashboard data. Please try again later.';
          }
        } else if (err.request) {
          // Request was made but no response received
          error.value = 'Could not connect to the server. Please check your internet connection.';
        } else {
          // Something else happened
          error.value = 'Failed to load dashboard data. Please try again later.';
        }
      }
    } finally {
      loading.value = false;
      loadingOrders.value = false;
      loadingSellerRequests.value = false;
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

  // Set loading state for sales chart
  salesChartLoading.value = true;
  error.value = null;

  // Use a small timeout to debounce rapid calls
  periodChangeTimeout = setTimeout(async () => {
    try {
      const data = await dashboardService.getSalesData(period);
      salesData.value = data || [];
    } catch (err) {
      // Only show error if it's not a cancelled request
      if (!err.message?.includes('canceled') && !err.message?.includes('aborted')) {
        console.error('Error fetching sales data:', err);

        // Set a user-friendly error message
        if (err.response) {
          // Server responded with an error status
          if (err.response.status >= 500) {
            error.value = 'A server error occurred while loading sales data. Please try again later.';
          } else {
            error.value = err.response.data?.message || `Failed to load sales data for period: ${period}`;
          }
        } else if (err.request) {
          // Request was made but no response received
          error.value = 'Could not connect to the server. Please check your internet connection.';
        } else {
          // Something else happened
          error.value = `Failed to load sales data for period: ${period}`;
        }
      }
    } finally {
      salesChartLoading.value = false;
      periodChangeTimeout = null;
    }
  }, 100); // Small delay to prevent multiple rapid calls
};

onMounted(() => {
  fetchDashboardData();
});

// Handle seller request approval
const approveSellerRequest = async (id) => {
  try {
    loadingSellerRequests.value = true;
    error.value = null;

    // Call the API to approve the seller request
    await dashboardService.approveSellerRequest(id);

    // Remove the approved request from the list
    sellerRequests.value = sellerRequests.value.filter(request => request.id !== id);

    // Show success message (you could add a toast notification here)
    console.log(`Seller request ${id} approved successfully`);
  } catch (err) {
    console.error(`Error approving seller request ${id}:`, err);

    // Set a user-friendly error message
    if (err.response) {
      // Server responded with an error status
      if (err.response.status === 401) {
        error.value = 'You are not authorized to approve seller requests. Please log in again.';
      } else if (err.response.status === 403) {
        error.value = 'You do not have permission to approve seller requests.';
      } else if (err.response.status === 404) {
        error.value = 'The seller request could not be found.';
        // Remove the request from the list since it doesn't exist
        sellerRequests.value = sellerRequests.value.filter(request => request.id !== id);
      } else if (err.response.status >= 500) {
        error.value = 'A server error occurred. Please try again later.';
      } else {
        error.value = err.response.data?.message || 'Failed to approve seller request.';
      }
    } else if (err.request) {
      // Request was made but no response received
      error.value = 'Could not connect to the server. Please check your internet connection.';
    } else {
      // Something else happened
      error.value = 'Failed to approve seller request.';
    }
  } finally {
    loadingSellerRequests.value = false;
  }
};

// Handle seller request rejection
const rejectSellerRequest = async (id) => {
  try {
    loadingSellerRequests.value = true;
    error.value = null;

    // In a real implementation, you might want to show a modal to get the rejection reason
    const reason = "Application rejected by admin";

    // Call the API to reject the seller request
    await dashboardService.rejectSellerRequest(id, reason);

    // Remove the rejected request from the list
    sellerRequests.value = sellerRequests.value.filter(request => request.id !== id);

    // Show success message (you could add a toast notification here)
    console.log(`Seller request ${id} rejected successfully`);
  } catch (err) {
    console.error(`Error rejecting seller request ${id}:`, err);

    // Set a user-friendly error message
    if (err.response) {
      // Server responded with an error status
      if (err.response.status === 401) {
        error.value = 'You are not authorized to reject seller requests. Please log in again.';
      } else if (err.response.status === 403) {
        error.value = 'You do not have permission to reject seller requests.';
      } else if (err.response.status === 404) {
        error.value = 'The seller request could not be found.';
        // Remove the request from the list since it doesn't exist
        sellerRequests.value = sellerRequests.value.filter(request => request.id !== id);
      } else if (err.response.status >= 500) {
        error.value = 'A server error occurred. Please try again later.';
      } else {
        error.value = err.response.data?.message || 'Failed to reject seller request.';
      }
    } else if (err.request) {
      // Request was made but no response received
      error.value = 'Could not connect to the server. Please check your internet connection.';
    } else {
      // Something else happened
      error.value = 'Failed to reject seller request.';
    }
  } finally {
    loadingSellerRequests.value = false;
  }
};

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
