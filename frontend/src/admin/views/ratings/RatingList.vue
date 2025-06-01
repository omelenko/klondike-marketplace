<template>
  <div class="rating-list">
    <div class="level">
      <div class="level-left">
        <div class="level-item">
          <h1 class="title">Ratings</h1>
        </div>
      </div>
      <div class="level-right">
        <div class="level-item">
          <div class="field has-addons">
            <div class="control">
              <input
                class="input"
                type="text"
                placeholder="Search ratings..."
                v-model="searchQuery"
                @input="debouncedSearch"
              />
            </div>
            <div class="control">
              <button class="button is-info" @click="search">
                <span class="icon">
                  <i class="fas fa-search"></i>
                </span>
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Loading -->
    <div class="has-text-centered" v-if="loading">
      <span class="icon is-large">
        <i class="fas fa-spinner fa-pulse fa-3x"></i>
      </span>
      <p class="mt-3">Loading ratings...</p>
    </div>

    <!-- Error -->
    <div class="notification is-danger" v-else-if="error">
      <button class="delete" @click="error = null"></button>
      {{ error }}
    </div>

    <!-- Ratings Table -->
    <div class="card" v-else-if="ratings.length > 0">
      <div class="card-content">
        <div class="table-container">
          <table class="table is-fullwidth is-hoverable">
            <thead>
              <tr>
                <th>Order</th>
                <th>User</th>
                <th>Service</th>
                <th>Delivery</th>
                <th>Accuracy</th>
                <th>Average</th>
                <th>Created</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="rating in ratings" :key="rating.id">
                <td>
                  <router-link :to="{ name: 'AdminOrderDetail', params: { id: rating.orderId } }">
                    #{{ rating.orderNumber || rating.orderId.substring(0, 8) }}
                  </router-link>
                </td>
                <td>{{ rating.userName }}</td>
                <td>
                  <div class="stars">
                    <span v-for="i in 5" :key="i" class="star" :class="{ 'is-filled': i <= rating.service }">
                      ★
                    </span>
                    <span class="ml-1">{{ rating.service }}</span>
                  </div>
                </td>
                <td>
                  <div class="stars">
                    <span v-for="i in 5" :key="i" class="star" :class="{ 'is-filled': i <= rating.deliveryTime }">
                      ★
                    </span>
                    <span class="ml-1">{{ rating.deliveryTime }}</span>
                  </div>
                </td>
                <td>
                  <div class="stars">
                    <span v-for="i in 5" :key="i" class="star" :class="{ 'is-filled': i <= rating.accuracy }">
                      ★
                    </span>
                    <span class="ml-1">{{ rating.accuracy }}</span>
                  </div>
                </td>
                <td>
                  <div class="stars">
                    <span v-for="i in 5" :key="i" class="star" :class="{ 'is-filled': i <= rating.average }">
                      ★
                    </span>
                    <span class="ml-1">{{ rating.average.toFixed(1) }}</span>
                  </div>
                </td>
                <td>{{ formatDate(rating.createdAt) }}</td>
                <td>
                  <div class="buttons">
                    <button
                      class="button is-small is-danger"
                      @click="deleteRating(rating.id)"
                      :disabled="actionLoading">
                      <span class="icon">
                        <i class="fas fa-trash"></i>
                      </span>
                      <span>Delete</span>
                    </button>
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
      <p><strong>No ratings found.</strong></p>
      <p>Try adjusting your search criteria.</p>
    </div>

    <!-- Pagination -->
    <nav class="pagination is-centered" v-if="pagination.totalPages > 1">
      <button
        class="pagination-previous"
        :disabled="pagination.currentPage === 1"
        @click="changePage(pagination.currentPage - 1)">
        Previous
      </button>
      <button
        class="pagination-next"
        :disabled="pagination.currentPage === pagination.totalPages"
        @click="changePage(pagination.currentPage + 1)">
        Next
      </button>
      <ul class="pagination-list">
        <li v-for="page in visiblePages" :key="page">
          <button
            class="pagination-link"
            :class="{ 'is-current': page === pagination.currentPage }"
            @click="changePage(page)">
            {{ page }}
          </button>
        </li>
      </ul>
    </nav>
  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue';
import { ratingsService } from '@/admin/services/ratings';
// Utility function for debouncing
const debounce = (func, wait) => {
  let timeout;
  return function executedFunction(...args) {
    const later = () => {
      clearTimeout(timeout);
      func(...args);
    };
    clearTimeout(timeout);
    timeout = setTimeout(later, wait);
  };
};

// Reactive data
const ratings = ref([]);
const loading = ref(false);
const error = ref(null);
const actionLoading = ref(false);
const searchQuery = ref('');

const sortBy = ref('createdAt');
const sortOrder = ref('desc');

// Pagination
const pagination = ref({
  currentPage: 1,
  totalPages: 1,
  totalItems: 0,
  pageSize: 15
});

// Computed
const visiblePages = computed(() => {
  const current = pagination.value.currentPage;
  const total = pagination.value.totalPages;
  const pages = [];

  for (let i = Math.max(1, current - 2); i <= Math.min(total, current + 2); i++) {
    pages.push(i);
  }

  return pages;
});

// Methods
const fetchRatings = async () => {
  loading.value = true;
  error.value = null;

  try {
    const params = {
      search: searchQuery.value,
      orderBy: sortBy.value,
      descending: sortOrder.value === 'desc',
      page: pagination.value.currentPage,
      pageSize: pagination.value.pageSize
    };

    const response = await ratingsService.getRatings(params);
    ratings.value = response.data.map(rating => ({
      ...rating,
      average: (rating.service + rating.deliveryTime + rating.accuracy) / 3
    }));
    pagination.value = {
      currentPage: response.currentPage,
      totalPages: response.totalPages,
      totalItems: response.totalItems,
      pageSize: response.pageSize
    };
  } catch (err) {
    error.value = err.message || 'Failed to load ratings';
  } finally {
    loading.value = false;
  }
};

const search = () => {
  pagination.value.currentPage = 1;
  fetchRatings();
};

const debouncedSearch = debounce(search, 300);

const changePage = (page) => {
  pagination.value.currentPage = page;
  fetchRatings();
};

const deleteRating = async (id) => {
  if (!confirm('Are you sure you want to delete this rating?')) {
    return;
  }

  actionLoading.value = true;
  try {
    await ratingsService.deleteRating(id);
    await fetchRatings(); // Refresh data
  } catch (err) {
    error.value = err.message || 'Failed to delete rating';
  } finally {
    actionLoading.value = false;
  }
};

// Utility methods
const formatDate = (dateString) => {
  return new Date(dateString).toLocaleDateString();
};

// Lifecycle
onMounted(() => {
  fetchRatings();
});
</script>

<style scoped>
.rating-list {
  padding: 1rem;
}

.table-container {
  overflow-x: auto;
}

.buttons {
  display: flex;
  gap: 0.5rem;
}

.stars {
  display: flex;
  align-items: center;
  gap: 2px;
}

.star {
  color: #ddd;
  font-size: 1em;
}

.star.is-filled {
  color: #ffd700;
}
</style>
