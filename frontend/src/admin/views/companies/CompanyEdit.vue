<template>
  <div class="admin-company-edit">
    <!-- Page Header -->
    <div class="admin-page-header">
      <div class="admin-header-content">
        <div class="admin-header-left">
          <nav class="admin-breadcrumb">
            <router-link to="/admin/companies" class="admin-breadcrumb-item">
              <i class="fas fa-building"></i>
              Companies
            </router-link>
            <span class="admin-breadcrumb-separator">/</span>
            <router-link 
              v-if="company.id" 
              :to="`/admin/companies/${company.id}`" 
              class="admin-breadcrumb-item">
              {{ company.name || 'Company Details' }}
            </router-link>
            <span class="admin-breadcrumb-separator">/</span>
            <span class="admin-breadcrumb-item admin-breadcrumb-current">
              Edit
            </span>
          </nav>
          <h1 class="admin-page-title">
            <i class="fas fa-edit"></i>
            Edit Company
          </h1>
          <p class="admin-page-subtitle">
            Update company information, financial details, and settings
          </p>
        </div>
        <div class="admin-header-right">
          <button class="admin-btn admin-btn-secondary" @click="resetForm" :disabled="saving">
            <i class="fas fa-undo"></i>
            <span>Reset</span>
          </button>
          <button class="admin-btn admin-btn-primary" @click="saveCompany" :disabled="saving">
            <i class="fas fa-save" :class="{ 'fa-spin': saving }"></i>
            <span>{{ saving ? 'Saving...' : 'Save Changes' }}</span>
          </button>
        </div>
      </div>
    </div>

    <!-- Loading State -->
    <div class="admin-loading-state" v-if="loading && !company.id">
      <div class="admin-spinner">
        <i class="fas fa-spinner fa-pulse"></i>
      </div>
      <p class="admin-loading-text">Loading company data...</p>
    </div>

    <!-- Error State -->
    <div class="admin-alert admin-alert-danger" v-else-if="error">
      <div class="admin-alert-icon">
        <i class="fas fa-exclamation-circle"></i>
      </div>
      <div class="admin-alert-content">
        <div class="admin-alert-message">{{ error }}</div>
      </div>
      <button class="admin-alert-close" @click="error = null">
        <i class="fas fa-times"></i>
      </button>
    </div>

    <!-- Edit Form -->
    <div v-else-if="company.id" class="admin-company-content">
      <form @submit.prevent="saveCompany" class="admin-company-form">
        
        <!-- Basic Information -->
        <div class="admin-card admin-form-section">
          <div class="admin-card-header">
            <h3 class="admin-card-title">
              <i class="fas fa-building admin-card-icon"></i>
              Basic Information
            </h3>
            <p class="admin-card-subtitle">Company name, description, and contact details</p>
          </div>
          <div class="admin-card-content">
            <div class="admin-form-grid">
              <div class="admin-form-group">
                <label class="admin-form-label">
                  Company Name *
                </label>
                <input 
                  type="text" 
                  v-model="form.company.name"
                  class="admin-form-control"
                  placeholder="Enter company name"
                  required
                />
              </div>

              <div class="admin-form-group">
                <label class="admin-form-label">
                  Contact Email *
                </label>
                <input 
                  type="email" 
                  v-model="form.company.contactEmail"
                  class="admin-form-control"
                  placeholder="contact@company.com"
                  required
                />
              </div>

              <div class="admin-form-group">
                <label class="admin-form-label">
                  Contact Phone
                </label>
                <input 
                  type="tel" 
                  v-model="form.company.contactPhone"
                  class="admin-form-control"
                  placeholder="+380 XX XXX XXXX"
                />
              </div>



              <div class="admin-form-group admin-form-group-full">
                <label class="admin-form-label">
                  Description
                </label>
                <textarea 
                  v-model="form.company.description"
                  class="admin-form-control"
                  rows="4"
                  placeholder="Describe the company..."
                ></textarea>
              </div>

              <div class="admin-form-group">
                <label class="admin-form-label">
                  Featured Company
                </label>
                <div class="admin-form-checkbox">
                  <input 
                    type="checkbox" 
                    id="featured"
                    v-model="form.company.isFeatured"
                    class="admin-checkbox"
                  />
                  <label for="featured" class="admin-checkbox-label">
                    Mark as featured company
                  </label>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- Address Information -->
        <div class="admin-card admin-form-section">
          <div class="admin-card-header">
            <h3 class="admin-card-title">
              <i class="fas fa-map-marker-alt admin-card-icon"></i>
              Address Information
            </h3>
            <p class="admin-card-subtitle">Company location and address details</p>
          </div>
          <div class="admin-card-content">
            <div class="admin-form-grid">
              <div class="admin-form-group">
                <label class="admin-form-label">
                  Region
                </label>
                <input 
                  type="text" 
                  v-model="form.company.addressRegion"
                  class="admin-form-control"
                  placeholder="e.g., Kyiv Oblast"
                />
              </div>

              <div class="admin-form-group">
                <label class="admin-form-label">
                  City
                </label>
                <input 
                  type="text" 
                  v-model="form.company.addressCity"
                  class="admin-form-control"
                  placeholder="e.g., Kyiv"
                />
              </div>

              <div class="admin-form-group">
                <label class="admin-form-label">
                  Postal Code
                </label>
                <input 
                  type="text" 
                  v-model="form.company.addressPostalCode"
                  class="admin-form-control"
                  placeholder="e.g., 01001"
                />
              </div>

              <div class="admin-form-group admin-form-group-full">
                <label class="admin-form-label">
                  Street Address
                </label>
                <input 
                  type="text" 
                  v-model="form.company.addressStreet"
                  class="admin-form-control"
                  placeholder="e.g., 123 Main Street, Building A"
                />
              </div>
            </div>
          </div>
        </div>

        <!-- Company Images -->
        <div class="admin-card admin-form-section">
          <div class="admin-card-header">
            <h3 class="admin-card-title">
              <i class="fas fa-images admin-card-icon"></i>
              Company Images
            </h3>
            <p class="admin-card-subtitle">Upload company logo and meta image for SEO</p>
          </div>
          <div class="admin-card-content">
            <div class="admin-form-grid">
              <div class="admin-form-group">
                <CompanyImageUpload
                  v-model="form.company.imageUrl"
                  label="Company Logo"
                  :company-id="company.id"
                  image-type="image"
                  @image-uploaded="handleImageUploaded"
                  @image-removed="handleImageRemoved"
                />
              </div>

              <div class="admin-form-group">
                <CompanyImageUpload
                  v-model="form.company.metaImageUrl"
                  label="Meta Image (SEO)"
                  :company-id="company.id"
                  image-type="meta-image"
                  @image-uploaded="handleMetaImageUploaded"
                  @image-removed="handleMetaImageRemoved"
                />
              </div>
            </div>
          </div>
        </div>

        <!-- Financial Information -->
        <div class="admin-card admin-form-section">
          <div class="admin-card-header">
            <h3 class="admin-card-title">
              <i class="fas fa-credit-card admin-card-icon"></i>
              Financial Information
            </h3>
            <p class="admin-card-subtitle">Banking and tax details for payments</p>
          </div>
          <div class="admin-card-content">
            <div class="admin-form-grid">
              <div class="admin-form-group">
                <label class="admin-form-label">
                  Bank Name
                </label>
                <input 
                  type="text" 
                  v-model="form.finance.bankName"
                  class="admin-form-control"
                  placeholder="e.g., PrivatBank"
                />
              </div>

              <div class="admin-form-group">
                <label class="admin-form-label">
                  Bank Code
                </label>
                <input 
                  type="text" 
                  v-model="form.finance.bankCode"
                  class="admin-form-control"
                  placeholder="e.g., 305299"
                />
              </div>

              <div class="admin-form-group admin-form-group-full">
                <label class="admin-form-label">
                  Bank Account Number
                </label>
                <input 
                  type="text" 
                  v-model="form.finance.bankAccount"
                  class="admin-form-control"
                  placeholder="e.g., 26006001234567890123456789"
                />
              </div>

              <div class="admin-form-group">
                <label class="admin-form-label">
                  Tax ID
                </label>
                <input 
                  type="text" 
                  v-model="form.finance.taxId"
                  class="admin-form-control"
                  placeholder="e.g., 1234567890"
                />
              </div>

              <div class="admin-form-group admin-form-group-full">
                <label class="admin-form-label">
                  Payment Details
                </label>
                <textarea 
                  v-model="form.finance.paymentDetails"
                  class="admin-form-control"
                  rows="3"
                  placeholder="Additional payment information..."
                ></textarea>
              </div>
            </div>
          </div>
        </div>

        <!-- Form Actions -->
        <div class="admin-form-actions">
          <router-link 
            :to="`/admin/companies/${company.id}`"
            class="admin-btn admin-btn-secondary">
            <i class="fas fa-times"></i>
            <span>Cancel</span>
          </router-link>
          
          <button 
            type="button"
            @click="resetForm"
            class="admin-btn admin-btn-secondary"
            :disabled="saving">
            <i class="fas fa-undo"></i>
            <span>Reset</span>
          </button>
          
          <button 
            type="submit"
            class="admin-btn admin-btn-primary"
            :disabled="saving">
            <i class="fas fa-save" :class="{ 'fa-spin': saving }"></i>
            <span>{{ saving ? 'Saving...' : 'Save Changes' }}</span>
          </button>
        </div>

      </form>
    </div>

  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { companiesService } from '@/admin/services/companies';
