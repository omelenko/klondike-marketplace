<template>
  <span class="status-badge" :class="statusClass">
    {{ statusText }}
  </span>
</template>

<script>
export default {
  name: 'StatusBadge',
  props: {
    status: {
      type: [String, Number],
      required: true
    }
  },
  computed: {
    statusClass() {
      const status = this.status.toString().toLowerCase();
      
      switch (status) {
        case 'approved':
        case 'active':
        case 'completed':
        case 'success':
        case '1':
          return 'status-success';
        case 'pending':
        case 'in progress':
        case 'processing':
        case '0':
          return 'status-pending';
        case 'rejected':
        case 'failed':
        case 'cancelled':
        case 'inactive':
        case '-1':
          return 'status-danger';
        default:
          return 'status-default';
      }
    },
    statusText() {
      const status = this.status.toString().toLowerCase();
      
      switch (status) {
        case '1':
          return 'Approved';
        case '0':
          return 'Pending';
        case '-1':
          return 'Rejected';
        default:
          return this.status.charAt(0).toUpperCase() + this.status.slice(1);
      }
    }
  }
};
</script>

<style scoped>
.status-badge {
  display: inline-block;
  padding: 4px 8px;
  border-radius: 4px;
  font-size: 12px;
  font-weight: 500;
  text-transform: capitalize;
}

.status-success {
  background-color: #d4edda;
  color: #155724;
}

.status-pending {
  background-color: #fff3cd;
  color: #856404;
}

.status-danger {
  background-color: #f8d7da;
  color: #721c24;
}

.status-default {
  background-color: #e9ecef;
  color: #495057;
}
</style>
