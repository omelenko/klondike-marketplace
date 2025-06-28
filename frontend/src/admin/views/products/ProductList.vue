<template>
  <div class="product-list">
    <div class="level">
      <div class="level-left">
        <div class="level-item">
          <h1 class="title">Products</h1>
        </div>
      </div>
      <div class="level-right">
        <div class="level-item">
          <router-link to="/admin/products/create" class="button is-primary">
            <span class="icon">
              <i class="fas fa-plus"></i>
            </span>
            <span>Add Product</span>
          </router-link>
        </div>
      </div>
    </div>

    <!-- Filters -->
    <div class="card mb-4">
      <div class="card-content">
        <div class="columns is-multiline">
          <div class="column is-3">
            <div class="field">
              <label class="label">Search</label>
              <div class="control has-icons-left">
                <input
                  class="input"
                  type="text"
                  placeholder="Search by name, SKU, description..."
                  v-model="filters.search"
                  @input="debouncedSearch">
                <span class="icon is-small is-left">
                  <i class="fas fa-search"></i>
                </span>
              </div>
            </div>
          </div>
          <div class="column is-3">
            <div class="field">
              <label class="label">Category</label>
              <div class="control">
                <div class="select is-fullwidth">
                  <select v-model="filters.categoryId" @change="fetchProducts(1)">
                    <option value="">All Categories</option>
                    <option
                      v-for="category in categories"
                      v-if="category && category.id"
                      :key="category.id"
                      :value="category.id">
                      {{ category.name || 'Unknown Category' }}
                    </option>
                  </select>
                </div>
              </div>
            </div>
          </div>
          <div class="column is-3">
            <div class="field">
              <label class="label">Status</label>
              <div class="control">
                <div class="select is-fullwidth">
                  <select v-model="filters.status" @change="fetchProducts(1)">
                    <option value="">All Statuses</option>
                    <option value="Pending">Pending</option>
                    <option value="Approved">Approved</option>
                    <option value="Rejected">Rejected</option>
                  </select>
                </div>
              </div>
            </div>
          </div>
          <div class="column is-3">
            <div class="field">
              <label class="label">Stock</label>
              <div class="control">
                <div class="select is-fullwidth">
                  <select v-model="filters.stock" @change="fetchProducts(1)">
                    <option value="">All</option>
                    <option value="in_stock">In Stock</option>
                    <option value="low_stock">Low Stock</option>
                    <option value="out_of_stock">Out of Stock</option>
                  </select>
                </div>
              </div>
            </div>
          </div>
          <div class="column is-12">
            <div class="field is-grouped is-grouped-right">
              <div class="control">
                <button 
                  class="button is-light" 
                  @click="resetFilters">
                  Reset
                </button>
              </div>
              <div class="control">
                <button 
                  class="button is-primary" 
                  @click="fetchProducts"
                  :class="{ 'is-loading': loading }">
                  Apply Filters
                </button>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Products Table -->
    <div class="card">
      <div class="card-content">
        <!-- Loading State -->
        <div v-if="loading && (!products || !products.length)" class="has-text-centered py-6">
          <span class="icon is-large">
            <i class="fas fa-spinner fa-pulse fa-2x"></i>
          </span>
          <p class="mt-2">Loading products...</p>
        </div>

        <!-- Empty State -->
        <div v-else-if="!loading && products && products.length === 0" class="has-text-centered py-6">
          <span class="icon is-large">
            <i class="fas fa-box fa-2x"></i>
          </span>
          <p class="mt-2">No products found</p>
          <p class="mt-2">Try adjusting your filters or add a new product</p>
          <div class="mt-4">
            <router-link to="/admin/products/create" class="button is-primary">
              <span class="icon">
                <i class="fas fa-plus"></i>
              </span>
              <span>Add Product</span>
            </router-link>
          </div>
        </div>

        <!-- Products Table -->
        <div v-else-if="!loading && products && products.length > 0">
          <div class="table-container">
            <table class="table is-fullwidth is-hoverable">
              <thead>
                <tr>
                  <th>Image</th>
                  <th>Name</th>
                  <th>Category</th>
                  <th>Price</th>
                  <th>Stock</th>
                  <th>Status</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                <tr
                  v-for="product in products"
                  v-if="product && product.id"
                  :key="`product-${product.id}`">
                  <td class="image-cell">
                    <figure class="image is-48x48">
                      <img
                        :src="getImageSrc(product)"
                        :alt="product.name || 'Product Image'"
                        @error="handleImageError($event, product)"
                        loading="lazy">
                    </figure>
                  </td>
                  <td>
                    <div class="product-name">{{ product.name || 'Unnamed Product' }}</div>
                    <div class="product-sku">SKU: {{ product.sku || 'N/A' }}</div>
                  </td>
                  <td>{{ getCategoryName(product.categoryId) }}</td>
                  <td>{{ formatCurrency(product.priceAmount || product.price || 0) }}</td>
                  <td>
                    <span
                      class="tag"
                      :class="getStockClass(product.stock || 0)">
                      {{ product.stock || 0 }}
                    </span>
                  </td>
                  <td>
                    <status-badge
                      v-if="product.status !== undefined"
                      :status="product.status"
                      type="product" />
                    <span v-else class="tag is-light">Unknown</span>
                  </td>
                  <td>
                    <div class="buttons are-small" v-if="product && product.id">
                      <router-link
                        :to="`/admin/products/${product.id}`"
                        class="button is-info"
                        title="View Product"
                        :key="`view-${product.id}`">
                        <span class="icon is-small">
                          <i class="fas fa-eye"></i>
                        </span>
                      </router-link>
                      <router-link
                        :to="`/admin/products/${product.id}/edit`"
                        class="button is-primary"
                        title="Edit Product"
                        :key="`edit-${product.id}`">
                        <span class="icon is-small">
                          <i class="fas fa-edit"></i>
                        </span>
                      </router-link>

                      <button
                        class="button is-danger"
                        @click="confirmDelete(product)"
                        title="Delete Product"
                        :disabled="loading"
                        :key="`delete-${product.id}`">
                        <span class="icon is-small">
                          <i class="fas fa-trash"></i>
                        </span>
                      </button>
                    </div>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>

          <!-- Pagination -->
          <pagination 
            :current-page="currentPage" 
            :total-pages="totalPages"
            @page-changed="handlePageChange" />
        </div>
      </div>
    </div>

    <!-- Delete Confirmation Modal -->
    <confirm-dialog
      :is-open="showDeleteModal"
      title="Delete Product"
      :message="`Are you sure you want to delete '${productToDelete?.name}'? This action cannot be undone.`"
      confirm-text="Delete"
      cancel-text="Cancel"
      @confirm="deleteProduct"
      @cancel="cancelDelete" />


  </div>
