<template>
  <div class="admin-page-content">
    <!-- Page Header -->
    <div class="admin-page-header">
      <div class="admin-page-title">
        <h1 class="admin-page-heading" style="color: white;">
          <i class="fas fa-comment-dots" style="color: white;"></i>
          Review Details
        </h1>
        <nav class="admin-breadcrumb">
          <router-link to="/admin" class="admin-breadcrumb-item" style="color: white;">Dashboard</router-link>
          <span class="admin-breadcrumb-separator" style="color: white;">/</span>
          <router-link to="/admin/reviews" class="admin-breadcrumb-item" style="color: white;">Reviews</router-link>
          <span class="admin-breadcrumb-separator" style="color: white;">/</span>
          <span class="admin-breadcrumb-item admin-breadcrumb-current" style="color: white;">
            {{ review.id ? `Review #${review.id.substring(0, 8)}...` : 'Review Details' }}
          </span>
        </nav>
      </div>
      <div class="admin-page-actions">
        <button
          v-if="review.productSlug"
          class="admin-btn admin-btn-secondary admin-btn-sm"
          @click="viewProduct"
          :disabled="actionLoading">
          <i class="fas fa-external-link-alt"></i>
          View Product
        </button>
        <button
          class="admin-btn admin-btn-secondary admin-btn-sm"
          @click="fetchReview"
          :disabled="loading">
          <i class="fas fa-sync-alt" :class="{ 'fa-spin': loading }"></i>
          Refresh
        </button>
      </div>
    </div>

    <!-- Loading State -->
    <div class="admin-loading-container" v-if="loading && !review.id">
      <div class="admin-loading-spinner">
        <i class="fas fa-spinner fa-spin"></i>
      </div>
      <p class="admin-loading-text">Loading review details...</p>
    </div>

    <!-- Error State -->
    <div class="admin-alert admin-alert--danger" v-else-if="error">
      <div class="admin-alert-content">
        <i class="fas fa-exclamation-circle"></i>
        <span>{{ error }}</span>
      </div>
      <button class="admin-alert-close" @click="error = null">
        <i class="fas fa-times"></i>
      </button>
    </div>

    <!-- Review Details -->
    <div v-else-if="review.id" class="admin-content-grid">
      <!-- Main Content -->
      <div class="admin-main-content">
        <!-- Review Information Card -->
        <div class="admin-card">
          <div class="admin-card-header">
            <h3 class="admin-card-title">
              <i class="fas fa-comment-dots"></i>
              Review Information
            </h3>
          </div>
          <div class="admin-card-content">
            <div class="admin-info-grid">
              <div class="admin-info-item">
                <label class="admin-info-label">Product</label>
                <div class="admin-info-value">
                  <div class="admin-link-group">
                    <router-link
                      :to="{ name: 'AdminProductDetail', params: { id: review.productId } }"
                      class="admin-link admin-link--primary">
                      <i class="fas fa-box"></i>
                      {{ review.productName }}
                    </router-link>
                    <div v-if="review.productSlug" class="admin-meta-text">
                      Slug: {{ review.productSlug }}
                    </div>
                  </div>
                </div>
              </div>

              <div class="admin-info-item">
                <label class="admin-info-label">User</label>
                <div class="admin-info-value">
                  <div class="admin-link-group">
                    <router-link
                      :to="{ name: 'AdminUserDetail', params: { id: review.userId } }"
                      class="admin-link admin-link--primary">
                      <i class="fas fa-user"></i>
                      {{ review.userName }}
                    </router-link>
                    <div v-if="review.userEmail" class="admin-meta-text">
                      {{ review.userEmail }}
                    </div>
                  </div>
                </div>
              </div>

              <div class="admin-info-item">
                <label class="admin-info-label">Overall Rating</label>
                <div class="admin-info-value">
                  <div class="admin-rating-display">
                    <div class="admin-stars">
                      <span v-for="i in 5" :key="i" class="admin-star" :class="{ 'admin-star--filled': i <= Math.round(review.averageRating || 0) }">
                        ★
                      </span>
                    </div>
                    <span class="admin-rating-text">
                      {{ review.averageRating ? review.averageRating.toFixed(1) : '0.0' }}/5
                    </span>
                  </div>
                </div>
              </div>

              <div class="admin-info-item">
                <label class="admin-info-label">Review ID</label>
                <div class="admin-info-value">
                  <code class="admin-code">{{ review.id }}</code>
                </div>
              </div>

              <div class="admin-info-item">
                <label class="admin-info-label">Created At</label>
                <div class="admin-info-value">
                  <span class="admin-date">{{ formatDateTime(review.createdAt) }}</span>
                </div>
              </div>

              <div class="admin-info-item" v-if="review.updatedAt && review.updatedAt !== review.createdAt">
                <label class="admin-info-label">Updated At</label>
                <div class="admin-info-value">
                  <span class="admin-date">{{ formatDateTime(review.updatedAt) }}</span>
                </div>
              </div>

              <div class="admin-info-item" v-if="review.parentId">
                <label class="admin-info-label">Parent Review</label>
                <div class="admin-info-value">
                  <router-link
                    :to="{ name: 'AdminReviewDetail', params: { id: review.parentId } }"
                    class="admin-link admin-link--secondary">
                    <i class="fas fa-reply"></i>
                    View Parent Review
                  </router-link>
                </div>
              </div>
            </div>
            
            <div class="admin-info-item admin-info-item--full" v-if="review.comment">
              <label class="admin-info-label">Comment</label>
              <div class="admin-info-value">
                <div class="admin-comment-box">
                  {{ review.comment }}
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- Detailed Rating Breakdown -->
        <div class="admin-card" v-if="review.serviceRating || review.deliveryTimeRating || review.accuracyRating">
          <div class="admin-card-header">
            <h3 class="admin-card-title">
              <i class="fas fa-star"></i>
              Detailed Rating Breakdown
            </h3>
          </div>
          <div class="admin-card-content">
            <div class="admin-rating-grid">
              <div class="admin-rating-item">
                <label class="admin-rating-label">Service Quality</label>
                <div class="admin-rating-display">
                  <div class="admin-stars">
                    <span v-for="i in 5" :key="i" class="admin-star" :class="{ 'admin-star--filled': i <= (review.serviceRating || 0) }">
                      ★
                    </span>
                  </div>
                  <div class="admin-rating-value">{{ review.serviceRating || 'N/A' }}/5</div>
                </div>
              </div>

              <div class="admin-rating-item">
                <label class="admin-rating-label">Delivery Time</label>
                <div class="admin-rating-display">
                  <div class="admin-stars">
                    <span v-for="i in 5" :key="i" class="admin-star" :class="{ 'admin-star--filled': i <= (review.deliveryTimeRating || 0) }">
                      ★
                    </span>
                  </div>
                  <div class="admin-rating-value">{{ review.deliveryTimeRating || 'N/A' }}/5</div>
                </div>
              </div>

              <div class="admin-rating-item">
                <label class="admin-rating-label">Product Accuracy</label>
                <div class="admin-rating-display">
                  <div class="admin-stars">
                    <span v-for="i in 5" :key="i" class="admin-star" :class="{ 'admin-star--filled': i <= (review.accuracyRating || 0) }">
                      ★
                    </span>
                  </div>
                  <div class="admin-rating-value">{{ review.accuracyRating || 'N/A' }}/5</div>
                </div>
              </div>
            </div>

            <!-- Average calculation display -->
            <div class="admin-rating-summary">
              <div class="admin-calculation">
                <span class="admin-calculation-label">Average: </span>
                <span class="admin-calculation-formula">
                  ({{ review.serviceRating || 0 }} + {{ review.deliveryTimeRating || 0 }} + {{ review.accuracyRating || 0 }}) ÷ 3 =
                  {{ review.averageRating ? review.averageRating.toFixed(1) : '0.0' }}
                </span>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Sidebar -->
      <div class="admin-sidebar">
        <!-- Actions Card -->
        <div class="admin-card">
          <div class="admin-card-header">
            <h3 class="admin-card-title">
              <i class="fas fa-cogs"></i>
              Actions
            </h3>
          </div>
          <div class="admin-card-content">
            <div class="admin-action-list">
              <button
                v-if="review.productSlug"
                class="admin-btn admin-btn-secondary admin-btn-block"
                @click="viewProduct"
                :disabled="actionLoading">
                <i class="fas fa-external-link-alt"></i>
                View Product Page
              </button>
              <router-link
                v-if="review.productId"
                :to="{ name: 'AdminProductDetail', params: { id: review.productId } }"
                class="admin-btn admin-btn-primary admin-btn-block">
                <i class="fas fa-box"></i>
                Product Admin
              </router-link>
              <router-link
                v-if="review.userId"
                :to="{ name: 'AdminUserDetail', params: { id: review.userId } }"
                class="admin-btn admin-btn-secondary admin-btn-block">
                <i class="fas fa-user"></i>
                User Profile
              </router-link>
              <button
                class="admin-btn admin-btn-primary admin-btn-block"
                @click="showEditModal = true"
                :disabled="actionLoading">
                <i class="fas fa-edit"></i>
                Edit Comment
              </button>
              <button
                class="admin-btn admin-btn-danger admin-btn-block"
                @click="showDeleteModal = true"
                :disabled="actionLoading">
                <i class="fas fa-trash"></i>
                Delete Review
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Edit Comment Modal -->
    <div class="modal" :class="{ 'is-active': showEditModal }">
      <div class="modal-background" @click="closeEditModal"></div>
      <div class="modal-card">
        <header class="modal-card-head">
          <p class="modal-card-title">Edit Review Comment</p>
          <button class="delete" @click="closeEditModal"></button>
        </header>
        <section class="modal-card-body">
          <div class="field">
            <label class="label">Comment</label>
            <div class="control">
              <textarea
                class="textarea"
                v-model="editedComment"
                placeholder="Enter review comment..."
                rows="4"
                maxlength="1000">
              </textarea>
            </div>
            <p class="help">{{ editedComment.length }}/1000 characters</p>
          </div>
        </section>
        <footer class="modal-card-foot">
          <button
            class="button is-primary"
            @click="updateReview"
            :class="{ 'is-loading': actionLoading }"
            :disabled="!editedComment.trim() || editedComment.length > 1000">
            Save Changes
          </button>
          <button class="button" @click="closeEditModal">Cancel</button>
        </footer>
      </div>
    </div>

    <!-- Delete Modal -->
    <div class="modal" :class="{ 'is-active': showDeleteModal }">
      <div class="modal-background" @click="showDeleteModal = false"></div>
      <div class="modal-card">
        <header class="modal-card-head">
          <p class="modal-card-title">Delete Review</p>
          <button class="delete" @click="showDeleteModal = false"></button>
        </header>
        <section class="modal-card-body">
          <p>Are you sure you want to delete this review? This action cannot be undone.</p>
        </section>
        <footer class="modal-card-foot">
          <button
            class="button is-danger"
            @click="deleteReview"
            :class="{ 'is-loading': actionLoading }">
            Delete Review
          </button>
          <button class="button" @click="showDeleteModal = false">Cancel</button>
        </footer>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, watch } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import reviewsService from '@/admin/services/reviews';

