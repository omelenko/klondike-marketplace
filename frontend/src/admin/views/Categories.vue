<template>
  <div class="admin-page">
    <!-- Page Header -->
    <div class="admin-page-header">
      <div class="admin-page-title-section">
        <h1 class="admin-page-title">
          <i class="fas fa-tags admin-page-icon"></i>
          Categories Management
        </h1>
        <p class="admin-page-subtitle">Manage category hierarchy and product organization</p>
      </div>
      <div class="admin-page-actions">
        <router-link
          to="/admin/categories/create"
          class="admin-btn admin-btn-primary"
          :class="{ 'admin-btn-disabled': loading }">
          <i class="fas fa-plus"></i>
          Add Category
        </router-link>
        <button
          class="admin-btn admin-btn-info"
          @click="toggleView"
          :disabled="loading">
          <i :class="showHierarchy ? 'fas fa-table' : 'fas fa-sitemap'"></i>
          {{ showHierarchy ? 'Table View' : 'Hierarchy View' }}
        </button>
      </div>
    </div>

    <!-- Stats Cards - Horizontal Layout -->
    <div class="categories-stats-horizontal">
      <div class="stats-card stats-card-primary">
        <div class="stats-card-icon">
          <i class="fas fa-folder"></i>
        </div>
        <div class="stats-card-content">
          <div class="stats-card-value">{{ stats.total }}</div>
          <div class="stats-card-label">Total Categories</div>
        </div>
      </div>

      <div class="stats-card stats-card-info">
        <div class="stats-card-icon">
          <i class="fas fa-sitemap"></i>
        </div>
        <div class="stats-card-content">
          <div class="stats-card-value">{{ stats.rootCategories }}</div>
          <div class="stats-card-label">Root Categories</div>
        </div>
      </div>

      <div class="stats-card stats-card-success">
        <div class="stats-card-icon">
          <i class="fas fa-box"></i>
        </div>
        <div class="stats-card-content">
          <div class="stats-card-value">{{ stats.withProducts }}</div>
          <div class="stats-card-label">With Products</div>
        </div>
      </div>

      <div class="stats-card stats-card-warning">
        <div class="stats-card-icon">
          <i class="fas fa-shopping-bag"></i>
        </div>
        <div class="stats-card-content">
          <div class="stats-card-value">{{ stats.totalProducts }}</div>
          <div class="stats-card-label">Total Products</div>
        </div>
      </div>
    </div>

    <!-- Search and Filters - Horizontal Layout -->
    <div class="categories-filters-horizontal">
      <div class="filters-header">
        <h3 class="filters-title">
          <i class="fas fa-search"></i>
          Search & Filters
        </h3>
        <button
          v-if="hasActiveFilters"
          class="filters-clear-btn"
          @click="resetFilters"
          title="Clear all filters">
          <i class="fas fa-times"></i>
          Clear Filters
        </button>
      </div>

      <div class="filters-content">
        <!-- Search Group -->
        <div class="filter-group filter-group-search">
          <div class="filter-item">
            <label class="filter-label">Search Categories</label>
            <div class="search-input-group">
              <select v-model="searchField" class="search-field-select">
                <option value="all">Name & Slug</option>
                <option value="name">Name Only</option>
                <option value="slug">Slug Only</option>
                <option value="description">Description Only</option>
              </select>
              <div class="search-input-wrapper">
                <input
                  class="search-input"
                  type="text"
                  :placeholder="getSearchPlaceholder()"
                  v-model="searchQuery"
                  @input="debouncedSearch">
                <div class="search-input-icon">
                  <i class="fas fa-search"></i>
                </div>
              </div>
              <button
                v-if="searchQuery"
                class="search-clear-btn"
                @click="clearSearch"
                title="Clear search">
                <i class="fas fa-times"></i>
              </button>
            </div>
          </div>

          <div class="filter-item">
            <label class="filter-label">Parent Category</label>
            <select v-model="filters.parentId" class="filter-select">
              <option value="">All Categories</option>
              <option value="root">Root Categories Only</option>
              <option
                v-for="category in filterCategories"
                :key="category.id"
                :value="category.id">
                {{ category.name }}
              </option>
            </select>
          </div>
        </div>

        <!-- Filters Group -->
        <div class="filter-group filter-group-options">
          <div class="filter-item">
            <label class="filter-label">Product Count</label>
            <select v-model="filters.productCount" class="filter-select">
              <option value="">Any</option>
              <option value="empty">Empty (0 products)</option>
              <option value="hasProducts">Has Products (>0)</option>
              <option value="many">Many Products (>10)</option>
            </select>
          </div>

          <div class="filter-item">
            <label class="filter-label">Sort By</label>
            <select v-model="sortBy" class="filter-select">
              <option value="name">Name</option>
              <option value="productCount">Product Count</option>
            </select>
          </div>

          <div class="filter-item">
            <label class="filter-label">Order</label>
            <select v-model="sortOrder" class="filter-select">
              <option value="asc">Ascending</option>
              <option value="desc">Descending</option>
            </select>
          </div>
        </div>
      </div>
    </div>

    <!-- Loading State -->
    <div v-if="loading" class="has-text-centered py-6">
      <div class="loader-wrapper">
        <div class="loader is-loading"></div>
        <p class="mt-3">Loading categories...</p>
      </div>
    </div>

    <!-- Error State -->
    <div v-else-if="error" class="notification is-danger">
      <button class="delete" @click="error = ''"></button>
      {{ error }}
    </div>

    <!-- Content -->
    <div v-else>
      <!-- Hierarchy View -->
      <div v-if="showHierarchy">
        <CategoryHierarchy
          :categories="allCategories"
          @edit="editCategory"
          @delete="confirmDelete"
          @add-child="createChildCategory"
          @view-products="viewCategoryProducts"
        />
      </div>

      <!-- Table View -->
      <div v-else>
        <CategoryTable
          :categories="categories"
          :all-categories="allCategories"
          :loading="loading"
          @edit="editCategory"
          @delete="confirmDelete"
          @view-products="viewCategoryProducts"
        />
        
        <!-- Pagination -->
        <div class="pagination-wrapper" v-if="pagination.totalPages > 1">
          <pagination
            :current-page="pagination.currentPage"
            :total-pages="pagination.totalPages"
            @page-changed="changePage" />
        </div>
      </div>
    </div>

    <!-- Modals -->
    <ConfirmDialog
      :is-open="showDeleteDialog"
      :title="'Delete Category'"
      :message="`Are you sure you want to delete '${categoryToDelete?.name}'? This action cannot be undone.`"
      :confirm-text="'Delete'"
      :confirm-button-class="'is-danger'"
      @confirm="handleDelete"
      @cancel="closeDeleteDialog"
    />
  </div>