</template>

<script setup>
import { ref, reactive, onMounted, onUnmounted, computed, nextTick } from 'vue';
import { productsService } from '@/admin/services/products';
import { categoriesService } from '@/admin/services/categories';
import StatusBadge from '@/admin/components/common/StatusBadge.vue';
import Pagination from '@/admin/components/common/Pagination.vue';
import ConfirmDialog from '@/admin/components/common/ConfirmDialog.vue';

// Enhanced state management with caching
const products = ref([]);
const categories = ref([]);

// Computed loading state
const loading = computed(() =>
  loadingStates.products || loadingStates.categories || loadingStates.delete
);

// Pagination state
const currentPage = ref(1);
const totalPages = ref(1);
const totalItems = ref(0);
const itemsPerPage = ref(10);

// Cache management
const cache = reactive({
  categories: null,
  categoriesTimestamp: null,
  products: new Map(), // Cache products by filter combination
  lastFilters: null
});

// Cache utilities
const CACHE_DURATION = 5 * 60 * 1000; // 5 minutes

const isCacheValid = (type, timestamp) => {
  if (!timestamp) return false;
  return Date.now() - timestamp < CACHE_DURATION;
};

const getCacheKey = (filters) => {
  return JSON.stringify({
    search: filters.search || '',
    categoryId: filters.categoryId || '',
    status: filters.status || '',
    stock: filters.stock || ''
  });
};

// Optimized computed properties
const hasProducts = computed(() =>
  Array.isArray(products.value) && products.value.length > 0
);

const hasCategories = computed(() =>
  Array.isArray(categories.value) && categories.value.length > 0
);

const isDataReady = computed(() =>
  !loadingStates.products && !loadingStates.categories
);

const hasActiveFilters = computed(() =>
  filters.search || filters.categoryId || filters.status || filters.stock
);

// Memoized category lookup for performance
const categoryMap = computed(() => {
  const map = new Map();
  if (hasCategories.value) {
    categories.value.forEach(category => {
      if (category && category.id) {
        map.set(category.id, category.name);
      }
    });
  }
  return map;
});

// Enhanced AbortController management
const requestControllers = reactive({
  products: null,
  categories: null,
  delete: null
});

