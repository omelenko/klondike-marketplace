<template>
  <div class="admin-page-container">
    <!-- Loading State -->
    <div v-if="loading" class="admin-loading-state">
      <div class="admin-loading-spinner">
        <i class="fas fa-spinner fa-spin"></i>
      </div>
      <p class="admin-loading-text">Loading product data...</p>
    </div>

    <!-- Error State -->
    <div v-else-if="error" class="admin-error-state">
      <AdminCard variant="danger" title="Error Loading Product">
        <div class="admin-error-content">
          <i class="fas fa-exclamation-triangle admin-error-icon"></i>
          <p class="admin-error-message">{{ error }}</p>
          <button class="admin-btn admin-btn-primary" @click="loadProduct">
            <i class="fas fa-redo"></i>
            Try Again
          </button>
        </div>
      </AdminCard>
    </div>

    <!-- Form Content -->
    <div v-else-if="isMounted" class="admin-page-content">
      <!-- Header -->
      <AdminProductHeader 
        :mode="isCreate ? 'create' : 'edit'"
        :product="formData"
        :title="isCreate ? 'Create New Product' : `Edit Product: ${formData.name || 'Untitled'}`"
        :subtitle="isCreate ? 'Add a new product to your catalog' : 'Update product information and settings'"
        :can-save="canSave"
        :can-create="canCreate"
        :saving="saving"
        :creating="saving && isCreate"
        @save="handleSubmit"
        @create="handleSubmit"
      />

      <!-- Form Content -->
      <form @submit.prevent="handleSubmit" class="admin-form">
        <div class="admin-form-grid">
          <!-- Basic Information Section -->
          <AdminFormSection 
            title="Basic Information" 
            description="Enter the core product details"
            variant="card"
            :required="true"
          >
            <div class="admin-form-row" v-if="formData && !loading">
              <div class="admin-form-col">
                <EnhancedCompanySelector
                  :model-value="formData.companyId"
                  @update:model-value="(value) => formData.companyId = value"
                  label="Company"
                  placeholder="Select company..."
                  :required="true"
                  :error-message="errors.companyId || ''"
                  help-text="Select the company that owns this product"
                  @change="handleCompanyChange"
                />
              </div>
              <div class="admin-form-col">
                <EnhancedCategorySelector
                  :model-value="formData.categoryId"
                  @update:model-value="(value) => formData.categoryId = value"
                  label="Category"
                  placeholder="Select category..."
                  :required="true"
                  :error-message="errors.categoryId || ''"
                  help-text="Choose the most appropriate category"
                  @change="handleCategoryChange"
                />
              </div>
            </div>

            <div class="admin-form-row" v-if="formData">
              <div class="admin-form-col">
                <label class="admin-form-label admin-form-label--required">Product Name</label>
                <input
                  v-model="formData.name"
                  type="text"
                  class="admin-form-input"
                  :class="{ 'admin-form-input--error': errors.name }"
                  placeholder="Enter product name"
                  required
                  @input="handleNameChange"
                />
                <div v-if="errors.name" class="admin-form-error">
                  <i class="fas fa-exclamation-triangle"></i>
                  {{ errors.name }}
                </div>
              </div>
            </div>

            <div class="admin-form-row">
              <div class="admin-form-col">
                <label class="admin-form-label">Product Slug</label>
                <input
                  v-model="formData.slug"
                  type="text"
                  class="admin-form-input"
                  :class="{ 'admin-form-input--error': errors.slug }"
                  placeholder="Auto-generated from name"
                  @input="handleSlugChange"
                />
                <div v-if="errors.slug" class="admin-form-error">
                  <i class="fas fa-exclamation-triangle"></i>
                  {{ errors.slug }}
                </div>
                <div class="admin-form-help">
                  Leave empty to auto-generate from product name
                </div>
              </div>
            </div>

            <div class="admin-form-row">
              <div class="admin-form-col">
                <label class="admin-form-label">Description</label>
                <textarea
                  v-model="formData.description"
                  class="admin-form-textarea"
                  :class="{ 'admin-form-textarea--error': errors.description }"
                  placeholder="Enter product description"
                  rows="4"
                ></textarea>
                <div v-if="errors.description" class="admin-form-error">
                  <i class="fas fa-exclamation-triangle"></i>
                  {{ errors.description }}
                </div>
              </div>
            </div>
          </AdminFormSection>

          <!-- Pricing & Inventory Section -->
          <AdminFormSection 
            title="Pricing & Inventory" 
            description="Set product pricing and stock information"
            variant="card"
          >
            <div class="admin-form-row">
              <div class="admin-form-col admin-form-col--half">
                <label class="admin-form-label admin-form-label--required">Price</label>
                <div class="admin-input-group">
                  <input
                    v-model="formData.priceAmount"
                    type="number"
                    step="0.01"
                    min="0"
                    class="admin-form-input"
                    :class="{ 'admin-form-input--error': errors.priceAmount }"
                    placeholder="0.00"
                    required
                  />
                  <select
                    v-model="formData.priceCurrency"
                    class="admin-form-select admin-form-select--addon"
                  >
                    <option value="UAH">UAH</option>
                    <option value="USD">USD</option>
                    <option value="EUR">EUR</option>
                  </select>
                </div>
                <div v-if="errors.priceAmount" class="admin-form-error">
                  <i class="fas fa-exclamation-triangle"></i>
                  {{ errors.priceAmount }}
                </div>
              </div>
              
              <div class="admin-form-col admin-form-col--half">
                <label class="admin-form-label">Stock Quantity</label>
                <input
                  v-model="formData.stock"
                  type="number"
                  min="0"
                  class="admin-form-input"
                  :class="{ 'admin-form-input--error': errors.stock }"
                  placeholder="0"
                />
                <div v-if="errors.stock" class="admin-form-error">
                  <i class="fas fa-exclamation-triangle"></i>
                  {{ errors.stock }}
                </div>
                <div class="admin-form-help">
                  Number of items available in stock
                </div>
              </div>
            </div>
          </AdminFormSection>

          <!-- Product Attributes Section -->
          <AdminFormSection 
            title="Product Attributes" 
            description="Add custom attributes like color, size, material, etc."
            variant="card"
          >
            <EnhancedProductAttributesEditor
              v-model="formData.attributes"
              @update:model-value="handleAttributesChange"
            />
          </AdminFormSection>

          <!-- Product Images Section -->
          <AdminFormSection
            title="Product Images"
            description="Upload and manage product images"
            variant="card"
          >
            <ProductImagesManager
              ref="productImagesManager"
              :product-id="productId"
              :images="formData.images || []"
              :is-create="false"
              @images-updated="handleImagesUpdated"
              @main-image-changed="handleMainImageChanged"
              @image-uploaded="handleImageUploaded"
              @image-deleted="handleImageDeleted"
              @pending-images-changed="handlePendingImagesChanged"
            />
          </AdminFormSection>

          <!-- Meta Image Section -->
          <AdminFormSection
            title="Meta Image (SEO)"
            description="Upload a meta image for SEO and social media sharing"
            variant="card"
          >
            <EntityMetaImageManager
              ref="metaImageManager"
              entity-type="product"
              :entity-id="productId"
              :current-image="formData.metaImage"
              :social-preview-title="formData.name || 'Product Name'"
              :social-preview-description="formData.metaDescription || formData.description || 'Product Description'"
              :social-preview-url="`https://marketplace.com/products/${formData.slug || productId}`"
              :local-mode="isCreate"
              @meta-image-uploaded="handleMetaImageUploaded"
              @meta-image-removed="handleMetaImageDeleted"
              @meta-image-changed="handlePendingMetaImageChanged"
            />
          </AdminFormSection>

          <!-- SEO & Metadata Section -->
          <AdminFormSection 
            title="SEO & Metadata" 
            description="Optimize your product for search engines"
            variant="card"
          >
            <div class="admin-form-row">
              <div class="admin-form-col">
                <label class="admin-form-label">Meta Title</label>
                <input
                  v-model="formData.metaTitle"
                  type="text"
                  class="admin-form-input"
                  :class="{ 'admin-form-input--error': errors.metaTitle }"
                  placeholder="SEO title for search engines"
                  maxlength="60"
                />
                <div class="admin-form-help">
                  <span :class="getTitleLengthClass(formData.metaTitle)">
                    {{ (formData.metaTitle || '').length }}/60 characters
                  </span>
                </div>
              </div>
            </div>

            <div class="admin-form-row">
              <div class="admin-form-col">
                <label class="admin-form-label">Meta Description</label>
                <textarea
                  v-model="formData.metaDescription"
                  class="admin-form-textarea"
                  :class="{ 'admin-form-textarea--error': errors.metaDescription }"
                  placeholder="Brief description for search engine results"
                  rows="3"
                  maxlength="160"
                ></textarea>
                <div class="admin-form-help">
                  <span :class="getDescriptionLengthClass(formData.metaDescription)">
                    {{ (formData.metaDescription || '').length }}/160 characters
                  </span>
                </div>
              </div>
            </div>


          </AdminFormSection>
        </div>
      </form>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, watch, onMounted, onBeforeUnmount, onUnmounted, nextTick } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import AdminCard from '../common/AdminCard.vue';