</template>

<script setup>
import { ref, computed, onMounted, watch } from 'vue';
import { useRouter } from 'vue-router';
import CategoryTable from '@/admin/components/categories/CategoryTable.vue';
import CategoryHierarchy from '@/admin/components/categories/CategoryHierarchy.vue';
import ConfirmDialog from '@/admin/components/common/ConfirmDialog.vue';
import Pagination from '@/admin/components/common/Pagination.vue';
import { categoriesService } from '@/admin/services/categories';

// Debounce utility function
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

// Router
const router = useRouter();

// Reactive data
const loading = ref(false);
const error = ref('');
const categories = ref([]);
const selectedCategory = ref(null);
const categoryToDelete = ref(null);

// UI state
const showDeleteDialog = ref(false);
const showHierarchy = ref(false);

// Search and filters
const searchQuery = ref('');
const searchField = ref('all');
const filters = ref({
  parentId: '',
  productCount: ''
});
const sortBy = ref('name');
const sortOrder = ref('asc');

// Pagination
const pagination = ref({
  currentPage: 1,
  totalPages: 1,
  totalItems: 0,
  perPage: 20
});

// Stats
const stats = ref({
  total: 0,
  rootCategories: 0,
  withProducts: 0,
  totalProducts: 0
});

// Computed properties
const parentCategories = computed(() => {
  return allCategories.value.filter(cat => !cat.parentId);
});