import CompanyImageUpload from '@/admin/components/companies/CompanyImageUpload.vue';
import api from '@/services/api';

const route = useRoute();
const router = useRouter();

// Reactive data
const company = ref({});
const loading = ref(false);
const saving = ref(false);
const error = ref(null);

// Form data
const form = reactive({
  company: {
    name: '',
    description: '',
    contactEmail: '',
    contactPhone: '',
    addressRegion: '',
    addressCity: '',
    addressStreet: '',
    addressPostalCode: '',
    imageUrl: '',
    metaImageUrl: '',
    isFeatured: false
  },
  finance: {
    bankName: '',
    bankAccount: '',
    bankCode: '',
    taxId: '',
    paymentDetails: ''
  }
});

// Image handling
const pendingImageFile = ref(null);
const pendingMetaImageFile = ref(null);
const originalImageUrl = ref('');
const originalMetaImageUrl = ref('');

// Original data for reset functionality
const originalData = reactive({
  company: {},
  finance: {}
});

// Methods
const fetchCompany = async () => {
  loading.value = true;
  error.value = null;

  try {
    const response = await companiesService.getDetailedCompany(route.params.id);
    company.value = response.data;
    
    // Populate form with current data
    populateForm(response.data);
    
    // Store original data for reset
    storeOriginalData(response.data);
  } catch (err) {
    error.value = err.message || 'Failed to load company data';
  } finally {
    loading.value = false;
  }
};

