<template>
  <div class="product-form">
    <div class="level">
      <div class="level-left">
        <div class="level-item">
          <h1 class="title">{{ isEditMode ? 'Edit Product' : 'Add Product' }}</h1>
        </div>
      </div>
      <div class="level-right">
        <div class="level-item">
          <router-link to="/admin/products" class="button is-light">
            <span class="icon">
              <i class="fas fa-arrow-left"></i>
            </span>
            <span>Back to Products</span>
          </router-link>
        </div>
      </div>
    </div>

    <div v-if="loading" class="has-text-centered py-6">
      <span class="icon is-large">
        <i class="fas fa-spinner fa-pulse fa-2x"></i>
      </span>
      <p class="mt-2">Loading product data...</p>
    </div>
    <div v-else-if="error" class="notification is-danger">
      <button class="delete" @click="error = null"></button>
      {{ error }}
    </div>
    <div v-else>
      <form @submit.prevent="saveProduct">
        <div class="columns">
          <!-- Main Product Information -->
          <div class="column is-8">
            <div class="card">
              <div class="card-header">
                <p class="card-header-title">Product Information</p>
              </div>
              <div class="card-content">
                <div class="field">
                  <label class="label">Product Name*</label>
                  <div class="control">
                    <input
                      class="input"
                      type="text"
                      v-model="product.name"
                      required
                      placeholder="Enter product name">
                  </div>
                </div>

                <div class="field">
                  <label class="label">Description*</label>
                  <div class="control">
                    <textarea
                      class="textarea"
                      v-model="product.description"
                      required
                      placeholder="Enter product description"
                      rows="5"></textarea>
                  </div>
                </div>

                <div class="columns">
                  <div class="column is-6">
                    <div class="field">
                      <label class="label">SKU</label>
                      <div class="control">
                        <input
                          class="input"
                          type="text"
                          v-model="product.sku"
                          placeholder="Enter product SKU">
                      </div>
                    </div>
                  </div>
                  <div class="column is-6">
                    <div class="field">
                      <label class="label">Slug</label>
                      <div class="control">
                        <input
                          class="input"
                          type="text"
                          v-model="product.slug"
                          placeholder="Enter product slug">
                      </div>
                      <p class="help">Leave empty to auto-generate from name</p>
                    </div>
                  </div>
                </div>
              </div>
            </div>

            <!-- Pricing and Inventory -->
            <div class="card mt-4">
              <div class="card-header">
                <p class="card-header-title">Pricing & Inventory</p>
              </div>
              <div class="card-content">
                <div class="columns">
                  <div class="column is-4">
                    <div class="field">
                      <label class="label">Price*</label>
                      <div class="control has-icons-left">
                        <input
                          class="input"
                          type="number"
                          v-model="product.price"
                          required
                          min="0"
                          step="0.01"
                          placeholder="0.00">
                        <span class="icon is-small is-left">
                          <i class="fas fa-hryvnia"></i>
                        </span>
                      </div>
                    </div>
                  </div>
                  <div class="column is-4">
                    <div class="field">
                      <label class="label">Compare at Price</label>
                      <div class="control has-icons-left">
                        <input
                          class="input"
                          type="number"
                          v-model="product.compareAtPrice"
                          min="0"
                          step="0.01"
                          placeholder="0.00">
                        <span class="icon is-small is-left">
                          <i class="fas fa-hryvnia"></i>
                        </span>
                      </div>
                    </div>
                  </div>
                  <div class="column is-4">
                    <div class="field">
                      <label class="label">Cost Price</label>
                      <div class="control has-icons-left">
                        <input
                          class="input"
                          type="number"
                          v-model="product.costPrice"
                          min="0"
                          step="0.01"
                          placeholder="0.00">
                        <span class="icon is-small is-left">
                          <i class="fas fa-hryvnia"></i>
                        </span>
                      </div>
                    </div>
                  </div>
                </div>

                <div class="columns">
                  <div class="column is-4">
                    <div class="field">
                      <label class="label">Stock*</label>
                      <div class="control">
                        <input
                          class="input"
                          type="number"
                          v-model="product.stock"
                          required
                          min="0"
                          step="1"
                          placeholder="0">
                      </div>
                    </div>
                  </div>
                  <div class="column is-4">
                    <div class="field">
                      <label class="label">Low Stock Threshold</label>
                      <div class="control">
                        <input
                          class="input"
                          type="number"
                          v-model="product.lowStockThreshold"
                          min="0"
                          step="1"
                          placeholder="5">
                      </div>
                    </div>
                  </div>
                  <div class="column is-4">
                    <div class="field">
                      <label class="label">Weight (kg)</label>
                      <div class="control">
                        <input
                          class="input"
                          type="number"
                          v-model="product.weight"
                          min="0"
                          step="0.01"
                          placeholder="0.00">
                      </div>
                    </div>
                  </div>
                </div>
              </div>
            </div>

            <!-- Product Images -->
            <div class="card mt-4">
              <div class="card-header">
                <p class="card-header-title">Product Images</p>
              </div>
              <div class="card-content">
                <div class="file is-boxed is-centered mb-4">
                  <label class="file-label">
                    <input
                      class="file-input"
                      type="file"
                      accept="image/*"
                      multiple
                      @change="handleImageUpload">
                    <span class="file-cta">
                      <span class="file-icon">
                        <i class="fas fa-upload"></i>
                      </span>
                      <span class="file-label">
                        Choose images to upload
                      </span>
                    </span>
                  </label>
                </div>

                <div v-if="uploadingImages" class="has-text-centered mb-4">
                  <span class="icon is-large">
                    <i class="fas fa-spinner fa-pulse fa-2x"></i>
                  </span>
                  <p class="mt-2">Uploading images...</p>
                </div>

                <div v-if="product.images && product.images.length > 0" class="product-images">
                  <div
                    v-for="(image, index) in product.images"
                    :key="index"
                    class="product-image-item">
                    <div class="image-container">
                      <img :src="image.url" alt="Product image">
                      <div class="image-actions">
                        <button
                          type="button"
                          class="button is-small is-primary"
                          :class="{ 'is-outlined': !image.isMain }"
                          @click="setMainImage(index)"
                          title="Set as main image">
                          <span class="icon is-small">
                            <i class="fas fa-star"></i>
                          </span>
                        </button>
                        <button
                          type="button"
                          class="button is-small is-danger"
                          @click="removeImage(index)"
                          title="Remove image">
                          <span class="icon is-small">
                            <i class="fas fa-trash"></i>
                          </span>
                        </button>
                      </div>
                    </div>
                    <div class="image-info">
                      <span v-if="image.isMain" class="tag is-primary">Main</span>
                    </div>
                  </div>
                </div>
                <div v-else class="has-text-centered">
                  <p>No images uploaded yet</p>
                </div>
              </div>
            </div>
          </div>

          <!-- Sidebar -->
          <div class="column is-4">
            <!-- Status and Visibility -->
            <div class="card">
              <div class="card-header">
                <p class="card-header-title">Status & Visibility</p>
              </div>
              <div class="card-content">
                <div class="field">
                  <label class="label">Status</label>
                  <div class="control">
                    <div class="select is-fullwidth">
                      <select v-model="product.status">
                        <option value="active">Active</option>
                        <option value="inactive">Inactive</option>
                        <option value="draft">Draft</option>
                      </select>
                    </div>
                  </div>
                </div>

                <div class="field">
                  <label class="label">Visibility</label>
                  <div class="control">
                    <label class="checkbox">
                      <input type="checkbox" v-model="product.isFeatured">
                      Featured product
                    </label>
                  </div>
                </div>

                <div class="field">
                  <label class="label">Publish Date</label>
                  <div class="control">
                    <input
                      class="input"
                      type="date"
                      v-model="product.publishDate">
                  </div>
                </div>
              </div>
            </div>

            <!-- Organization -->
            <div class="card mt-4">
              <div class="card-header">
                <p class="card-header-title">Organization</p>
              </div>
              <div class="card-content">
                <div class="field">
                  <label class="label">Category*</label>
                  <div class="control">
                    <div class="select is-fullwidth">
                      <select v-model="product.categoryId" required>
                        <option value="" disabled>Select a category</option>
                        <option
                          v-for="category in categories"
                          :key="category.id"
                          :value="category.id">
                          {{ category.name }}
                        </option>
                      </select>
                    </div>
                  </div>
                </div>

                <div class="field">
                  <label class="label">Tags</label>
                  <div class="control">
                    <input
                      class="input"
                      type="text"
                      v-model="tagsInput"
                      placeholder="Enter tags separated by commas">
                  </div>
                </div>

                <div v-if="product.tags && product.tags.length > 0" class="tags-container">
                  <span
                    v-for="(tag, index) in product.tags"
                    :key="index"
                    class="tag is-primary is-medium">
                    {{ tag }}
                    <button
                      class="delete is-small"
                      type="button"
                      @click="removeTag(index)"></button>
                  </span>
                </div>
              </div>
            </div>

            <!-- Actions -->
            <div class="card mt-4">
              <div class="card-content">
                <div class="field is-grouped">
                  <div class="control is-expanded">
                    <button
                      type="submit"
                      class="button is-primary is-fullwidth"
                      :class="{ 'is-loading': saving }">
                      {{ isEditMode ? 'Update Product' : 'Create Product' }}
                    </button>
                  </div>
                  <div class="control">
                    <router-link
                      to="/admin/products"
                      class="button is-light">
                      Cancel
                    </router-link>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </form>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted, watch } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { productsService } from '@/admin/services/products';
