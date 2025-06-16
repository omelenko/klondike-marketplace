<template>
  <div class="product-view">
    <!-- Loading State -->
    <div v-if="loading" class="has-text-centered py-6">
      <div class="loader is-loading"></div>
      <p class="mt-4">Loading product details...</p>
    </div>

    <!-- Error State -->
    <div v-else-if="error" class="notification is-danger">
      <strong>Error:</strong> {{ error }}
    </div>

    <!-- Product Details -->
    <div v-else-if="product" class="product-details">
      <!-- Header -->
      <div class="level mb-5">
        <div class="level-left">
          <div class="level-item">
            <button class="button" @click="goBack">
              <span class="icon">
                <i class="fas fa-arrow-left"></i>
              </span>
              <span>Back to Products</span>
            </button>
          </div>
          <div class="level-item">
            <div>
              <h1 class="title is-3">{{ product.name }}</h1>
              <p class="subtitle is-6 has-text-grey">{{ product.slug }}</p>
            </div>
          </div>
        </div>
        <div class="level-right">
          <div class="level-item">
            <div class="tags">
              <span class="tag is-large" :class="getStatusClass(product.status)">
                {{ getStatusLabel(product.status) }}
              </span>
            </div>
          </div>
        </div>
      </div>

      <!-- Main Info Grid -->
      <div class="columns">
        <!-- Left Column -->
        <div class="column is-8">
          <!-- Basic Information -->
          <div class="box">
            <h2 class="title is-5 mb-4">📋 Basic Information</h2>
            <div class="columns is-multiline">
              <div class="column is-6">
                <div class="field">
                  <label class="label">Product ID</label>
                  <div class="control">
                    <input class="input" type="text" :value="product.id" readonly>
                  </div>
                </div>
              </div>
              <div class="column is-6">
                <div class="field">
                  <label class="label">Company</label>
                  <div class="control">
                    <div class="field has-addons">
                      <div class="control is-expanded">
                        <input class="input" type="text" :value="companyName" readonly>
                      </div>
                      <div class="control">
                        <button
                          class="button is-info"
                          type="button"
                          @click="viewCompany"
                          :disabled="!currentCompany"
                          title="View company details"
                        >
                          <span class="icon">
                            <i class="fas fa-eye"></i>
                          </span>
                        </button>
                      </div>
                    </div>
                  </div>
                </div>
              </div>
              <div class="column is-12">
                <div class="field">
                  <label class="label">Name</label>
                  <div class="control">
                    <input class="input" type="text" :value="product.name" readonly>
                  </div>
                </div>
              </div>
              <div class="column is-12">
                <div class="field">
                  <label class="label">Description</label>
                  <div class="control">
                    <textarea class="textarea" :value="product.description" readonly rows="4"></textarea>
                  </div>
                </div>
              </div>
            </div>
          </div>

          <!-- Pricing & Inventory -->
          <div class="box">
            <h2 class="title is-5 mb-4">💰 Pricing & Inventory</h2>
            <div class="columns">
              <div class="column is-4">
                <div class="field">
                  <label class="label">Price</label>
                  <div class="control">
                    <input class="input" type="text" 
                           :value="`${product.priceAmount} ${product.priceCurrency}`" readonly>
                  </div>
                </div>
              </div>
              <div class="column is-4">
                <div class="field">
                  <label class="label">Stock</label>
                  <div class="control">
                    <input class="input" type="number" :value="product.stock" readonly>
                  </div>
                </div>
              </div>
              <div class="column is-4">
                <div class="field">
                  <label class="label">Category</label>
                  <div class="control">
                    <input class="input" type="text" :value="categoryName" readonly>
                  </div>
                </div>
              </div>
            </div>
          </div>

          <!-- Attributes -->
          <div class="box" v-if="parsedAttributes && Object.keys(parsedAttributes).length > 0">
            <h2 class="title is-5 mb-4">🏷️ Attributes</h2>
            <div class="table-container">
              <table class="table is-fullwidth is-striped">
                <thead>
                  <tr>
                    <th>Attribute</th>
                    <th>Values</th>
                  </tr>
                </thead>
                <tbody>
                  <tr v-for="(values, key) in parsedAttributes" :key="key">
                    <td><strong>{{ key }}</strong></td>
                    <td>
                      <span v-if="Array.isArray(values)" class="tags">
                        <span v-for="value in values" :key="value" class="tag is-light">{{ value }}</span>
                      </span>
                      <span v-else class="tag is-light">{{ values }}</span>
                    </td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>
        </div>

        <!-- Right Column -->
        <div class="column is-4">
          <!-- Product Images -->
          <div class="box">
            <h2 class="title is-5 mb-4">🖼️ Product Images</h2>

            <!-- Main Image -->
            <div v-if="productImages.length > 0" class="field">
              <label class="label">Main Image</label>
              <div class="control">
                <figure class="image is-square">
                  <img :src="mainImage?.imageUrl || productImages[0]?.imageUrl"
                       :alt="mainImage?.altText || product.name"
                       @error="handleImageError"
                       class="is-rounded">
                </figure>
              </div>
            </div>

            <!-- All Images Gallery -->
            <div v-if="productImages.length > 1" class="field">
              <label class="label">All Images ({{ productImages.length }})</label>
              <div class="columns is-multiline">
                <div v-for="image in productImages" :key="image.id" class="column is-6">
                  <div class="card">
                    <div class="card-image">
                      <figure class="image is-4by3">
                        <img :src="image.imageUrl"
                             :alt="image.altText || 'Product image'"
                             @error="handleImageError">
                      </figure>
                    </div>
                    <div class="card-content p-2">
                      <div class="level is-mobile">
                        <div class="level-left">
                          <div class="level-item">
                            <span class="tag is-small" :class="image.isMain ? 'is-primary' : 'is-light'">
                              {{ image.isMain ? 'Main' : `#${image.order}` }}
                            </span>
                          </div>
                        </div>
                        <div class="level-right">
                          <div class="level-item">
                            <span class="tag is-small is-info">{{ formatDate(image.createdAt) }}</span>
                          </div>
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
              </div>
            </div>

            <!-- Meta Image (separate from product images) -->
            <div v-if="product.metaImage" class="field">
              <label class="label">Meta Image (SEO)</label>
              <div class="control">
                <figure class="image is-128x128">
                  <img :src="product.metaImage"
                       :alt="product.name"
                       @error="handleImageError"
                       class="is-rounded">
                </figure>
              </div>
            </div>

            <!-- No Images State -->
            <div v-if="productImages.length === 0 && !product.metaImage"
                 class="has-background-light has-text-centered p-6 is-rounded">
              <span class="icon is-large has-text-grey">
                <i class="fas fa-images fa-3x"></i>
              </span>
              <p class="has-text-grey mt-2">No images available</p>
            </div>
          </div>

          <!-- Status -->
          <div class="box">
            <h2 class="title is-5 mb-4">📊 Status</h2>
            <div class="field">
              <label class="label">Product Status</label>
              <div class="control">
                <span class="tag is-large" :class="getStatusClass(product.status)">
                  {{ getStatusLabel(product.status) }}
                </span>
              </div>
            </div>
            <div v-if="product.approvedAt" class="field">
              <label class="label">Approved At</label>
              <div class="control">
                <input class="input" type="text" :value="formatDate(product.approvedAt)" readonly>
              </div>
            </div>
            <div v-if="product.approvedByUserId" class="field">
              <label class="label">Approved By</label>
              <div class="control">
                <input class="input" type="text" :value="product.approvedByUserId" readonly>
              </div>
            </div>
          </div>

          <!-- Timestamps -->
          <div class="box">
            <h2 class="title is-5 mb-4">⏰ Timestamps</h2>
            <div class="field">
              <label class="label">Created At</label>
              <div class="control">
                <input class="input" type="text" :value="formatDate(product.createdAt)" readonly>
              </div>
            </div>
            <div v-if="product.updatedAt" class="field">
              <label class="label">Updated At</label>
              <div class="control">
                <input class="input" type="text" :value="formatDate(product.updatedAt)" readonly>
              </div>
            </div>
          </div>

          <!-- SEO Meta -->
          <div class="box" v-if="product.metaTitle || product.metaDescription || product.metaImage">
            <h2 class="title is-5 mb-4">🔍 SEO Meta</h2>
            <div v-if="product.metaTitle" class="field">
              <label class="label">Meta Title</label>
              <div class="control">
                <input class="input" type="text" :value="product.metaTitle" readonly>
              </div>
            </div>
            <div v-if="product.metaDescription" class="field">
              <label class="label">Meta Description</label>
              <div class="control">
                <textarea class="textarea" :value="product.metaDescription" readonly rows="3"></textarea>
              </div>
            </div>
            <div v-if="product.metaImage" class="field">
              <label class="label">Meta Image</label>
              <div class="control">
                <figure class="image is-128x128">
                  <img :src="product.metaImage" :alt="product.name" 
                       @error="handleImageError" class="is-rounded">
                </figure>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { productsService } from '@/admin/services/products';
