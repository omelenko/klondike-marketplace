<template>
  <div class="product-selector-modal" :class="{ 'modal-active': isOpen }">
    <div class="modal-backdrop" @click="closeModal"></div>
    <div class="modal-content">
      <div class="modal-header">
        <h3 class="modal-title">
          <i class="fas fa-search"></i>
          Select Product
        </h3>
        <button class="modal-close" @click="closeModal">
          <i class="fas fa-times"></i>
        </button>
      </div>

      <div class="modal-body">
        <!-- Search Input -->
        <div class="search-section">
          <div class="search-input-group">
            <input
              class="search-input"
              type="text"
              placeholder="Search products..."
              v-model="searchQuery"
              @input="searchProducts"
            >
            <i class="fas fa-search search-icon"></i>
          </div>
        </div>

        <!-- Loading State -->
        <div v-if="loading" class="loading-state">
          <i class="fas fa-spinner fa-pulse fa-2x"></i>
          <p>Loading products...</p>
        </div>

        <!-- Products List -->
        <div v-else-if="products.length > 0" class="products-list">
          <div 
            v-for="product in products" 
            :key="product.id"
            class="product-item"
            @click="selectProduct(product)"
          >
            <div class="media">
              <div class="media-left" v-if="product.image">
                <figure class="image is-48x48">
                  <img :src="product.image" :alt="product.name" @error="handleImageError">
                </figure>
              </div>
              <div class="media-left" v-else>
                <div class="placeholder-image">
                  <i class="fas fa-image"></i>
                </div>
              </div>
              <div class="media-content">
                <div class="content">
                  <p>
                    <strong>{{ product.name }}</strong>
                    <br>
                    <small class="has-text-grey">{{ product.categoryName || 'No Category' }}</small>
                    <br>
                    <span class="tag is-primary is-light">{{ formatCurrency(product.priceAmount) }}</span>
                    <span v-if="product.stock !== undefined" class="tag" :class="getStockClass(product.stock)">
                      Stock: {{ product.stock }}
                    </span>
                  </p>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- No Results -->
        <div v-else-if="!loading && searchQuery" class="has-text-centered py-4">
          <span class="icon is-large has-text-grey-light">
            <i class="fas fa-search fa-2x"></i>
          </span>
          <p class="has-text-grey">No products found for "{{ searchQuery }}"</p>
        </div>

        <!-- Initial State -->
        <div v-else class="empty-state">
          <i class="fas fa-box fa-2x"></i>
          <p>Start typing to search for products</p>
        </div>
      </div>

      <div class="modal-footer">
        <button class="btn btn-secondary" @click="closeModal">Cancel</button>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, watch } from 'vue';
import { productsService } from '@/admin/services/products';

// Props
const props = defineProps({
  isOpen: {
    type: Boolean,
    default: false
  }
});

// Emits
const emit = defineEmits(['close', 'select']);

// State
const searchQuery = ref('');
const products = ref([]);
const loading = ref(false);
const searchTimeout = ref(null);

// Methods
const closeModal = () => {
  emit('close');
  searchQuery.value = '';
  products.value = [];
};

const selectProduct = (product) => {
  emit('select', product);
  closeModal();
};

const searchProducts = async () => {
  // Clear previous timeout
  if (searchTimeout.value) {
    clearTimeout(searchTimeout.value);
  }

  // Don't search if query is too short
  if (searchQuery.value.length < 2) {
    products.value = [];
    return;
  }

  // Debounce search
  searchTimeout.value = setTimeout(async () => {
    loading.value = true;
    try {
      const response = await productsService.getProducts({
        search: searchQuery.value,
        pageSize: 20
      });
      
      if (response && response.data) {
        products.value = response.data;
      } else {
        products.value = [];
      }
    } catch (error) {
      console.error('Error searching products:', error);
      products.value = [];
    } finally {
      loading.value = false;
    }
  }, 300);
};

const formatCurrency = (amount) => {
  if (!amount && amount !== 0) return '$0.00';
  return new Intl.NumberFormat('en-US', {
    style: 'currency',
    currency: 'USD'
  }).format(amount);
};

const getStockClass = (stock) => {
  if (stock === 0) return 'is-danger';
  if (stock < 10) return 'is-warning';
  return 'is-success';
};