const populateForm = (data) => {
  // Company data
  Object.assign(form.company, {
    name: data.name || '',
    description: data.description || '',
    contactEmail: data.contactEmail || '',
    contactPhone: data.contactPhone || '',
    addressRegion: data.addressRegion || '',
    addressCity: data.addressCity || '',
    addressStreet: data.addressStreet || '',
    addressPostalCode: data.addressPostalCode || '',
    imageUrl: data.imageUrl || '',
    metaImageUrl: data.metaImage || data.metaImageUrl || '',
    isFeatured: data.isFeatured || false
  });

  // Store original image URLs
  originalImageUrl.value = data.imageUrl || '';
  originalMetaImageUrl.value = data.metaImage || data.metaImageUrl || '';

  // Finance data
  if (data.finance) {
    Object.assign(form.finance, {
      bankName: data.finance.bankName || '',
      bankAccount: data.finance.bankAccount || '',
      bankCode: data.finance.bankCode || '',
      taxId: data.finance.taxId || '',
      paymentDetails: data.finance.paymentDetails || ''
    });
  }
};

const storeOriginalData = (data) => {
  originalData.company = { ...form.company };
  originalData.finance = { ...form.finance };
};

const resetForm = () => {
  Object.assign(form.company, originalData.company);
  Object.assign(form.finance, originalData.finance);
  pendingImageFile.value = null;
  pendingMetaImageFile.value = null;
};

// Image handling methods
const handleImageUploaded = (data) => {
  if (data.isPending) {
    pendingImageFile.value = data.file;
  }
};

const handleImageRemoved = async (data) => {
  try {
    if (data && data.imageUrl && !data.imageUrl.startsWith('data:')) {
      // Видаляємо зображення з сервера
      await deleteCompanyImage(route.params.id, data.imageUrl);
    }

    // Очищуємо локальні дані
    pendingImageFile.value = null;
    form.company.imageUrl = '';
    originalImageUrl.value = '';
  } catch (err) {
    console.error('Failed to remove image:', err);
    error.value = 'Failed to remove image: ' + (err.message || 'Unknown error');
  }
};