const hasActiveFilters = computed(() => {
  return searchQuery.value ||
         filters.value.parentId ||
         filters.value.productCount ||
         sortBy.value !== 'name' ||
         sortOrder.value !== 'asc';
});

// Get all categories that belong to a specific root category
const getCategoriesByRoot = (rootCategoryId) => {
  const result = [];
  const visited = new Set();

  const findChildren = (parentId) => {
    allCategories.value.forEach(cat => {
      if (cat.parentId === parentId && !visited.has(cat.id)) {
        visited.add(cat.id);
        result.push(cat);
        findChildren(cat.id); // Recursively find children
      }
    });
  };

  findChildren(rootCategoryId);
  return result;
};

// Only root categories for dropdown filter
const filterCategories = computed(() => {
  return parentCategories.value;
});



// Debounced search
const debouncedSearch = debounce(() => {
  pagination.value.currentPage = 1;
  fetchCategories();
}, 300);

// Store all categories for dropdown and hierarchy
const allCategories = ref([]);

// Fetch all categories for dropdown and other operations
const fetchAllCategories = async () => {
  try {
    const response = await categoriesService.getAll({ pageSize: 10000 }); // Increase limit
    allCategories.value = response.data || [];
    console.log('📊 Fetched all categories:', allCategories.value.length);
    console.log('📊 Category hierarchy structure:', allCategories.value.map(cat => ({
      id: cat.id,
      name: cat.name,
      parentId: cat.parentId
    })));
  } catch (err) {
    console.error('Error fetching all categories:', err);
  }
};