import AdminFormSection from '../common/AdminFormSection.vue';
import AdminProductHeader from './AdminProductHeader.vue';
import EnhancedCompanySelector from './EnhancedCompanySelector.vue';
import EnhancedCategorySelector from './EnhancedCategorySelector.vue';
import EnhancedProductAttributesEditor from './EnhancedProductAttributesEditor.vue';
import ProductImagesManager from './ProductImagesManager.vue';
import EntityMetaImageManager from '../common/EntityMetaImageManager.vue';
import { productsService } from '../../services/products.js';

// Props
const props = defineProps({
  productId: {
    type: [String, Number],
    default: null
  },
  isCreate: {
    type: Boolean,
    default: false
  }
});

// Emits
const emit = defineEmits(['save', 'cancel', 'created', 'updated']);

// Router
const route = useRoute();
const router = useRouter();

// Reactive data
const loading = ref(false);
const saving = ref(false);
const error = ref(null);
const errors = ref({});
const isMounted = ref(false);

// Component refs
const productImagesManager = ref(null);
const metaImageManager = ref(null);

// Form data - ініціалізуємо з безпечними значеннями
const formData = ref({
  name: '',
  slug: '',
  description: '',
  companyId: null,
  categoryId: null,
  priceAmount: null,
  priceCurrency: 'UAH',
  stock: 0,
  attributes: {},
  images: [],
  metaTitle: '',
  metaDescription: '',
  metaImage: '',
  metaImageArray: [], // For image uploader component
  status: 0 // Default to pending
});

