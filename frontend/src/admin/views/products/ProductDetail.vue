<template>
  <div class="product-detail">
    <div class="level">
      <div class="level-left">
        <div class="level-item">
          <h1 class="title">Product Details</h1>
        </div>
      </div>
      <div class="level-right">
        <div class="level-item">
          <router-link to="/admin/products" class="button is-light">
            <span class="icon">
              <i class="fas fa-arrow-left"></i>
            </span>
            <span>Back to Products</span>
          </router-link>
        </div>
      </div>
    </div>

    <div v-if="loading" class="has-text-centered py-6">
      <span class="icon is-large">
        <i class="fas fa-spinner fa-pulse fa-2x"></i>
      </span>
      <p class="mt-2">Loading product details...</p>
    </div>
    <div v-else-if="error" class="notification is-danger">
      <button class="delete" @click="error = null"></button>
      {{ error }}
    </div>
    <div v-else-if="!product.id" class="notification is-warning">
      <p>Product not found.</p>
      <router-link to="/admin/products" class="button is-primary mt-4">
        Back to Products
      </router-link>
    </div>
    <div v-else>
      <!-- Product Header -->
      <div class="card mb-4">
        <div class="card-content">
          <div class="columns">
            <div class="column is-8">
              <h2 class="product-title">{{ product.name }}</h2>
              <p class="product-sku">SKU: {{ product.sku || 'N/A' }}</p>
            </div>
            <div class="column is-4 has-text-right">
              <div class="buttons is-right">
                <router-link 
                  :to="`/admin/products/${product.id}/edit`" 
                  class="button is-primary">
                  <span class="icon">
                    <i class="fas fa-edit"></i>
                  </span>
                  <span>Edit</span>
                </router-link>
                <button 
                  class="button is-danger" 
                  @click="confirmDelete">
                  <span class="icon">
                    <i class="fas fa-trash"></i>
                  </span>
                  <span>Delete</span>
                </button>
              </div>
            </div>
          </div>
        </div>
      </div>

      <div class="columns">
        <!-- Product Images -->
        <div class="column is-4">
          <div class="card">
            <div class="card-header">
              <p class="card-header-title">Product Images</p>
            </div>
            <div class="card-content">
              <div v-if="product.images && product.images.length > 0" class="product-images">
                <div class="main-image">
                  <img 
                    :src="mainImage" 
                    :alt="product.name"
                    @error="handleImageError">
                </div>
                <div v-if="product.images.length > 1" class="image-thumbnails">
                  <div 
                    v-for="(image, index) in product.images" 
                    :key="index" 
                    class="thumbnail"
                    :class="{ 'is-active': image.isMain }"
                    @click="setActiveImage(index)">
                    <img 
                      :src="image.url" 
                      :alt="`${product.name} - Image ${index + 1}`"
                      @error="handleImageError">
                  </div>
                </div>
              </div>
              <div v-else class="no-image">
                <span class="icon is-large">
                  <i class="fas fa-image fa-3x"></i>
                </span>
                <p class="mt-2">No images available</p>
              </div>
            </div>
          </div>
        </div>

        <!-- Product Information -->
        <div class="column is-8">
          <div class="card">
            <div class="card-header">
              <p class="card-header-title">Product Information</p>
            </div>
            <div class="card-content">
              <div class="columns">
                <div class="column is-6">
                  <div class="info-group">
                    <h3 class="info-label">Price</h3>
                    <p class="info-value">{{ formatCurrency(product.price) }}</p>
                  </div>
                </div>
                <div class="column is-6">
                  <div class="info-group">
                    <h3 class="info-label">Status</h3>
                    <p class="info-value">
                      <status-badge 
                        :status="product.status" 
                        type="product" />
                    </p>
                  </div>
                </div>
              </div>

              <div class="columns">
                <div class="column is-6">
                  <div class="info-group">
                    <h3 class="info-label">Category</h3>
                    <p class="info-value">{{ product.categoryName || 'N/A' }}</p>
                  </div>
                </div>
                <div class="column is-6">
                  <div class="info-group">
                    <h3 class="info-label">Stock</h3>
                    <p class="info-value">
                      <span 
                        class="tag" 
                        :class="getStockClass(product.stock)">
                        {{ product.stock }}
                      </span>
                    </p>
                  </div>
                </div>
              </div>

              <div class="info-group">
                <h3 class="info-label">Description</h3>
                <div class="content">
                  <p>{{ product.description }}</p>
                </div>
              </div>

              <div v-if="product.tags && product.tags.length > 0" class="info-group">
                <h3 class="info-label">Tags</h3>
                <div class="tags">
                  <span 
                    v-for="(tag, index) in product.tags" 
                    :key="index" 
                    class="tag is-primary">
                    {{ tag }}
                  </span>
                </div>
              </div>
            </div>
          </div>

          <!-- Additional Details -->
          <div class="card mt-4">
            <div class="card-header">
              <p class="card-header-title">Additional Details</p>
            </div>
            <div class="card-content">
              <div class="columns is-multiline">
                <div class="column is-6">
                  <div class="info-group">
                    <h3 class="info-label">Compare at Price</h3>
                    <p class="info-value">
                      {{ product.compareAtPrice ? formatCurrency(product.compareAtPrice) : 'N/A' }}
                    </p>
                  </div>
                </div>
                <div class="column is-6">
                  <div class="info-group">
                    <h3 class="info-label">Cost Price</h3>
                    <p class="info-value">
                      {{ product.costPrice ? formatCurrency(product.costPrice) : 'N/A' }}
                    </p>
                  </div>
                </div>
                <div class="column is-6">
                  <div class="info-group">
                    <h3 class="info-label">Weight</h3>
                    <p class="info-value">
                      {{ product.weight ? `${product.weight} kg` : 'N/A' }}
                    </p>
                  </div>
                </div>
                <div class="column is-6">
                  <div class="info-group">
                    <h3 class="info-label">Featured</h3>
                    <p class="info-value">
                      <span class="icon">
                        <i 
                          class="fas" 
                          :class="product.isFeatured ? 'fa-check has-text-success' : 'fa-times has-text-danger'">
                        </i>
                      </span>
                      {{ product.isFeatured ? 'Yes' : 'No' }}
                    </p>
                  </div>
                </div>
                <div class="column is-6">
                  <div class="info-group">
                    <h3 class="info-label">Created At</h3>
                    <p class="info-value">
                      {{ formatDate(product.createdAt) }}
                    </p>
                  </div>
                </div>
                <div class="column is-6">
                  <div class="info-group">
                    <h3 class="info-label">Last Updated</h3>
                    <p class="info-value">
                      {{ formatDate(product.updatedAt) }}
                    </p>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Delete Confirmation Modal -->
    <confirm-dialog
      :is-open="showDeleteModal"
      title="Delete Product"
      :message="`Are you sure you want to delete '${product.name}'? This action cannot be undone.`"
      confirm-text="Delete"
      cancel-text="Cancel"
      @confirm="deleteProduct"
      @cancel="cancelDelete" />
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { productsService } from '@/admin/services/products';
import StatusBadge from '@/admin/components/common/StatusBadge.vue';
import ConfirmDialog from '@/admin/components/common/ConfirmDialog.vue';