import { categoriesService } from '@/admin/services/categories';
import { useToast } from '@/composables/useToast';

const route = useRoute();
const router = useRouter();

// Get toast functionality
const { showToast } = useToast();

// State
const loading = ref(false);
const saving = ref(false);
const error = ref(null);
const categories = ref([]);
const uploadingImages = ref(false);
const tagsInput = ref('');

// Product data
const product = reactive({
  name: '',
  description: '',
  sku: '',
  slug: '',
  price: 0,
  compareAtPrice: null,
  costPrice: null,
  stock: 0,
  lowStockThreshold: 5,
  weight: null,
  status: 'active',
  isFeatured: false,
  publishDate: new Date().toISOString().split('T')[0],
  categoryId: '',
  tags: [],
  images: []
});

// Computed properties
const isEditMode = computed(() => !!route.params.id);
const productId = computed(() => route.params.id);

// Watch tags input
watch(tagsInput, (newValue) => {
  if (newValue.includes(',')) {
    const tags = newValue.split(',').map(tag => tag.trim()).filter(tag => tag);
    product.tags = [...new Set([...product.tags, ...tags])];
    tagsInput.value = '';
  }
});

// Fetch product data if in edit mode
const fetchProduct = async () => {
  if (!isEditMode.value) return;

  loading.value = true;
  error.value = null;

  try {
    console.log(`Fetching product with ID: ${productId.value}`);
    const data = await productsService.getProductById(productId.value);
    console.log('Product data received:', data);

    // Update product data
    Object.keys(product).forEach(key => {
      if (data[key] !== undefined) {
        product[key] = data[key];
      }
    });

    // Handle price if it comes as an object with amount property
    if (data.price && typeof data.price === 'object' && data.price.amount !== undefined) {
      product.price = data.price.amount;
    }

    // Handle tags if they come as a string
    if (typeof data.tags === 'string') {
      product.tags = data.tags.split(',').map(tag => tag.trim()).filter(tag => tag);
    }

    // Ensure images is an array
    if (!Array.isArray(product.images)) {
      product.images = [];
    }

    // If product has a slug object with value property, extract it
    if (data.slug && typeof data.slug === 'object' && data.slug.value) {
      product.slug = data.slug.value;
    }

  } catch (err) {
    console.error('Error fetching product:', err);
    error.value = 'Failed to load product data. Please try again.';
    showToast('Failed to load product data', 'error');
  } finally {
    loading.value = false;
  }
};

