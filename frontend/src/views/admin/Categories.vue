<template>
  <div>
    <div class="notification is-info is-light" v-if="loading">
      <p>Loading categories...</p>
    </div>

    <div class="notification is-danger is-light" v-if="error">
      <p>{{ error }}</p>
      <button class="button is-small is-danger mt-2" @click="fetchCategories">Retry</button>
    </div>

    <!-- Toolbar -->
    <div class="level">
      <div class="level-left">
        <div class="level-item">
          <div class="field has-addons">
            <div class="control">
              <input class="input" type="text" placeholder="Search categories..." v-model="searchQuery" @input="handleSearch">
            </div>
            <div class="control">
              <button class="button is-info" @click="fetchCategories">
                <span class="icon">
                  <i class="fas fa-search"></i>
                </span>
              </button>
            </div>
          </div>
        </div>
      </div>
      <div class="level-right">
        <div class="level-item">
          <button class="button is-primary" @click="showAddModal = true">
            <span class="icon"><i class="fas fa-plus"></i></span>
            <span>Add Category</span>
          </button>
        </div>
      </div>
    </div>

    <!-- Categories Table -->
    <div class="box">
      <table class="table is-fullwidth is-striped is-hoverable">
        <thead>
          <tr>
            <th>ID</th>
            <th>Name</th>
            <th>Slug</th>
            <th>Products</th>
            <th>Created</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="category in categories" :key="category.id">
            <td>{{ category.id }}</td>
            <td>{{ category.name }}</td>
            <td>{{ category.slug }}</td>
            <td>{{ category.productCount || 0 }}</td>
            <td>{{ formatDate(category.createdAt) }}</td>
            <td>
              <div class="buttons are-small">
                <button class="button is-info" @click="editCategory(category)">
                  <span class="icon"><i class="fas fa-edit"></i></span>
                </button>
                <button class="button is-danger" @click="confirmDelete(category)">
                  <span class="icon"><i class="fas fa-trash"></i></span>
                </button>
              </div>
            </td>
          </tr>
          <tr v-if="categories.length === 0">
            <td colspan="6" class="has-text-centered">No categories found</td>
          </tr>
        </tbody>
      </table>
    </div>

    <!-- Pagination -->
    <nav class="pagination is-centered" role="navigation" aria-label="pagination" v-if="totalPages > 1">
      <a class="pagination-previous" :disabled="currentPage === 1" @click="changePage(currentPage - 1)">Previous</a>
      <a class="pagination-next" :disabled="currentPage === totalPages" @click="changePage(currentPage + 1)">Next</a>
      <ul class="pagination-list">
        <li v-for="item in paginationItems" :key="item.value">
          <a
            v-if="item.type === 'page'"
            class="pagination-link"
            :class="{ 'is-current': currentPage === item.value }"
            @click="changePage(item.value)"
          >
            {{ item.value }}
          </a>
          <span v-else class="pagination-ellipsis">&hellip;</span>
        </li>
      </ul>
    </nav>

    <!-- Add/Edit Category Modal -->
    <div class="modal" :class="{ 'is-active': showAddModal || showEditModal }">
      <div class="modal-background" @click="closeModals"></div>
      <div class="modal-card">
        <header class="modal-card-head">
          <p class="modal-card-title">{{ showEditModal ? 'Edit Category' : 'Add Category' }}</p>
          <button class="delete" aria-label="close" @click="closeModals"></button>
        </header>
        <section class="modal-card-body">
          <div class="notification is-danger is-light" v-if="error">
            <p>{{ error }}</p>
          </div>

          <div class="field">
            <label class="label">Name</label>
            <div class="control">
              <input class="input" type="text" placeholder="Category name" v-model="categoryForm.name" @input="generateSlug">
            </div>
          </div>

          <div class="field">
            <label class="label">Slug</label>
            <div class="control">
              <input
                class="input"
                :class="{ 'is-danger': slugError }"
                type="text"
                placeholder="category-slug"
                v-model="categoryForm.slug"
                @input="validateSlug">
            </div>
            <p class="help" :class="{ 'is-danger': slugError }">
              {{ slugError ? slugError : 'URL-friendly version of the name. Leave blank to auto-generate.' }}
            </p>
          </div>

          <div class="field">
            <label class="label">Description</label>
            <div class="control">
              <textarea class="textarea" placeholder="Category description" v-model="categoryForm.description"></textarea>
            </div>
          </div>
        </section>
        <footer class="modal-card-foot">
          <button class="button is-success" @click="saveCategory" :disabled="formSubmitting">
            <span class="icon" v-if="formSubmitting">
              <i class="fas fa-spinner fa-spin"></i>
            </span>
            <span>Save</span>
          </button>
          <button class="button" @click="closeModals">Cancel</button>
        </footer>
      </div>
    </div>

    <!-- Delete Confirmation Modal -->
    <div class="modal" :class="{ 'is-active': showDeleteModal }">
      <div class="modal-background" @click="showDeleteModal = false"></div>
      <div class="modal-card">
        <header class="modal-card-head">
          <p class="modal-card-title">Confirm Delete</p>
          <button class="delete" aria-label="close" @click="showDeleteModal = false"></button>
        </header>
        <section class="modal-card-body">
          <div class="notification is-danger is-light" v-if="error">
            <p>{{ error }}</p>
          </div>

          <p>Are you sure you want to delete the category "{{ categoryToDelete?.name }}"?</p>
          <p v-if="categoryToDelete?.productCount > 0" class="has-text-danger">
            Warning: This category contains {{ categoryToDelete?.productCount }} products.
            Deleting it may affect these products.
          </p>
        </section>
        <footer class="modal-card-foot">
          <button class="button is-danger" @click="deleteCategory" :disabled="formSubmitting">
            <span class="icon" v-if="formSubmitting">
              <i class="fas fa-spinner fa-spin"></i>
            </span>
            <span>Delete</span>
          </button>
          <button class="button" @click="showDeleteModal = false">Cancel</button>
        </footer>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, watch } from 'vue';
