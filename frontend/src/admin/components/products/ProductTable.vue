<template>
  <div class="product-table">
    <div class="table-container">
      <table class="table is-fullwidth is-hoverable">
        <thead>
          <tr>
            <th class="hide-mobile">ID</th>
            <th class="image-cell">Image</th>
            <th>Name</th>
            <th class="hide-mobile">Category</th>
            <th>Price</th>
            <th>Stock</th>
            <th>Status</th>
            <th class="text-right">Actions</th>
          </tr>
        </thead>
        <tbody v-if="!loading && products.length > 0">
          <tr v-for="product in products" :key="product.id">
            <td class="hide-mobile text-visible">{{ product.id }}</td>
            <td class="image-cell">
              <figure class="image is-48x48 mx-auto">
                <img
                  :src="product.imageUrl || '/images/placeholder.png'"
                  :alt="product.name"
                  class="product-thumbnail" />
              </figure>
            </td>
            <td>
              <div class="product-name">{{ product.name }}</div>
              <div class="product-sku" v-if="product.sku">SKU: {{ product.sku }}</div>
            </td>
            <td class="hide-mobile text-medium-dark">{{ product.category || 'Uncategorized' }}</td>
            <td class="align-middle price-value">{{ formatCurrency(product.price) }}</td>
            <td class="align-middle text-center">
              <span
                class="tag"
                :class="getStockClass(product.stock)">
                {{ product.stock }}
              </span>
            </td>
            <td class="align-middle">
              <status-badge :status="product.status" />
            </td>
            <td class="align-middle">
              <div class="buttons are-small">
                <button
                  class="button is-info"
                  @click="$emit('view', product)"
                  title="View">
                  <span class="icon"><i class="fas fa-eye"></i></span>
                </button>
                <button
                  class="button is-primary"
                  @click="$emit('edit', product)"
                  title="Edit">
                  <span class="icon"><i class="fas fa-edit"></i></span>
                </button>
                <button
                  class="button is-danger"
                  @click="$emit('delete', product)"
                  title="Delete">
                  <span class="icon"><i class="fas fa-trash"></i></span>
                </button>
              </div>
            </td>
          </tr>
        </tbody>
        <tbody v-else-if="loading">
          <tr>
            <td colspan="8" class="has-text-centered py-6">
              <div class="loader-wrapper">
                <div class="loader is-loading"></div>
              </div>
              <p class="mt-3 loading-text text-medium-dark">Loading products...</p>
            </td>
          </tr>
        </tbody>
        <tbody v-else>
          <tr>
            <td colspan="8" class="has-text-centered py-6">
              <span class="icon is-large">
                <i class="fas fa-box fa-2x"></i>
              </span>
              <p class="mt-3 empty-text text-medium-dark">No products found.</p>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<script setup>
import StatusBadge from '@/components/admin/common/StatusBadge.vue';

defineProps({
  products: {
    type: Array,
    required: true
  },
  loading: {
    type: Boolean,
    default: false
  }
});

defineEmits(['view', 'edit', 'delete']);

const formatCurrency = (value) => {
  return new Intl.NumberFormat('en-US', {
    style: 'currency',
    currency: 'USD'
  }).format(value);
};

// Get stock class based on stock level
const getStockClass = (stock) => {
  if (stock <= 0) {
    return 'is-danger';
  } else if (stock <= 5) {
    return 'is-warning';
  } else {
    return 'is-success';
  }
};
</script>

<style scoped>
/* Most styles are now in admin-layout-fixes.css */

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
</style>
