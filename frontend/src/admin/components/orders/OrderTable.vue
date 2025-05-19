<template>
  <div class="order-table">
    <div class="table-container">
      <table class="table is-fullwidth is-striped">
        <thead>
          <tr>
            <th>Order ID</th>
            <th>Customer</th>
            <th>Date</th>
            <th>Total</th>
            <th>Status</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody v-if="!loading && orders.length > 0">
          <tr v-for="order in orders" :key="order.id">
            <td class="order-id text-important">{{ order.id }}</td>
            <td class="text-visible">{{ order.customerName }}</td>
            <td class="date-value">{{ formatDate(order.createdAt) }}</td>
            <td class="price-value">{{ formatCurrency(order.total) }}</td>
            <td>
              <div class="select is-small">
                <select
                  :value="order.status"
                  @change="statusChanged($event, order.id)"
                  class="ensure-visible">
                  <option value="Pending">Pending</option>
                  <option value="Processing">Processing</option>
                  <option value="Shipped">Shipped</option>
                  <option value="Delivered">Delivered</option>
                  <option value="Cancelled">Cancelled</option>
                  <option value="Refunded">Refunded</option>
                </select>
              </div>
            </td>
            <td>
              <div class="buttons are-small">
                <button
                  class="button is-info"
                  @click="$emit('view', order.id)">
                  <span class="icon"><i class="fas fa-eye"></i></span>
                </button>
              </div>
            </td>
          </tr>
        </tbody>
        <tbody v-else-if="loading">
          <tr>
            <td colspan="6" class="has-text-centered py-6">
              <div class="loader-wrapper">
                <div class="loader is-loading"></div>
              </div>
              <p class="mt-3 loading-text text-medium-dark">Loading orders...</p>
            </td>
          </tr>
        </tbody>
        <tbody v-else>
          <tr>
            <td colspan="6" class="has-text-centered py-6">
              <span class="icon is-large">
                <i class="fas fa-shopping-cart fa-2x"></i>
              </span>
              <p class="mt-3 empty-text text-medium-dark">No orders found.</p>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<script setup>
defineProps({
  orders: {
    type: Array,
    required: true
  },
  loading: {
    type: Boolean,
    default: false
  }
});

const emit = defineEmits(['view', 'update-status']);

const formatDate = (dateString) => {
  if (!dateString) return '';
  const date = new Date(dateString);
  return new Intl.DateTimeFormat('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  }).format(date);
};

const formatCurrency = (value) => {
  return new Intl.NumberFormat('en-US', {
    style: 'currency',
    currency: 'USD'
  }).format(value);
};

const statusChanged = (event, orderId) => {
  const newStatus = event.target.value;
  emit('update-status', orderId, newStatus);
};
</script>

<style scoped>
.loader-wrapper {
  padding: 2rem;
  display: flex;
  justify-content: center;
}

.loader {
  height: 80px;
  width: 80px;
}
</style>