// Переконуємося, що formData завжди має правильну структуру
const ensureFormDataIntegrity = () => {
  if (!formData.value) {
    formData.value = {};
  }

  // Переконуємося, що всі необхідні поля існують
  const defaults = {
    name: '',
    slug: '',
    description: '',
    companyId: null,
    categoryId: null,
    priceAmount: null,
    priceCurrency: 'UAH',
    stock: 0,
    attributes: {},
    images: [],
    metaTitle: '',
    metaDescription: '',
    metaImage: '',
    status: 0
  };

  Object.keys(defaults).forEach(key => {
    if (formData.value[key] === undefined) {
      formData.value[key] = defaults[key];
    }
  });
};

// Original data for comparison
const originalData = ref({});

// Computed
const currentProductId = computed(() => {
  return props.productId || route.params.id;
});

const canSave = computed(() => {
  // Додаємо захист від null/undefined
  if (!formData.value) return false;

  return formData.value.name &&
         formData.value.companyId &&
         formData.value.categoryId &&
         formData.value.priceAmount !== null &&
         !saving.value;
});

const canCreate = computed(() => {
  return canSave.value && props.isCreate;
});

const hasChanges = computed(() => {
  if (props.isCreate) return true;
  if (!formData.value || !originalData.value) return false;

  return JSON.stringify(formData.value) !== JSON.stringify(originalData.value);
});