import { categoriesService } from '@/admin/services/categories';
import { companiesService } from '@/admin/services/companies';
import api from '@/services/api';

// Props
const props = defineProps({
  productId: {
    type: String,
    required: false
  }
});

// Route
const route = useRoute();
const router = useRouter();

// State
const product = ref(null);
const loading = ref(true);
const error = ref(null);
const companies = ref([]);
const categories = ref([]);
const productImages = ref([]);

// Get product ID from props or route
const currentProductId = computed(() => {
  return props.productId || route.params.id;
});

// Computed properties
const companyName = computed(() => {
  if (!product.value?.companyId || !companies.value.length) return 'Unknown Company';
  const company = companies.value.find(c => c.id === product.value.companyId);
  return company?.name || 'Unknown Company';
});

const categoryName = computed(() => {
  // First try to get category name from product.categoryName
  if (product.value?.categoryName) {
    // Extract only the last part of the hierarchy (Grandchild)
    // If categoryName is "Parent > Child > Grandchild", we want only "Grandchild"
    const parts = product.value.categoryName.split(' > ');
    return parts[parts.length - 1].trim();
  }

  // If categoryName is null, try to find category by ID in loaded categories
  if (product.value?.categoryId && categories.value.length > 0) {
    const category = categories.value.find(cat => cat.id === product.value.categoryId);
    return category?.name || 'Unknown Category';
  }

  return 'Unknown Category';
});