// Methods
const fetchCategories = async () => {
  loading.value = true;
  error.value = '';

  try {
    // Always fetch all categories for dropdown
    await fetchAllCategories();
    const params = {
      page: pagination.value.currentPage,
      pageSize: pagination.value.perPage,
      // Don't send productCount sorting to backend as it's calculated after DB query
      orderBy: sortBy.value === 'productCount' ? 'name' : sortBy.value,
      descending: sortOrder.value === 'desc'
    };

    // Add search parameters
    if (searchQuery.value && searchField.value === 'all') {
      // Use backend search for name and slug
      params.filter = searchQuery.value;
    }

    // Add parent filter
    if (filters.value.parentId === 'root') {
      // For root categories only, we need to filter on frontend
      // because backend doesn't support null parentId filtering properly
    } else if (filters.value.parentId) {
      // Don't send parentId to backend, we'll filter on frontend
      // to include all descendants of the selected root category
    }

    // Note: Product count filter is applied on frontend after data is received

    const response = await categoriesService.getAll(params);

    let categoriesData = response.data || [];

    // If we have search query but not using backend search, get more data
    if (searchQuery.value && searchField.value !== 'all') {
      // Get all categories for frontend search
      try {
        const allResponse = await categoriesService.getAll({
          pageSize: 1000,
          orderBy: sortBy.value === 'productCount' ? 'name' : sortBy.value,
          descending: sortOrder.value === 'desc'
        });
        categoriesData = allResponse.data || [];
      } catch (err) {
        console.warn('Failed to get all categories for search, using current page:', err);
        // Use current data if failed to get all
        categoriesData = response.data || [];
      }
    }

    // Apply parent category filter (show all descendants of selected root)
    if (filters.value.parentId && filters.value.parentId !== 'root') {
      const selectedRootId = filters.value.parentId;
      const descendantIds = new Set();

      console.log('🔍 Filtering by root category:', selectedRootId);
      console.log('📊 All categories available:', allCategories.value.length);
      console.log('📊 Categories before filter:', categoriesData.length);

      // Get all descendants of the selected root category using allCategories
      const addDescendants = (parentId) => {
        // Convert parentId to string for comparison
        const parentIdStr = String(parentId);
        const children = allCategories.value.filter(cat => String(cat.parentId) === parentIdStr);
        console.log(`🔍 Found ${children.length} children for parent ${parentId}`);

        children.forEach(cat => {
          const catIdStr = String(cat.id);
          if (!descendantIds.has(catIdStr)) {
            descendantIds.add(catIdStr);
            console.log(`➕ Added descendant: ${cat.name} (${cat.id})`);
            addDescendants(cat.id); // Recursively add children
          }
        });
      };

      // Add the root category itself and all its descendants
      const selectedRootIdStr = String(selectedRootId);
      descendantIds.add(selectedRootIdStr);
      console.log(`➕ Added root category: ${selectedRootId}`);
      addDescendants(selectedRootId);

      console.log('📊 Total descendant IDs:', descendantIds.size);
      console.log('📊 Descendant IDs:', Array.from(descendantIds));

      // Filter to show only categories that belong to this root
      categoriesData = categoriesData.filter(cat => descendantIds.has(String(cat.id)));

      console.log('📊 Categories after filter:', categoriesData.length);
      console.log('📊 Filtered categories:', categoriesData.map(cat => `${cat.name} (${cat.id})`));
    }

    // Apply "Root Categories Only" filter
    if (filters.value.parentId === 'root') {
      console.log('🔍 Filtering for root categories only');
      console.log('📊 Categories before root filter:', categoriesData.length);

      categoriesData = categoriesData.filter(cat => !cat.parentId || cat.parentId === null || cat.parentId === '');

      console.log('📊 Categories after root filter:', categoriesData.length);
      console.log('📊 Root categories:', categoriesData.map(cat => `${cat.name} (${cat.id}) - parentId: ${cat.parentId}`));
    }

    // Apply frontend filters
    if (filters.value.productCount) {
      categoriesData = categoriesData.filter(cat => {
        switch (filters.value.productCount) {
          case 'empty':
            return (cat.productCount || 0) === 0;
          case 'hasProducts':
            return (cat.productCount || 0) > 0;
          case 'many':
            return (cat.productCount || 0) > 10;
          default:
            return true;
        }
      });
    }

    // Apply search field filter if specific field is selected
    if (searchQuery.value && searchField.value !== 'all') {
      const query = searchQuery.value.toLowerCase();
      categoriesData = categoriesData.filter(cat => {
        switch (searchField.value) {
          case 'name':
            return cat.name?.toLowerCase().includes(query);
          case 'slug':
            return cat.slug?.toLowerCase().includes(query);
          case 'description':
            return cat.description?.toLowerCase().includes(query);
          default:
            return true;
        }
      });
    }

    // Apply search for 'all' fields (backend search might have failed)
    if (searchQuery.value && searchField.value === 'all' && categoriesData.length === 0) {
      // Fallback to frontend search if backend search failed
      try {
        const allResponse = await categoriesService.getAll({
          pageSize: 1000,
          orderBy: sortBy.value === 'productCount' ? 'name' : sortBy.value,
          descending: sortOrder.value === 'desc'
        });
        const allData = allResponse.data || [];
        const query = searchQuery.value.toLowerCase();
        categoriesData = allData.filter(cat =>
          cat.name?.toLowerCase().includes(query) ||
          cat.slug?.toLowerCase().includes(query) ||
          cat.description?.toLowerCase().includes(query)
        );
      } catch (err) {
        console.warn('Fallback search also failed:', err);
      }
    }

    // Apply frontend sorting if we have frontend filtering or if sorting by productCount
    const hasFiltering = filters.value.productCount ||
                        (searchQuery.value && searchField.value !== 'all') ||
                        (filters.value.parentId && filters.value.parentId !== 'root') ||
                        searchQuery.value; // Always sort if we have any search

    const needsFrontendSorting = hasFiltering || sortBy.value === 'productCount';

    if (needsFrontendSorting && categoriesData.length > 0) {
      categoriesData.sort((a, b) => {
        let aValue, bValue;

        switch (sortBy.value) {
          case 'name':
            aValue = a.name?.toLowerCase() || '';
            bValue = b.name?.toLowerCase() || '';
            break;
          case 'productCount':
            aValue = a.productCount || 0;
            bValue = b.productCount || 0;
            break;
          case 'createdAt':
            aValue = new Date(a.createdAt || 0);
            bValue = new Date(b.createdAt || 0);
            break;
          default:
            aValue = a.name?.toLowerCase() || '';
            bValue = b.name?.toLowerCase() || '';
        }

        if (aValue < bValue) return sortOrder.value === 'asc' ? -1 : 1;
        if (aValue > bValue) return sortOrder.value === 'asc' ? 1 : -1;
        return 0;
      });
    }

    categories.value = categoriesData;

    // Update pagination (adjust for frontend filtering)
    const originalTotal = response.total || 0;
    const filteredTotal = categoriesData.length;

    pagination.value = {
      currentPage: response.currentPage || 1,
      totalPages: hasFiltering ? 1 : (response.totalPages || Math.ceil(originalTotal / (response.pageSize || 20))),
      totalItems: hasFiltering ? filteredTotal : originalTotal,
      perPage: response.pageSize || 20
    };

    // Hierarchy is built by CategoryHierarchy component from allCategories

    // Update stats
    await updateStats();

  } catch (err) {
    console.error('Error fetching categories:', err);
    error.value = 'Failed to load categories. Please try again.';
  } finally {
    loading.value = false;
  }
};

