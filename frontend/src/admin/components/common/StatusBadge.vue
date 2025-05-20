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
  font-weight: 500;
}

.tag.is-success {
  background-color: #48c774;
}

.tag.is-warning {
  background-color: #ffdd57;
  color: rgba(0, 0, 0, 0.7);
}

.tag.is-danger {
  background-color: #ff3860;
}

.tag.is-info {
  background-color: #3298dc;
}

.tag.is-primary {
  background-color: #ff7700;
}

.tag.is-light {
  background-color: #f5f5f5;
  color: #363636;
}

.tag.is-success.is-light {
  background-color: #effaf3;
  color: #257942;
}

.tag.is-warning.is-light {
  background-color: #fffbeb;
  color: #947600;
}

.tag.is-danger.is-light {
  background-color: #feecf0;
  color: #cc0f35;
}

.tag.is-info.is-light {
  background-color: #eef6fc;
  color: #1d72aa;
}

.tag.is-primary.is-light {
  background-color: #fff0e6;
  color: #cc5f00;
}
</style>
