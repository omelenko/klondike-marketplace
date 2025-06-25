<template>
  <div class="order-list">
    <div class="level">
      <div class="level-left">
        <div class="level-item">
          <h1 class="title">Orders</h1>
        </div>
      </div>
      <div class="level-right">
        <div class="level-item">
          <button 
            class="button is-primary" 
            @click="exportOrders"
            :class="{ 'is-loading': exporting }">
            <span class="icon">
              <i class="fas fa-download"></i>
            </span>
            <span>Export Orders</span>
          </button>
        </div>
      </div>
    </div>

    <!-- Search and Filters -->
    <SearchAndFilters
      :filters="filters"
      :filter-fields="filterFields"
      search-label="Search Orders"
      search-placeholder="Order ID, customer name, email..."
      search-column-class="is-4"
      :total-items="totalItems"
      item-name="orders"
      :loading="loading"
      @search-changed="handleSearchChange"
      @filter-changed="handleFilterChange"
      @reset-filters="handleResetFilters"
    />

    <!-- Error Display -->
    <div class="notification is-danger" v-if="error">
      <button class="delete" @click="error = null"></button>
      <p><strong>Error:</strong> {{ error }}</p>
      <button class="button is-light mt-2" @click="forceRefresh">
        <span class="icon"><i class="fas fa-redo"></i></span>
        <span>Retry</span>
      </button>
    </div>

    <!-- Orders Table -->
    <div class="card">
      <div class="card-content">
        <!-- Loading indicator with overlay -->
        <div v-if="loading" class="loading-overlay">
          <div class="loading-content">
            <span class="icon is-large">
              <i class="fas fa-spinner fa-pulse fa-2x"></i>
            </span>
            <p class="mt-2">{{ isFirstLoad ? 'Loading orders...' : 'Updating orders...' }}</p>
          </div>
        </div>

        <div v-if="!loading && (!items || !items.length)" class="has-text-centered py-6">
          <span class="icon is-large">
            <i class="fas fa-shopping-cart fa-2x"></i>
          </span>
          <p class="mt-2">No orders found</p>
          <p class="mt-2">Try adjusting your search criteria or filters</p>
        </div>
        <div v-else>
          <div class="table-container">
            <table class="table is-fullwidth is-hoverable">
              <thead>
                <tr>
                  <th>Order ID</th>
                  <th>Customer</th>
                  <th>Date</th>
                  <th>Total</th>
                  <th>Status</th>
                  <th>Payment</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="order in items" :key="order.id">
                  <td>
                    <code class="has-text-info">{{ order.id }}</code>
                  </td>
                  <td>
                    <div>
                      <strong>{{ order.customerName || order.userName || 'N/A' }}</strong>
                      <br>
                      <small class="has-text-grey">{{ order.customerEmail || 'No email' }}</small>
                    </div>
                  </td>
                  <td>{{ formatDate(order.createdAt) }}</td>
                  <td>
                    <strong class="has-text-success">{{ formatCurrency(order.totalPriceAmount, order.totalPriceCurrency) }}</strong>
                  </td>
                  <td>
                    <span class="tag" :class="getOrderStatusClass(order.status)">
                      {{ getOrderStatusText(order.status) }}
                    </span>
                  </td>
                  <td>
                    <span class="tag" :class="getPaymentStatusClass(order.paymentStatusText || order.paymentStatus)">
                      {{ getPaymentStatusText(order.paymentStatusText || order.paymentStatus) }}
                    </span>
                  </td>
                  <td>
                    <div class="buttons are-small">
                      <router-link
                        :to="`/admin/orders/${order.id}/view`"
                        class="button is-info"
                        title="View Order">
                        <span class="icon is-small">
                          <i class="fas fa-eye"></i>
                        </span>
                      </router-link>
                      <router-link
                        :to="`/admin/orders/${order.id}/edit`"
                        class="button is-primary"
                        title="Edit Order">
                        <span class="icon is-small">
                          <i class="fas fa-edit"></i>
                        </span>
                      </router-link>
                      <button
                        class="button is-warning"
                        @click="openStatusModal(order)"
                        title="Update Status">
                        <span class="icon is-small">
                          <i class="fas fa-cog"></i>
                        </span>
                      </button>
                    </div>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>

          <!-- Pagination -->
          <pagination
            :current-page="currentPage"
            :total-pages="totalPages"
            @page-changed="handlePageChange" />
        </div>
      </div>
    </div>

    <!-- Status Update Modal -->
    <div class="modal" :class="{ 'is-active': showStatusModal }">
      <div class="modal-background" @click="closeStatusModal"></div>
      <div class="modal-card">
        <header class="modal-card-head">
          <p class="modal-card-title">Update Order Status</p>
          <button class="delete" aria-label="close" @click="closeStatusModal"></button>
        </header>
        <section class="modal-card-body">
          <div v-if="selectedOrder" class="content">
            <p><strong>Order ID:</strong> {{ selectedOrder.id }}</p>
            <p><strong>Customer:</strong> {{ selectedOrder.userName }}</p>
            <p><strong>Current Status:</strong> 
              <status-badge 
                :status="selectedOrder.status" 
                type="order" />
            </p>
            
            <div class="field">
              <label class="label">New Status</label>
              <div class="control">
                <div class="select is-fullwidth">
                  <select v-model="newStatus">
                    <option value="pending">Pending</option>
                    <option value="processing">Processing</option>
                    <option value="shipped">Shipped</option>
                    <option value="delivered">Delivered</option>
                    <option value="cancelled">Cancelled</option>
                    <option value="refunded">Refunded</option>
                  </select>
                </div>
              </div>
            </div>
            
            <div class="field">
              <label class="label">Payment Status</label>
              <div class="control">
                <div class="select is-fullwidth">
                  <select v-model="newPaymentStatus">
                    <option value="pending">Pending</option>
                    <option value="paid">Paid</option>
                    <option value="failed">Failed</option>
                    <option value="refunded">Refunded</option>
                  </select>
                </div>
              </div>
            </div>
            
            <div class="field">
              <label class="label">Note (Optional)</label>
              <div class="control">
                <textarea 
                  class="textarea" 
                  v-model="statusNote" 
                  placeholder="Add a note about this status change">
                </textarea>
              </div>
            </div>
          </div>
        </section>
        <footer class="modal-card-foot">
          <button 
            class="button is-primary" 
            @click="updateOrderStatus"
            :class="{ 'is-loading': updatingStatus }">
            Update Status
          </button>
          <button class="button" @click="closeStatusModal">Cancel</button>
        </footer>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, onUnmounted, onActivated } from 'vue';
