<template>
  <section class="catalog-section">
    <ProductGrid
      :products="products"
      :loading="loading"
      :error="error"
      :show-actions="showActions"
      :show-pagination="showPagination"
      :current-page="currentPage"
      :total-items="totalItems"
      :page-size="pageSize"
      :grid-columns="gridColumns"
      :category-slug="categorySlug"
      :empty-message="emptyMessage"
      @page-changed="$emit('page-changed', $event)"
      @product-added-to-cart="$emit('product-added-to-cart', $event)"
      @product-added-to-wishlist="$emit('product-added-to-wishlist', $event)"
      @retry="$emit('retry')"
    />
  </section>
</template>

<script>
import ProductGrid from '@/components/common/ProductGrid.vue';

export default {
  name: 'CatalogProducts',
  components: {
    ProductGrid
  },
  props: {
    products: {
      type: Array,
      default: () => []
    },
    loading: {
      type: Boolean,
      default: false
    },
    error: {
      type: String,
      default: null
    },
    showActions: {
      type: Boolean,
      default: true
    },
    showPagination: {
      type: Boolean,
      default: false
    },
    currentPage: {
      type: Number,
      default: 1
    },
    totalItems: {
      type: Number,
      default: 0
    },
    pageSize: {
      type: Number,
      default: 12
    },
    gridColumns: {
      type: Number,
      default: 4
    },
    categorySlug: {
      type: String,
      default: null
    },
    emptyMessage: {
      type: String,
      default: null
    }
  }
}
</script>

<style scoped>
.catalog-section {
  width: 100%;
}
</style>