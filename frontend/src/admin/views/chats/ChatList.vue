<template>
  <div class="chat-list">
    <div class="level">
      <div class="level-left">
        <div class="level-item">
          <h1 class="title">Chats</h1>
        </div>
      </div>
    </div>

    <!-- Loading -->
    <div class="has-text-centered" v-if="loading">
      <span class="icon is-large">
        <i class="fas fa-spinner fa-pulse fa-3x"></i>
      </span>
      <p class="mt-3">Loading chats...</p>
    </div>

    <!-- Error -->
    <div class="notification is-danger" v-else-if="error">
      <button class="delete" @click="error = null"></button>
      {{ error }}
    </div>

    <!-- Chats Table -->
    <div class="card" v-else-if="chats.length > 0">
      <div class="card-content">
        <div class="table-container">
          <table class="table is-fullwidth is-hoverable">
            <thead>
              <tr>
                <th>Buyer</th>
                <th>Seller</th>
                <th>Last Message</th>
                <th>Created</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="chat in chats" :key="chat.id">
                <td>{{ chat.buyerName }}</td>
                <td>{{ chat.sellerName }}</td>
                <td>{{ formatDate(chat.lastMessageAt) }}</td>
                <td>{{ formatDate(chat.createdAt) }}</td>
                <td>
                  <div class="buttons">
                    <router-link
                      :to="{ name: 'AdminChatDetail', params: { id: chat.id } }"
                      class="button is-small is-info">
                      <span class="icon">
                        <i class="fas fa-eye"></i>
                      </span>
                      <span>View</span>
                    </router-link>
                  </div>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>

    <!-- No Data -->
    <div class="notification is-warning" v-else>
      <p><strong>No chats found.</strong></p>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { chatsService } from '@/admin/services/chats';

// Reactive data
const chats = ref([]);
const loading = ref(false);
const error = ref(null);

// Methods
const fetchChats = async () => {
  loading.value = true;
  error.value = null;
  
  try {
    const response = await chatsService.getChats();
    chats.value = response.data;
  } catch (err) {
    error.value = err.message || 'Failed to load chats';
  } finally {
    loading.value = false;
  }
};

// Utility methods
const formatDate = (dateString) => {
  return new Date(dateString).toLocaleDateString();
};

// Lifecycle
onMounted(() => {
  fetchChats();
});
</script>

<style scoped>
.chat-list {
  padding: 1rem;
}

.table-container {
  overflow-x: auto;
}

.buttons {
  display: flex;
  gap: 0.5rem;
}
</style>