const route = useRoute();
const router = useRouter();

// State
const loading = ref(true);
const error = ref(null);
const product = ref({});
const activeImageIndex = ref(0);
const showDeleteModal = ref(false);

// Computed properties
const productId = computed(() => route.params.id);
const mainImage = computed(() => {
  if (!product.value.images || product.value.images.length === 0) {
    return 'https://via.placeholder.com/500?text=No+Image';
  }
  
  const mainImg = product.value.images.find(img => img.isMain);
  if (mainImg) {
    return mainImg.url;
  }
  
  return product.value.images[activeImageIndex.value].url;
});

// Fetch product data
const fetchProduct = async () => {
  loading.value = true;
  error.value = null;
  
  try {
    const data = await productsService.getProductById(productId.value);
    product.value = data;
    
    // Ensure images is an array
    if (!Array.isArray(product.value.images)) {
      product.value.images = [];
    }
    
    // Handle tags if they come as a string
    if (typeof product.value.tags === 'string') {
      product.value.tags = product.value.tags.split(',').map(tag => tag.trim()).filter(tag => tag);
    }
  } catch (err) {
    console.error('Error fetching product:', err);
    error.value = 'Failed to load product data. Please try again.';
  } finally {
    loading.value = false;
  }
};

// Format currency
const formatCurrency = (value) => {
  if (!value || isNaN(value)) return '₴0.00';

  return new Intl.NumberFormat('uk-UA', {
    style: 'currency',
    currency: 'UAH', // Display as UAH for user, but backend uses HRN
    minimumFractionDigits: 2
  }).format(value);
};