import categoryService from '../../services/category.service';

// State
const loading = ref(false);
const error = ref(null);
const categories = ref([]);
const searchQuery = ref('');
const currentPage = ref(1);
const itemsPerPage = ref(10);
const totalItems = ref(0);
const showAddModal = ref(false);
const showEditModal = ref(false);
const showDeleteModal = ref(false);
const formSubmitting = ref(false);
const slugError = ref('');
const categoryToDelete = ref(null);
const categoryForm = ref({
  id: null,
  name: '',
  slug: '',
  description: ''
});

// Computed
const totalPages = computed(() => Math.ceil(totalItems.value / itemsPerPage.value));

const paginationItems = computed(() => {
  const items = [];
  const maxVisiblePages = 5;

  if (totalPages.value <= maxVisiblePages) {
    // Show all pages if there are few
    for (let i = 1; i <= totalPages.value; i++) {
      items.push({ type: 'page', value: i });
    }
  } else {
    // Always show first page
    items.push({ type: 'page', value: 1 });

    // Calculate range around current page
    let startPage = Math.max(2, currentPage.value - 1);
    let endPage = Math.min(totalPages.value - 1, currentPage.value + 1);

    // Adjust if at the beginning
    if (currentPage.value <= 2) {
      endPage = Math.min(totalPages.value - 1, maxVisiblePages - 1);
    }

    // Adjust if at the end
    if (currentPage.value >= totalPages.value - 1) {
      startPage = Math.max(2, totalPages.value - maxVisiblePages + 2);
    }

    // Add ellipsis before middle pages if needed
    if (startPage > 2) {
      items.push({ type: 'ellipsis' });
    }

    // Add middle pages
    for (let i = startPage; i <= endPage; i++) {
      items.push({ type: 'page', value: i });
    }

    // Add ellipsis after middle pages if needed
    if (endPage < totalPages.value - 1) {
      items.push({ type: 'ellipsis' });
    }

    // Always show last page
    items.push({ type: 'page', value: totalPages.value });
  }

  return items;
});

// Auto-generate slug when name changes
watch(() => categoryForm.value.name, (newName) => {
  // Only auto-generate if slug is empty or user hasn't manually edited it
  if (!categoryForm.value.slug) {
    categoryForm.value.slug = slugify(newName);
  }
});

// Methods
const fetchCategories = async () => {
  loading.value = true;
  error.value = null;

  try {
    const response = await categoryService.getAll({
      filter: searchQuery.value,
      page: currentPage.value,
      pageSize: itemsPerPage.value,
      orderBy: 'name',
      descending: false
    });

    categories.value = response.data.items || [];
    totalItems.value = response.data.totalCount || 0;
  } catch (err) {
    console.error('Error fetching categories:', err);
    error.value = 'Failed to load categories. Please try again.';

    // Use mock data as fallback
    categories.value = [
      { id: '1', name: 'Electronics', slug: 'electronics', productCount: 25, description: 'Electronic devices and gadgets' },
      { id: '2', name: 'Audio', slug: 'audio', productCount: 15, description: 'Audio equipment and accessories' },
      { id: '3', name: 'Wearables', slug: 'wearables', productCount: 10, description: 'Wearable technology and devices' },
      { id: '4', name: 'Photography', slug: 'photography', productCount: 8, description: 'Cameras and photography equipment' },
      { id: '5', name: 'Gaming', slug: 'gaming', productCount: 12, description: 'Gaming consoles and accessories' },
      { id: '6', name: 'Accessories', slug: 'accessories', productCount: 30, description: 'Various accessories for devices' },
      { id: '7', name: 'Storage', slug: 'storage', productCount: 5, description: 'Storage solutions and devices' }
    ];
    totalItems.value = categories.value.length;
  } finally {
    loading.value = false;
  }
};