// Hierarchy is now handled by CategoryHierarchy component

const updateStats = async () => {
  try {
    // Try to get stats from backend
    const backendStats = await categoriesService.getStats();
    stats.value = {
      total: backendStats.totalCategories || 0,
      rootCategories: backendStats.rootCategories || 0,
      withProducts: backendStats.categoriesWithProducts || 0,
      totalProducts: backendStats.totalProducts || 0
    };
  } catch (err) {
    console.warn('Failed to fetch stats from backend, using local calculation:', err);
    // Fallback to local calculation
    stats.value.total = pagination.value.totalItems;
    stats.value.rootCategories = categories.value.filter(cat => !cat.parentId).length;
    stats.value.withProducts = categories.value.filter(cat => cat.productCount > 0).length;
    stats.value.totalProducts = categories.value.reduce((sum, cat) => sum + (cat.productCount || 0), 0);
  }
};

const getSearchPlaceholder = () => {
  const placeholders = {
    all: 'Search by name and slug (backend + frontend)...',
    name: 'Search by category name (frontend only)...',
    slug: 'Search by category slug (frontend only)...',
    description: 'Search by description (frontend only)...'
  };
  return placeholders[searchField.value] || placeholders.all;
};

// Category display utilities removed - no longer needed

const clearSearch = () => {
  searchQuery.value = '';
  searchField.value = 'all';
  pagination.value.currentPage = 1;
  fetchCategories();
};

const resetFilters = () => {
  searchQuery.value = '';
  searchField.value = 'all';
  filters.value.parentId = '';
  filters.value.productCount = '';
  sortBy.value = 'name';
  sortOrder.value = 'asc';
  pagination.value.currentPage = 1;
  fetchCategories();
};

const changePageSize = () => {
  pagination.value.currentPage = 1;
  fetchCategories();
};



const toggleView = async () => {
  showHierarchy.value = !showHierarchy.value;
  // CategoryHierarchy component will build hierarchy from allCategories
  // No additional loading needed
};

const changePage = (page) => {
  if (page >= 1 && page <= pagination.value.totalPages) {
    pagination.value.currentPage = page;
    fetchCategories();
  }
};

// Navigation handlers
const editCategory = (category) => {
  router.push(`/admin/categories/${category.id}/edit`);
};

const createChildCategory = (parentCategory) => {
  router.push({
    path: '/admin/categories/create',
    query: { parentId: parentCategory.id }
  });
};

const confirmDelete = (category) => {
  categoryToDelete.value = category;
  showDeleteDialog.value = true;
};

const closeDeleteDialog = () => {
  showDeleteDialog.value = false;
  categoryToDelete.value = null;
};

const handleDelete = async () => {
  if (!categoryToDelete.value) return;

  try {
    console.log('Deleting category:', categoryToDelete.value);
    await categoriesService.delete(categoryToDelete.value.id);
    console.log('Category deleted successfully');
    closeDeleteDialog();

    // Refresh both views
    await fetchCategories();
    await fetchAllCategories(); // For hierarchy view

    console.log('Categories refreshed after delete');
  } catch (err) {
    console.error('Error deleting category:', err);
    closeDeleteDialog();

    // Обробляємо специфічні помилки від сервера
    if (err.response && err.response.data && err.response.data.message) {
      error.value = err.response.data.message;
    } else {
      error.value = `Failed to delete category: ${err.message || 'Please try again.'}`;
    }
  }
};