// Request management utilities
const createAbortController = (type) => {
  // Cancel previous request if exists
  if (requestControllers[type]) {
    requestControllers[type].abort();
  }

  // Create new controller
  requestControllers[type] = new AbortController();
  return requestControllers[type];
};

const cleanupController = (type) => {
  if (requestControllers[type]) {
    requestControllers[type] = null;
  }
};

// UI state
const showDeleteModal = ref(false);
const productToDelete = ref(null);
const searchTimeout = ref(null);

// Loading states for different operations
const loadingStates = reactive({
  products: false,
  categories: false,
  delete: false
});

// Error management
const errors = reactive({
  products: null,
  categories: null,
  delete: null,
  general: null
});

// Centralized error handling
const handleError = (type, error, context = '') => {
  console.error(`Error in ${type}${context ? ` (${context})` : ''}:`, error);

  // Store error for UI display
  errors[type] = {
    message: error.message || 'An unexpected error occurred',
    code: error.code || 'UNKNOWN_ERROR',
    timestamp: Date.now(),
    context
  };

  // Auto-clear error after 10 seconds
  setTimeout(() => {
    if (errors[type] && errors[type].timestamp === errors[type].timestamp) {
      errors[type] = null;
    }
  }, 10000);
};

// Clear specific error
const clearError = (type) => {
  errors[type] = null;
};

// Check if error should trigger retry
const shouldRetry = (error) => {
  return error.code === 'NETWORK_ERROR' ||
         error.code === 'TIMEOUT' ||
         error.message?.includes('timeout') ||
         error.message?.includes('network');
};

// Filters
const filters = reactive({
  search: '',
  categoryId: '',
  status: '',
  stock: ''
});

// Enhanced fetch products with better error handling
const fetchProducts = async (page = 1, retryCount = 0) => {
  const maxRetries = 2;

  try {
    // Create new abort controller for this request
    const controller = createAbortController('products');

    loadingStates.products = true;
    currentPage.value = page;

    // Add delay for rapid requests to prevent race conditions
    if (retryCount === 0) {
      await new Promise(resolve => setTimeout(resolve, 100));
    }

    const response = await productsService.getProducts({
      page: currentPage.value,
      pageSize: itemsPerPage.value,
      limit: itemsPerPage.value,
      signal: controller.signal,
      ...filters
    });

    console.log('Products API response:', response);

    // Enhanced response handling with validation
    if (response && typeof response === 'object') {
      const productsData = response.data || response.products || response.items || [];

      // Validate products array
      if (Array.isArray(productsData)) {
        products.value = productsData.filter(product =>
          product && typeof product === 'object' && product.id
        );
        console.log('Products loaded:', products.value.length);
      } else {
        products.value = [];
        console.warn('Invalid products data format:', productsData);
      }

      // Handle pagination with validation
      if (response.pagination && typeof response.pagination === 'object') {
        totalPages.value = Math.max(1, response.pagination.totalPages || 1);
        totalItems.value = Math.max(0, response.pagination.total || 0);
        currentPage.value = Math.max(1, response.pagination.page || 1);
        console.log('Pagination:', response.pagination);
      }
    } else {
      products.value = [];
      console.warn('Invalid response format:', response);
    }

  } catch (error) {
    // Handle different types of errors
    if (error.name === 'CanceledError' || error.code === 'ERR_CANCELED') {
      console.log('Products request was canceled');
      clearError('products'); // Clear any previous errors
      return;
    }

    // Retry logic for network errors
    if (retryCount < maxRetries && shouldRetry(error)) {
      console.log(`Retrying products fetch (attempt ${retryCount + 1}/${maxRetries})`);
      await new Promise(resolve => setTimeout(resolve, 1000 * (retryCount + 1)));
      return fetchProducts(page, retryCount + 1);
    }

    // Handle error with centralized system
    handleError('products', error, `page ${page}, retry ${retryCount}`);
    products.value = [];

    // Attempt graceful degradation
    if (retryCount === 0) {
      console.log('Attempting graceful degradation...');
      // Could show cached data or simplified view
    }

  } finally {
    loadingStates.products = false;
    cleanupController('products');
  }
};