const route = useRoute();
const router = useRouter();

// Reactive data
const review = ref({});
const loading = ref(false);
const error = ref(null);
const actionLoading = ref(false);
const showDeleteModal = ref(false);
const showEditModal = ref(false);
const editedComment = ref('');

// Methods
const fetchReview = async () => {
  const reviewId = route.params.id;

  // Перевіряємо валідність ID
  if (!reviewId || reviewId === 'undefined') {
    error.value = 'Invalid review ID';
    loading.value = false;
    return;
  }

  loading.value = true;
  error.value = null;

  try {
    const response = await reviewsService.getReviewById(reviewId);
    review.value = response || {};
  } catch (err) {
    console.error('Error fetching review:', err);
    if (err.message === 'canceled') {
      // Ігноруємо скасовані запити
      return;
    }
    error.value = err.message || 'Failed to load review details';
  } finally {
    loading.value = false;
  }
};

const viewProduct = () => {
  if (review.value.productSlug) {
    window.open(`/products/${review.value.productSlug}`, '_blank');
  }
};

const closeEditModal = () => {
  showEditModal.value = false;
  editedComment.value = '';
};

const updateReview = async () => {
  if (!editedComment.value.trim()) return;

  actionLoading.value = true;
  try {
    await reviewsService.updateReview(review.value.id, {
      comment: editedComment.value.trim()
    });

    review.value.comment = editedComment.value.trim();
    closeEditModal();
    alert('Review updated successfully');
  } catch (err) {
    console.error('Error updating review:', err);
    alert('Failed to update review');
  } finally {
    actionLoading.value = false;
  }
};