const viewCategoryProducts = (category) => {
  // Navigate to category view page
  router.push(`/admin/categories/${category.id}`);
};

// Watchers
watch([sortBy, sortOrder], () => {
  pagination.value.currentPage = 1;
  fetchCategories();
});

watch(() => filters.value.parentId, () => {
  pagination.value.currentPage = 1;
  fetchCategories();
});

watch(() => filters.value.productCount, () => {
  pagination.value.currentPage = 1;
  fetchCategories();
});

// Hierarchy view doesn't need special watchers anymore

// Lifecycle
onMounted(() => {
  fetchCategories();
});
</script>

<style scoped>
/* Horizontal Stats Cards */
.categories-stats-horizontal {
  display: flex;
  gap: 1.5rem;
  margin-bottom: 2rem;
  flex-wrap: wrap;
}

.stats-card {
  flex: 1;
  min-width: 200px;
  background: white;
  border-radius: 12px;
  padding: 1.5rem;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  border: 1px solid #e5e7eb;
  display: flex;
  align-items: center;
  gap: 1rem;
  transition: all 0.3s ease;
}

.stats-card:hover {
  transform: translateY(-2px);
  box-shadow: 0 4px 16px rgba(0, 0, 0, 0.15);
}

.stats-card-icon {
  width: 48px;
  height: 48px;
  border-radius: 12px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 1.5rem;
  color: white;
  flex-shrink: 0;
}

.stats-card-primary .stats-card-icon {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
}

