<template>
  <div class="admin-page">
    <!-- Page Header -->
    <div class="admin-page-header">
      <div class="admin-page-title-section">
        <h1 class="admin-page-title">
          <i class="fas fa-shopping-cart admin-page-icon"></i>
          Orders Management
        </h1>
        <p class="admin-page-subtitle">Manage customer orders, track status, and process payments</p>
      </div>
      <div class="admin-page-actions">
        <button
          class="admin-btn admin-btn-primary"
          @click="exportOrders"
          :disabled="exporting">
          <i class="fas fa-download" :class="{ 'fa-spinner fa-pulse': exporting }"></i>
          Export Orders
        </button>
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

    <!-- Error State -->
    <div v-if="error" class="admin-error-state">
      <div class="admin-error-icon">
        <i class="fas fa-exclamation-triangle"></i>
      </div>
      <h3 class="admin-error-title">Error Loading Orders</h3>
      <p class="admin-error-message">{{ error }}</p>
      <button @click="forceRefresh" class="admin-btn admin-btn-primary">
        <i class="fas fa-refresh"></i>
        Try Again
      </button>
    </div>

    <!-- Loading State -->
    <div v-if="loading" class="admin-loading-state">
      <div class="admin-spinner">
        <i class="fas fa-spinner fa-pulse"></i>
      </div>
      <p class="admin-loading-text">{{ isFirstLoad ? 'Loading orders...' : 'Updating orders...' }}</p>
    </div>

    <!-- Empty State -->
    <div v-else-if="!items || !items.length" class="admin-empty-state">
      <div class="admin-empty-icon">
        <i class="fas fa-shopping-cart"></i>
      </div>
      <h3 class="admin-empty-title">No Orders Found</h3>
      <p class="admin-empty-message">Try adjusting your search criteria or filters</p>
    </div>

    <!-- Orders Table -->
    <div v-else class="admin-card">
      <div class="admin-card-header">
        <h3 class="admin-card-title">
          <i class="fas fa-table"></i>
          Orders List
        </h3>
        <div class="admin-card-actions">
          <span class="admin-results-count">{{ totalItems }} orders found</span>
        </div>
      </div>
      <div class="admin-card-content">
        <div class="admin-table-container">
          <table :key="`orders-table-${forceRerenderKey}`" class="admin-table">
            <thead class="admin-table-header">
              <tr>
                <th class="admin-table-th">Order ID</th>
                <th class="admin-table-th">Customer</th>
                <th class="admin-table-th">Date</th>
                <th class="admin-table-th">Total</th>
                <th class="admin-table-th">Status</th>
                <th class="admin-table-th">Payment</th>
                <th class="admin-table-th admin-table-th-actions">Actions</th>
              </tr>
            </thead>
            <tbody class="admin-table-body">
              <tr v-for="(order, index) in items" :key="`${order.id}-${index}-${Date.now()}`" class="admin-table-row">
                <td class="admin-table-td">
                  <div class="admin-order-id">{{ order.id }}</div>
                </td>
                <td class="admin-table-td">
                  <div class="admin-customer-info">
                    <div class="admin-customer-name">{{ order.customerName || order.userName || 'N/A' }}</div>
                    <div class="admin-customer-email">{{ order.customerEmail || 'No email' }}</div>
                  </div>
                </td>
                <td class="admin-table-td">
                  <div class="admin-date">{{ formatDate(order.createdAt) }}</div>
                </td>
                <td class="admin-table-td">
                  <div class="admin-price">{{ formatCurrency(order.totalPriceAmount, order.totalPriceCurrency) }}</div>
                </td>
                <td class="admin-table-td">
                  <span class="admin-badge" :class="getOrderStatusClass(order.status)">
                    {{ getOrderStatusText(order.status) }}
                  </span>
                </td>
                <td class="admin-table-td">
                  <span class="admin-badge" :class="getPaymentStatusClass(order.paymentStatusText || order.paymentStatus)">
                    {{ getPaymentStatusText(order.paymentStatusText || order.paymentStatus) }}
                  </span>
                </td>
                <td class="admin-table-td admin-table-actions">
                  <div class="admin-action-buttons">
                    <router-link
                      :to="`/admin/orders/${order.id}/view`"
                      class="admin-btn admin-btn-sm admin-btn-info"
                      title="View Order"
                      @click="logViewOrder(order)">
                      <i class="fas fa-eye"></i>
                    </router-link>
                    <router-link
                      :to="`/admin/orders/${order.id}/edit`"
                      class="admin-btn admin-btn-sm admin-btn-primary"
                      title="Edit Order"
                      @click="logEditOrder(order)">
                      <i class="fas fa-edit"></i>
                    </router-link>
                    <button
                      class="admin-btn admin-btn-sm admin-btn-warning"
                      @click="openStatusModal(order)"
                      title="Update Status">
                      <i class="fas fa-cog"></i>
                    </button>
                  </div>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>

      <!-- Pagination -->
      <div class="admin-card-footer">
        <pagination
          :current-page="currentPage"
          :total-pages="totalPages"
          @page-changed="handlePageChange" />
      </div>
    </div>

    <!-- Status Update Modal -->
    <div v-if="showStatusModal" class="admin-modal admin-modal-active">
      <div class="admin-modal-backdrop" @click="closeStatusModal"></div>
      <div class="admin-modal-content">
        <div class="admin-modal-header">
          <h3 class="admin-modal-title">
            <i class="fas fa-edit"></i>
            Update Order Status
          </h3>
          <button class="admin-modal-close" @click="closeStatusModal">
            <i class="fas fa-times"></i>
          </button>
        </div>
        <div class="admin-modal-body">
          <div v-if="selectedOrder" class="admin-form-grid">
            <div class="admin-form-field admin-form-field-full">
              <div class="admin-order-summary">
                <div class="admin-summary-item">
                  <span class="admin-summary-label">Order ID:</span>
                  <span class="admin-summary-value">{{ selectedOrder.id }}</span>
                </div>
                <div class="admin-summary-item">
                  <span class="admin-summary-label">Name:</span>
                  <span class="admin-summary-value">{{ selectedOrder.customerName || 'N/A' }}</span>
                </div>
              </div>
            </div>

            <div class="admin-form-field">
              <label class="admin-form-label">Order Status</label>
              <div class="admin-form-control">
                <select v-model="newStatus" class="admin-form-select">
                  <option value="0">Processing</option>
                  <option value="1">Pending</option>
                  <option value="2">Shipped</option>
                  <option value="3">Delivered</option>
                  <option value="4">Cancelled</option>
                </select>
              </div>
            </div>

            <div class="admin-form-field">
              <label class="admin-form-label">Payment Status</label>
              <div class="admin-form-control">
                <select v-model="newPaymentStatus" class="admin-form-select">
                  <option value="0">Pending</option>
                  <option value="1">Completed</option>
                  <option value="2">Refunded</option>
                  <option value="3">Failed</option>
                </select>
              </div>
            </div>


          </div>
        </div>
        <div class="admin-modal-footer">
          <button
            class="admin-btn admin-btn-primary"
            @click="updateOrderStatus"
            :disabled="updatingStatus">
            <i v-if="updatingStatus" class="fas fa-spinner fa-pulse"></i>
            <i v-else class="fas fa-save"></i>
            Update Status
          </button>
          <button class="admin-btn admin-btn-secondary" @click="closeStatusModal">
            <i class="fas fa-times"></i>
            Cancel
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, onUnmounted, onActivated, nextTick } from 'vue';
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
import { useLogging } from '@/composables/useLogging';
import { useToast } from '@/composables/useToast';