// Enhanced fetch categories with caching and error handling
const fetchCategories = async (retryCount = 0, forceRefresh = false) => {
  const maxRetries = 2;

  // Check cache first
  if (!forceRefresh && cache.categories && isCacheValid('categories', cache.categoriesTimestamp)) {
    console.log('Using cached categories');
    categories.value = cache.categories;
    return;
  }

  try {
    // Create new abort controller for this request
    const controller = createAbortController('categories');

    loadingStates.categories = true;

    const response = await categoriesService.getCategories({
      signal: controller.signal
    });
    console.log('Categories API response:', response);

    // Enhanced response handling with validation
    if (response && typeof response === 'object') {
      const categoriesData = response.categories || response.data ||
                           (Array.isArray(response) ? response : []);

      // Validate categories array
      if (Array.isArray(categoriesData)) {
        const validCategories = categoriesData.filter(category =>
          category && typeof category === 'object' && category.id
        );

        categories.value = validCategories;

        // Cache the categories
        cache.categories = validCategories;
        cache.categoriesTimestamp = Date.now();

        console.log('Categories loaded and cached:', categories.value.length);
      } else {
        categories.value = [];
        console.warn('Invalid categories data format:', categoriesData);
      }
    } else {
      categories.value = [];
      console.warn('Invalid categories response format:', response);
    }

  } catch (error) {
    // Handle different types of errors
    if (error.name === 'CanceledError' || error.code === 'ERR_CANCELED') {
      console.log('Categories request was canceled');
      return;
    }

    // Retry logic for network errors
    if (retryCount < maxRetries && (
      error.code === 'NETWORK_ERROR' ||
      error.code === 'TIMEOUT' ||
      error.message?.includes('timeout')
    )) {
      console.log(`Retrying categories fetch (attempt ${retryCount + 1}/${maxRetries})`);
      await new Promise(resolve => setTimeout(resolve, 1000 * (retryCount + 1)));
      return fetchCategories(retryCount + 1);
    }

    console.error('Error fetching categories:', error);
    categories.value = [];
  } finally {
    loadingStates.categories = false;
    cleanupController('categories');
  }
};

// Reset filters
const resetFilters = () => {
  filters.search = '';
  filters.categoryId = '';
  filters.status = '';
  filters.stock = '';
  fetchProducts(1);
};

// Handle page change
const handlePageChange = (page) => {
  fetchProducts(page);
};

// Debounced search
const debouncedSearch = () => {
  if (searchTimeout.value) {
    clearTimeout(searchTimeout.value);
  }

  searchTimeout.value = setTimeout(() => {
    fetchProducts(1);
    searchTimeout.value = null;
  }, 500); // 500ms debounce
};

// Optimized category name lookup using memoized map
const getCategoryName = (categoryId) => {
  if (!categoryId) return 'Unknown';
  return categoryMap.value.get(categoryId) || 'Unknown';
};

