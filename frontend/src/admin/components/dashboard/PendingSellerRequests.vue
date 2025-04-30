<template>
  <div class="card">
    <div class="card-header">
      <p class="card-header-title">Pending Seller Applications</p>
      <div class="card-header-icon">
        <router-link to="/admin/seller-requests" class="button is-small">
          View All
        </router-link>
      </div>
    </div>
    <div class="card-content">
      <div class="table-container">
        <table class="table is-fullwidth">
          <thead>
            <tr>
              <th>User</th>
              <th>Store Name</th>
              <th>Date</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="request in requests" :key="request.id">
              <td>{{ request.userName }}</td>
              <td>{{ request.storeName }}</td>
              <td>{{ formatDate(request.createdAt) }}</td>
              <td>
                <div class="buttons are-small">
                  <router-link :to="`/admin/seller-requests/${request.id}`" class="button is-info">
                    <span class="icon"><i class="fas fa-eye"></i></span>
                  </router-link>
                </div>
              </td>
            </tr>
            <tr v-if="requests.length === 0">
              <td colspan="4" class="has-text-centered">No pending applications</td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>
  </div>
</template>

<script setup>
import { defineProps } from 'vue';

const props = defineProps({
  requests: {
    type: Array,
    required: true
  }
});

// Format date
const formatDate = (dateString) => {
  const date = new Date(dateString);
  return new Intl.DateTimeFormat('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric'
  }).format(date);
};
</script>

<style scoped>
.table-container {
  overflow-x: auto;
}
</style>