// Logging
const {
  logPageView,
  logUserAction,
  logError,
  logCriticalAction,
  logAdminAction,
  LOG_CATEGORIES,
  ACTION_TYPES
} = useLogging();

// Toast notifications
const { showToast } = useToast();

// Status conversion functions
const convertStatusNumberToString = (status) => {
  // Convert string to number if needed
  const statusNum = typeof status === 'string' ? parseInt(status) : status;
  switch (statusNum) {
    case 0: return 'processing';
    case 1: return 'pending';
    case 2: return 'shipped';
    case 3: return 'delivered';
    case 4: return 'cancelled';
    default: return 'processing';
  }
};

const convertPaymentStatusNumberToString = (status) => {
  // Convert string to number if needed
  const statusNum = typeof status === 'string' ? parseInt(status) : status;
  switch (statusNum) {
    case 0: return 'pending';
    case 1: return 'completed';
    case 2: return 'refunded';
    case 3: return 'failed';
    default: return 'pending';
  }
};

// Action loading state
const exporting = ref(false);
const showStatusModal = ref(false);
const selectedOrder = ref(null);
const newStatus = ref('');
const newPaymentStatus = ref('');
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

// Additional state for preventing concurrent updates
const isRefreshing = ref(false);
const forceRerenderKey = ref(0);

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

    // Логуємо експорт замовлень
    await logAdminAction(ACTION_TYPES.EXPORT, 'Order', null, {
      action: 'export_orders',
      filters: { ...filters },
      timestamp: new Date().toISOString()
    });

    // Prepare export filters using current filters
    const exportFilters = { ...filters };

    // Remove empty filters
    Object.keys(exportFilters).forEach(key => {
      if (!exportFilters[key]) {
        delete exportFilters[key];
      }
    });

    const result = await exportService.exportOrdersToExcel(exportFilters, 'orders_export');

    // Логуємо успішний експорт
    await logAdminAction(ACTION_TYPES.EXPORT, 'Order', null, {
      action: 'export_orders_success',
      filename: result.filename,
      recordCount: result.recordCount || 'unknown'
    });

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
const openStatusModal = async (order) => {
  console.log('Opening status modal for order:', order);

  // Логуємо відкриття модального вікна зміни статусу
  await logAdminAction(ACTION_TYPES.UPDATE, 'Order', order.id, {
    action: 'open_status_modal',
    orderId: order.id,
    currentStatus: order.status,
    currentPaymentStatus: order.paymentStatus
  });

  selectedOrder.value = order;
  // Convert to string for dropdown (option values are strings)
  newStatus.value = order.status !== undefined ? order.status.toString() : '0';
  newPaymentStatus.value = order.paymentStatus !== undefined ? order.paymentStatus.toString() : '0';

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
  if (!selectedOrder.value || updatingStatus.value || isRefreshing.value) return;

  updatingStatus.value = true;
  isRefreshing.value = true;

  const orderInfo = {
    id: selectedOrder.value.id,
    oldStatus: selectedOrder.value.status,
    newStatus: newStatus.value,
    oldPaymentStatus: selectedOrder.value.paymentStatus,
    newPaymentStatus: newPaymentStatus.value
  };

  try {
    console.log('Updating order status:', orderInfo);

    // Логуємо початок зміни статусу замовлення
    const isCriticalChange = (
      (orderInfo.oldStatus !== 4 && parseInt(orderInfo.newStatus) === 4) || // Скасування
      (orderInfo.oldPaymentStatus !== 2 && parseInt(orderInfo.newPaymentStatus) === 2) // Повернення коштів
    );

    if (isCriticalChange) {
      await logCriticalAction(LOG_CATEGORIES.ORDER_MANAGEMENT, ACTION_TYPES.UPDATE, orderInfo.id, 'Order', {
        action: 'critical_order_status_change',
        changes: orderInfo,
        timestamp: new Date().toISOString()
      });
    } else {
      await logAdminAction(ACTION_TYPES.UPDATE, 'Order', orderInfo.id, {
        action: 'order_status_change',
        changes: orderInfo
      });
    }

    // Update order status and payment status together
    const newStatusNum = parseInt(newStatus.value);
    const newPaymentStatusNum = parseInt(newPaymentStatus.value);

    if (newStatusNum !== selectedOrder.value.status || newPaymentStatusNum !== selectedOrder.value.paymentStatus) {
      await ordersService.updateOrderStatus(selectedOrder.value.id, {
        status: convertStatusNumberToString(newStatus.value),
        paymentStatus: convertPaymentStatusNumberToString(newPaymentStatus.value)
      });

      // Логуємо успішну зміну статусу
      await logAdminAction(ACTION_TYPES.UPDATE, 'Order', orderInfo.id, {
        action: 'order_status_updated_successfully',
        changes: orderInfo
      });

      console.log('✅ Order status and payment status updated successfully');
    }



    // Force complete DOM refresh by destroying and recreating the table
    const tableContainer = document.querySelector('.admin-table-container');
    if (tableContainer) {
      tableContainer.style.display = 'none';
    }

    // Clear items and wait
    items.value = [];
    await nextTick();

    // Refresh data
    await fetchData(currentPage.value);

    // Show table again
    await nextTick();
    if (tableContainer) {
      tableContainer.style.display = '';
    }

    console.log('✅ Order list refreshed after status update');

    // Показуємо успішний тост
    showToast(`Order #${selectedOrder.value.id} status has been successfully updated`, 'success');

    // Close modal
    closeStatusModal();
    console.log('✅ Status update completed successfully');
  } catch (error) {
    console.error('❌ Error updating order status:', error);

    // Логуємо помилку зміни статусу
    await logError(LOG_CATEGORIES.ORDER_MANAGEMENT, error, {
      action: 'order_status_update_failed',
      orderId: orderInfo.id,
      changes: orderInfo
    });

    // Показуємо помилку в тості
    showToast(`Failed to update order #${selectedOrder.value.id} status. Please try again.`, 'error');
  } finally {
    updatingStatus.value = false;
    isRefreshing.value = false;
  }
};





