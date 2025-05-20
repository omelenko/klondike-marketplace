<template>
  <span class="tag" :class="statusClass">
    {{ formattedStatus }}
  </span>
</template>

<script setup>
import { computed } from 'vue';

const props = defineProps({
  status: {
    type: String,
    required: true
  },
  label: {
    type: String,
    default: ''
  },
  type: {
    type: String,
    default: 'default',
    validator: (value) => ['default', 'order', 'payment', 'user', 'product'].includes(value)
  }
});

// Format status text
const formattedStatus = computed(() => {
  if (!props.status) return 'Unknown';

  return props.label || props.status;
});

// Determine status class based on status and type
const statusClass = computed(() => {
  if (!props.status) return 'is-light';

  const status = props.status.toLowerCase();

  // Default status classes
  if (props.type === 'default') {
    switch (status) {
      case 'active':
        return 'is-success';
      case 'inactive':
        return 'is-warning';
      case 'pending':
        return 'is-info';
      case 'approved':
        return 'is-success';
      case 'rejected':
        return 'is-danger';
      case 'completed':
        return 'is-success';
      case 'cancelled':
        return 'is-danger';
      default:
        return 'is-light';
    }
  }

  // Order status classes
  if (props.type === 'order') {
    switch (status) {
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
      case 'refunded':
        return 'is-danger is-light';
      case 'on hold':
        return 'is-warning is-light';
      default:
        return 'is-light';
    }
  }

  // Payment status classes
  if (props.type === 'payment') {
    switch (status) {
      case 'paid':
        return 'is-success';
      case 'pending':
        return 'is-warning';
      case 'failed':
        return 'is-danger';
      case 'refunded':
        return 'is-danger is-light';
      case 'partially refunded':
        return 'is-warning is-light';
      default:
        return 'is-light';
    }
  }

  // User status classes
  if (props.type === 'user') {
    switch (status) {
      case 'active':
        return 'is-success';
      case 'inactive':
        return 'is-warning';
      case 'banned':
        return 'is-danger';
      case 'pending':
        return 'is-info';
      default:
        return 'is-light';
    }
  }

  // Product status classes
  if (props.type === 'product') {
    switch (status) {
      case 'active':
        return 'is-success';
      case 'inactive':
        return 'is-warning';
      case 'out of stock':
        return 'is-danger';
      case 'low stock':
        return 'is-warning is-light';
      case 'draft':
        return 'is-info is-light';
      default:
        return 'is-light';
    }
  }

  return 'is-light';
});
</script>

<style scoped>
.tag {
  text-transform: capitalize;
  font-weight: var(--font-medium, 500);
  font-size: var(--font-sm, 0.875rem);
  padding: var(--space-1, 0.25rem) var(--space-3, 0.75rem);
  border-radius: 9999px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  line-height: 1.5;
  letter-spacing: 0.01em;
}

/* Status colors with improved contrast */
.tag.is-success {
  background-color: var(--status-success-bg, #0d6e32);
  color: var(--status-success-text, #ffffff);
}

.tag.is-warning {
  background-color: var(--status-warning-bg, #cc8a00);
  color: var(--status-warning-text, #ffffff);
}

.tag.is-danger {
  background-color: var(--status-danger-bg, #b71c1c);
  color: var(--status-danger-text, #ffffff);
}

.tag.is-info {
  background-color: var(--status-info-bg, #0a58ca);
  color: var(--status-info-text, #ffffff);
}

.tag.is-primary {
  background-color: var(--status-primary-bg, #0d6efd);
  color: var(--status-primary-text, #ffffff);
}

.tag.is-light {
  background-color: #f5f5f5;
  color: #333333 !important; /* Darker text for better readability */
  font-weight: 500;
}

/* Light variants with better contrast */
.tag.is-success.is-light {
  background-color: var(--status-success-light-bg, #d1e7dd);
  color: var(--status-success-light-text, #0d6e32);
}

.tag.is-warning.is-light {
  background-color: var(--status-warning-light-bg, #fff3cd);
  color: var(--status-warning-light-text, #664400);
}

.tag.is-danger.is-light {
  background-color: var(--status-danger-light-bg, #f8d7da);
  color: var(--status-danger-light-text, #842029);
}

.tag.is-info.is-light {
  background-color: var(--status-info-light-bg, #cfe2ff);
  color: var(--status-info-light-text, #0a3977);
}

.tag.is-primary.is-light {
  background-color: var(--status-primary-light-bg, #cfe2ff);
  color: var(--status-primary-light-text, #084298);
}
</style>
