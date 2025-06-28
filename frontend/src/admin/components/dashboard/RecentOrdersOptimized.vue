<template>
  <div class="admin-recent-orders">
    <div class="admin-recent-orders__header">
      <h3 class="admin-recent-orders__title">
        <i class="admin-recent-orders__icon fas fa-shopping-cart"></i>
        Recent Orders
      </h3>
      <router-link 
        to="/admin/orders" 
        class="admin-recent-orders__view-all"
      >
        <span>View All</span>
        <i class="fas fa-arrow-right"></i>
      </router-link>
    </div>

    <div class="admin-recent-orders__content">
      <!-- Loading State -->
      <div v-if="loading" class="admin-recent-orders__loading">
        <div class="admin-recent-orders__loading-spinner">
          <i class="fas fa-spinner fa-pulse"></i>
        </div>
        <p class="admin-recent-orders__loading-text">Loading recent orders...</p>
      </div>

      <!-- Empty State -->
      <div v-else-if="!orders || orders.length === 0" class="admin-recent-orders__empty">
        <div class="admin-recent-orders__empty-icon">
          <i class="fas fa-shopping-cart"></i>
        </div>
        <h4 class="admin-recent-orders__empty-title">No Recent Orders</h4>
        <p class="admin-recent-orders__empty-text">
          Orders will appear here once customers start making purchases.
        </p>
      </div>

      <!-- Orders List -->
      <div v-else class="admin-recent-orders__list">
        <div 
          v-for="order in orders" 
          :key="order.id"
          class="admin-recent-orders__item"
          @click="navigateToOrder(order.id)"
        >
          <div class="admin-recent-orders__item-header">
            <div class="admin-recent-orders__order-info">
              <span class="admin-recent-orders__order-id">#{{ order.id }}</span>
              <span class="admin-recent-orders__order-date">{{ formatDate(order.createdAt) }}</span>
            </div>
            <div class="admin-recent-orders__order-status">
              <status-badge :status="order.status" type="order" />
            </div>
          </div>

          <div class="admin-recent-orders__item-content">
            <div class="admin-recent-orders__customer">
              <div class="admin-recent-orders__customer-avatar">
                <i class="fas fa-user"></i>
              </div>
              <div class="admin-recent-orders__customer-info">
                <span class="admin-recent-orders__customer-name">{{ order.customerName }}</span>
                <span class="admin-recent-orders__customer-email">{{ order.customerEmail }}</span>
              </div>
            </div>

            <div class="admin-recent-orders__order-details">
              <div class="admin-recent-orders__amount">
                <span class="admin-recent-orders__amount-label">Total</span>
                <span class="admin-recent-orders__amount-value">{{ formatCurrency(order.total) }}</span>
              </div>
              <div class="admin-recent-orders__items">
                <span class="admin-recent-orders__items-count">{{ order.itemsCount }} items</span>
              </div>
            </div>
          </div>

          <div class="admin-recent-orders__item-actions">
            <button 
              class="admin-recent-orders__action-btn admin-recent-orders__action-btn--view"
              @click.stop="navigateToOrder(order.id)"
              :title="`View order #${order.id}`"
            >
              <i class="fas fa-eye"></i>
            </button>
            <button 
              v-if="order.status === 'pending'"
              class="admin-recent-orders__action-btn admin-recent-orders__action-btn--process"
              @click.stop="processOrder(order.id)"
              :title="`Process order #${order.id}`"
            >
              <i class="fas fa-check"></i>
            </button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { computed } from 'vue';
import { useRouter } from 'vue-router';
import StatusBadge from '@/admin/components/common/StatusBadge.vue';

const props = defineProps({
  orders: {
    type: Array,
    default: () => []
  },
  loading: {
    type: Boolean,
    default: false
  }
});

const emit = defineEmits(['process-order']);

const router = useRouter();

// Computed properties
const hasOrders = computed(() => props.orders && props.orders.length > 0);

// Methods
const formatCurrency = (value) => {
  const numValue = typeof value === 'string' ? Number(value) : value;
  
  if (isNaN(numValue)) {
    return 'UAH 0.00';
  }

  return new Intl.NumberFormat('uk-UA', {
    style: 'currency',
    currency: 'UAH',
    currencyDisplay: 'code'
  }).format(numValue).replace('UAH', 'UAH');
};

const formatDate = (dateString) => {
  if (!dateString) return 'Unknown';
  
  try {
    const date = new Date(dateString);
    return new Intl.DateTimeFormat('uk-UA', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    }).format(date);
  } catch (error) {
    console.error('Error formatting date:', error);
    return 'Invalid date';
  }
};

const navigateToOrder = (orderId) => {
  router.push(`/admin/orders/${orderId}`);
};

const processOrder = (orderId) => {
  emit('process-order', orderId);
};
</script>

<style scoped>
.admin-recent-orders {
  background: white;
  border-radius: 1rem;
  padding: 1.5rem;
  box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.1), 0 2px 4px -1px rgba(0, 0, 0, 0.06);
  height: 100%;
  display: flex;
  flex-direction: column;
}

