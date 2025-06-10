<template>
  <div class="admin-categories">
    <div class="level">
      <div class="level-left">
        <div class="level-item">
          <h1 class="title">Categories</h1>
        </div>
      </div>
      <div class="level-right">
        <div class="level-item">
          <button class="button is-primary" @click="openAddCategoryModal">
            <span class="icon"><i class="fas fa-plus"></i></span>
            <span>Add Category</span>
          </button>
        </div>
      </div>
    </div>

    <!-- Search and Filters -->
    <SearchAndFilters
      :filters="filters"
      :filter-fields="filterFields"
      search-label="Search Categories"
      search-placeholder="Search by name, slug, or description..."
      search-column-class="is-4"
      :total-items="totalItems"
      item-name="categories"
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
      <p class="mt-2">Loading categories...</p>
    </div>

    <!-- Error -->
    <div class="notification is-danger" v-else-if="error">
      <p>{{ error }}</p>
      <button class="button is-light mt-2" @click="fetchData">
        <span class="icon"><i class="fas fa-redo"></i></span>
        <span>Retry</span>
      </button>
    </div>

    <!-- Categories Table -->
    <div class="card" v-else>
      <div class="card-content">
        <div class="table-container" :class="{ 'is-loading': loading && !isFirstLoad }">
          <category-table
            :categories="items"
            :loading="loading"
            @edit="editCategory"
            @delete="confirmDeleteCategory" />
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

    <!-- Add/Edit Category Modal -->
    <category-form-modal
      :is-open="isCategoryModalOpen"
      :category="selectedCategory"
      @close="closeCategoryModal"
      @save="saveCategory" />

    <!-- Delete Confirmation Modal -->
    <confirm-dialog
      :is-open="isDeleteModalOpen"
      :title="'Delete Category'"
      :message="'Are you sure you want to delete this category? All products in this category will be affected.'"
      @confirm="deleteCategory"
      @cancel="isDeleteModalOpen = false" />
  </div>
</template>

<script setup>
import { ref } from 'vue';
import SearchAndFilters from '@/admin/components/common/SearchAndFilters.vue';
import CategoryTable from '@/admin/components/categories/CategoryTable.vue';
import CategoryFormModal from '@/admin/components/categories/CategoryFormModal.vue';
import Pagination from '@/admin/components/common/Pagination.vue';
import ConfirmDialog from '@/admin/components/common/ConfirmDialog.vue';
import { categoriesService } from '@/admin/services/categories';
import { useAdminSearch } from '@/composables/useAdminSearch';

// Filter configuration
const filterFields = [
  {
    key: 'sortBy',
    label: 'Sort By',
    type: 'select',
    columnClass: 'is-4',
    allOption: false,
    options: [
      { value: 'Name', label: 'Name' },
      { value: 'CreatedAt', label: 'Created Date' },
      { value: 'ProductCount', label: 'Product Count' }
    ]
  },
  {
    key: 'sortOrder',
    label: 'Order',
    type: 'select',
    columnClass: 'is-4',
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
  fetchFunction: categoriesService.getCategories,
  defaultFilters: {
    sortBy: 'Name',
    sortOrder: 'asc'
  },
  debounceTime: 300,
  defaultPageSize: 15,
  clientSideSearch: false
});

// Modal state
const isCategoryModalOpen = ref(false);
const isDeleteModalOpen = ref(false);
const selectedCategory = ref(null);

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
      filters[key] = 'Name';
    } else if (key === 'sortOrder') {
      filters[key] = 'asc';
    } else {
      filters[key] = '';
    }
  });
};

// Open add category modal
const openAddCategoryModal = () => {
  selectedCategory.value = null; // Reset selected category for adding new
  isCategoryModalOpen.value = true;
};

// Edit category
const editCategory = (category) => {
  selectedCategory.value = { ...category };
  isCategoryModalOpen.value = true;
};

// Close category modal
const closeCategoryModal = () => {
  isCategoryModalOpen.value = false;
  selectedCategory.value = null;
};

// Save category (create or update)
const saveCategory = async (categoryData) => {
  try {
    if (categoryData.id) {
      await categoriesService.updateCategory(categoryData.id, categoryData);
    } else {
      await categoriesService.createCategory(categoryData);
    }
    closeCategoryModal();
    fetchData(currentPage.value);
  } catch (error) {
    console.error('Error saving category:', error);
  }
};

// Confirm delete category
const confirmDeleteCategory = (category) => {
  selectedCategory.value = category;
  isDeleteModalOpen.value = true;
};

// Delete category
const deleteCategory = async () => {
  if (!selectedCategory.value) return;

  try {
    await categoriesService.deleteCategory(selectedCategory.value.id);
    isDeleteModalOpen.value = false;
    fetchData(currentPage.value);
  } catch (error) {
    console.error('Error deleting category:', error);
  }
};
</script>

<style scoped>
.admin-categories {
  padding: 1rem;
}
</style>
