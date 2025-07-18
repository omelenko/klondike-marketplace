<template>
  <div class="admin-page-content">
    <!-- Page Header -->
    <div class="admin-page-header">
      <div class="admin-page-title">
        <h1 class="admin-page-heading" style="color: white;">
          <i class="fas fa-star" style="color: white;"></i>
          Edit Rating
        </h1>
        <nav class="admin-breadcrumb">
          <router-link to="/admin" class="admin-breadcrumb-item" style="color: white;">Dashboard</router-link>
          <span class="admin-breadcrumb-separator" style="color: white;">/</span>
          <router-link to="/admin/ratings" class="admin-breadcrumb-item" style="color: white;">Ratings</router-link>
          <span class="admin-breadcrumb-separator" style="color: white;">/</span>
          <span class="admin-breadcrumb-item admin-breadcrumb-current" style="color: white;">
            {{ rating?.id ? `Rating #${rating.id.substring(0, 8)}...` : 'Edit Rating' }}
          </span>
        </nav>
      </div>
      <div class="admin-page-actions">
        <router-link 
          :to="{ name: 'AdminRatings' }" 
          class="admin-btn admin-btn-secondary admin-btn-sm">
          <i class="fas fa-arrow-left"></i>
          Back to Ratings
        </router-link>
        <button
          class="admin-btn admin-btn-secondary admin-btn-sm"
          @click="fetchRating"
          :disabled="loading">
          <i class="fas fa-sync-alt" :class="{ 'fa-spin': loading }"></i>
          Refresh
        </button>
      </div>
    </div>

    <!-- Loading State -->
    <div class="admin-loading-container" v-if="loading && !rating">
      <div class="admin-loading-spinner">
        <i class="fas fa-spinner fa-spin"></i>
      </div>
      <p class="admin-loading-text">Loading rating details...</p>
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

    <!-- Rating Edit Form -->
    <div v-else-if="rating" class="admin-content-grid">
      <!-- Main Content -->
      <div class="admin-main-content">
        <!-- Rating Information Card -->
        <div class="admin-card">
          <div class="admin-card-header">
            <h3 class="admin-card-title">
              <i class="fas fa-info-circle"></i>
              Rating Information
            </h3>
          </div>
          <div class="admin-card-content">
            <div class="admin-info-grid">
              <div class="admin-info-item">
                <label class="admin-info-label">Product</label>
                <div class="admin-info-value">
                  <div class="admin-link-group">
                    <router-link
                      v-if="rating.productId"
                      :to="{ name: 'AdminProductDetail', params: { id: rating.productId } }"
                      class="admin-link admin-link--primary">
                      <i class="fas fa-box"></i>
                      {{ rating.productName || 'Unknown Product' }}
                    </router-link>
                    <span v-else class="admin-text-muted">{{ rating.productName || 'Unknown Product' }}</span>
                  </div>
                </div>
              </div>

              <div class="admin-info-item">
                <label class="admin-info-label">User</label>
                <div class="admin-info-value">
                  <div class="admin-link-group">
                    <router-link
                      v-if="rating.userId"
                      :to="{ name: 'AdminUserDetail', params: { id: rating.userId } }"
                      class="admin-link admin-link--primary">
                      <i class="fas fa-user"></i>
                      {{ rating.userName || 'Unknown User' }}
                    </router-link>
                    <span v-else class="admin-text-muted">{{ rating.userName || 'Unknown User' }}</span>
                  </div>
                </div>
              </div>

              <div class="admin-info-item">
                <label class="admin-info-label">Rating ID</label>
                <div class="admin-info-value">
                  <code class="admin-code">{{ rating.id }}</code>
                </div>
              </div>

              <div class="admin-info-item">
                <label class="admin-info-label">Created At</label>
                <div class="admin-info-value">
                  <span class="admin-date">{{ formatDateTime(rating.createdAt) }}</span>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- Edit Form Card -->
        <div class="admin-card">
          <div class="admin-card-header">
            <h3 class="admin-card-title">
              <i class="fas fa-edit"></i>
              Edit Rating Values
            </h3>
          </div>
          <div class="admin-card-content">
            <form @submit.prevent="updateRating" class="admin-form">
              <div class="admin-form-grid">
                <div class="admin-form-group">
                  <label class="admin-form-label" for="service">
                    Service Quality
                    <span class="admin-form-required">*</span>
                  </label>
                  <div class="admin-rating-input">
                    <select 
                      id="service"
                      v-model="form.service" 
                      class="admin-form-control"
                      required>
                      <option value="">Select rating</option>
                      <option v-for="i in 5" :key="i" :value="i">{{ i }} Star{{ i > 1 ? 's' : '' }}</option>
                    </select>
                    <div class="admin-rating-preview">
                      <span v-for="i in 5" :key="i" class="admin-star" :class="{ 'admin-star--filled': i <= form.service }">
                        ★
                      </span>
                    </div>
                  </div>
                </div>

                <div class="admin-form-group">
                  <label class="admin-form-label" for="deliveryTime">
                    Delivery Time
                    <span class="admin-form-required">*</span>
                  </label>
                  <div class="admin-rating-input">
                    <select 
                      id="deliveryTime"
                      v-model="form.deliveryTime" 
                      class="admin-form-control"
                      required>
                      <option value="">Select rating</option>
                      <option v-for="i in 5" :key="i" :value="i">{{ i }} Star{{ i > 1 ? 's' : '' }}</option>
                    </select>
                    <div class="admin-rating-preview">
                      <span v-for="i in 5" :key="i" class="admin-star" :class="{ 'admin-star--filled': i <= form.deliveryTime }">
                        ★
                      </span>
                    </div>
                  </div>
                </div>

                <div class="admin-form-group">
                  <label class="admin-form-label" for="accuracy">
                    Product Accuracy
                    <span class="admin-form-required">*</span>
                  </label>
                  <div class="admin-rating-input">
                    <select 
                      id="accuracy"
                      v-model="form.accuracy" 
                      class="admin-form-control"
                      required>
                      <option value="">Select rating</option>
                      <option v-for="i in 5" :key="i" :value="i">{{ i }} Star{{ i > 1 ? 's' : '' }}</option>
                    </select>
                    <div class="admin-rating-preview">
                      <span v-for="i in 5" :key="i" class="admin-star" :class="{ 'admin-star--filled': i <= form.accuracy }">
                        ★
                      </span>
                    </div>
                  </div>
                </div>
              </div>

              <!-- Average Display -->
              <div class="admin-rating-summary" v-if="form.service && form.deliveryTime && form.accuracy">
                <div class="admin-calculation">
                  <span class="admin-calculation-label">Average Rating: </span>
                  <span class="admin-calculation-formula">
                    ({{ form.service }} + {{ form.deliveryTime }} + {{ form.accuracy }}) ÷ 3 = 
                    {{ ((form.service + form.deliveryTime + form.accuracy) / 3).toFixed(1) }}
                  </span>
                </div>
              </div>

              <div class="admin-form-actions">
                <button 
                  type="submit" 
                  class="admin-btn admin-btn-primary"
                  :disabled="saving || !isFormValid"
                  :class="{ 'admin-btn--loading': saving }">
                  <i class="fas fa-save"></i>
                  {{ saving ? 'Saving...' : 'Save Changes' }}
                </button>
                <router-link 
                  :to="{ name: 'AdminRatings' }" 
                  class="admin-btn admin-btn-secondary">
                  <i class="fas fa-times"></i>
                  Cancel
                </router-link>
              </div>
            </form>
          </div>
        </div>
      </div>

      <!-- Sidebar -->
      <div class="admin-sidebar">
        <!-- Current Rating Card -->
        <div class="admin-card">
          <div class="admin-card-header">
            <h3 class="admin-card-title">
              <i class="fas fa-star"></i>
              Current Rating
            </h3>
          </div>
          <div class="admin-card-content">
            <div class="admin-rating-display-list">
              <div class="admin-rating-display-item">
                <span class="admin-rating-display-label">Service:</span>
                <div class="admin-rating-display-value">
                  <div class="admin-stars">
                    <span v-for="i in 5" :key="i" class="admin-star" :class="{ 'admin-star--filled': i <= rating.service }">
                      ★
                    </span>
                  </div>
                  <span class="admin-rating-number">{{ rating.service }}/5</span>
                </div>
              </div>

              <div class="admin-rating-display-item">
                <span class="admin-rating-display-label">Delivery:</span>
                <div class="admin-rating-display-value">
                  <div class="admin-stars">
                    <span v-for="i in 5" :key="i" class="admin-star" :class="{ 'admin-star--filled': i <= rating.deliveryTime }">
                      ★
                    </span>
                  </div>
                  <span class="admin-rating-number">{{ rating.deliveryTime }}/5</span>
                </div>
              </div>

              <div class="admin-rating-display-item">
                <span class="admin-rating-display-label">Accuracy:</span>
                <div class="admin-rating-display-value">
                  <div class="admin-stars">
                    <span v-for="i in 5" :key="i" class="admin-star" :class="{ 'admin-star--filled': i <= rating.accuracy }">
                      ★
                    </span>
                  </div>
                  <span class="admin-rating-number">{{ rating.accuracy }}/5</span>
                </div>
              </div>

              <div class="admin-rating-display-item admin-rating-display-item--total">
                <span class="admin-rating-display-label">Average:</span>
                <div class="admin-rating-display-value">
                  <div class="admin-stars">
                    <span v-for="i in 5" :key="i" class="admin-star" :class="{ 'admin-star--filled': i <= Math.round(averageRating) }">
                      ★
                    </span>
                  </div>
                  <span class="admin-rating-number">{{ averageRating.toFixed(1) }}/5</span>
                </div>
              </div>
            </div>
          </div>
        </div>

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
              <router-link
                v-if="rating.productId"
                :to="{ name: 'AdminProductDetail', params: { id: rating.productId } }"
                class="admin-btn admin-btn-secondary admin-btn-block">
                <i class="fas fa-box"></i>
                View Product
              </router-link>
              <router-link
                v-if="rating.userId"
                :to="{ name: 'AdminUserDetail', params: { id: rating.userId } }"
                class="admin-btn admin-btn-secondary admin-btn-block">
                <i class="fas fa-user"></i>
                View User
              </router-link>
              <button
                class="admin-btn admin-btn-danger admin-btn-block"
                @click="showDeleteModal = true">
                <i class="fas fa-trash"></i>
                Delete Rating
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Delete Modal -->
    <div class="modal" :class="{ 'is-active': showDeleteModal }">
      <div class="modal-background" @click="showDeleteModal = false"></div>
      <div class="modal-card">
        <header class="modal-card-head">
          <p class="modal-card-title">Delete Rating</p>
          <button class="delete" @click="showDeleteModal = false"></button>
        </header>
        <section class="modal-card-body">
          <p>Are you sure you want to delete this rating? This action cannot be undone.</p>
        </section>
        <footer class="modal-card-foot">
          <button
            class="button is-danger"
            @click="deleteRating"
            :class="{ 'is-loading': deleting }">
            Delete Rating
          </button>
          <button class="button" @click="showDeleteModal = false">Cancel</button>
        </footer>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, computed, watch } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import ratingsService from '@/admin/services/ratings';