// Format date
const formatDate = (dateString) => {
  if (!dateString) return 'N/A';
  try {
    // Handle backend date format: "2025-06-02 20:35:40.231835+03"
    const date = new Date(dateString);
    return new Intl.DateTimeFormat('uk-UA', {
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
      hour: '2-digit',
      minute: '2-digit',
      second: '2-digit'
    }).format(date);
  } catch (e) {
    console.error('Error formatting date:', e, dateString);
    return dateString;
  }
};

// Get stock class
const getStockClass = (stock) => {
  if (stock <= 0) {
    return 'is-danger';
  } else if (stock <= 5) {
    return 'is-warning';
  } else {
    return 'is-success';
  }
};

// Handle image error
const handleImageError = (event) => {
  event.target.src = 'https://via.placeholder.com/500?text=No+Image';
};

// Set active image
const setActiveImage = (index) => {
  activeImageIndex.value = index;
};

// Confirm delete
const confirmDelete = () => {
  showDeleteModal.value = true;
};

// Delete product
const deleteProduct = async () => {
  try {
    await productsService.deleteProduct(productId.value);
    router.push('/admin/products');
  } catch (err) {
    console.error('Error deleting product:', err);
    error.value = 'Failed to delete product. Please try again.';
  } finally {
    showDeleteModal.value = false;
  }
};

// Cancel delete
const cancelDelete = () => {
  showDeleteModal.value = false;
};

// Lifecycle hooks
onMounted(() => {
  fetchProduct();
});
</script>

<style scoped>
.product-detail {
  padding: 1rem;
}

.title {
  margin-bottom: 1.5rem;
}

.mb-4 {
  margin-bottom: 1.5rem;
}

.mt-2 {
  margin-top: 0.5rem;
}

.mt-4 {
  margin-top: 1.5rem;
}

.py-6 {
  padding-top: 3rem;
  padding-bottom: 3rem;
}

.product-title {
  font-size: 1.5rem;
  font-weight: 600;
  margin-bottom: 0.5rem;
}

.product-sku {
  font-size: 0.9rem;
  color: #7a7a7a;
}

.product-images {
  display: flex;
  flex-direction: column;
}

.main-image {
  width: 100%;
  height: 300px;
  overflow: hidden;
  border-radius: 4px;
  margin-bottom: 1rem;
}

.main-image img {
  width: 100%;
  height: 100%;
  object-fit: contain;
}

.image-thumbnails {
  display: flex;
  flex-wrap: wrap;
  gap: 0.5rem;
}

.thumbnail {
  width: 60px;
  height: 60px;
  border-radius: 4px;
  overflow: hidden;
  cursor: pointer;
  border: 2px solid transparent;
  transition: border-color 0.2s;
}

.thumbnail.is-active {
  border-color: #ff7700;
}

.thumbnail img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.no-image {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  height: 300px;
  background-color: #f5f5f5;
  border-radius: 4px;
  color: #7a7a7a;
}

.info-group {
  margin-bottom: 1.5rem;
}

.info-group:last-child {
  margin-bottom: 0;
}

.info-label {
  font-size: 0.9rem;
  font-weight: 600;
  color: #7a7a7a;
  margin-bottom: 0.25rem;
}

.info-value {
  font-size: 1rem;
}

.button.is-primary {
  background-color: #ff7700;
}

.button.is-primary:hover {
  background-color: #e66a00;
}

.tag.is-primary {
  background-color: #ff7700;
}
</style>
