<template>
  <error-boundary>
    <div class="category-list">
      <div class="level">
        <div class="level-left">
          <div class="level-item">
            <h1 class="title">Categories</h1>
          </div>
        </div>
        <div class="level-right">
          <div class="level-item">
            <router-link to="/admin/categories/create" class="button is-primary">
              <span class="icon">
                <i class="fas fa-plus"></i>
              </span>
              <span>Add Category</span>
            </router-link>
          </div>
        </div>
      </div>

      <!-- Filters -->
      <div class="card mb-4 filter-box">
        <div class="card-content">
          <div class="columns">
            <div class="column is-4">
              <div class="field">
                <label class="label">Search</label>
                <div class="control has-icons-left">
                  <input
                    class="input"
                    type="text"
                    placeholder="Search categories..."
                    v-model="filters.search"
                    @input="debouncedSearch">
                  <span class="icon is-small is-left">
                    <i class="fas fa-search"></i>
                  </span>
                </div>
              </div>
            </div>
            <div class="column is-4">
              <div class="field">
                <label class="label">Parent Category</label>
                <div class="control">
                  <div class="select is-fullwidth">
                    <select v-model="filters.parentId" @change="fetchCategories">
                      <option value="">All Categories</option>
                      <option value="null">Root Categories Only</option>
                      <option
                        v-for="category in parentCategories"
                        :key="category.id"
                        :value="category.id">
                        {{ category.name }}
                      </option>
                    </select>
                  </div>
                </div>
              </div>
            </div>
            <div class="column is-4">
              <div class="field">
                <label class="label">Sort By</label>
                <div class="control">
                  <div class="select is-fullwidth">
                    <select v-model="sortBy" @change="fetchCategories">
                      <option value="name">Name</option>
                      <option value="createdAt">Date Created</option>
                      <option value="updatedAt">Date Updated</option>
                      <option value="productCount">Product Count</option>
                    </select>
                  </div>
                </div>
              </div>
            </div>
          </div>

          <div class="filter-buttons">
            <button
              class="button is-light"
              @click="resetFilters"
              type="button">
              <span class="icon"><i class="fas fa-undo"></i></span>
              <span>Reset</span>
            </button>
            <button
              class="button is-primary"
              @click="fetchCategories"
              :class="{ 'is-loading': loading }"
              type="button">
              <span class="icon"><i class="fas fa-filter"></i></span>
              <span>Apply Filters</span>
            </button>
          </div>
        </div>
      </div>

      <!-- View Options -->
      <div class="view-options mb-4">
        <div class="buttons has-addons">
          <button
            class="button"
            :class="{ 'is-primary': viewMode === 'list' }"
            @click="viewMode = 'list'">
            <span class="icon">
              <i class="fas fa-list"></i>
            </span>
            <span>List View</span>
          </button>
          <button
            class="button"
            :class="{ 'is-primary': viewMode === 'tree' }"
            @click="viewMode = 'tree'">
            <span class="icon">
              <i class="fas fa-sitemap"></i>
            </span>
            <span>Tree View</span>
          </button>
        </div>
      </div>

      <!-- Categories Content -->
      <div class="card">
        <div class="card-content">
          <!-- Loading Skeleton -->
          <category-skeleton
            v-if="loading && !categories.length"
            :view-mode="viewMode"
            :count="5" />

          <!-- Error State -->
          <div v-else-if="error" class="has-text-centered py-6">
            <span class="icon is-large has-text-danger">
              <i class="fas fa-exclamation-triangle fa-2x"></i>
            </span>
            <p class="mt-2 has-text-danger has-text-weight-bold">{{ error }}</p>
            <div class="mt-4">
              <button class="button is-primary" @click="fetchCategories">
                <span class="icon">
                  <i class="fas fa-sync-alt"></i>
                </span>
                <span>Try Again</span>
              </button>
            </div>
          </div>

          <!-- Empty State -->
          <div v-else-if="!categories.length" class="has-text-centered py-6">
            <span class="icon is-large">
              <i class="fas fa-folder-open fa-2x"></i>
            </span>
            <p class="mt-2">No categories found</p>
            <p class="mt-2">Create your first category to organize your products</p>
            <div class="mt-4">
              <router-link to="/admin/categories/create" class="button is-primary">
                <span class="icon">
                  <i class="fas fa-plus"></i>
                </span>
                <span>Add Category</span>
              </router-link>
            </div>
          </div>

          <!-- Content -->
          <div v-else>
          <!-- List View -->
          <div v-if="viewMode === 'list'" class="table-container">
            <table class="table is-fullwidth is-hoverable">
              <thead>
                <tr>
                  <th>Image</th>
                  <th>Name</th>
                  <th>Parent</th>
                  <th>Products</th>
                  <th>Slug</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="category in categories" :key="category.id">
                  <td class="image-cell">
                    <figure class="image is-48x48">
                      <img
                        :src="category.image || 'https://via.placeholder.com/48'"
                        :alt="category.name"
                        @error="handleImageError">
                    </figure>
                  </td>
                  <td>{{ category.name }}</td>
                  <td>{{ getParentName(category.parentId) }}</td>
                  <td>{{ category.productCount || 0 }}</td>
                  <td>{{ category.slug }}</td>
                  <td>
                    <div class="buttons are-small">
                      <router-link
                        :to="`/admin/categories/${category.id}`"
                        class="button is-info"
                        title="View">
                        <span class="icon is-small">
                          <i class="fas fa-eye"></i>
                        </span>
                      </router-link>
                      <router-link
                        :to="`/admin/categories/${category.id}/edit`"
                        class="button is-primary"
                        title="Edit">
                        <span class="icon is-small">
                          <i class="fas fa-edit"></i>
                        </span>
                      </router-link>
                      <button
                        class="button is-danger"
                        @click="confirmDelete(category)"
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

          <!-- Tree View -->
          <div v-else-if="viewMode === 'tree'" class="category-tree">
            <div v-if="categoryTree.length === 0" class="has-text-centered py-4">
              <p>No category hierarchy to display</p>
            </div>
            <div v-else class="tree-container">
              <ul class="tree-root">
                <li v-for="category in categoryTree" :key="category.id" class="tree-item">
                  <div class="tree-node">
                    <div class="node-content">
                      <span class="icon" @click="toggleNode(category.id)">
                        <i
                          v-if="category.children && category.children.length > 0"
                          class="fas"
                          :class="expandedNodes.includes(category.id) ? 'fa-chevron-down' : 'fa-chevron-right'">
                        </i>
                        <i v-else class="fas fa-circle fa-xs"></i>
                      </span>
                      <figure class="image is-24x24 mr-2">
                        <img
                          :src="category.image || 'https://via.placeholder.com/24'"
                          :alt="category.name"
                          @error="handleImageError">
                      </figure>
                      <span class="node-name">{{ category.name }}</span>
                      <span class="node-count">({{ category.productCount || 0 }})</span>
                    </div>
                    <div class="node-actions">
                      <div class="buttons are-small">
                        <router-link
                          :to="`/admin/categories/${category.id}`"
                          class="button is-info is-small"
                          title="View">
                          <span class="icon is-small">
                            <i class="fas fa-eye"></i>
                          </span>
                        </router-link>
                        <router-link
                          :to="`/admin/categories/${category.id}/edit`"
                          class="button is-primary is-small"
                          title="Edit">
                          <span class="icon is-small">
                            <i class="fas fa-edit"></i>
                          </span>
                        </router-link>
                        <button
                          class="button is-danger is-small"
                          @click="confirmDelete(category)"
                          title="Delete">
                          <span class="icon is-small">
                            <i class="fas fa-trash"></i>
                          </span>
                        </button>
                      </div>
                    </div>
                  </div>
                  <div v-if="expandedNodes.includes(category.id) && category.children && category.children.length > 0">
                    <category-tree-node
                      :categories="category.children"
                      :expanded-nodes="expandedNodes"
                      @toggle-node="toggleNode"
                      @delete-category="confirmDelete" />
                  </div>
                </li>
              </ul>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Delete Confirmation Modal -->
    <confirm-dialog
      :is-open="showDeleteModal"
      title="Delete Category"
      :message="`Are you sure you want to delete '${categoryToDelete?.name}'? This may affect products in this category.`"
      confirm-text="Delete"
      cancel-text="Cancel"
      @confirm="deleteCategory"
      @cancel="cancelDelete" />
  </div>
  </error-boundary>