import { ordersService } from '@/admin/services/orders';
import { exportService } from '@/admin/services/exportService';
import { useAdminSearch } from '@/composables/useAdminSearch';
import SearchAndFilters from '@/admin/components/common/SearchAndFilters.vue';
import StatusBadge from '@/admin/components/common/StatusBadge.vue';
import Pagination from '@/admin/components/common/Pagination.vue';
import { eventBus, EVENTS, updateFlags } from '@/admin/utils/eventBus';
import {
  ORDER_STATUS_OPTIONS,
  PAYMENT_STATUS_OPTIONS,
  getOrderStatusText,
  getOrderStatusClass,
  getPaymentStatusText,
  getPaymentStatusClass,
  getCurrencyLocale
} from '@/admin/utils/orderConstants';

// Action loading state
const exporting = ref(false);
const showStatusModal = ref(false);
const selectedOrder = ref(null);
const newStatus = ref('');
const newPaymentStatus = ref('');
const statusNote = ref('');
const updatingStatus = ref(false);

// Filter fields configuration (matching backend enums exactly)
const filterFields = [
  {
    key: 'status',
    label: 'Order Status',
    type: 'select',
    options: [
      { value: '', label: 'All Order Status' },
      { value: 0, label: 'Processing' },  // OrderStatus.Processing = 0
      { value: 1, label: 'Pending' },     // OrderStatus.Pending = 1
      { value: 2, label: 'Shipped' },     // OrderStatus.Shipped = 2
      { value: 3, label: 'Delivered' },   // OrderStatus.Delivered = 3
      { value: 4, label: 'Cancelled' }    // OrderStatus.Cancelled = 4
    ]
  },
  {
    key: 'paymentStatus',
    label: 'Payment Status',
    type: 'select',
    options: [
      { value: '', label: 'All Payment Status' },
      { value: 0, label: 'Pending' },     // PaymentStatus.Pending = 0
      { value: 1, label: 'Completed' },   // PaymentStatus.Completed = 1
      { value: 2, label: 'Refunded' },    // PaymentStatus.Refunded = 2
      { value: 3, label: 'Failed' }       // PaymentStatus.Failed = 3
    ]
  },
  {
    key: 'dateRange',
    label: 'Date Range',
    type: 'select',
    options: [
      { value: '', label: 'All Time' },
      { value: 'today', label: 'Today' },
      { value: 'yesterday', label: 'Yesterday' },
      { value: 'last7days', label: 'Last 7 Days' },
      { value: 'last30days', label: 'Last 30 Days' },
      { value: 'thisMonth', label: 'This Month' },
      { value: 'lastMonth', label: 'Last Month' }
    ]
  }
];