const deleteReview = async () => {
  actionLoading.value = true;
  try {
    await reviewsService.deleteReview(review.value.id);
    alert('Review deleted successfully');
    router.push({ name: 'AdminReviews' });
  } catch (err) {
    console.error('Error deleting review:', err);
    alert('Failed to delete review');
  } finally {
    actionLoading.value = false;
    showDeleteModal.value = false;
  }
};

const formatDateTime = (dateString) => {
  if (!dateString) return 'N/A';
  return new Date(dateString).toLocaleString();
};

// Watch for route changes
watch(() => route.params.id, () => {
  if (route.params.id) {
    fetchReview();
  }
}, { immediate: true });

// Lifecycle
onMounted(() => {
  if (route.params.id) {
    fetchReview();
  }
});

// Watch for edit modal
watch(showEditModal, (newValue) => {
  if (newValue) {
    editedComment.value = review.value.comment || '';
  }
});
</script>

<style scoped>
/* Additional styles for review detail */
.admin-content-grid {
  display: grid;
  grid-template-columns: 1fr 300px;
  gap: 1.5rem;
  align-items: start;
}

.admin-main-content {
  display: flex;
  flex-direction: column;
  gap: 1.5rem;
}

.admin-info-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 1rem;
}

.admin-info-item--full {
  grid-column: 1 / -1;
}