// Format currency
const formatCurrency = (value) => {
  return new Intl.NumberFormat('uk-UA', {
    style: 'currency',
    currency: 'UAH'
  }).format(value);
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

// Get image source with fallback
const getImageSrc = (product) => {
  if (product.image && product.image.trim() !== '') {
    return product.image;
  }
  // Return a data URL for a simple gray placeholder
  return 'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iNDgiIGhlaWdodD0iNDgiIHZpZXdCb3g9IjAgMCA0OCA0OCIgZmlsbD0ibm9uZSIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj4KPHJlY3Qgd2lkdGg9IjQ4IiBoZWlnaHQ9IjQ4IiBmaWxsPSIjRjVGNUY1Ii8+CjxwYXRoIGQ9Ik0yNCAzNkMzMC42Mjc0IDM2IDM2IDMwLjYyNzQgMzYgMjRDMzYgMTcuMzcyNiAzMC42Mjc0IDEyIDI0IDEyQzE3LjM3MjYgMTIgMTIgMTcuMzcyNiAxMiAyNEMxMiAzMC42Mjc0IDE3LjM3MjYgMzYgMjQgMzZaIiBzdHJva2U9IiNEMUQxRDEiIHN0cm9rZS13aWR0aD0iMiIgZmlsbD0ibm9uZSIvPgo8cGF0aCBkPSJNMjQgMjhWMjAiIHN0cm9rZT0iI0QxRDFEMSIgc3Ryb2tlLXdpZHRoPSIyIiBzdHJva2UtbGluZWNhcD0icm91bmQiLz4KPHA+YXRoIGQ9Ik0yMCAyNEwyOCAyNCIgc3Ryb2tlPSIjRDFEMUQxIiBzdHJva2Utd2lkdGg9IjIiIHN0cm9rZS1saW5lY2FwPSJyb3VuZCIvPgo8L3N2Zz4K';
};

// Handle image error
const handleImageError = (event, product) => {
  // Prevent infinite loop by checking if already using fallback
  if (!event.target.src.startsWith('data:image/svg+xml')) {
    console.log('🖼️ Image failed to load for product:', product.name);
    event.target.src = 'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iNDgiIGhlaWdodD0iNDgiIHZpZXdCb3g9IjAgMCA0OCA0OCIgZmlsbD0ibm9uZSIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj4KPHJlY3Qgd2lkdGg9IjQ4IiBoZWlnaHQ9IjQ4IiBmaWxsPSIjRjVGNUY1Ii8+CjxwYXRoIGQ9Ik0yNCAzNkMzMC42Mjc0IDM2IDM2IDMwLjYyNzQgMzYgMjRDMzYgMTcuMzcyNiAzMC42Mjc0IDEyIDI0IDEyQzE3LjM3MjYgMTIgMTIgMTcuMzcyNiAxMiAyNEMxMiAzMC42Mjc0IDE3LjM3MjYgMzYgMjQgMzZaIiBzdHJva2U9IiNEMUQxRDEiIHN0cm9rZS13aWR0aD0iMiIgZmlsbD0ibm9uZSIvPgo8cGF0aCBkPSJNMjQgMjhWMjAiIHN0cm9rZT0iI0QxRDFEMSIgc3Ryb2tlLXdpZHRoPSIyIiBzdHJva2UtbGluZWNhcD0icm91bmQiLz4KPHA+YXRoIGQ9Ik0yMCAyNEwyOCAyNCIgc3Ryb2tlPSIjRDFEMUQxIiBzdHJva2Utd2lkdGg9IjIiIHN0cm9rZS1saW5lY2FwPSJyb3VuZCIvPgo8L3N2Zz4K';
  }
};

// Confirm delete
const confirmDelete = (product) => {
  productToDelete.value = product;
  showDeleteModal.value = true;
};

// Delete product
const deleteProduct = async () => {
  if (!productToDelete.value) return;
  
  try {
    await productsService.deleteProduct(productToDelete.value.id);
    products.value = products.value.filter(p => p.id !== productToDelete.value.id);
    showDeleteModal.value = false;
    productToDelete.value = null;
  } catch (error) {
    console.error('Error deleting product:', error);
  }
};

// Cancel delete
const cancelDelete = () => {
  showDeleteModal.value = false;
  productToDelete.value = null;
};

// Enhanced lifecycle management
onMounted(async () => {
  try {
    // Ensure DOM is ready
    await nextTick();

    // Initialize data with proper sequencing
    console.log('ProductList: Starting data initialization');

    // Load categories first (needed for filters)
    await fetchCategories();

    // Then load products
    await fetchProducts();

    console.log('ProductList: Data initialization completed');

  } catch (error) {
    console.error('Error in ProductList onMounted:', error);

    // Attempt recovery
    try {
      console.log('ProductList: Attempting recovery...');
      await new Promise(resolve => setTimeout(resolve, 1000));
      await fetchProducts();
    } catch (recoveryError) {
      console.error('ProductList: Recovery failed:', recoveryError);
    }
  }
});

// Enhanced cleanup with proper controller management
onUnmounted(() => {
  console.log('ProductList: Cleaning up...');

  // Cancel all ongoing requests
  Object.keys(requestControllers).forEach(type => {
    if (requestControllers[type]) {
      console.log(`Canceling ${type} request`);
      requestControllers[type].abort();
      requestControllers[type] = null;
    }
  });

  // Clear search timeout
  if (searchTimeout.value) {
    clearTimeout(searchTimeout.value);
    searchTimeout.value = null;
  }

  // Reset loading states
  Object.keys(loadingStates).forEach(key => {
    loadingStates[key] = false;
  });

  console.log('ProductList: Cleanup completed');
});
</script>

<style scoped>
.product-list {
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

.image-cell {
  width: 60px;
}

.product-name {
  font-weight: 500;
}

.product-sku {
  font-size: 0.8rem;
  color: #7a7a7a;
}

.table th {
  font-weight: 600;
  color: #363636;
  background-color: #f9f9f9;
}

.button.is-primary {
  background-color: #ff7700;
}

.button.is-primary:hover {
  background-color: #e66a00;
}

.button.is-primary.is-outlined {
  background-color: transparent;
  border-color: #ff7700;
  color: #ff7700;
}

.button.is-primary.is-outlined:hover {
  background-color: #ff7700;
  color: white;
}
</style>
