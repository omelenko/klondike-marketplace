<template>
  <div class="card">
    <div class="card-header">
      <p class="card-header-title">Recent Orders</p>
      <div class="card-header-icon">
        <router-link to="/admin/orders" class="button is-small">
          View All
        </router-link>
      </div>
    </div>
    <div class="card-content">
      <div class="table-container">
        <table class="table is-fullwidth">
          <thead>
            <tr>
              <th>Order ID</th>
              <th>Customer</th>
              <th>Amount</th>
              <th>Status</th>
              <th>Date</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="order in orders" :key="order.id">
              <td>{{ order.id }}</td>
              <td>{{ order.customerName }}</td>
              <td>{{ formatCurrency(order.total) }}</td>
              <td>
                <span class="tag" :class="getStatusClass(order.status)">
                  {{ order.status }}
                </span>
              </td>
              <td>{{ formatDate(order.createdAt) }}</td>
            </tr>
            <tr v-if="orders.length === 0">
              <td colspan="5" class="has-text-centered">No recent orders</td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>
  </div>
</template>

<script setup>
import { defineProps } from 'vue';

const props = defineProps({
  orders: {
    type: Array,
    required: true
  }
});

// Format currency
const formatCurrency = (value) => {
  return new Intl.NumberFormat('en-US', {
    style: 'currency',
    currency: 'USD'
  }).format(value);
};

// Format date
const formatDate = (dateString) => {
  const date = new Date(dateString);
  return new Intl.DateTimeFormat('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric'
  }).format(date);
};

// Get status class
const getStatusClass = (status) => {
  switch (status.toLowerCase()) {
    case 'pending':
      return 'is-warning';
    case 'processing':
      return 'is-info';
    case 'shipped':
      return 'is-primary';
    case 'delivered':
      return 'is-success';
    case 'cancelled':
      return 'is-danger';
    default:
      return 'is-light';
  }
};
</script>

<style scoped>
.table-container {
  overflow-x: auto;
}

.tag {
  white-space: nowrap;
}
</style>