</template>

<script setup>
import { ref, reactive, onMounted, onUnmounted, computed, watch, inject } from 'vue';
import { useStore } from 'vuex';
import { categoriesService } from '@/admin/services/categories';
import ConfirmDialog from '@/admin/components/common/ConfirmDialog.vue';
import CategoryTreeNode from '@/admin/components/categories/CategoryTreeNode.vue';
import CategorySkeleton from '@/admin/components/categories/CategorySkeleton.vue';
import ErrorBoundary from '@/components/ErrorBoundary.vue';

// Store
const store = useStore();

// Error boundary
const errorBoundary = inject('errorBoundary', {
  setError: () => {},
  clearError: () => {}
});

// State
const categories = ref([]);
const loading = ref(false);
const error = ref(null);
const viewMode = ref('list');
const showDeleteModal = ref(false);
const categoryToDelete = ref(null);
const expandedNodes = ref([]);
const searchTimeout = ref(null);

// Filters
const filters = reactive({
  search: '',
  parentId: ''
});

// Computed properties
const parentCategories = computed(() => {
  return categories.value.filter(category => !category.parentId);
});

const categoryTree = computed(() => {
  if (viewMode.value !== 'tree') return [];

  // Build tree structure
  const tree = [];
  const map = {};

  // First pass: create map of categories by ID
  categories.value.forEach(category => {
    map[category.id] = { ...category, children: [] };
  });

  // Second pass: build tree structure
  categories.value.forEach(category => {
    const node = map[category.id];

    if (category.parentId && map[category.parentId]) {
      // This is a child node, add to parent's children
      map[category.parentId].children.push(node);
    } else {
      // This is a root node
      tree.push(node);
    }
  });

  return tree;
});