// Methods
const loadProduct = async () => {
  try {
    // Check if component is still mounted
    if (!isMounted.value) {
      return;
    }

    // Переконуємося, що formData має правильну структуру
    ensureFormDataIntegrity();

    if (props.isCreate) {
      // Set default values for new product
      formData.value = {
        name: '',
        slug: '',
        description: '',
        companyId: null,
        categoryId: null,
        priceAmount: null,
        priceCurrency: 'UAH',
        stock: 0,
        attributes: {},
        images: [],
        metaTitle: '',
        metaDescription: '',
        metaImage: '',
        status: 0
      };
      originalData.value = { ...formData.value };

      // Переконуємося, що структура правильна після ініціалізації
      await nextTick();
      if (isMounted.value) {
        ensureFormDataIntegrity();
      }
      return;
    }

    // Завантажуємо існуючий продукт
    loading.value = true;
    error.value = null;

    const response = await productsService.getProductByIdWithImages(currentProductId.value);

    // Check if component is still mounted after async operation
    if (!isMounted.value) {
      return;
    }

    const product = response.data || response;

    formData.value = {
      ...product,
      priceAmount: product.priceAmount || null,
      priceCurrency: product.priceCurrency || 'UAH',
      stock: product.stock || 0,
      attributes: convertAttributesFromAPI(product.attributes),
      images: convertImagesFromAPI(product.images || []),
      metaTitle: product.metaTitle || '',
      metaDescription: product.metaDescription || '',
      metaImage: product.metaImage || '',
      metaImageArray: product.metaImage ? [{ url: product.metaImage, name: 'Meta Image' }] : []
    };

    originalData.value = { ...formData.value };

    // Переконуємося, що структура правильна після завантаження
    await nextTick();
    if (isMounted.value) {
      ensureFormDataIntegrity();
    }

  } catch (err) {
    console.error('Error loading product:', err);

    // Only update error state if component is still mounted
    if (isMounted.value) {
      error.value = err.message || 'Failed to load product';
      // У випадку помилки, переконуємося, що formData має правильну структуру
      ensureFormDataIntegrity();
    }
  } finally {
    // Only update loading state if component is still mounted
    if (isMounted.value) {
      loading.value = false;
    }
  }
};

const validateForm = () => {
  errors.value = {};

  if (!formData.value.name?.trim()) {
    errors.value.name = 'Product name is required';
  }

  if (!formData.value.companyId) {
    errors.value.companyId = 'Company selection is required';
  }

  if (!formData.value.categoryId) {
    errors.value.categoryId = 'Category selection is required';
  }

  if (!formData.value.priceAmount || formData.value.priceAmount <= 0) {
    errors.value.priceAmount = 'Valid price is required';
  }

  if (formData.value.slug && !/^[a-z0-9-]+$/.test(formData.value.slug)) {
    errors.value.slug = 'Slug can only contain lowercase letters, numbers, and hyphens';
  }

  if (formData.value.metaImage && !isValidHttpUrl(formData.value.metaImage)) {
    errors.value.metaImage = 'Meta image must be a valid HTTP/HTTPS URL';
  }

  return Object.keys(errors.value).length === 0;
};

const generateSlug = (name) => {
  return name
    .toLowerCase()
    .trim()
    .replace(/[^\w\s-]/g, '') // Remove special characters
    .replace(/[\s_-]+/g, '-') // Replace spaces and underscores with hyphens
    .replace(/^-+|-+$/g, ''); // Remove leading/trailing hyphens
};

const convertAttributesFromAPI = (attributes) => {
  if (!attributes) return {};

  let parsedAttributes = attributes;

  // If attributes is a string, parse it
  if (typeof attributes === 'string') {
    try {
      parsedAttributes = JSON.parse(attributes);
    } catch (e) {
      console.error('Error parsing attributes:', e);
      return {};
    }
  }

  // Convert from API format (key: "value1,value2") to our format (key: [value1, value2])
  const result = {};
  Object.keys(parsedAttributes).forEach(key => {
    const value = parsedAttributes[key];
    if (typeof value === 'string') {
      // Split by comma and trim whitespace
      result[key] = value.split(',').map(v => v.trim()).filter(v => v);
    } else if (Array.isArray(value)) {
      // Already in array format
      result[key] = value;
    } else {
      // Convert to string and then to array
      result[key] = [String(value)];
    }
  });

  return result;
};

const convertImagesFromAPI = (apiImages) => {
  if (!Array.isArray(apiImages)) return [];

  return apiImages.map(apiImage => ({
    id: apiImage.id || apiImage.Id,
    url: apiImage.image || apiImage.Image || apiImage.imageUrl || apiImage.ImageUrl,
    name: apiImage.altText || apiImage.AltText || `Image ${apiImage.order || apiImage.Order || 1}`,
    uploaded: true,
    isMain: apiImage.isMain || apiImage.IsMain || false,
    order: apiImage.order || apiImage.Order || 0,
    altText: apiImage.altText || apiImage.AltText || ''
  }));
};

