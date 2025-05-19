<template>
  <div class="card mb-4">
    <div class="card-content">
      <div class="columns is-multiline">
        <!-- Basic Filters -->
        <div class="column is-6">
          <div class="field">
            <label class="label">Search</label>
            <div class="control has-icons-left">
              <input
                class="input"
                type="text"
                placeholder="Name, email, username..."
                v-model="filters.search">
              <span class="icon is-small is-left">
                <i class="fas fa-search"></i>
              </span>
            </div>
          </div>
        </div>
        <div class="column is-6">
          <div class="field">
            <label class="label">Role</label>
            <div class="control">
              <div class="select is-fullwidth">
                <select v-model="filters.role">
                  <option value="">All Roles</option>
                  <option value="Admin">Admin</option>
                  <option value="Seller">Seller</option>
                  <option value="Buyer">Buyer</option>
                  <option value="Moderator">Moderator</option>
                </select>
              </div>
            </div>
          </div>
        </div>

        <!-- Filter Actions -->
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
                @click="applyFilters">
                Apply Filters
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { reactive, ref, watch, nextTick } from 'vue';

const emit = defineEmits(['filter-changed']);

// Filter state
const filters = reactive({
  search: '',
  role: ''
});

// Apply filters
const applyFilters = () => {
  emitCleanFilters();
};

// Reset filters
const resetFilters = () => {
  filters.search = '';
  filters.role = '';

  emitCleanFilters();
};

// Helper function to emit clean filters
const emitCleanFilters = () => {
  // Create a clean filter object (remove null/empty values)
  const cleanFilters = {};

  Object.entries(filters).forEach(([key, value]) => {
    if (value !== null && value !== undefined && value !== '') {
      cleanFilters[key] = value;
    }
  });

  console.log('🔍 Emitting clean filters:', JSON.stringify(cleanFilters));

  // If role is present, log it specifically
  if (cleanFilters.role) {
    console.log('🔑 Role filter value:', cleanFilters.role);

    // Ensure role is exactly as selected in the dropdown
    // This is critical for the backend to process it correctly
    console.log('🔒 Role filter case preserved:', cleanFilters.role);
  }

  // Create a fresh object to ensure reactivity
  const freshFilters = JSON.parse(JSON.stringify(cleanFilters));

  // Emit the clean filters
  console.log('📣 Emitting filter-changed event with:', JSON.stringify(freshFilters));

  // Use nextTick to ensure Vue's reactivity system has processed any pending updates
  nextTick(() => {
    emit('filter-changed', freshFilters);
    console.log('✅ Filter-changed event emitted');
  });
};

// Watch for changes in filter fields with debounce
const debounceTimeout = 300; // 300ms debounce - faster response
let debounceTimer = null;

const debouncedEmit = () => {
  clearTimeout(debounceTimer);
  debounceTimer = setTimeout(() => {
    console.log('Debounce timer expired, emitting filters');
    emitCleanFilters();
  }, debounceTimeout);
};

// Watch each filter field for changes
watch(() => filters.search, () => debouncedEmit());
watch(() => filters.role, () => debouncedEmit());
</script>

<style scoped>
.mb-4 {
  margin-bottom: 1.5rem;
}

.button.is-text {
  text-decoration: none;
  padding: 0.5rem;
  height: auto;
  border-radius: 4px;
}

.button.is-text:hover {
  background-color: rgba(0, 0, 0, 0.05);
}

/* Smooth transition for advanced filters */
.column {
  transition: all 0.3s ease;
}

/* Filter buttons styling */
.field.is-grouped-right {
  justify-content: flex-end;
}
</style>