// Navigation logging methods
const logViewOrder = async (order) => {
  await logUserAction(LOG_CATEGORIES.ORDER_MANAGEMENT, ACTION_TYPES.READ, order.id, 'Order', {
    action: 'navigate_to_order_details',
    orderId: order.id,
    orderStatus: order.status,
    totalAmount: order.totalPriceAmount
  });
};

const logEditOrder = async (order) => {
  await logAdminAction(ACTION_TYPES.UPDATE, 'Order', order.id, {
    action: 'navigate_to_edit_order',
    orderId: order.id,
    orderStatus: order.status,
    totalAmount: order.totalPriceAmount
  });
};

// Event listeners
let unsubscribeOrderUpdated;
let windowFocusHandler;

// Lifecycle hooks
onMounted(async () => {
  // Логуємо перегляд сторінки управління замовленнями
  await logPageView('Orders Management', {
    timestamp: new Date().toISOString()
  });

  // Check if orders need to be refreshed due to changes in other components
  if (updateFlags.shouldRefreshOrders()) {
    console.log('🔄 Orders marked for refresh, loading fresh data...');
    updateFlags.clearOrdersRefreshFlag();
  }

  fetchData();

  // Listen for order updates from other components with debounce
  let refreshTimeout;
  unsubscribeOrderUpdated = eventBus.on(EVENTS.ORDER_UPDATED, () => {
    console.log('📡 Received order update event, refreshing list...');

    // Skip if already refreshing
    if (isRefreshing.value) {
      console.log('⏭️ Skipping refresh - already in progress');
      return;
    }

    // Clear previous timeout to debounce rapid updates
    if (refreshTimeout) {
      clearTimeout(refreshTimeout);
    }

    refreshTimeout = setTimeout(async () => {
      if (!isRefreshing.value) {
        // Clear items first
        items.value = [];
        await nextTick();
        fetchData(currentPage.value);
      }
    }, 100);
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
/* Order specific styling */
.admin-order-id {
  font-family: 'Courier New', monospace;
  font-weight: 600;
  color: var(--admin-primary-color);
  background: var(--admin-bg-light);
  padding: 4px 8px;
  border-radius: var(--admin-border-radius-sm);
  font-size: 13px;
}

.admin-customer-info {
  display: flex;
  flex-direction: column;
  gap: 2px;
}

.admin-customer-name {
  font-weight: 600;
  color: var(--admin-text-primary);
}

.admin-customer-email {
  font-size: 12px;
  color: var(--admin-text-secondary);
}

.admin-price {
  font-weight: 600;
  color: var(--admin-success-color);
  font-size: 14px;
}

.admin-date {
  color: var(--admin-text-secondary);
  font-size: 14px;
}

/* Order summary in modal */
.admin-order-summary {
  background: var(--admin-bg-light);
  border-radius: var(--admin-border-radius);
  padding: var(--admin-spacing-md);
  margin-bottom: var(--admin-spacing-md);
}

.admin-summary-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 8px 0;
  border-bottom: 1px solid var(--admin-border-color);
}

.admin-summary-item:last-child {
  border-bottom: none;
}

.admin-summary-label {
  font-weight: 600;
  color: var(--admin-text-secondary);
}

.admin-summary-value {
  color: var(--admin-text-primary);
  font-weight: 500;
}

/* Badge styling for order statuses */
.admin-badge.is-pending {
  background: #ffc107;
  color: #000;
}

.admin-badge.is-processing {
  background: #17a2b8;
  color: white;
}

.admin-badge.is-shipped {
  background: #007bff;
  color: white;
}

.admin-badge.is-delivered {
  background: #28a745;
  color: white;
}

.admin-badge.is-cancelled {
  background: #dc3545;
  color: white;
}

.admin-badge.is-refunded {
  background: #6c757d;
  color: white;
}

.admin-badge.is-paid {
  background: #28a745;
  color: white;
}

.admin-badge.is-failed {
  background: #dc3545;
  color: white;
}

/* Modal Styles */
.admin-modal {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background: rgba(0, 0, 0, 0.5);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 1000;
}

.admin-modal-backdrop {
  position: absolute;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
}

.admin-modal-content {
  background: white;
  border-radius: 8px;
  box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
  max-width: 500px;
  width: 90%;
  max-height: 90vh;
  overflow-y: auto;
  position: relative;
  z-index: 1001;
}

.admin-modal-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 1.5rem;
  border-bottom: 1px solid #e5e7eb;
}

.admin-modal-title {
  font-size: 1.25rem;
  font-weight: 600;
  color: #1f2937;
  margin: 0;
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.admin-modal-close {
  background: none;
  border: none;
  font-size: 1.5rem;
  color: #6b7280;
  cursor: pointer;
  padding: 0.25rem;
  border-radius: 4px;
  transition: color 0.2s ease;
}

.admin-modal-close:hover {
  color: #374151;
}

.admin-modal-body {
  padding: 1.5rem;
}

.admin-modal-footer {
  display: flex;
  justify-content: flex-end;
  gap: 1rem;
  padding: 1.5rem;
  border-top: 1px solid #e5e7eb;
  background: #f8fafc;
}

/* Admin Notes Styles */
.admin-notes-list {
  max-height: 200px;
  overflow-y: auto;
  border: 1px solid #e5e7eb;
  border-radius: 6px;
  background: #f9fafb;
  padding: 0.5rem;
}

.admin-note-item {
  padding: 0.75rem;
  border-bottom: 1px solid #e5e7eb;
  background: white;
  margin-bottom: 0.5rem;
  border-radius: 4px;
  font-size: 0.875rem;
}

.admin-note-item:last-child {
  margin-bottom: 0;
}

.admin-note-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 0.25rem;
  font-size: 0.75rem;
}

.admin-note-author {
  font-weight: 600;
  color: #374151;
}

.admin-note-date {
  color: #6b7280;
}

.admin-note-content {
  color: #1f2937;
  line-height: 1.4;
  white-space: pre-wrap;
}

.admin-note-more {
  text-align: center;
  color: #6b7280;
  font-size: 0.75rem;
  font-style: italic;
  padding: 0.5rem;
}
</style>