const currentCompany = computed(() => {
  if (!product.value?.companyId || !companies.value.length) return null;
  return companies.value.find(c => c.id === product.value.companyId);
});

const parsedAttributes = computed(() => {
  if (!product.value?.attributes) return {};

  try {
    if (typeof product.value.attributes === 'string') {
      return JSON.parse(product.value.attributes);
    }
    return product.value.attributes;
  } catch (e) {
    console.error('Error parsing attributes:', e);
    return {};
  }
});

const mainImage = computed(() => {
  return productImages.value.find(img => img.isMain) || productImages.value[0] || null;
});

// Methods
const getStatusClass = (status) => {
  if (!status) return 'is-light';
  const statusStr = String(status).toLowerCase();
  switch (statusStr) {
    case 'approved': case '1': return 'is-success';
    case 'pending': case '0': return 'is-warning';
    case 'rejected': case '2': return 'is-danger';
    default: return 'is-light';
  }
};

const getStatusLabel = (status) => {
  if (!status) return 'Unknown';
  const statusStr = String(status).toLowerCase();
  switch (statusStr) {
    case 'approved': case '1': return 'Approved';
    case 'pending': case '0': return 'Pending';
    case 'rejected': case '2': return 'Rejected';
    default: return 'Unknown';
  }
};

const getApprovalClass = (isApproved) => {
  return isApproved ? 'is-success' : 'is-warning';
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
      minute: '2-digit',
      second: '2-digit'
    }).format(date);
  } catch (e) {
    console.error('Error formatting date:', e, dateString);
    return dateString;
  }
};

