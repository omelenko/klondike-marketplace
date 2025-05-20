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
    <div class="card mb-4 filter-box">
      <div class="card-content">
        <div class="columns is-multiline">
          <div class="column is-3">
            <div class="field">
              <label class="label">Search</label>
              <div class="control has-icons-left">
                <input
                  class="input"
                  type="text"
                  placeholder="Search products..."
                  v-model="filters.search"
                  @keyup.enter="fetchProducts">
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
                  <select v-model="filters.categoryId">
                    <option value="">All Categories</option>
                    <option
                      v-for="category in categories"
                      :key="category.id"
                      :value="category.id">
                      {{ category.name }}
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
                  <select v-model="filters.status">
                    <option value="">All Statuses</option>
                    <option value="active">Active</option>
                    <option value="inactive">Inactive</option>
                    <option value="draft">Draft</option>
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
                  <select v-model="filters.stock">
                    <option value="">All</option>
                    <option value="in_stock">In Stock</option>
                    <option value="low_stock">Low Stock</option>
                    <option value="out_of_stock">Out of Stock</option>
                  </select>
                </div>
              </div>
            </div>
          </div>
        </div>

        <div class="filter-buttons">
          <button
            class="button is-light"
            @click="resetFilters">
            <span class="icon">
              <i class="fas fa-undo"></i>
            </span>
            <span>Reset</span>
          </button>
          <button
            class="button is-primary"
            @click="fetchProducts"
            :class="{ 'is-loading': loading }">
            <span class="icon">
              <i class="fas fa-filter"></i>
            </span>
            <span>Apply Filters</span>
          </button>
        </div>
      </div>
    </div>

    <!-- Products Table -->
    <div class="card">
      <div class="card-content">
        <div v-if="loading && !products.length" class="has-text-centered py-6">
          <span class="icon is-large">
            <i class="fas fa-spinner fa-pulse fa-2x"></i>
          </span>
          <p class="mt-2">Loading products...</p>
        </div>
        <div v-else-if="error" class="has-text-centered py-6">
          <div class="error-state">
            <span class="icon is-large">
              <i class="fas fa-exclamation-triangle fa-2x"></i>
            </span>
            <h3 class="title is-5 mt-4">Error Loading Products</h3>
            <p class="subtitle is-6 mt-2">{{ error }}</p>
            <div class="mt-4 buttons is-centered">
              <button
                class="button is-light"
                @click="resetFilters">
                <span class="icon">
                  <i class="fas fa-undo"></i>
                </span>
                <span>Reset Filters</span>
              </button>
              <button
                class="button is-primary"
                @click="fetchProducts(currentPage)">
                <span class="icon">
                  <i class="fas fa-sync"></i>
                </span>
                <span>Try Again</span>
              </button>
            </div>
          </div>
        </div>
        <div v-else-if="!products.length" class="has-text-centered py-6">
          <div class="empty-state">
            <span class="icon is-large">
              <i class="fas fa-search fa-2x"></i>
            </span>
            <h3 class="title is-5 mt-4">No products found</h3>
            <p class="subtitle is-6 mt-2">
              {{ hasActiveFilters ? 'No results match your current filters.' : 'There are no products in the system yet.' }}
            </p>
            <div class="mt-4 buttons is-centered">
              <button
                v-if="hasActiveFilters"
                class="button is-light"
                @click="resetFilters">
                <span class="icon">
                  <i class="fas fa-undo"></i>
                </span>
                <span>Reset Filters</span>
              </button>
              <router-link to="/admin/products/create" class="button is-primary">
                <span class="icon">
                  <i class="fas fa-plus"></i>
                </span>
                <span>Add Product</span>
              </router-link>
            </div>
          </div>
        </div>
        <div v-else>
          <div class="table-container">
            <table class="table is-fullwidth is-hoverable">
              <thead>
                <tr>
                  <th class="image-cell">Image</th>
                  <th>Name</th>
                  <th class="hide-mobile">Category</th>
                  <th>Price</th>
                  <th>Stock</th>
                  <th>Status</th>
                  <th class="text-right">Actions</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="product in products" :key="product.id">
                  <td class="image-cell">
                    <figure class="image is-48x48 mx-auto">
                      <img
                        class="product-thumbnail"
                        :src="product.image || 'https://via.placeholder.com/48'"
                        :alt="product.name"
                        @error="handleImageError">
                    </figure>
                  </td>
                  <td>
                    <div class="product-name">{{ product.name }}</div>
                    <div class="product-sku">SKU: {{ product.sku || 'N/A' }}</div>
                  </td>
                  <td class="hide-mobile">{{ product.categoryName || 'Uncategorized' }}</td>
                  <td class="align-middle">{{ formatCurrency(product.price) }}</td>
                  <td class="align-middle text-center">
                    <span
                      class="tag"
                      :class="getStockClass(product.stock)">
                      {{ product.stock }}
                    </span>
                  </td>
                  <td class="align-middle">
                    <status-badge
                      :status="product.status"
                      type="product" />
                  </td>
                  <td class="align-middle">
                    <div class="buttons are-small">
                      <router-link
                        :to="`/admin/products/${product.id}`"
                        class="button is-info"
                        title="View">
                        <span class="icon is-small">
                          <i class="fas fa-eye"></i>
                        </span>
                      </router-link>
                      <router-link
                        :to="`/admin/products/${product.id}/edit`"
                        class="button is-primary"
                        title="Edit">
                        <span class="icon is-small">
                          <i class="fas fa-edit"></i>
                        </span>
                      </router-link>
                      <button
                        class="button is-danger"
                        @click="confirmDelete(product)"
                        title="Delete">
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
import { ref, reactive, onMounted, computed } from 'vue';
import { productsService } from '@/admin/services/products';
import { categoriesService } from '@/admin/services/categories';
import StatusBadge from '@/admin/components/common/StatusBadge.vue';
import Pagination from '@/admin/components/common/Pagination.vue';
import ConfirmDialog from '@/admin/components/common/ConfirmDialog.vue';
import { useToast } from '@/composables/useToast';