const route = useRoute();
const router = useRouter();

// Reactive data
const loading = ref(false);
const saving = ref(false);
const deleting = ref(false);
const error = ref(null);
const rating = ref(null);
const showDeleteModal = ref(false);

const form = ref({
  service: '',
  deliveryTime: '',
  accuracy: ''
});

// Computed properties
const ratingId = computed(() => route.params.id);

const averageRating = computed(() => {
  if (!rating.value) return 0;
  return (rating.value.service + rating.value.deliveryTime + rating.value.accuracy) / 3;
});

const isFormValid = computed(() => {
  return form.value.service && form.value.deliveryTime && form.value.accuracy;
});

// Methods
const fetchRating = async () => {
  const id = ratingId.value;

  // Перевіряємо валідність ID
  if (!id || id === 'undefined') {
    error.value = 'Invalid rating ID';
    loading.value = false;
    return;
  }

  loading.value = true;
  error.value = null;

  try {
    const response = await ratingsService.getRatingById(id);
    rating.value = response;

    // Заповнюємо форму поточними значеннями
    form.value = {
      service: response.service || '',
      deliveryTime: response.deliveryTime || '',
      accuracy: response.accuracy || ''
    };
  } catch (err) {
    console.error('Error fetching rating:', err);
    if (err.message === 'canceled') {
      return;
    }
    error.value = err.message || 'Failed to load rating';
  } finally {
    loading.value = false;
  }
};