const isValidHttpUrl = (string) => {
  if (!string || typeof string !== 'string') return false;

  try {
    const url = new URL(string);
    return url.protocol === 'http:' || url.protocol === 'https:';
  } catch (_) {
    return false;
  }
};

const uploadPendingImages = async (productId) => {
  try {
    console.log('Uploading pending images for product:', productId);

    // Upload regular product images
    if (formData.value.images && formData.value.images.length > 0) {
      for (const image of formData.value.images) {
        if (image.file && !image.uploaded) {
          console.log('Uploading product image:', image.file.name);
          try {
            const response = await productsService.uploadProductImageSingle(productId, image.file);
            console.log('Product image uploaded successfully:', response);
            image.uploaded = true;
            if (response && response.success && response.data) {
              image.id = response.data;
            }
          } catch (error) {
            console.error('Error uploading product image:', error);
          }
        }
      }
    }

    // Meta image upload is now handled by MetaImageManager

    console.log('Finished uploading pending images');
  } catch (error) {
    console.error('Error in uploadPendingImages:', error);
  }
};

const handleSubmit = async () => {
  if (!validateForm()) {
    return;
  }

  try {
    saving.value = true;

    // Auto-generate slug if empty
    if (!formData.value.slug && formData.value.name) {
      formData.value.slug = generateSlug(formData.value.name);
    }

    // Convert attributes from our format (key: [values]) to API format (key: "value1,value2")
    const convertedAttributes = {};
    if (formData.value.attributes && typeof formData.value.attributes === 'object') {
      Object.keys(formData.value.attributes).forEach(key => {
        const values = formData.value.attributes[key];
        if (Array.isArray(values)) {
          // Join array values with comma
          convertedAttributes[key] = values.join(', ');
        } else {
          // If it's already a string, use as is
          convertedAttributes[key] = String(values);
        }
      });
    }

    // Validate and clean metaImage URL
    let cleanMetaImage = formData.value.metaImage || '';
    if (cleanMetaImage && !isValidHttpUrl(cleanMetaImage)) {
      console.warn('Invalid metaImage URL, setting to empty:', cleanMetaImage);
      cleanMetaImage = '';
    }

    const productData = {
      ...formData.value,
      attributes: convertedAttributes,
      metaImage: cleanMetaImage
    };

    let result;
    if (props.isCreate) {
      result = await productsService.createProduct(productData);
      emit('created', result);

      const productId = result.data?.id || result.id;

      // Upload images after product creation
      if (productId) {
        await uploadPendingImages(productId);

        // Also upload pending images through ProductImagesManager
        if (productImagesManager.value && productImagesManager.value.uploadPendingImages) {
          await productImagesManager.value.uploadPendingImages(productId);
        }

        // Upload pending meta image through EntityMetaImageManager
        if (metaImageManager.value && metaImageManager.value.uploadPendingFile) {
          await metaImageManager.value.uploadPendingFile();
        }
      }

      // Redirect to edit page
      router.push(`/admin/products/${productId}/edit`);
    } else {
      result = await productsService.updateProduct(currentProductId.value, productData);
      emit('updated', result);

      // Upload pending images after product update
      await uploadPendingImages(currentProductId.value);

      // Also upload pending images through ProductImagesManager
      if (productImagesManager.value && productImagesManager.value.uploadPendingImages) {
        await productImagesManager.value.uploadPendingImages(currentProductId.value);
      }

      // Upload pending meta image through EntityMetaImageManager
      if (metaImageManager.value && metaImageManager.value.uploadPendingFile) {
        await metaImageManager.value.uploadPendingFile();
      }

      originalData.value = { ...formData.value };
    }

    emit('save', result);
  } catch (err) {
    console.error('Error saving product:', err);
    error.value = err.message || 'Failed to save product';
  } finally {
    saving.value = false;
  }
};

// Event handlers
const handleNameChange = () => {
  if (!formData.value) {
    console.error('FormData not initialized when handling name change');
    return;
  }

  // Auto-generate slug if it's empty or matches the previous auto-generated slug
  if (!formData.value.slug || formData.value.slug === generateSlug(originalData.value?.name || '')) {
    formData.value.slug = generateSlug(formData.value.name || '');
  }

  // Auto-generate meta title if empty
  if (!formData.value.metaTitle) {
    formData.value.metaTitle = formData.value.name || '';
  }

  // Clear name error
  if (errors.value && errors.value.name) {
    delete errors.value.name;
  }
};