// Use the admin search composable
const {
  items,
  loading,
  error,
  isFirstLoad,
  currentPage,
  totalPages,
  totalItems,
  filters,
  fetchData,
  handlePageChange
} = useAdminSearch({
  fetchFunction: async (params) => {
    try {
      error.value = null;
      const result = await ordersService.getAllAdmin(params);
      isFirstLoad.value = false;
      return result;
    } catch (err) {
      console.error('❌ Error fetching orders:', err);
      error.value = err.message || 'Failed to load orders';
      isFirstLoad.value = false;
      throw err;
    }
  },
  defaultFilters: {
    status: '',
    paymentStatus: '',
    dateRange: ''
  },
  debounceTime: 300,
  defaultPageSize: 10,
  clientSideSearch: false
});



// Event handlers
const handleSearchChange = (searchValue) => {
  console.log('Search changed to:', searchValue);
  filters.search = searchValue;
};

const handleFilterChange = (filterKey, filterValue) => {
  console.log(`Filter ${filterKey} changed to:`, filterValue);
  filters[filterKey] = filterValue;
};

const handleResetFilters = () => {
  console.log('Resetting filters');
  Object.keys(filters).forEach(key => {
    if (key === 'search') {
      filters[key] = '';
    } else {
      filters[key] = '';
    }
  });
  // Trigger data fetch after reset
  fetchData(1);
};

// Export orders
const exportOrders = async () => {
  try {
    exporting.value = true;

    // Prepare export filters using current filters
    const exportFilters = { ...filters };

    // Remove empty filters
    Object.keys(exportFilters).forEach(key => {
      if (!exportFilters[key]) {
        delete exportFilters[key];
      }
    });

    const result = await exportService.exportOrdersToExcel(exportFilters, 'orders_export');

    // Show success notification
    console.log('Export successful:', result);
    alert(`Successfully exported orders to ${result.filename}`);

  } catch (error) {
    console.error('Export failed:', error);
    alert(`Export failed: ${error.message}`);
  } finally {
    exporting.value = false;
  }
};

// Force refresh function
const forceRefresh = async () => {
  try {
    error.value = null;
    ordersService.forceRefresh(); // Clear cache
    await fetchData(1); // Reset to first page
    console.log('🔄 Orders force refreshed successfully');
  } catch (err) {
    console.error('❌ Error during force refresh:', err);
    error.value = err.message || 'Failed to refresh orders';
  }
};