const handleImageError = (event) => {
  event.target.style.display = 'none';
  event.target.parentElement.innerHTML = '<div class="placeholder-image"><i class="fas fa-image"></i></div>';
};

// Load initial products when modal opens
const loadInitialProducts = async () => {
  loading.value = true;
  try {
    const response = await productsService.getProducts({
      pageSize: 20
    });

    if (response && response.data) {
      products.value = response.data;
    } else {
      products.value = [];
    }
  } catch (error) {
    console.error('Error loading initial products:', error);
    products.value = [];
  } finally {
    loading.value = false;
  }
};

// Watch for modal open/close
watch(() => props.isOpen, (newValue) => {
  if (newValue) {
    // Load initial products when modal opens
    loadInitialProducts();
  } else {
    searchQuery.value = '';
    products.value = [];
  }
});
</script>

<style scoped>
/* Modal */
.product-selector-modal {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  z-index: 1000;
  display: flex;
  align-items: center;
  justify-content: center;
  opacity: 0;
  visibility: hidden;
  transition: all 0.3s ease;
}

.modal-active {
  opacity: 1;
  visibility: visible;
}

.modal-backdrop {
  position: absolute;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background-color: rgba(0, 0, 0, 0.5);
}

.modal-content {
  position: relative;
  background: white;
  border-radius: 8px;
  width: 90%;
  max-width: 600px;
  max-height: 80vh;
  display: flex;
  flex-direction: column;
  box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
}

.modal-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 1rem 1.5rem;
  border-bottom: 1px solid #e0e0e0;
}

.modal-title {
  margin: 0;
  font-size: 1.25rem;
  font-weight: 600;
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.modal-close {
  background: none;
  border: none;
  font-size: 1.25rem;
  cursor: pointer;
  color: #666;
  padding: 0.25rem;
}

.modal-close:hover {
  color: #333;
}

.modal-body {
  padding: 1.5rem;
  flex: 1;
  overflow-y: auto;
}

.search-section {
  margin-bottom: 1rem;
}

.search-input-group {
  position: relative;
}

.search-input {
  width: 100%;
  padding: 0.75rem 2.5rem 0.75rem 1rem;
  border: 1px solid #ddd;
  border-radius: 4px;
  font-size: 1rem;
}

.search-input:focus {
  outline: none;
  border-color: #007bff;
  box-shadow: 0 0 0 2px rgba(0, 123, 255, 0.25);
}

.search-icon {
  position: absolute;
  right: 0.75rem;
  top: 50%;
  transform: translateY(-50%);
  color: #666;
}

.loading-state, .empty-state {
  text-align: center;
  padding: 2rem;
  color: #666;
}

.loading-state i, .empty-state i {
  margin-bottom: 1rem;
  color: #999;
}

.products-list {
  max-height: 400px;
  overflow-y: auto;
}

.product-item {
  padding: 1rem;
  border-bottom: 1px solid #e0e0e0;
  cursor: pointer;
  transition: background-color 0.2s;
  display: flex;
  align-items: center;
  gap: 1rem;
}

.product-item:hover {
  background-color: #f5f5f5;
}

.product-item:last-child {
  border-bottom: none;
}

.product-name {
  font-weight: 600;
  margin-bottom: 0.25rem;
}

.product-price {
  color: #28a745;
  font-weight: 600;
}

.product-stock {
  font-size: 0.875rem;
  color: #666;
}

.placeholder-image {
  width: 48px;
  height: 48px;
  background-color: #f5f5f5;
  display: flex;
  align-items: center;
  justify-content: center;
  color: #999;
  border-radius: 4px;
}

.modal-footer {
  padding: 1rem 1.5rem;
  border-top: 1px solid #e0e0e0;
  display: flex;
  justify-content: flex-end;
}

.btn {
  padding: 0.5rem 1rem;
  border: 1px solid #ddd;
  border-radius: 4px;
  background: white;
  cursor: pointer;
  font-size: 0.875rem;
}

.btn-secondary {
  color: #666;
}

.btn-secondary:hover {
  background-color: #f8f9fa;
}

.media-content {
  overflow: hidden;
}

.tag {
  margin-right: 0.25rem;
}
</style>