const handleSearch = () => {
  currentPage.value = 1;
  fetchCategories();
};

const changePage = (page) => {
  currentPage.value = page;
  fetchCategories();
};

const formatDate = (date) => {
  if (!date) return 'N/A';

  const dateObj = date instanceof Date ? date : new Date(date);

  return new Intl.DateTimeFormat('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric'
  }).format(dateObj);
};

// Validate slug
const validateSlug = () => {
  if (!categoryForm.value.slug) {
    slugError.value = '';
    return true;
  }

  if (!isValidSlug(categoryForm.value.slug)) {
    slugError.value = 'Slug can only contain lowercase letters, numbers, and hyphens.';
    return false;
  }

  slugError.value = '';
  return true;
};

const slugify = (text) => {
  return text
    .toString()
    .toLowerCase()
    .replace(/\s+/g, '-')           // Replace spaces with -
    .replace(/[^\w\-]+/g, '')       // Remove all non-word chars
    .replace(/\-\-+/g, '-')         // Replace multiple - with single -
    .replace(/^-+/, '')             // Trim - from start of text
    .replace(/-+$/, '');            // Trim - from end of text
};

const isValidSlug = (slug) => {
  return /^[a-z0-9]+(?:-[a-z0-9]+)*$/.test(slug);
};

const editCategory = (category) => {
  categoryForm.value = { ...category };
  showEditModal.value = true;
};

const confirmDelete = (category) => {
  categoryToDelete.value = category;
  showDeleteModal.value = true;
};

const deleteCategory = async () => {
  if (!categoryToDelete.value) return;

  formSubmitting.value = true;
  error.value = null;

  try {
    await categoryService.delete(categoryToDelete.value.id);
    showDeleteModal.value = false;
    categoryToDelete.value = null;
    fetchCategories();
  } catch (err) {
    console.error('Error deleting category:', err);
    error.value = 'Failed to delete category. Please try again.';

    if (err.response && err.response.data && err.response.data.message) {
      error.value = err.response.data.message;
    }
  } finally {
    formSubmitting.value = false;
  }
};

const saveCategory = async () => {
  // Validate form before saving
  if (!categoryForm.value.name) {
    error.value = 'Name is required';
    return;
  }

  // If slug is empty, generate it from the name
  if (!categoryForm.value.slug) {
    categoryForm.value.slug = slugify(categoryForm.value.name);
  }

  // Validate slug
  if (!validateSlug()) {
    error.value = 'Please fix the slug format issues before saving';
    return;
  }

  formSubmitting.value = true;
  error.value = null;

  try {
    if (categoryForm.value.id) {
      // Update existing category
      await categoryService.update(categoryForm.value.id, categoryForm.value);
    } else {
      // Create new category
      await categoryService.create(categoryForm.value);
    }

    closeModals();
    fetchCategories();
  } catch (err) {
    console.error('Error saving category:', err);
    error.value = 'Failed to save category. Please try again.';

    if (err.response && err.response.data && err.response.data.message) {
      error.value = err.response.data.message;
    }

    if (err.response && err.response.status === 409) {
      slugError.value = 'This slug is already in use. Please choose another one.';
    }
  } finally {
    formSubmitting.value = false;
  }
};

const closeModals = () => {
  showAddModal.value = false;
  showEditModal.value = false;
  categoryForm.value = {
    id: null,
    name: '',
    slug: '',
    description: ''
  };
  slugError.value = '';
};

// Fetch data when component is mounted
onMounted(() => {
  fetchCategories();
});
</script>

<style scoped>
.level {
  margin-bottom: 1.5rem;
}

.table-container {
  overflow-x: auto;
}

.pagination {
  margin-top: 1.5rem;
}

.buttons {
  justify-content: flex-start;
}

.modal-card {
  width: 80%;
  max-width: 600px;
}

.notification {
  margin-bottom: 1.5rem;
}

.mt-2 {
  margin-top: 0.5rem;
}
</style>
