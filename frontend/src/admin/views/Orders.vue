<template>
  <div class="admin-orders">
    <div class="level">
      <div class="level-left">
        <div class="level-item">
          <h1 class="title">Orders</h1>
        </div>
      </div>
    </div>

    <!-- Filters -->
    <order-filters @filter-changed="applyFilters" />

    <!-- Orders Table -->
    <order-table
      :orders="orders"
      :loading="loading"
      @view="viewOrderDetails"
      @update-status="updateOrderStatus" />

    <!-- Pagination -->
    <div class="pagination-wrapper">
      <pagination
        :current-page="currentPage"
        :total-pages="totalPages"
        @page-changed="changePage" />
    </div>

    <!-- Order Details Modal -->
    <order-details-modal
      :is-open="isOrderDetailsModalOpen"
      :order="selectedOrder"
      @close="closeOrderDetailsModal"
      @update-status="updateOrderStatus" />
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import OrderFilters from '@/admin/components/orders/OrderFilters.vue';
import OrderTable from '@/admin/components/orders/OrderTable.vue';
import OrderDetailsModal from '@/admin/components/orders/OrderDetailsModal.vue';
import Pagination from '@/admin/components/common/Pagination.vue';
import { ordersService } from '@/admin/services/orders';

// State
const orders = ref([]);
const loading = ref(false);
const currentPage = ref(1);
const totalPages = ref(1);
const filters = ref({});
const isOrderDetailsModalOpen = ref(false);
const selectedOrder = ref(null);

// Fetch orders with pagination and filters
const fetchOrders = async () => {
  loading.value = true;
  try {
    const response = await ordersService.getOrders({
      page: currentPage.value,
      ...filters.value
    });
    orders.value = response.items;
    totalPages.value = response.totalPages;
  } catch (error) {
    console.error('Error fetching orders:', error);
  } finally {
    loading.value = false;
  }
};

// Change page
const changePage = (page) => {
  currentPage.value = page;
  fetchOrders();
};

// Apply filters
const applyFilters = (newFilters) => {
  filters.value = newFilters;
  currentPage.value = 1; // Reset to first page when filters change
  fetchOrders();
};

// View order details
const viewOrderDetails = async (orderId) => {
  loading.value = true;
  try {
    const orderDetails = await ordersService.getOrderById(orderId);
    selectedOrder.value = orderDetails;
    isOrderDetailsModalOpen.value = true;
  } catch (error) {
    console.error('Error fetching order details:', error);
  } finally {
    loading.value = false;
  }
};

// Close order details modal
const closeOrderDetailsModal = () => {
  isOrderDetailsModalOpen.value = false;
  selectedOrder.value = null;
};

// Update order status
const updateOrderStatus = async (orderId, newStatus) => {
  loading.value = true;
  try {
    await ordersService.updateOrderStatus(orderId, newStatus);

    // If the order details modal is open, update the selected order status
    if (selectedOrder.value && selectedOrder.value.id === orderId) {
      selectedOrder.value.status = newStatus;
    }

    // Refresh the orders list
    fetchOrders();
  } catch (error) {
    console.error('Error updating order status:', error);
  } finally {
    loading.value = false;
  }
};

onMounted(() => {
  fetchOrders();
});
</script>

<style scoped>
.admin-orders {
  padding: 1rem;
}

.pagination-wrapper {
  margin-top: 1.5rem;
  display: flex;
  justify-content: center;
}
</style>
