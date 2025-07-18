<template>
  <div class="admin-order-view">
    <!-- Header -->
    <div class="level">
      <div class="level-left">
        <div class="level-item">
          <nav class="breadcrumb" aria-label="breadcrumbs">
            <ul>
              <li>
                <router-link to="/admin/orders">
                  <span class="icon is-small">
                    <i class="fas fa-list"></i>
                  </span>
                  <span>Orders</span>
                </router-link>
              </li>
              <li class="is-active">
                <a href="#" aria-current="page">
                  <span class="icon is-small">
                    <i class="fas fa-eye"></i>
                  </span>
                  <span>View Order</span>
                </a>
              </li>
            </ul>
          </nav>
        </div>
      </div>
      <div class="level-right">
        <div class="level-item">
          <div class="buttons">
            <button
              class="button is-info"
              @click="openStatusModal"
              v-if="order"
            >
              <span class="icon">
                <i class="fas fa-cog"></i>
              </span>
              <span>Update Status</span>
            </button>
            <router-link
              :to="`/admin/orders/${orderId}/edit`"
              class="button is-primary"
              v-if="order"
            >
              <span class="icon">
                <i class="fas fa-edit"></i>
              </span>
              <span>Edit Order</span>
            </router-link>
            <button 
              class="button is-light"
              @click="goBack"
            >
              <span class="icon">
                <i class="fas fa-arrow-left"></i>
              </span>
              <span>Back to Orders</span>
            </button>
          </div>
        </div>
      </div>
    </div>

    <!-- Loading State -->
    <div class="has-text-centered py-6" v-if="loading">
      <span class="icon is-large">
        <i class="fas fa-spinner fa-pulse fa-2x"></i>
      </span>
      <p class="mt-2">Loading order details...</p>
    </div>

    <!-- Error State -->
    <div class="notification is-danger" v-else-if="error">
      <p>{{ error }}</p>
      <button class="button is-light mt-2" @click="fetchOrderDetails">
        <span class="icon"><i class="fas fa-redo"></i></span>
        <span>Retry</span>
      </button>
    </div>

    <!-- Order Not Found -->
    <div class="notification is-warning" v-else-if="!order">
      <p>Order not found.</p>
      <button class="button is-light mt-2" @click="goBack">
        <span class="icon"><i class="fas fa-arrow-left"></i></span>
        <span>Back to Orders</span>
      </button>
    </div>

    <!-- Order Content -->
    <div v-else>
      <!-- Order Header Info -->
      <div class="card mb-4">
        <div class="card-content">
          <div class="level">
            <div class="level-left">
              <div class="level-item">
                <div>
                  <h1 class="title is-4">
                    Order #{{ order.id }}
                  </h1>
                  <p class="subtitle is-6">
                    Placed on {{ formatDate(order.createdAt) }} at {{ formatTime(order.createdAt) }}
                  </p>
                </div>
              </div>
            </div>
            <div class="level-right">
              <div class="level-item">
                <div class="tags">
                  <span class="tag is-medium" :class="getOrderStatusClass(order.status)">
                    {{ getOrderStatusText(order.status) }}
                  </span>
                  <span class="tag is-medium" :class="getPaymentStatusClass(order.paymentStatus)">
                    {{ getPaymentStatusText(order.paymentStatus) }}
                  </span>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Order Details Component -->
      <OrderDetails :order="order" />

      <!-- Order Items Table Component -->
      <div class="mt-4">
        <OrderItemsTable
          :items="order.items || []"
          :tax="0"
          :shipping="order.shipping || 0"
          :discount="order.discount || 0"
          :editable="false"
        />
      </div>

      <!-- Order Notes Section -->
      <div class="card mt-4" v-if="order">
        <div class="card-header">
          <p class="card-header-title">
            <span class="icon">
              <i class="fas fa-sticky-note"></i>
            </span>
            Order Notes
          </p>
        </div>
        <div class="card-content">
          <div v-if="order.notes && order.notes.trim()" class="content">
            <p class="has-text-grey-dark">{{ order.notes }}</p>
          </div>
          <div v-else class="content">
            <p class="has-text-grey-light">
              <em>No notes available for this order.</em>
            </p>
          </div>
        </div>
      </div>
      <div class="card mt-4" v-if="order">
        <div class="card-header">
          <p class="card-header-title">
            <span class="icon">
              <i class="fas fa-sticky-note"></i>
            </span>
            Order Notes
          </p>
        </div>
        <div class="card-content">
          <div v-if="order.notes && order.notes.trim()">
            <p class="content">{{ order.notes }}</p>
          </div>
          <div v-else class="has-text-grey-light">
            <em>No notes available for this order.</em>
          </div>
        </div>
      </div>

      <!-- Order Status Update Modal -->
      <OrderStatusUpdateModal
        :is-open="showStatusModal"
        :order="order"
        @close="closeStatusModal"
        @updated="handleStatusUpdated"
      />

    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import OrderDetails from '@/admin/components/orders/OrderDetails.vue';
