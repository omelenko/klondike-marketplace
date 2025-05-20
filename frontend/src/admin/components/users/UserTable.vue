<template>
  <div class="user-table">
    <div class="table-container">
      <table class="table is-fullwidth is-striped">
        <thead>
          <tr>
            <th>ID</th>
            <th>Name</th>
            <th>Email</th>
            <th>Role</th>
            <th>Registered</th>
            <th>Status</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody v-if="!loading && users.length > 0">
          <tr v-for="user in users" :key="user.id">
            <td class="user-id text-important">{{ truncateId(user.id) }}</td>
            <td class="text-visible">{{ user.username || (user.firstName && user.lastName ? `${user.firstName} ${user.lastName}` : 'N/A') }}</td>
            <td class="text-medium-dark">{{ user.email }}</td>
            <td>
              <div class="select is-small">
                <select
                  :value="user.role"
                  @change="roleChanged($event, user.id)"
                  :disabled="user.role === 'Admin' && currentUserRole !== 'Admin'"
                  class="ensure-visible">
                  <option value="Admin">Admin</option>
                  <option value="Moderator">Moderator</option>
                  <option value="Seller">Seller</option>
                  <option value="Buyer">Buyer</option>
                </select>
              </div>
            </td>
            <td class="date-value">{{ formatDate(user.createdAt || user.registeredAt) }}</td>
            <td>
              <span class="tag" :class="getStatusClass(user.status)">
                {{ user.status }}
              </span>
            </td>
            <td>
              <div class="buttons are-small">
                <button
                  class="button is-primary"
                  @click="$emit('edit', user)">
                  <span class="icon"><i class="fas fa-edit"></i></span>
                </button>
                <button
                  class="button is-danger"
                  @click="$emit('delete', user)"
                  :disabled="user.role === 'Admin' && currentUserRole !== 'Admin'">
                  <span class="icon"><i class="fas fa-trash"></i></span>
                </button>
              </div>
            </td>
          </tr>
        </tbody>
        <tbody v-else-if="loading">
          <tr>
            <td colspan="7" class="has-text-centered py-6">
              <div class="loader-wrapper">
                <div class="loader is-loading"></div>
              </div>
              <p class="mt-3 loading-text text-medium-dark">Loading users...</p>
            </td>
          </tr>
        </tbody>
        <tbody v-else>
          <tr>
            <td colspan="7" class="has-text-centered py-6">
              <span class="icon is-large">
                <i class="fas fa-users fa-2x"></i>
              </span>
              <p class="mt-3 empty-text text-medium-dark">No users found.</p>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<script setup>
import { computed } from 'vue';
import { useStore } from 'vuex';

const props = defineProps({
  users: {
    type: Array,
    required: true
  },
  loading: {
    type: Boolean,
    default: false
  }
});

const emit = defineEmits(['edit', 'delete', 'change-role']);

const store = useStore();
const currentUserRole = computed(() => store.getters['auth/user']?.role || '');

// Format date
const formatDate = (dateString) => {
  if (!dateString) return 'N/A';
  const date = new Date(dateString);
  return new Intl.DateTimeFormat('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric'
  }).format(date);
};

// Truncate ID for display
const truncateId = (id) => {
  if (!id) return 'N/A';
  if (typeof id === 'string' && id.length > 8) {
    return id.substring(0, 8) + '...';
  }
  return id;
};

// Get status class for tag
const getStatusClass = (status) => {
  if (!status) return 'is-light';

  switch (status.toLowerCase()) {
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
};

// Handle role change
const roleChanged = (event, userId) => {
  const newRole = event.target.value;
  emit('change-role', userId, newRole);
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
