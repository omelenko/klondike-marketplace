<template>
  <div class="review-list">
    <div class="level">
      <div class="level-left">
        <div class="level-item">
          <h1 class="title">Reviews</h1>
        </div>
      </div>
      <div class="level-right">
        <div class="level-item">
          <div class="field has-addons">
            <div class="control">
              <input
                class="input"
                type="text"
                placeholder="Search reviews..."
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

    <!-- Filters -->
    <div class="box">
      <div class="columns">
        <div class="column is-3">
          <div class="field">
            <label class="label">Rating</label>
            <div class="control">
              <div class="select is-fullwidth">
                <select v-model="filters.rating" @change="search">
                  <option value="">All Ratings</option>
                  <option value="5">5 Stars</option>
                  <option value="4">4 Stars</option>
                  <option value="3">3 Stars</option>
                  <option value="2">2 Stars</option>
                  <option value="1">1 Star</option>
                </select>
              </div>
            </div>
          </div>
        </div>
        <div class="column is-3">
          <div class="field">
            <label class="label">Sort By</label>
            <div class="control">
              <div class="select is-fullwidth">
                <select v-model="sortBy" @change="search">
                  <option value="createdAt">Created Date</option>
                  <option value="rating">Rating</option>
                  <option value="productName">Product</option>
                </select>
              </div>
            </div>
          </div>
        </div>
        <div class="column is-3">
          <div class="field">
            <label class="label">Order</label>
            <div class="control">
              <div class="select is-fullwidth">
                <select v-model="sortOrder" @change="search">
                  <option value="desc">Descending</option>
                  <option value="asc">Ascending</option>
                </select>
              </div>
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
      <p class="mt-3">Loading reviews...</p>
    </div>

    <!-- Error -->
    <div class="notification is-danger" v-else-if="error">
      <button class="delete" @click="error = null"></button>
      {{ error }}
    </div>

    <!-- Reviews Table -->
    <div class="card" v-else-if="reviews.length > 0">
      <div class="card-content">
        <div class="table-container">
          <table class="table is-fullwidth is-hoverable">
            <thead>
              <tr>
                <th>Product</th>
                <th>User</th>
                <th>Rating</th>
                <th>Comment</th>
                <th>Created</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="review in reviews" :key="review.id">
                <td>
                  <strong>{{ review.productName }}</strong>
                </td>
                <td>{{ review.userName }}</td>
                <td>
                  <div class="stars">
                    <span v-for="i in 5" :key="i" class="star" :class="{ 'is-filled': i <= review.rating }">
                      ★
                    </span>
                  </div>
                </td>
                <td>
                  <span class="has-text-grey">
                    {{ truncateText(review.comment, 50) }}
                  </span>
                </td>
                <td>{{ formatDate(review.createdAt) }}</td>
                <td>
                  <div class="buttons">
                    <router-link
                      :to="{ name: 'AdminReviewDetail', params: { id: review.id } }"
                      class="button is-small is-info">
                      <span class="icon">
                        <i class="fas fa-eye"></i>
                      </span>
                      <span>View</span>
                    </router-link>
                    <button
                      class="button is-small is-danger"
                      @click="deleteReview(review.id)"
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
      <p><strong>No reviews found.</strong></p>
      <p>Try adjusting your search criteria or filters.</p>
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
import { reviewsService } from '@/admin/services/reviews';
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
const reviews = ref([]);
const loading = ref(false);
const error = ref(null);
const actionLoading = ref(false);
const searchQuery = ref('');

// Filters
const filters = ref({
  rating: ''
});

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
const fetchReviews = async () => {
  loading.value = true;
  error.value = null;

  try {
    const params = {
      search: searchQuery.value,
      rating: filters.value.rating,
      orderBy: sortBy.value,
      descending: sortOrder.value === 'desc',
      page: pagination.value.currentPage,
      pageSize: pagination.value.pageSize
    };

    const response = await reviewsService.getReviews(params);
    reviews.value = response.data;
    pagination.value = {
      currentPage: response.currentPage,
      totalPages: response.totalPages,
      totalItems: response.totalItems,
      pageSize: response.pageSize
    };
  } catch (err) {
    error.value = err.message || 'Failed to load reviews';
  } finally {
    loading.value = false;
  }
};

const search = () => {
  pagination.value.currentPage = 1;
  fetchReviews();
};

const debouncedSearch = debounce(search, 300);

const changePage = (page) => {
  pagination.value.currentPage = page;
  fetchReviews();
};

const deleteReview = async (id) => {
  if (!confirm('Are you sure you want to delete this review?')) {
    return;
  }

  actionLoading.value = true;
  try {
    await reviewsService.deleteReview(id);
    await fetchReviews(); // Refresh data
  } catch (err) {
    error.value = err.message || 'Failed to delete review';
  } finally {
    actionLoading.value = false;
  }
};

// Utility methods
const formatDate = (dateString) => {
  return new Date(dateString).toLocaleDateString();
};

const truncateText = (text, length) => {
  if (!text) return '';
  return text.length > length ? text.substring(0, length) + '...' : text;
};

// Lifecycle
onMounted(() => {
  fetchReviews();
});
</script>

<style scoped>
.review-list {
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
  gap: 2px;
}

.star {
  color: #ddd;
  font-size: 1.2em;
}

.star.is-filled {
  color: #ffd700;
}
</style>