const handleSlugChange = () => {
  // Clear slug error
  if (errors.value.slug) {
    delete errors.value.slug;
  }
};

const handleCompanyChange = (companyId) => {
  if (!formData.value) {
    console.error('FormData not initialized when handling company change');
    return;
  }

  formData.value.companyId = companyId;
  if (errors.value && errors.value.companyId) {
    delete errors.value.companyId;
  }
};

const handleCategoryChange = (categoryId) => {
  if (!formData.value) {
    console.error('FormData not initialized when handling category change');
    return;
  }

  formData.value.categoryId = categoryId;
  if (errors.value && errors.value.categoryId) {
    delete errors.value.categoryId;
  }
};

const handleAttributesChange = (attributes) => {
  formData.value.attributes = attributes;
};

// New image management methods
const handleImagesUpdated = async () => {
  // Reload product data to get updated images
  await loadProduct();
};

const handleMainImageChanged = (imageId) => {
  console.log('Main image changed:', imageId);
  // The ProductImagesManager handles the API call
  // We just need to refresh the data
  loadProduct();
};

const handleImageUploaded = (response) => {
  console.log('Image uploaded:', response);
  // Refresh product data
  loadProduct();
};

const handleImageDeleted = (imageId) => {
  console.log('Image deleted:', imageId);
  // Refresh product data
  loadProduct();
};

const handlePendingImagesChanged = (pendingImages) => {
  console.log('Pending images changed:', pendingImages);
  // Store pending images for later processing if needed
};

// Meta image management methods
const handleMetaImageUploaded = (data) => {
  console.log('Meta image uploaded:', data);
  // Update the formData with the new meta image URL
  formData.value.metaImage = data.fileUrl;
  // Reload product data to get updated meta image
  loadProduct();
};

const handleMetaImageDeleted = () => {
  console.log('Meta image deleted');
  // Clear the meta image from formData
  formData.value.metaImage = null;
  // Reload product data
  loadProduct();
};

const handlePendingMetaImageChanged = (change) => {
  console.log('Pending meta image changed:', change);
  // Store pending change for later upload
  if (change) {
    // In create mode, we'll upload this after product creation
    console.log('Meta image will be uploaded after product creation');
  }
};

// Helper methods for SEO character counts
const getTitleLengthClass = (title) => {
  const length = (title || '').length;
  if (length <= 50) return 'admin-text-success';
  if (length <= 60) return 'admin-text-warning';
  return 'admin-text-danger';
};

const getDescriptionLengthClass = (description) => {
  const length = (description || '').length;
  if (length <= 140) return 'admin-text-success';
  if (length <= 160) return 'admin-text-warning';
  return 'admin-text-danger';
};

// Lifecycle
onMounted(async () => {
  try {
    isMounted.value = true;

    // Переконуємося, що formData має правильну структуру з самого початку
    ensureFormDataIntegrity();

    // Ensure DOM is ready before loading data
    await nextTick();

    // Check if component is still mounted before proceeding
    if (!isMounted.value) return;

    await loadProduct();

    // Add beforeunload listener
    window.addEventListener('beforeunload', beforeUnload);
  } catch (error) {
    console.error('Error in ProductEdit onMounted:', error);
    // У випадку помилки, переконуємося, що formData має правильну структуру
    if (isMounted.value) {
      ensureFormDataIntegrity();
    }
  }
});

// Watch for route changes
watch(() => route.params.id, async (newId) => {
  if (newId && !props.isCreate && isMounted.value) {
    await nextTick();
    await loadProduct();
  }
});

// Watch for metaImageArray changes to sync with metaImage
watch(() => formData.value.metaImageArray, (newImages) => {
  if (newImages && newImages.length > 0) {
    const imageUrl = newImages[0].url || newImages[0].src || '';
    // Only set metaImage if we have a valid HTTP/HTTPS URL
    if (imageUrl && isValidHttpUrl(imageUrl)) {
      formData.value.metaImage = imageUrl;
    } else {
      formData.value.metaImage = '';
    }
  } else {
    formData.value.metaImage = '';
  }
}, { deep: true });

// Warn about unsaved changes
const beforeUnload = (event) => {
  if (hasChanges.value && !saving.value) {
    event.preventDefault();
    event.returnValue = '';
  }
};

onBeforeUnmount(() => {
  isMounted.value = false;
});