.admin-recent-orders__header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 1.5rem;
  padding-bottom: 1rem;
  border-bottom: 1px solid #e5e7eb;
}

.admin-recent-orders__title {
  font-size: 1.125rem;
  font-weight: 600;
  color: #1f2937;
  margin: 0;
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.admin-recent-orders__icon {
  color: #3b82f6;
  font-size: 1rem;
}

.admin-recent-orders__view-all {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  padding: 0.5rem 1rem;
  background: linear-gradient(135deg, #3b82f6 0%, #1d4ed8 100%);
  color: white;
  text-decoration: none;
  border-radius: 0.5rem;
  font-size: 0.875rem;
  font-weight: 500;
  transition: all 0.3s ease;
}

.admin-recent-orders__view-all:hover {
  transform: translateY(-2px);
  box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.1);
  color: white;
  text-decoration: none;
}

.admin-recent-orders__content {
  flex: 1;
  display: flex;
  flex-direction: column;
}

.admin-recent-orders__loading,
.admin-recent-orders__empty {
  flex: 1;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  text-align: center;
  padding: 2rem 1rem;
}

.admin-recent-orders__loading-spinner,
.admin-recent-orders__empty-icon {
  font-size: 2rem;
  color: #6b7280;
  margin-bottom: 1rem;
}

.admin-recent-orders__loading-spinner {
  color: #3b82f6;
}

.admin-recent-orders__loading-text,
.admin-recent-orders__empty-text {
  color: #6b7280;
  margin: 0;
  font-size: 0.875rem;
}

.admin-recent-orders__empty-title {
  font-size: 1rem;
  font-weight: 600;
  color: #374151;
  margin: 0 0 0.5rem 0;
}

.admin-recent-orders__list {
  flex: 1;
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
  max-height: 400px;
  overflow-y: auto;
}

.admin-recent-orders__item {
  border: 1px solid #e5e7eb;
  border-radius: 0.75rem;
  padding: 1rem;
  transition: all 0.3s ease;
  cursor: pointer;
  background: #fafafa;
}

.admin-recent-orders__item:hover {
  border-color: #3b82f6;
  box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.1);
  transform: translateY(-1px);
}

.admin-recent-orders__item-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 0.75rem;
}

.admin-recent-orders__order-info {
  display: flex;
  flex-direction: column;
  gap: 0.25rem;
}

.admin-recent-orders__order-id {
  font-weight: 600;
  color: #1f2937;
  font-size: 0.875rem;
}

.admin-recent-orders__order-date {
  font-size: 0.75rem;
  color: #6b7280;
}

.admin-recent-orders__item-content {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 0.75rem;
}

.admin-recent-orders__customer {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  flex: 1;
}

.admin-recent-orders__customer-avatar {
  width: 2rem;
  height: 2rem;
  border-radius: 50%;
  background: linear-gradient(135deg, #3b82f6, #1d4ed8);
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
  font-size: 0.75rem;
}

.admin-recent-orders__customer-info {
  display: flex;
  flex-direction: column;
  gap: 0.125rem;
}

.admin-recent-orders__customer-name {
  font-weight: 500;
  color: #1f2937;
  font-size: 0.875rem;
}

.admin-recent-orders__customer-email {
  font-size: 0.75rem;
  color: #6b7280;
}

.admin-recent-orders__order-details {
  display: flex;
  flex-direction: column;
  align-items: flex-end;
  gap: 0.25rem;
}

.admin-recent-orders__amount {
  display: flex;
  flex-direction: column;
  align-items: flex-end;
}

.admin-recent-orders__amount-label {
  font-size: 0.75rem;
  color: #6b7280;
}

.admin-recent-orders__amount-value {
  font-weight: 600;
  color: #1f2937;
  font-size: 0.875rem;
}

.admin-recent-orders__items-count {
  font-size: 0.75rem;
  color: #6b7280;
}

.admin-recent-orders__item-actions {
  display: flex;
  gap: 0.5rem;
  justify-content: flex-end;
}

.admin-recent-orders__action-btn {
  width: 2rem;
  height: 2rem;
  border: none;
  border-radius: 0.375rem;
  display: flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  transition: all 0.2s ease;
  font-size: 0.75rem;
}

.admin-recent-orders__action-btn--view {
  background: #f3f4f6;
  color: #374151;
}

.admin-recent-orders__action-btn--view:hover {
  background: #e5e7eb;
  color: #1f2937;
}

.admin-recent-orders__action-btn--process {
  background: #dcfce7;
  color: #166534;
}

.admin-recent-orders__action-btn--process:hover {
  background: #bbf7d0;
  color: #14532d;
}

/* Responsive */
@media screen and (max-width: 768px) {
  .admin-recent-orders {
    padding: 1rem;
  }
  
  .admin-recent-orders__item-content {
    flex-direction: column;
    align-items: flex-start;
    gap: 0.75rem;
  }
  
  .admin-recent-orders__order-details {
    align-items: flex-start;
  }
  
  .admin-recent-orders__amount {
    align-items: flex-start;
  }
}
</style>