const handleMetaImageUploaded = (data) => {
  if (data.isPending) {
    pendingMetaImageFile.value = data.file;
  }
};

const handleMetaImageRemoved = async (data) => {
  try {
    if (data && data.imageUrl && !data.imageUrl.startsWith('data:')) {
      // Видаляємо мета-зображення з сервера
      await deleteCompanyMetaImage(route.params.id);
    }

    // Очищуємо локальні дані
    pendingMetaImageFile.value = null;
    form.company.metaImageUrl = '';
    originalMetaImageUrl.value = '';
  } catch (err) {
    console.error('Failed to remove meta image:', err);
    error.value = 'Failed to remove meta image: ' + (err.message || 'Unknown error');
  }
};

const uploadImage = async (companyId) => {
  if (!pendingImageFile.value) return;

  const formData = new FormData();

  // Sanitize filename like in ProductImageManager
  const sanitizedFileName = sanitizeFileName(pendingImageFile.value.name);
  const fileWithSanitizedName = new File([pendingImageFile.value], sanitizedFileName, {
    type: pendingImageFile.value.type,
    lastModified: pendingImageFile.value.lastModified
  });

  formData.append('file', fileWithSanitizedName);

  await api.post(`/api/admin/companies/${companyId}/images`, formData, {
    headers: {
      'Content-Type': 'multipart/form-data'
    },
    timeout: 30000
  });
};

const uploadMetaImage = async (companyId) => {
  if (!pendingMetaImageFile.value) return;

  const formData = new FormData();

  // Sanitize filename like in ProductImageManager
  const sanitizedFileName = sanitizeFileName(pendingMetaImageFile.value.name);
  const fileWithSanitizedName = new File([pendingMetaImageFile.value], sanitizedFileName, {
    type: pendingMetaImageFile.value.type,
    lastModified: pendingMetaImageFile.value.lastModified
  });

  formData.append('file', fileWithSanitizedName);

  await api.post(`/api/admin/companies/${companyId}/meta-image`, formData, {
    headers: {
      'Content-Type': 'multipart/form-data'
    },
    timeout: 30000
  });
};

// Delete company image
const deleteCompanyImage = async (companyId, imageUrl) => {
  // Отримуємо ID зображення з URL або використовуємо API для видалення за URL
  // Для простоти використаємо API, який видаляє зображення компанії
  await api.delete(`/api/admin/companies/${companyId}/images/current`);
};

// Delete company meta image
const deleteCompanyMetaImage = async (companyId) => {
  await api.delete(`/api/admin/companies/${companyId}/meta-image`);
};

// Helper function to sanitize filenames (copied from ProductImageManager)
const sanitizeFileName = (fileName) => {
  const sanitized = fileName
    .replace(/[а-яё]/gi, (match) => {
      const cyrillicToLatin = {
        'а': 'a', 'б': 'b', 'в': 'v', 'г': 'g', 'д': 'd', 'е': 'e', 'ё': 'yo',
        'ж': 'zh', 'з': 'z', 'и': 'i', 'й': 'y', 'к': 'k', 'л': 'l', 'м': 'm',
        'н': 'n', 'о': 'o', 'п': 'p', 'р': 'r', 'с': 's', 'т': 't', 'у': 'u',
        'ф': 'f', 'х': 'h', 'ц': 'ts', 'ч': 'ch', 'ш': 'sh', 'щ': 'sch',
        'ъ': '', 'ы': 'y', 'ь': '', 'э': 'e', 'ю': 'yu', 'я': 'ya'
      };
      return cyrillicToLatin[match.toLowerCase()] || match;
    })
    .replace(/[^a-zA-Z0-9.-]/g, '_')
    .replace(/_+/g, '_')
    .replace(/^_|_$/g, '');

  return sanitized || 'image';
};

