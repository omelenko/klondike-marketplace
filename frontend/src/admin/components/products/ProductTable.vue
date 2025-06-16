<template>
  <div class="product-table">
    <div class="table-container">
      <table class="table is-fullwidth is-striped">
        <thead>
          <tr>
            <th>Image</th>
            <th>Name</th>
            <th>Category</th>
            <th>Price</th>
            <th>Stock</th>
            <th>Status</th>
            <th>Created At</th>
            <th style="width: 140px;">Actions</th>
          </tr>
        </thead>
        <tbody v-if="!loading && products.length > 0">
          <tr v-for="product in products" :key="product.id">
            <td>
              <figure class="image is-48x48">
                <img 
                  :src="product.imageUrl || '/images/placeholder.png'" 
                  :alt="product.name"
                  class="product-thumbnail" />
              </figure>
            </td>
            <td>{{ product.name }}</td>
            <td>{{ product.categoryName || 'Unknown' }}</td>
            <td>{{ formatCurrency(product.priceAmount || product.price || product.priceValue) }}</td>
            <td>
              <span class="tag" :class="getStockClass(product.stock || product.stockQuantity || 0)">
                {{ product.stock || product.stockQuantity || 0 }}
              </span>
            </td>
            <td>
              <status-badge :status="product.status" type="product" />
            </td>
            <td>{{ formatDate(product.createdAt) }}</td>
            <td style="width: 140px;">
              <div class="buttons are-small has-addons">
                <button
                  class="button is-info is-small"
                  @click="$emit('view', product)"
                  title="View Product">
                  <span class="icon is-small"><i class="fas fa-eye"></i></span>
                </button>
                <button
                  class="button is-primary is-small"
                  @click="$emit('edit', product)"
                  title="Edit Product">
                  <span class="icon is-small"><i class="fas fa-edit"></i></span>
                </button>
                <button
                  class="button is-danger is-small"
                  @click="$emit('delete', product)"
                  title="Delete Product">
                  <span class="icon is-small"><i class="fas fa-trash"></i></span>
                </button>
              </div>
            </td>
          </tr>
        </tbody>
        <tbody v-else-if="loading">
          <tr>
            <td colspan="9" class="has-text-centered">
              <div class="loader-wrapper">
                <div class="loader is-loading"></div>
              </div>
            </td>
          </tr>
        </tbody>
        <tbody v-else>
          <tr>
            <td colspan="9" class="has-text-centered">
              No products found.
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<script setup>
import StatusBadge from '@/admin/components/common/StatusBadge.vue';

const props = defineProps({
  products: {
    type: Array,
    required: true
  },
  categories: {
    type: Array,
    default: () => []
  },
  loading: {
    type: Boolean,
    default: false
  }
});

defineEmits(['view', 'edit', 'delete']);

const formatCurrency = (value) => {
  if (!value || isNaN(value)) return '₴0.00';

  return new Intl.NumberFormat('uk-UA', {
    style: 'currency',
    currency: 'UAH',
    minimumFractionDigits: 2
  }).format(value);
};

const formatDate = (dateString) => {
  if (!dateString) return 'N/A';
  try {
    // Handle backend date format: "2025-06-02 20:35:40.231835+03"
    const date = new Date(dateString);
    return new Intl.DateTimeFormat('uk-UA', {
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
      hour: '2-digit',
      minute: '2-digit'
    }).format(date);
  } catch (e) {
    console.error('Error formatting date:', e, dateString);
    return dateString;
  }
};

// Function to get category name by ID
const getCategoryName = (categoryId) => {
  if (!categoryId || !props.categories || props.categories.length === 0) {
    return 'Unknown';
  }

  // Recursive function to search in nested categories
  const findCategory = (categories, id) => {
    for (const category of categories) {
      if (category.id === id) {
        return category.name;
      }
      if (category.children && category.children.length > 0) {
        const found = findCategory(category.children, id);
        if (found) return found;
      }
    }
    return null;
  };

  return findCategory(props.categories, categoryId) || 'Unknown';
};

// Function to get display category name with logging
// Removed - using direct categoryName in template

// Function to get stock level class
const getStockClass = (stock) => {
  const stockValue = parseInt(stock) || 0;

  if (stockValue <= 0) {
    return 'is-danger'; // Out of stock
  } else if (stockValue <= 10) {
    return 'is-warning'; // Low stock
  } else {
    return 'is-success'; // In stock
  }
};

// Functions available in template automatically
</script>

<style scoped>
.product-thumbnail {
  object-fit: cover;
  width: 48px;
  height: 48px;
  border-radius: 4px;
}

.loader-wrapper {
  padding: 2rem;
  display: flex;
  justify-content: center;
}

.loader {
  height: 80px;
  width: 80px;
}
</style>