onUnmounted(() => {
  window.removeEventListener('beforeunload', beforeUnload);
});
</script>

<style scoped>
.admin-page-container {
  min-height: 100vh;
  background: var(--admin-bg-secondary);
}

.admin-loading-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  min-height: 400px;
  text-align: center;
}

.admin-loading-spinner {
  font-size: 2rem;
  color: var(--admin-primary);
  margin-bottom: var(--admin-space-md);
}

.admin-loading-text {
  font-size: var(--admin-text-lg);
  color: var(--admin-text-muted);
  margin: 0;
}

.admin-error-state {
  max-width: 600px;
  margin: var(--admin-space-xl) auto;
}

.admin-error-content {
  display: flex;
  flex-direction: column;
  align-items: center;
  text-align: center;
  gap: var(--admin-space-md);
}

.admin-error-icon {
  font-size: 3rem;
  color: var(--admin-danger);
}

.admin-error-message {
  font-size: var(--admin-text-base);
  color: var(--admin-text-primary);
  margin: 0;
  line-height: 1.6;
}

.admin-form {
  max-width: 1200px;
  margin: 0 auto;
  padding: 0 var(--admin-space-lg);
}

.admin-form-grid {
  display: flex;
  flex-direction: column;
  gap: var(--admin-space-xl);
}

.admin-form-row {
  display: flex;
  gap: var(--admin-space-lg);
  align-items: flex-start;
}

.admin-form-col {
  flex: 1;
  min-width: 0;
}

.admin-form-col--half {
  flex: 0 0 calc(50% - var(--admin-space-lg) / 2);
}

.admin-form-label {
  display: block;
  font-size: var(--admin-text-sm);
  font-weight: var(--admin-font-semibold);
  color: var(--admin-text-primary);
  margin-bottom: var(--admin-space-xs);
}

.admin-form-label--required::after {
  content: ' *';
  color: var(--admin-danger);
}

.admin-form-input,
.admin-form-textarea,
.admin-form-select {
  width: 100%;
  padding: var(--admin-space-sm);
  border: 1px solid var(--admin-border-light);
  border-radius: var(--admin-radius-md);
  font-size: var(--admin-text-base);
  background: var(--admin-bg-primary);
  color: var(--admin-text-primary);
  transition: all var(--admin-transition-base);
}

.admin-form-input:focus,
.admin-form-textarea:focus,
.admin-form-select:focus {
  outline: none;
  border-color: var(--admin-primary);
  box-shadow: 0 0 0 1px var(--admin-primary);
}

.admin-form-input--error,
.admin-form-textarea--error {
  border-color: var(--admin-danger);
  box-shadow: 0 0 0 1px var(--admin-danger);
}

.admin-form-textarea {
  resize: vertical;
  min-height: 100px;
}

.admin-input-group {
  display: flex;
  gap: 0;
}

.admin-input-group .admin-form-input {
  border-top-right-radius: 0;
  border-bottom-right-radius: 0;
  border-right: none;
}

.admin-form-select--addon {
  border-top-left-radius: 0;
  border-bottom-left-radius: 0;
  min-width: 80px;
}

.admin-form-error {
  display: flex;
  align-items: center;
  gap: var(--admin-space-xs);
  margin-top: var(--admin-space-xs);
  font-size: var(--admin-text-sm);
  color: var(--admin-danger);
}

.admin-form-help {
  margin-top: var(--admin-space-xs);
  font-size: var(--admin-text-sm);
  color: var(--admin-text-muted);
}

.admin-text-success {
  color: var(--admin-success);
}

.admin-text-warning {
  color: var(--admin-warning);
}

.admin-text-danger {
  color: var(--admin-danger);
}

/* Responsive */
@media (max-width: 768px) {
  .admin-form {
    padding: 0 var(--admin-space-md);
  }

  .admin-form-grid {
    gap: var(--admin-space-lg);
  }

  .admin-form-row {
    flex-direction: column;
    gap: var(--admin-space-md);
  }

  .admin-form-col--half {
    flex: 1;
  }

  .admin-input-group {
    flex-direction: column;
  }

  .admin-input-group .admin-form-input {
    border-radius: var(--admin-radius-md);
    border-right: 1px solid var(--admin-border-light);
  }

  .admin-form-select--addon {
    border-radius: var(--admin-radius-md);
  }
}
</style>