import OrderItemsTable from '@/admin/components/orders/OrderItemsTable.vue';
import OrderStatusUpdateModal from '@/admin/components/orders/OrderStatusUpdateModal.vue';

import { ordersService } from '@/admin/services/orders';
import {
  getOrderStatusText,
  getOrderStatusClass,
  getPaymentStatusText,
  getPaymentStatusClass
} from '@/admin/utils/orderConstants';
import { useToast } from '@/composables/useToast';

// Router
const route = useRoute();
const router = useRouter();

// Composables
const { showToast } = useToast();

// State
const order = ref(null);
const loading = ref(false);
const error = ref(null);
const showStatusModal = ref(false);

// Computed
const orderId = computed(() => route.params.id);

// Methods
const fetchOrderDetails = async () => {
  if (!orderId.value) {
    error.value = 'Order ID is required';
    return;
  }

  loading.value = true;
  error.value = null;

  try {
    console.log('Fetching order details for ID:', orderId.value);
    const orderData = await ordersService.getOrderById(orderId.value);
    
    if (orderData) {
      order.value = orderData;
      console.log('Order details loaded:', orderData);
    } else {
      error.value = 'Order not found';
    }
  } catch (err) {
    console.error('Error fetching order details:', err);
    error.value = err.message || 'Failed to load order details';
  } finally {
    loading.value = false;
  }
};



const goBack = () => {
  router.push('/admin/orders');
};

// Utility functions
const formatDate = (dateString) => {
  if (!dateString) return 'N/A';
  const date = new Date(dateString);
  return date.toLocaleDateString('en-US', {
    year: 'numeric',
    month: 'long',
    day: 'numeric'
  });
};

const formatTime = (dateString) => {
  if (!dateString) return 'N/A';
  const date = new Date(dateString);
  return date.toLocaleTimeString('en-US', {
    hour: '2-digit',
    minute: '2-digit'
  });
};

// Status utility functions are now imported from orderConstants

// Status modal methods
const openStatusModal = () => {
  console.log('Opening status modal for order:', order.value);
  showStatusModal.value = true;
  console.log('showStatusModal.value:', showStatusModal.value);
};

const closeStatusModal = () => {
  showStatusModal.value = false;
};

const handleStatusUpdated = async (data) => {
  // Update local order data
  if (order.value) {
    order.value.status = data.status;
    order.value.paymentStatus = data.paymentStatus;
    if (data.notes) {
      order.value.notes = data.notes;
    }
  }

  // Show success message
  showToast(`Order #${order.value?.id} status updated successfully`, 'success');

  // Refresh order details to get latest data
  await fetchOrderDetails();

  closeStatusModal();
};

// Lifecycle
onMounted(() => {
  fetchOrderDetails();
});
</script>

<style scoped>
.admin-order-view {
  padding: 1rem;
}

.breadcrumb {
  margin-bottom: 0;
}

.breadcrumb a {
  display: flex;
  align-items: center;
}

.breadcrumb .icon {
  margin-right: 0.25rem;
}

.level {
  margin-bottom: 1.5rem;
}

.tags {
  gap: 0.5rem;
}

.tag.is-medium {
  font-size: 0.875rem;
  padding: 0.5rem 0.75rem;
}

.card {
  box-shadow: 0 2px 3px rgba(10, 10, 10, 0.1);
}
</style>