// Debounced search
const debouncedSearch = () => {
  // Clear any existing timeout
  if (searchTimeout.value) {
    clearTimeout(searchTimeout.value);
  }

  // Set a new timeout
  searchTimeout.value = setTimeout(() => {
    fetchCategories();
    searchTimeout.value = null;
  }, 300); // 300ms debounce
};

// Fetch categories using Vuex store
const fetchCategories = async () => {
  try {
    // Clear any error
    errorBoundary.clearError();
    error.value = null;

    // Set loading state
    loading.value = true;

    // Fetch categories from store
    const response = await store.dispatch('categories/fetchCategories', filters);

    if (response && response.categories) {
      categories.value = response.categories;
    } else {
      categories.value = [];
    }
  } catch (err) {
    console.error('Error fetching categories:', err);

    // Set local error state for component-level error display
    error.value = err.message || 'Failed to load categories. Please try again.';

    // Only set error boundary for non-404 errors (to avoid full-page error)
    if (!err.originalError || err.originalError.response?.status !== 404) {
      errorBoundary.setError(err);
    }

    categories.value = [];
  } finally {
    loading.value = false;
  }
};

// Fetch category tree using Vuex store
const fetchCategoryTree = async () => {
  if (viewMode.value !== 'tree') return;

  try {
    // Clear any error
    errorBoundary.clearError();
    error.value = null;

    // Fetch tree from store
    const tree = await store.dispatch('categories/fetchCategoryTree');

    if (tree) {
      // Expand all root nodes by default
      tree.forEach(node => {
        if (node.children && node.children.length > 0) {
          expandedNodes.value.push(node.id);
        }
      });
    }
  } catch (err) {
    console.error('Error fetching category tree:', err);

    // Set local error state for component-level error display
    error.value = err.message || 'Failed to load category tree. Please try again.';

    // Only set error boundary for non-404 errors (to avoid full-page error)
    if (!err.originalError || err.originalError.response?.status !== 404) {
      errorBoundary.setError(err);
    }
  }
};