const updateRating = async () => {
  if (!isFormValid.value) return;

  saving.value = true;

  try {
    await ratingsService.updateRating(ratingId.value, {
      service: parseInt(form.value.service),
      deliveryTime: parseInt(form.value.deliveryTime),
      accuracy: parseInt(form.value.accuracy)
    });

    alert('Rating updated successfully');
    router.push({ name: 'AdminRatings' });
  } catch (err) {
    console.error('Error updating rating:', err);
    alert(err.message || 'Failed to update rating');
  } finally {
    saving.value = false;
  }
};

const deleteRating = async () => {
  deleting.value = true;

  try {
    await ratingsService.deleteRating(ratingId.value);
    alert('Rating deleted successfully');
    router.push({ name: 'AdminRatings' });
  } catch (err) {
    console.error('Error deleting rating:', err);
    alert(err.message || 'Failed to delete rating');
  } finally {
    deleting.value = false;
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
    fetchRating();
  }
}, { immediate: true });

// Lifecycle
onMounted(() => {
  if (route.params.id) {
    fetchRating();
  }
});
</script>

<style scoped>
/* Rating Edit specific styles */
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

.admin-form-grid {
  display: grid;
  grid-template-columns: 1fr;
  gap: 1.5rem;
}

.admin-rating-input {
  display: flex;
  align-items: center;
  gap: 1rem;
}

