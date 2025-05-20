<template>
  <div class="category-table">
    <div class="table-container">
      <table class="table is-fullwidth is-hoverable">
        <thead>
          <tr>
            <th class="hide-mobile">ID</th>
            <th>Name</th>
            <th>Slug</th>
            <th class="hide-mobile">Description</th>
            <th>Products</th>
            <th class="text-right">Actions</th>
          </tr>
        </thead>
        <tbody v-if="!loading && categories.length > 0">
          <tr v-for="category in categories" :key="category.id">
            <td class="hide-mobile text-visible">{{ category.id }}</td>
            <td class="text-visible">{{ category.name }}</td>
            <td class="text-medium-dark">{{ category.slug }}</td>
            <td class="hide-mobile">{{ truncateText(category.description, 50) }}</td>
            <td class="text-center">{{ category.productCount || 0 }}</td>
            <td class="align-middle">
              <div class="buttons are-small">
                <button
                  class="button is-info"
                  @click="$emit('view', category)"
                  title="View">
                  <span class="icon"><i class="fas fa-eye"></i></span>
                </button>
                <button
                  class="button is-primary"
                  @click="$emit('edit', category)"
                  title="Edit">
                  <span class="icon"><i class="fas fa-edit"></i></span>
                </button>
                <button
                  class="button is-danger"
                  @click="$emit('delete', category)"
                  :disabled="category.productCount > 0"
                  title="Delete">
                  <span class="icon"><i class="fas fa-trash"></i></span>
                </button>
              </div>
            </td>
          </tr>
        </tbody>
        <tbody v-else-if="loading">
          <tr>
            <td colspan="6" class="has-text-centered py-6">
              <div class="loader-wrapper">
                <div class="loader is-loading"></div>
              </div>
              <p class="mt-3 loading-text text-medium-dark">Loading categories...</p>
            </td>
          </tr>
        </tbody>
        <tbody v-else>
          <tr>
            <td colspan="6" class="has-text-centered py-6">
              <span class="icon is-large">
                <i class="fas fa-folder fa-2x"></i>
              </span>
              <p class="mt-3 empty-text text-medium-dark">No categories found.</p>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<script setup>
defineProps({
  categories: {
    type: Array,
    required: true
  },
  loading: {
    type: Boolean,
    default: false
  }
});

defineEmits(['view', 'edit', 'delete']);

const truncateText = (text, maxLength) => {
  if (!text) return '';
  return text.length > maxLength ? text.substring(0, maxLength) + '...' : text;
};
</script>

<style scoped>
/* Most styles are now in admin-layout-fixes.css and admin-table-text.css */

.loader-wrapper {
  padding: var(--space-6, 1.5rem);
  display: flex;
  justify-content: center;
}

.loader {
  height: 80px;
  width: 80px;
}

.py-6 {
  padding-top: 3rem;
  padding-bottom: 3rem;
}

.mt-3 {
  margin-top: var(--space-3, 0.75rem);
}

.text-center {
  text-align: center !important;
}
</style>