.admin-comment-box {
  background: var(--admin-bg-secondary);
  border: 1px solid var(--admin-border-color);
  border-radius: 6px;
  padding: 1rem;
  font-size: 0.95rem;
  line-height: 1.5;
  white-space: pre-wrap;
  word-break: break-word;
}

.admin-rating-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 1.5rem;
}

.admin-rating-item {
  text-align: center;
  padding: 1rem;
  background: var(--admin-bg-secondary);
  border-radius: 8px;
  border: 1px solid var(--admin-border-color);
}

.admin-rating-label {
  display: block;
  font-weight: 600;
  color: var(--admin-text-primary);
  margin-bottom: 0.5rem;
  font-size: 0.9rem;
}

.admin-rating-display {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 0.5rem;
}

.admin-rating-value {
  font-weight: 600;
  color: var(--admin-text-primary);
  font-size: 1.1rem;
}

.admin-rating-summary {
  margin-top: 1.5rem;
  padding-top: 1.5rem;
  border-top: 1px solid var(--admin-border-color);
  text-align: center;
}

.admin-calculation {
  background: var(--admin-bg-secondary);
  padding: 1rem;
  border-radius: 6px;
  border: 1px solid var(--admin-border-color);
}

.admin-calculation-label {
  color: var(--admin-text-secondary);
  font-size: 0.9rem;
}

.admin-calculation-formula {
  font-weight: 600;
  color: var(--admin-text-primary);
  font-family: 'Courier New', monospace;
}

.admin-action-list {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

@media (max-width: 768px) {
  .admin-content-grid {
    grid-template-columns: 1fr;
    gap: 1rem;
  }

  .admin-info-grid {
    grid-template-columns: 1fr;
  }

  .admin-rating-grid {
    grid-template-columns: 1fr;
  }
}
</style>

<style scoped>
/* Import admin styles */
@import '@/assets/css/admin/admin.css';
</style>