// Fetch categories
const fetchCategories = async () => {
  try {
    console.log('Fetching categories');
    const response = await categoriesService.getCategories();
    console.log('Categories response:', response);

    if (response && response.categories) {
      categories.value = response.categories;
    } else if (Array.isArray(response)) {
      // Handle case where API returns array directly
      categories.value = response;
    } else {
      console.warn('Unexpected categories response format:', response);
      categories.value = [];
    }
  } catch (err) {
    console.error('Error fetching categories:', err);
    showToast('Failed to load categories', 'error');
  }
};

// Handle image upload
const handleImageUpload = async (event) => {
  const files = event.target.files;
  if (!files.length) return;

  uploadingImages.value = true;
  error.value = null;

  try {
    for (const file of files) {
      if (!file.type.startsWith('image/')) {
        console.warn(`Skipping non-image file: ${file.name}`);
        continue;
      }

      console.log(`Processing image file: ${file.name}`);

      if (isEditMode.value) {
        // Upload to server if in edit mode
        console.log(`Uploading image for product ${productId.value}`);
        const response = await productsService.uploadProductImage(productId.value, file);
        console.log('Image upload response:', response);

        if (response && response.image) {
          product.images.push(response.image);
          showToast('Image uploaded successfully', 'success');
        } else if (response && response.id) {
          // Handle case where API returns image ID directly
          product.images.push({
            id: response.id,
            url: response.url || URL.createObjectURL(file),
            isMain: product.images.length === 0
          });
          showToast('Image uploaded successfully', 'success');
        }
      } else {
        // Just create a local URL for preview if in create mode
        const imageUrl = URL.createObjectURL(file);
        product.images.push({
          url: imageUrl,
          file: file,
          isMain: product.images.length === 0 // First image is main by default
        });
      }
    }

    // Clear the input
    event.target.value = '';
  } catch (err) {
    console.error('Error uploading images:', err);
    error.value = 'Failed to upload images. Please try again.';
    showToast('Failed to upload images: ' + (err.message || 'Unknown error'), 'error');
  } finally {
    uploadingImages.value = false;
  }
};