// Get toast functionality
const { showToast } = useToast();

// Check if any filters are active
const hasActiveFilters = computed(() => {
  return filters.search ||
         filters.categoryId ||
         filters.status ||
         filters.stock;
});

// State
const products = ref([]);
const categories = ref([]);
const loading = ref(false);
const error = ref(null);
const currentPage = ref(1);
const totalPages = ref(1);
const totalItems = ref(0);
const itemsPerPage = ref(10);
const showDeleteModal = ref(false);
const productToDelete = ref(null);

// Filters
const filters = reactive({
  search: '',
  categoryId: '',
  status: '',
  stock: ''
});

// Fetch products
const fetchProducts = async (page = 1) => {
  loading.value = true;
  error.value = null;
  currentPage.value = page;

  try {
    console.log('Fetching products for page:', page);

    // Let the service handle the parameter cleaning and formatting
    const params = {
      page: currentPage.value,
      limit: itemsPerPage.value,
      search: filters.search,
      categoryId: filters.categoryId,
      status: filters.status,
      stock: filters.stock
    };

    console.log('Fetching products with params:', params);

    const response = await productsService.getProducts(params);

    // The service now handles error cases and returns a standardized response
    products.value = response.products || [];

    if (response.pagination) {
      totalPages.value = response.pagination.totalPages || 1;
      totalItems.value = response.pagination.total || 0;
      currentPage.value = response.pagination.page || 1;
    } else {
      // Default values if pagination is not provided
      totalPages.value = 1;
      totalItems.value = products.value.length;
      currentPage.value = 1;
    }

    // If we got an empty array but no error was thrown, check if filters are active
    if (products.value.length === 0 && hasActiveFilters.value) {
      console.log('No products found with current filters');
    }
  } catch (err) {
    console.error('Error in fetchProducts function:', err);
    error.value = err.message || 'An unexpected error occurred';
    products.value = [];
    totalPages.value = 1;
    totalItems.value = 0;
  } finally {
    loading.value = false;
  }
};

// Fetch categories
const fetchCategories = async () => {
  try {
    console.log('Fetching categories');
    const response = await categoriesService.getCategories();
    console.log('Categories response:', response);

    if (response && response.categories) {
      categories.value = response.categories;
    } else if (Array.isArray(response)) {
      // Handle case where API returns array directly
      categories.value = response;
    } else {
      console.warn('Unexpected categories response format:', response);
      categories.value = [];
    }
  } catch (error) {
    console.error('Error fetching categories:', error);
    showToast('Failed to load categories', 'error');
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

// Handle image error
const handleImageError = (event) => {
  event.target.src = 'https://via.placeholder.com/48?text=No+Image';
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
    console.log(`Deleting product with ID: ${productToDelete.value.id}`);
    await productsService.deleteProduct(productToDelete.value.id);

    // Show success message
    showToast(`Product "${productToDelete.value.name}" deleted successfully`, 'success');

    // Remove from local array
    products.value = products.value.filter(p => p.id !== productToDelete.value.id);

    // Close modal and reset
    showDeleteModal.value = false;
    productToDelete.value = null;
  } catch (error) {
    console.error('Error deleting product:', error);
    showToast(`Failed to delete product: ${error.message || 'Unknown error'}`, 'error');
  }
};

// Cancel delete
const cancelDelete = () => {
  showDeleteModal.value = false;
  productToDelete.value = null;
};

// Lifecycle hooks
onMounted(() => {
  fetchProducts();
  fetchCategories();
});
</script>

<style scoped>
.product-list {
  padding: var(--space-4, 1rem);
}

/* Custom primary button color - keep this to maintain brand consistency */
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

/* Empty state styling */
.py-6 {
  padding-top: 3rem;
  padding-bottom: 3rem;
}

.empty-state {
  padding: 2rem;
  max-width: 500px;
  margin: 0 auto;
}

.empty-state .icon {
  color: #dbdbdb;
}

.empty-state .title {
  color: #363636;
  margin-bottom: 0.5rem;
}

.empty-state .subtitle {
  color: #7a7a7a;
  margin-bottom: 1.5rem;
}

/* Error state styling */
.error-state {
  padding: 2rem;
  max-width: 500px;
  margin: 0 auto;
}

.error-state .icon {
  color: #f14668;
}

.error-state .title {
  color: #363636;
  margin-bottom: 0.5rem;
}

.error-state .subtitle {
  color: #7a7a7a;
  margin-bottom: 1.5rem;
}

/* Filter buttons styling */
.filter-buttons {
  display: flex;
  justify-content: flex-end;
  margin-top: 1rem;
  gap: 0.5rem;
}
</style>