const handleImageError = (event) => {
  event.target.src = 'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMTI4IiBoZWlnaHQ9IjEyOCIgdmlld0JveD0iMCAwIDEyOCAxMjgiIGZpbGw9Im5vbmUiIHhtbG5zPSJodHRwOi8vd3d3LnczLm9yZy8yMDAwL3N2ZyI+CjxyZWN0IHdpZHRoPSIxMjgiIGhlaWdodD0iMTI4IiBmaWxsPSIjRjVGNUY1Ii8+CjxwYXRoIGQ9Ik02NCA5NkM4MC41Njg1IDk2IDk2IDgwLjU2ODUgOTYgNjRDOTYgNDcuNDMxNSA4MC41Njg1IDMyIDY0IDMyQzQ3LjQzMTUgMzIgMzIgNDcuNDMxNSAzMiA2NEMzMiA4MC41Njg1IDQ3LjQzMTUgOTYgNjQgOTZaIiBzdHJva2U9IiNEMUQxRDEiIHN0cm9rZS13aWR0aD0iNCIgZmlsbD0ibm9uZSIvPgo8L3N2Zz4K';
};

const viewCompany = () => {
  if (currentCompany.value) {
    // Navigate to company view page
    router.push(`/admin/companies/${currentCompany.value.id}`);
  }
};

const goBack = () => {
  router.push('/admin/products');
};

// Load data
const loadProduct = async () => {
  try {
    loading.value = true;
    error.value = null;

    const response = await productsService.getProductById(currentProductId.value);
    product.value = response.data || response;

    console.log('Product loaded:', product.value);

    // Load product images
    await loadProductImages();
  } catch (err) {
    console.error('Error loading product:', err);
    error.value = err.message || 'Failed to load product';
  } finally {
    loading.value = false;
  }
};

const loadProductImages = async () => {
  try {
    const response = await api.get(`/api/admin/products/${currentProductId.value}/with-images`);

    if (response.data && response.data.success && response.data.data) {
      productImages.value = response.data.data.images || [];
      console.log('Product images loaded:', productImages.value.length);
    }
  } catch (err) {
    console.error('Error loading product images:', err);
    productImages.value = [];
  }
};

const loadCompanies = async () => {
  try {
    console.log('🏢 Loading companies for view...');
    const response = await companiesService.getCompanies({ pageSize: 200 });
    console.log('📦 Raw companies response:', response);

    // Defensive programming: ensure we always get an array
    let companiesData = [];
    if (response && response.data && Array.isArray(response.data)) {
      companiesData = response.data;
    } else if (response && response.companies && Array.isArray(response.companies)) {
      companiesData = response.companies;
    } else if (Array.isArray(response)) {
      companiesData = response;
    } else {
      console.warn('⚠️ Unexpected companies response structure:', response);
      companiesData = [];
    }

    companies.value = companiesData;
    console.log('✅ Companies loaded for view:', companies.value.length);
  } catch (err) {
    console.error('❌ Error loading companies for view:', err);
    companies.value = [];
  }
};

const loadCategories = async () => {
  try {
    console.log('🏷️ Loading categories for view...');
    const categoriesData = await productsService.getCategories({ pageSize: 1000 });
    categories.value = Array.isArray(categoriesData) ? categoriesData : [];
    console.log('✅ Categories loaded for view:', categories.value.length);
  } catch (err) {
    console.error('❌ Error loading categories for view:', err);
    categories.value = [];
  }
};

// Initialize
onMounted(async () => {
  await Promise.all([
    loadProduct(),
    loadCompanies(),
    loadCategories()
  ]);
});
</script>

<style scoped>
.product-view {
  padding: 1rem;
}

.loader {
  width: 3rem;
  height: 3rem;
  border: 4px solid #f3f3f3;
  border-top: 4px solid #3498db;
  border-radius: 50%;
  animation: spin 1s linear infinite;
}

@keyframes spin {
  0% { transform: rotate(0deg); }
  100% { transform: rotate(360deg); }
}

.box {
  margin-bottom: 1.5rem;
}

.tags .tag {
  margin-right: 0.5rem;
  margin-bottom: 0.5rem;
}

.image img {
  object-fit: cover;
}
</style>