// Reset filters
const resetFilters = () => {
  filters.search = '';
  filters.parentId = '';
  fetchCategories();
};

// Get parent category name
const getParentName = (parentId) => {
  if (!parentId) return 'None';

  const parent = categories.value.find(c => c.id === parentId);
  return parent ? parent.name : 'Unknown';
};

// Handle image error
const handleImageError = (event) => {
  event.target.src = 'https://via.placeholder.com/48?text=No+Image';
};

// Toggle tree node
const toggleNode = (categoryId) => {
  const index = expandedNodes.value.indexOf(categoryId);
  if (index === -1) {
    expandedNodes.value.push(categoryId);
  } else {
    expandedNodes.value.splice(index, 1);
  }
};

// Confirm delete
const confirmDelete = (category) => {
  categoryToDelete.value = category;
  showDeleteModal.value = true;
};

// Delete category
const deleteCategory = async () => {
  if (!categoryToDelete.value) return;

  try {
    // Clear any error
    errorBoundary.clearError();

    // Delete category using store
    await store.dispatch('categories/deleteCategory', categoryToDelete.value.id);

    // Remove from local list
    categories.value = categories.value.filter(c => c.id !== categoryToDelete.value.id);

    showDeleteModal.value = false;
    categoryToDelete.value = null;
  } catch (error) {
    console.error('Error deleting category:', error);
    errorBoundary.setError(error);
  }
};

// Cancel delete
const cancelDelete = () => {
  showDeleteModal.value = false;
  categoryToDelete.value = null;
};

// Watch for view mode changes
watch(viewMode, (newMode) => {
  if (newMode === 'tree') {
    fetchCategoryTree();
  }
});

// Lifecycle hooks
onMounted(() => {
  // Fetch initial data
  fetchCategories();
});

// Clean up resources when component is unmounted
onUnmounted(() => {
  // Clear any pending timeouts
  if (searchTimeout.value) {
    clearTimeout(searchTimeout.value);
  }
});
</script>

<style scoped>
.category-list {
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

.mr-2 {
  margin-right: 0.5rem;
}

.py-4 {
  padding-top: 2rem;
  padding-bottom: 2rem;
}

.py-6 {
  padding-top: 3rem;
  padding-bottom: 3rem;
}

.image-cell {
  width: 60px;
}

.table th {
  font-weight: 600;
  color: #363636;
  background-color: #f9f9f5;
}

.button.is-primary {
  background-color: #ff7700;
}

.button.is-primary:hover {
  background-color: #e66a00;
}

.tree-container {
  padding: 1rem;
}

.tree-root {
  list-style: none;
  padding: 0;
  margin: 0;
}

.tree-item {
  margin-bottom: 0.5rem;
}

.tree-node {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0.5rem;
  border-radius: 4px;
  transition: background-color 0.2s;
}

.tree-node:hover {
  background-color: #f5f5f5;
}

.node-content {
  display: flex;
  align-items: center;
}

.node-name {
  font-weight: 500;
  margin-right: 0.5rem;
}

.node-count {
  color: #7a7a7a;
  font-size: 0.9rem;
}

.node-actions {
  opacity: 0;
  transition: opacity 0.2s;
}

.tree-node:hover .node-actions {
  opacity: 1;
}
</style>