.stats-card-info .stats-card-icon {
  background: linear-gradient(135deg, #3b82f6 0%, #1d4ed8 100%);
}

.stats-card-success .stats-card-icon {
  background: linear-gradient(135deg, #10b981 0%, #059669 100%);
}

.stats-card-warning .stats-card-icon {
  background: linear-gradient(135deg, #f59e0b 0%, #d97706 100%);
}

.stats-card-content {
  flex: 1;
}

.stats-card-value {
  font-size: 2rem;
  font-weight: 700;
  color: #1f2937;
  line-height: 1;
  margin-bottom: 0.25rem;
}

.stats-card-label {
  font-size: 0.875rem;
  color: #6b7280;
  font-weight: 500;
}

/* Horizontal Filters */
.categories-filters-horizontal {
  background: white;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  border: 1px solid #e5e7eb;
  margin-bottom: 2rem;
  overflow: hidden;
}

.filters-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 1.25rem 1.5rem;
  background: #f8fafc;
  border-bottom: 1px solid #e5e7eb;
}

.filters-title {
  font-size: 1.125rem;
  font-weight: 600;
  color: #1f2937;
  margin: 0;
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.filters-title i {
  color: #6b7280;
}

.filters-clear-btn {
  background: #ef4444;
  color: white;
  border: none;
  border-radius: 6px;
  padding: 0.5rem 1rem;
  font-size: 0.875rem;
  font-weight: 500;
  cursor: pointer;
  display: flex;
  align-items: center;
  gap: 0.5rem;
  transition: all 0.2s ease;
}

.filters-clear-btn:hover {
  background: #dc2626;
  transform: translateY(-1px);
}

.filters-content {
  padding: 1.5rem;
  display: flex;
  gap: 2rem;
  flex-wrap: wrap;
}

.filter-group {
  display: flex;
  gap: 1.5rem;
  flex-wrap: wrap;
}

.filter-group-search {
  flex: 2;
  min-width: 400px;
}

.filter-group-options {
  flex: 1;
  min-width: 300px;
}

.filter-item {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
  min-width: 150px;
}

.filter-label {
  font-size: 0.875rem;
  font-weight: 500;
  color: #374151;
}

.search-input-group {
  display: flex;
  gap: 0.5rem;
  align-items: flex-end;
}

.search-field-select {
  background: white;
  border: 1px solid #d1d5db;
  border-radius: 6px;
  padding: 0.5rem;
  font-size: 0.875rem;
  color: #374151;
  min-width: 120px;
  height: 38px;
}

.search-input-wrapper {
  position: relative;
  flex: 1;
}

.search-input {
  width: 100%;
  background: white;
  border: 1px solid #d1d5db;
  border-radius: 6px;
  padding: 0.5rem 2.5rem 0.5rem 0.75rem;
  font-size: 0.875rem;
  color: #374151;
  transition: border-color 0.2s ease;
}

.search-input:focus {
  outline: none;
  border-color: #3b82f6;
  box-shadow: 0 0 0 3px rgba(59, 130, 246, 0.1);
}

.search-input-icon {
  position: absolute;
  right: 0.75rem;
  top: 50%;
  transform: translateY(-50%);
  color: #6b7280;
  pointer-events: none;
}

.search-clear-btn {
  background: #6b7280;
  color: white;
  border: none;
  border-radius: 6px;
  padding: 0.5rem;
  cursor: pointer;
  height: 38px;
  width: 38px;
  display: flex;
  align-items: center;
  justify-content: center;
  transition: all 0.2s ease;
}

.search-clear-btn:hover {
  background: #4b5563;
}

.filter-select {
  background: white;
  border: 1px solid #d1d5db;
  border-radius: 6px;
  padding: 0.5rem 0.75rem;
  font-size: 0.875rem;
  color: #374151;
  transition: border-color 0.2s ease;
  width: 100%;
}

.filter-select:focus {
  outline: none;
  border-color: #3b82f6;
  box-shadow: 0 0 0 3px rgba(59, 130, 246, 0.1);
}

/* Responsive Design */
@media (max-width: 1024px) {
  .categories-stats-horizontal {
    grid-template-columns: repeat(2, 1fr);
  }

  .filters-content {
    flex-direction: column;
    gap: 1.5rem;
  }

  .filter-group {
    flex-direction: column;
  }

  .filter-group-search,
  .filter-group-options {
    min-width: auto;
  }
}

@media (max-width: 768px) {
  .categories-stats-horizontal {
    flex-direction: column;
  }

  .stats-card {
    min-width: auto;
  }

  .filters-header {
    flex-direction: column;
    gap: 1rem;
    align-items: flex-start;
  }

  .search-input-group {
    flex-direction: column;
    gap: 0.75rem;
  }

  .search-field-select {
    min-width: auto;
  }

  .filter-item {
    min-width: auto;
  }
}

@media (max-width: 480px) {
  .filters-content {
    padding: 1rem;
  }

  .filters-header {
    padding: 1rem;
  }

  .stats-card {
    padding: 1rem;
  }

  .stats-card-icon {
    width: 40px;
    height: 40px;
    font-size: 1.25rem;
  }

  .stats-card-value {
    font-size: 1.5rem;
  }
}

/* Pagination wrapper */
.pagination-wrapper {
  margin: 2rem 0;
  display: flex;
  justify-content: center;
}

.pagination-link,
.pagination-previous,
.pagination-next {
  display: inline-flex !important;
  align-items: center !important;
  justify-content: center !important;
  min-width: 2.5rem !important;
  height: 2.5rem !important;
  padding: 0.5rem !important;
  background: white !important;
  border: 1px solid #dbdbdb !important;
  border-radius: 4px !important;
  color: #363636 !important;
  font-size: 0.875rem !important;
  text-decoration: none !important;
  cursor: pointer !important;
  transition: all 0.2s ease !important;
}

.pagination-link:hover,
.pagination-previous:hover,
.pagination-next:hover {
  background: #f5f5f5 !important;
  border-color: #b5b5b5 !important;
}

.pagination-link.is-current {
  background: #ff7700 !important;
  border-color: #ff7700 !important;
  color: white !important;
}

.pagination-ellipsis {
  display: inline-flex !important;
  align-items: center !important;
  justify-content: center !important;
  min-width: 2.5rem !important;
  height: 2.5rem !important;
  color: #b5b5b5 !important;
}
</style>