// Format date
const formatDate = (dateString) => {
  if (!dateString) return '';
  
  return new Intl.DateTimeFormat('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  }).format(new Date(dateString));
};

// Format currency with support for different currencies using standardized constants
const formatCurrency = (value, currency = 'UAH') => {
  if (!value) return '₴0.00';

  // Округлюємо до 2 знаків після коми
  const numValue = typeof value === 'string' ? parseFloat(value) : value;

  // Use standardized currency locale mapping
  const currencyInfo = getCurrencyLocale(currency);

  return new Intl.NumberFormat(currencyInfo.locale, {
    style: 'currency',
    currency: currencyInfo.currency,
    minimumFractionDigits: 2,
    maximumFractionDigits: 2
  }).format(numValue);
};

// Status utility functions are now imported from orderConstants





// Open status modal
const openStatusModal = (order) => {
  console.log('Opening status modal for order:', order);
  selectedOrder.value = order;
  newStatus.value = order.status;
  // Use numeric payment status, not text
  newPaymentStatus.value = order.paymentStatus !== undefined ? order.paymentStatus : 0;
  statusNote.value = '';
  showStatusModal.value = true;
  console.log('Modal state:', {
    orderId: order.id,
    currentStatus: order.status,
    currentPaymentStatus: order.paymentStatus,
    newStatus: newStatus.value,
    newPaymentStatus: newPaymentStatus.value
  });
};

// Close status modal
const closeStatusModal = () => {
  showStatusModal.value = false;
  selectedOrder.value = null;
};

// Update order status
const updateOrderStatus = async () => {
  if (!selectedOrder.value) return;

  updatingStatus.value = true;

  try {
    console.log('Updating order status:', {
      orderId: selectedOrder.value.id,
      oldStatus: selectedOrder.value.status,
      newStatus: newStatus.value,
      oldPaymentStatus: selectedOrder.value.paymentStatus,
      newPaymentStatus: newPaymentStatus.value
    });

    // Update order status
    if (newStatus.value !== selectedOrder.value.status) {
      await ordersService.updateOrderStatus(selectedOrder.value.id, newStatus.value);
      console.log('✅ Order status updated successfully');
    }

    // Update payment status
    if (newPaymentStatus.value !== selectedOrder.value.paymentStatus) {
      await ordersService.updatePaymentStatus(selectedOrder.value.id, newPaymentStatus.value);
      console.log('✅ Payment status updated successfully');
    }

    // Add note if provided
    if (statusNote.value.trim()) {
      await ordersService.addOrderNote(selectedOrder.value.id, statusNote.value);
      console.log('✅ Order note added successfully');
    }

    // Refresh the entire list to get updated data including totals
    await fetchData(currentPage.value);
    console.log('✅ Order list refreshed after status update');

    // Close modal
    closeStatusModal();
    console.log('✅ Status update completed successfully');
  } catch (error) {
    console.error('❌ Error updating order status:', error);
    // Show user-friendly error message
    alert('Failed to update order status. Please try again.');
  } finally {
    updatingStatus.value = false;
  }
};





// Event listeners
let unsubscribeOrderUpdated;
let windowFocusHandler;

// Lifecycle hooks
onMounted(() => {
  // Check if orders need to be refreshed due to changes in other components
  if (updateFlags.shouldRefreshOrders()) {
    console.log('🔄 Orders marked for refresh, loading fresh data...');
    updateFlags.clearOrdersRefreshFlag();
  }

  fetchData();

  // Listen for order updates from other components
  unsubscribeOrderUpdated = eventBus.on(EVENTS.ORDER_UPDATED, () => {
    console.log('📡 Received order update event, refreshing list...');
    fetchData(currentPage.value);
  });

  // Listen for window focus events (when user returns to the tab)
  windowFocusHandler = () => {
    if (updateFlags.shouldRefreshOrders()) {
      console.log('🔄 Window focused and orders need refresh, loading fresh data...');
      updateFlags.clearOrdersRefreshFlag();
      fetchData(currentPage.value);
    }
  };
  window.addEventListener('focus', windowFocusHandler);
});

onUnmounted(() => {
  // Clean up event listeners
  if (unsubscribeOrderUpdated) {
    unsubscribeOrderUpdated();
  }
  if (windowFocusHandler) {
    window.removeEventListener('focus', windowFocusHandler);
  }
});

// This hook is called every time the component becomes active
// (including when navigating back from other pages)
onActivated(() => {
  console.log('📍 OrderList component activated');

  // Check if orders need to be refreshed
  if (updateFlags.shouldRefreshOrders()) {
    console.log('🔄 Orders marked for refresh, loading fresh data...');
    updateFlags.clearOrdersRefreshFlag();
    fetchData(currentPage.value);
  }
});
</script>

<style scoped>
.order-list {
  padding: 1rem;
}

.title {
  margin-bottom: 1.5rem;
}

.mb-4 {
  margin-bottom: 1.5rem;
}

.mt-2 {
  margin-top: 0.5rem;
}

.py-6 {
  padding-top: 3rem;
  padding-bottom: 3rem;
}

.table th {
  font-weight: 600;
  color: #363636;
  background-color: #f9f9f5;
}

.button.is-primary {
  background-color: #ff7700;
}

.button.is-primary:hover {
  background-color: #e66a00;
}

/* Loading overlay styles */
.loading-overlay {
  position: relative;
  min-height: 200px;
  display: flex;
  align-items: center;
  justify-content: center;
  background-color: rgba(255, 255, 255, 0.9);
  border-radius: 6px;
}

.loading-content {
  text-align: center;
  color: #4a4a4a;
}

.loading-content .icon {
  color: #3273dc;
}
</style>
