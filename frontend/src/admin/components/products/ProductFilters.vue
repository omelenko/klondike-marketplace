<template>
  <div class="box mb-4">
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
              @input="debounceSearch">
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
                <option v-for="category in categories" :key="category.id" :value="category.id">
                  {{ category.name }}
                </option>
              </select>
            </div>
          </div>
        </div>
      </div>
      
      <div class="column is-3">
        <div class="field">
          <label class="label">Price Range</label>
          <div class="columns is-mobile">
            <div class="column is-6">
              <input 
                class="input" 
                type="number" 
                placeholder="Min" 
                v-model.number="filters.minPrice">
            </div>
            <div class="column is-6">
              <input 
                class="input" 
                type="number" 
                placeholder="Max" 
                v-model.number="filters.maxPrice">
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
                <option value="">All</option>
                <option value="active">Active</option>
                <option value="inactive">Inactive</option>
                <option value="out_of_stock">Out of Stock</option>
              </select>
            </div>
          </div>
        </div>
      </div>
    </div>
    
    <div class="columns">
      <div class="column is-12">
        <div class="buttons is-right">
          <button class="button is-light" @click="resetFilters">
            <span class="icon"><i class="fas fa-undo"></i></span>
            <span>Reset</span>
          </button>
          <button class="button is-primary" @click="applyFilters">
            <span class="icon"><i class="fas fa-filter"></i></span>
            <span>Apply Filters</span>
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue';
import { productsService } from '@/admin/services/products';

const emit = defineEmits(['filter-changed']);

// Filter state
const filters = reactive({
  search: '',
  categoryId: '',
  minPrice: null,
  maxPrice: null,
  status: ''
});

// Categories for dropdown
const categories = ref([]);

// Fetch categories
const fetchCategories = async () => {
  try {
    const response = await productsService.getCategories();
    categories.value = response;
  } catch (error) {
    console.error('Error fetching categories:', error);
  }
};

// Apply filters
const applyFilters = () => {
  // Create a clean filter object (remove null/empty values)
  const cleanFilters = {};
  
  Object.entries(filters).forEach(([key, value]) => {
    if (value !== null && value !== '') {
      cleanFilters[key] = value;
    }
  });
  
  emit('filter-changed', cleanFilters);
};

// Reset filters
const resetFilters = () => {
  filters.search = '';
  filters.categoryId = '';
  filters.minPrice = null;
  filters.maxPrice = null;
  filters.status = '';
  
  emit('filter-changed', {});
};

// Debounce search to avoid too many requests
let searchTimeout;
const debounceSearch = () => {
  clearTimeout(searchTimeout);
  searchTimeout = setTimeout(() => {
    applyFilters();
  }, 500);
};

onMounted(() => {
  fetchCategories();
});
</script>

<style scoped>
.mb-4 {
  margin-bottom: 1.5rem;
}
</style>
