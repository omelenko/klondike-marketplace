<template>
  <div class="admin-dashboard">
    <h1 class="title">Admin Dashboard</h1>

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
          icon="dollar-sign"
          color="is-primary" />
      </div>
    </div>

    <!-- Charts -->
    <div class="columns">
      <div class="column is-8">
        <sales-chart :data="salesData" />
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
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import AdminStatCard from '@/admin/components/common/AdminStatCard.vue';
import SalesChart from '@/admin/components/dashboard/SalesChart.vue';
import OrdersByStatusChart from '@/admin/components/dashboard/OrdersByStatusChart.vue';
import RecentOrders from '@/admin/components/dashboard/RecentOrders.vue';
import PendingSellerRequests from '@/admin/components/dashboard/PendingSellerRequests.vue';
import { dashboardService } from '@/admin/services/dashboard';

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

// Table data
const recentOrders = ref([]);
const sellerRequests = ref([]);

// Format currency
const formatCurrency = (value) => {
  return new Intl.NumberFormat('en-US', {
    style: 'currency',
    currency: 'USD'
  }).format(value);
};

// Fetch dashboard data
const fetchDashboardData = async () => {
  try {
    const data = await dashboardService.getDashboardData();
    stats.value = data.stats;
    salesData.value = data.salesData;
    ordersByStatus.value = data.ordersByStatus;
    recentOrders.value = data.recentOrders;
    sellerRequests.value = data.sellerRequests;
  } catch (error) {
    console.error('Error fetching dashboard data:', error);
  }
};

onMounted(() => {
  fetchDashboardData();
});
</script>

<style scoped>
.admin-dashboard {
  padding: 1rem;
}
</style>