// Set main image
const setMainImage = async (index) => {
  // Update local state first for immediate UI feedback
  product.images.forEach((image, i) => {
    image.isMain = i === index;
  });

  if (isEditMode.value && product.images[index].id) {
    try {
      console.log(`Setting image ${product.images[index].id} as main for product ${productId.value}`);
      await productsService.setMainProductImage(productId.value, product.images[index].id);
      showToast('Main image updated successfully', 'success');
    } catch (err) {
      console.error('Error setting main image:', err);
      showToast('Failed to set main image: ' + (err.message || 'Unknown error'), 'error');

      // Revert the UI change on error
      const previousMainIndex = product.images.findIndex(img => img.isMain && img.id !== product.images[index].id);
      if (previousMainIndex !== -1) {
        product.images.forEach((image, i) => {
          image.isMain = i === previousMainIndex;
        });
      }
    }
  }
};

// Remove image
const removeImage = async (index) => {
  const image = product.images[index];

  if (isEditMode.value && image.id) {
    try {
      console.log(`Deleting image with ID: ${image.id}`);
      await productsService.deleteProductImage(image.id);
      showToast('Image deleted successfully', 'success');
    } catch (err) {
      console.error('Error deleting image:', err);
      showToast('Failed to delete image: ' + (err.message || 'Unknown error'), 'error');
      return;
    }
  }

  // Remove from array
  product.images.splice(index, 1);

  // If we removed the main image, set the first image as main
  if (image.isMain && product.images.length > 0) {
    product.images[0].isMain = true;

    if (isEditMode.value && product.images[0].id) {
      try {
        console.log(`Setting image ${product.images[0].id} as main for product ${productId.value}`);
        await productsService.setMainProductImage(productId.value, product.images[0].id);
        showToast('Main image updated successfully', 'success');
      } catch (err) {
        console.error('Error setting main image:', err);
        showToast('Failed to set main image: ' + (err.message || 'Unknown error'), 'error');
      }
    }
  }
};

// Remove tag
const removeTag = (index) => {
  product.tags.splice(index, 1);
};