const saveCompany = async () => {
  saving.value = true;
  error.value = null;

  try {
    // Prepare company data, excluding image URLs if they are preview URLs
    const companyData = { ...form.company };

    // Don't send preview URLs (data:image/...) to the server
    if (companyData.imageUrl && companyData.imageUrl.startsWith('data:')) {
      companyData.imageUrl = originalImageUrl.value;
    }

    if (companyData.metaImageUrl && companyData.metaImageUrl.startsWith('data:')) {
      companyData.metaImageUrl = originalMetaImageUrl.value;
    }

    // Convert empty strings to null for proper validation
    if (companyData.imageUrl === '') {
      companyData.imageUrl = null;
    }

    if (companyData.metaImageUrl === '') {
      companyData.metaImageUrl = null;
    }

    // First update company data
    const updateData = {
      company: {
        ...companyData,
        metaImageUrl: companyData.metaImageUrl // Переконуємося, що поле передається
      },
      finance: form.finance
    };

    await companiesService.updateDetailedCompany(route.params.id, updateData);

    // Upload images if there are pending files
    if (pendingImageFile.value) {
      await uploadImage(route.params.id);
    }

    if (pendingMetaImageFile.value) {
      await uploadMetaImage(route.params.id);
    }

    // Redirect to company detail page
    router.push(`/admin/companies/${route.params.id}`);
  } catch (err) {
    error.value = err.message || 'Failed to update company';
  } finally {
    saving.value = false;
  }
};

// Initialize
onMounted(() => {
  fetchCompany();
});
</script>

<style scoped>
.admin-company-form {
  display: flex;
  flex-direction: column;
  gap: 2rem;
}

.admin-form-section {
  margin-bottom: 0;
}

.admin-card-subtitle {
  font-size: 0.875rem;
  color: var(--admin-text-muted);
  margin-top: 0.25rem;
}

.admin-form-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 1.5rem;
}

.admin-form-group {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.admin-form-group-full {
  grid-column: 1 / -1;
}

.admin-form-label {
  font-size: 0.875rem;
  font-weight: 600;
  color: var(--admin-text-secondary);
  margin-bottom: 0.25rem;
}

.admin-form-control {
  padding: 0.75rem;
  border: 1px solid var(--admin-border-light);
  border-radius: 6px;
  font-size: 0.9rem;
  transition: border-color 0.2s ease, box-shadow 0.2s ease;
  background: var(--admin-bg-primary);
  color: var(--admin-text-primary);
}

.admin-form-control:focus {
  outline: none;
  border-color: var(--admin-primary);
  box-shadow: 0 0 0 3px rgba(50, 115, 220, 0.1);
}

.admin-form-control::placeholder {
  color: var(--admin-text-light);
}

.admin-form-checkbox {
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.admin-checkbox {
  width: 18px;
  height: 18px;
  accent-color: var(--admin-primary);
}

.admin-checkbox-label {
  font-size: 0.9rem;
  color: var(--admin-text-primary);
  cursor: pointer;
  margin: 0;
}

.admin-form-actions {
  display: flex;
  justify-content: flex-end;
  gap: 1rem;
  padding: 2rem 0;
  border-top: 1px solid var(--admin-border-light);
  margin-top: 1rem;
}

/* Responsive Design */
@media (max-width: 768px) {
  .admin-form-grid {
    grid-template-columns: 1fr;
  }

  .admin-form-actions {
    flex-direction: column;
    gap: 0.75rem;
  }

  .admin-form-actions .admin-btn {
    width: 100%;
    justify-content: center;
  }
}

@media (min-width: 1200px) {
  .admin-form-grid {
    grid-template-columns: repeat(3, 1fr);
  }
}

/* Form Validation States */
.admin-form-control:invalid {
  border-color: var(--admin-danger);
}

.admin-form-control:invalid:focus {
  border-color: var(--admin-danger);
  box-shadow: 0 0 0 3px rgba(241, 70, 104, 0.1);
}

/* Enhanced form styling */
.admin-form-control[type="email"],
.admin-form-control[type="tel"],
.admin-form-control[type="url"] {
  font-family: 'Courier New', monospace;
}

textarea.admin-form-control {
  resize: vertical;
  min-height: 100px;
}

/* Loading and disabled states */
.admin-form-control:disabled {
  background: var(--admin-bg-tertiary);
  color: var(--admin-text-muted);
  cursor: not-allowed;
}

.admin-btn:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

/* Success state for saved forms */
.form-saved {
  border-color: var(--admin-success);
  background: rgba(72, 199, 116, 0.05);
}

.form-saved:focus {
  border-color: var(--admin-success);
  box-shadow: 0 0 0 3px rgba(72, 199, 116, 0.1);
}
</style>