.admin-rating-input .admin-form-control {
  flex: 0 0 200px;
}

.admin-rating-preview {
  display: flex;
  gap: 0.25rem;
}

.admin-rating-summary {
  margin-top: 1.5rem;
  padding: 1rem;
  background: var(--admin-bg-secondary);
  border-radius: 6px;
  border: 1px solid var(--admin-border-color);
  text-align: center;
}

.admin-calculation {
  font-size: 1.1rem;
}

.admin-calculation-label {
  color: var(--admin-text-secondary);
  font-weight: 500;
}

.admin-calculation-formula {
  color: var(--admin-text-primary);
  font-weight: 600;
  font-family: 'Courier New', monospace;
}

.admin-rating-display-list {
  display: flex;
  flex-direction: column;
  gap: 1rem;
}

.admin-rating-display-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 0.75rem;
  background: var(--admin-bg-secondary);
  border-radius: 6px;
  border: 1px solid var(--admin-border-color);
}

.admin-rating-display-item--total {
  background: var(--admin-primary-light);
  border-color: var(--admin-primary);
  font-weight: 600;
}

.admin-rating-display-label {
  font-weight: 500;
  color: var(--admin-text-primary);
  min-width: 80px;
}

.admin-rating-display-value {
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.admin-rating-number {
  font-weight: 600;
  color: var(--admin-text-primary);
  min-width: 40px;
  text-align: right;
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

  .admin-rating-input {
    flex-direction: column;
    align-items: flex-start;
    gap: 0.5rem;
  }

  .admin-rating-input .admin-form-control {
    flex: 1 1 auto;
    width: 100%;
  }

  .admin-rating-display-item {
    flex-direction: column;
    align-items: flex-start;
    gap: 0.5rem;
  }

  .admin-rating-display-value {
    width: 100%;
    justify-content: space-between;
  }
}
</style>

<style scoped>
/* Import admin styles */
@import '@/assets/css/admin/admin.css';
</style>
