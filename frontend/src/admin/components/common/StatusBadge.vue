<template>
  <span class="tag" :class="statusClass">
    {{ label || status }}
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
  statusMap: {
    type: Object,
    default: () => ({
      active: 'is-success',
      inactive: 'is-danger',
      pending: 'is-warning',
      approved: 'is-success',
      rejected: 'is-danger',
      processing: 'is-info',
      shipped: 'is-link',
      delivered: 'is-success',
      cancelled: 'is-danger',
      refunded: 'is-light'
    })
  }
});

const statusClass = computed(() => {
  const statusLower = props.status.toLowerCase();
  return props.statusMap[statusLower] || 'is-light';
});
</script>

<style scoped>
.tag {
  font-weight: 600;
  text-transform: capitalize;
}
</style>
