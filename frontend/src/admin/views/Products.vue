<template>
  <div class="admin-products">
    <div class="level">
      <div class="level-left">
        <div class="level-item">
          <h1 class="title">Products</h1>
        </div>
      </div>
      <div class="level-right">
        <div class="level-item">
          <button class="button is-primary" @click="openAddProductModal">
            <span class="icon"><i class="fas fa-plus"></i></span>
            <span>Add Product</span>
          </button>
        </div>
      </div>
    </div>

    <!-- Search and Filters -->
    <SearchAndFilters
      :filters="filters"
      :filter-fields="filterFields"
      search-label="Search Products"
      search-placeholder="Search by name, description, or category..."
      search-column-class="is-4"
      :total-items="totalItems"
      item-name="products"
      :loading="loading"
      @search-changed="handleSearchChange"
      @filter-changed="handleFilterChange"
      @reset-filters="handleResetFilters"
    />

    <!-- Loading -->
    <div class="has-text-centered py-6" v-if="loading && isFirstLoad">
      <span class="icon is-large">
        <i class="fas fa-spinner fa-pulse fa-2x"></i>
      </span>
      <p class="mt-2">Loading products...</p>
    </div>

    <!-- Error -->
    <div class="notification is-danger" v-else-if="error">
      <p>{{ error }}</p>
      <button class="button is-light mt-2" @click="fetchData">
        <span class="icon"><i class="fas fa-redo"></i></span>
        <span>Retry</span>
      </button>
    </div>

    <!-- Products Table -->
    <div class="card" v-else>
      <div class="card-content">
        <div class="table-container" :class="{ 'is-loading': loading && !isFirstLoad }">
          <product-table
            :products="items"
            :loading="loading"
            @edit="editProduct"
            @delete="confirmDeleteProduct" />
        </div>
      </div>
    </div>

    <!-- Pagination -->
    <div class="pagination-wrapper" v-if="totalPages > 1">
      <pagination
        :current-page="currentPage"
        :total-pages="totalPages"
        @page-changed="handlePageChange" />
    </div>

    <!-- Add/Edit Product Modal -->
    <product-form-modal
      :is-open="isProductModalOpen"
      :product="selectedProduct"
      @close="closeProductModal"
      @save="saveProduct" />

    <!-- Delete Confirmation Modal -->
    <confirm-dialog
      :is-open="isDeleteModalOpen"
      :title="'Delete Product'"
      :message="'Are you sure you want to delete this product? This action cannot be undone.'"
      @confirm="deleteProduct"
      @cancel="isDeleteModalOpen = false" />
  </div>
</template>

<script setup>
import { ref } from 'vue';
import SearchAndFilters from '@/admin/components/common/SearchAndFilters.vue';
import ProductTable from '@/admin/components/products/ProductTable.vue';
import ProductFormModal from '@/admin/components/products/ProductFormModal.vue';
import Pagination from '@/admin/components/common/Pagination.vue';
import ConfirmDialog from '@/admin/components/common/ConfirmDialog.vue';
import { productsService } from '@/admin/services/products';
import { useAdminSearch } from '@/composables/useAdminSearch';

// Filter configuration
const filterFields = [
  {
    key: 'categoryId',
    label: 'Category',
    type: 'select',
    columnClass: 'is-3',
    allOption: 'All Categories',
    options: [] // Will be populated dynamically
  },
  {
    key: 'status',
    label: 'Status',
    type: 'select',
    columnClass: 'is-3',
    allOption: 'All Statuses',
    options: [
      { value: 'Pending', label: 'Draft' },
      { value: 'Approved', label: 'Active' },
      { value: 'Rejected', label: 'Inactive' }
    ]
  },
  {
    key: 'sortBy',
    label: 'Sort By',
    type: 'select',
    columnClass: 'is-3',
    allOption: false,
    options: [
      { value: 'Name', label: 'Name' },
      { value: 'CreatedAt', label: 'Created Date' },
      { value: 'Price', label: 'Price' }
    ]
  },
  {
    key: 'sortOrder',
    label: 'Order',
    type: 'select',
    columnClass: 'is-3',
    options: [
      { value: 'desc', label: 'Descending' },
      { value: 'asc', label: 'Ascending' }
    ]
  }
];

// Use the admin search composable
const {
  items,
  loading,
  error,
  isFirstLoad,
  currentPage,
  totalPages,
  totalItems,
  filters,
  fetchData,
  handlePageChange
} = useAdminSearch({
  fetchFunction: productsService.getProducts,
  defaultFilters: {
    categoryId: '',
    status: '',
    sortBy: 'CreatedAt',
    sortOrder: 'desc'
  },
  debounceTime: 300,
  defaultPageSize: 15,
  clientSideSearch: false
});

// Modal state
const isProductModalOpen = ref(false);
const isDeleteModalOpen = ref(false);
const selectedProduct = ref(null);

// Event handlers
const handleSearchChange = (searchValue) => {
  filters.search = searchValue;
};

const handleFilterChange = (filterKey, filterValue) => {
  filters[filterKey] = filterValue;
};

const handleResetFilters = () => {
  Object.keys(filters).forEach(key => {
    if (key === 'search') {
      filters[key] = '';
    } else if (key === 'sortBy') {
      filters[key] = 'CreatedAt';
    } else if (key === 'sortOrder') {
      filters[key] = 'desc';
    } else {
      filters[key] = '';
    }
  });
};

// Open add product modal
const openAddProductModal = () => {
  selectedProduct.value = null; // Reset selected product for adding new
  isProductModalOpen.value = true;
};

// Edit product
const editProduct = (product) => {
  selectedProduct.value = { ...product };
  isProductModalOpen.value = true;
};

// Close product modal
const closeProductModal = () => {
  isProductModalOpen.value = false;
  selectedProduct.value = null;
};

// Save product (create or update)
const saveProduct = async (productData) => {
  try {
    if (productData.id) {
      await productsService.updateProduct(productData.id, productData);
    } else {
      await productsService.createProduct(productData);
    }
    closeProductModal();
    fetchData(currentPage.value);
  } catch (error) {
    console.error('Error saving product:', error);
  }
};

// Confirm delete product
const confirmDeleteProduct = (product) => {
  selectedProduct.value = product;
  isDeleteModalOpen.value = true;
};

// Delete product
const deleteProduct = async () => {
  if (!selectedProduct.value) return;

  try {
    await productsService.deleteProduct(selectedProduct.value.id);
    isDeleteModalOpen.value = false;
    fetchData(currentPage.value);
  } catch (error) {
    console.error('Error deleting product:', error);
  }
};
</script>

<style scoped>
.admin-products {
  padding: 1rem;
}

.pagination-wrapper {
  margin-top: 1.5rem;
  display: flex;
  justify-content: center;
}
</style>