// Save product
const saveProduct = async () => {
  saving.value = true;
  error.value = null;

  try {
    // Add any remaining tags from input
    if (tagsInput.value.trim()) {
      const tags = tagsInput.value.split(',').map(tag => tag.trim()).filter(tag => tag);
      product.tags = [...new Set([...product.tags, ...tags])];
      tagsInput.value = '';
    }

    // Prepare product data
    const productData = { ...product };

    // Format data for API
    // Convert price to number if it's a string
    if (typeof productData.price === 'string') {
      productData.price = parseFloat(productData.price);
    }

    // Convert stock to number if it's a string
    if (typeof productData.stock === 'string') {
      productData.stock = parseInt(productData.stock, 10);
    }

    // Handle images for new product
    if (!isEditMode.value) {
      // Remove the actual File objects before sending to API
      delete productData.images;
    }

    console.log('Saving product data:', productData);

    let savedProduct;
    let newProductId;

    if (isEditMode.value) {
      // Update existing product
      console.log(`Updating product with ID: ${productId.value}`);
      savedProduct = await productsService.updateProduct(productId.value, productData);
      console.log('Product updated successfully:', savedProduct);
      showToast('Product updated successfully', 'success');
    } else {
      // Create new product
      console.log('Creating new product');
      savedProduct = await productsService.createProduct(productData);
      console.log('Product created successfully:', savedProduct);
      showToast('Product created successfully', 'success');

      // Get the new product ID
      if (savedProduct.id) {
        newProductId = savedProduct.id;
      } else if (savedProduct.product && savedProduct.product.id) {
        newProductId = savedProduct.product.id;
      }

      // Upload images if any
      if (product.images.length > 0 && newProductId) {
        console.log(`Uploading ${product.images.length} images for new product ${newProductId}`);
        for (const image of product.images) {
          if (image.file) {
            try {
              await productsService.uploadProductImage(newProductId, image.file);
            } catch (uploadErr) {
              console.error('Error uploading image:', uploadErr);
              showToast('Some images could not be uploaded', 'warning');
            }
          }
        }
      }
    }

    // Redirect to product list
    router.push('/admin/products');
  } catch (err) {
    console.error('Error saving product:', err);
    error.value = 'Failed to save product. Please check your input and try again.';
    showToast('Failed to save product: ' + (err.message || 'Unknown error'), 'error');
  } finally {
    saving.value = false;
  }
};

// Lifecycle hooks
onMounted(() => {
  fetchCategories();
  fetchProduct();
});
</script>

<style scoped>
.product-form {
  padding: 1rem;
}

.title {
  margin-bottom: 1.5rem;
}

.mt-2 {
  margin-top: 0.5rem;
}

.mt-4 {
  margin-top: 1.5rem;
}

.mb-4 {
  margin-bottom: 1.5rem;
}

.py-6 {
  padding-top: 3rem;
  padding-bottom: 3rem;
}

.product-images {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(150px, 1fr));
  gap: 1rem;
}

.product-image-item {
  display: flex;
  flex-direction: column;
}

.image-container {
  position: relative;
  padding-top: 100%; /* 1:1 Aspect Ratio */
  overflow: hidden;
  border-radius: 4px;
  border: 1px solid #dbdbdb;
}

.image-container img {
  position: absolute;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.image-actions {
  position: absolute;
  top: 0;
  right: 0;
  display: flex;
  gap: 0.25rem;
  padding: 0.25rem;
  background-color: rgba(255, 255, 255, 0.8);
  border-bottom-left-radius: 4px;
}

.image-info {
  margin-top: 0.5rem;
  text-align: center;
}

.tags-container {
  display: flex;
  flex-wrap: wrap;
  gap: 0.5rem;
  margin-top: 0.5rem;
}

.button.is-primary {
  background-color: #ff7700;
}

.button.is-primary:hover {
  background-color: #e66a00;
}

.button.is-primary.is-outlined {
  background-color: transparent;
  border-color: #ff7700;
  color: #ff7700;
}

.button.is-primary.is-outlined:hover {
  background-color: #ff7700;
  color: white;
}

.tag.is-primary {
  background-color: #ff7700;
}
</style>
