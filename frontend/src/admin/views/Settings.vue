<template>
  <div class="admin-page">
    <!-- Page Header -->
    <div class="admin-page-header">
      <div class="admin-page-title-section">
        <h1 class="admin-page-title" style="color: white;">
          <i class="fas fa-cog admin-page-icon" style="color: white;"></i>
          Settings
        </h1>
        <p class="admin-page-subtitle" style="color: white;">Manage system configuration and preferences</p>
      </div>
      <div class="admin-page-actions">
        <button
          class="button is-light"
          @click="refreshSettings"
          :disabled="loading"
        >
          <span class="icon">
            <i class="fas fa-sync-alt"></i>
          </span>
          <span>Refresh</span>
        </button>
        <button
          class="button is-primary"
          @click="saveAllSettings"
          :disabled="saving || loading || !hasChanges"
        >
          <span class="icon">
            <i class="fas fa-save"></i>
          </span>
          <span>{{ saving ? 'Saving...' : 'Save All Changes' }}</span>
        </button>
      </div>
    </div>

    <!-- Loading State -->
    <div v-if="loading" class="admin-loading-container">
      <div class="admin-loading-spinner">
        <i class="fas fa-spinner fa-spin fa-2x"></i>
        <p>Loading settings...</p>
      </div>
    </div>

    <!-- Category Tabs -->
    <div v-else class="settings-container">
      <div class="settings-tabs">
        <button
          v-for="category in categories"
          :key="category.key"
          class="settings-tab"
          :class="{ active: activeCategory === category.key }"
          @click="setActiveCategory(category.key)"
        >
          <i :class="category.icon"></i>
          {{ category.name }}
        </button>
      </div>

      <!-- Settings Content -->
      <div class="settings-content">
        <div v-if="activeCategory" class="settings-card">
          <div class="settings-card-header">
            <h3 class="settings-card-title">
              <i :class="getCurrentCategoryIcon()"></i>
              {{ getCurrentCategoryName() }}
            </h3>
            <p class="settings-card-description">{{ getCurrentCategoryDescription() }}</p>
          </div>
          
          <div class="settings-card-body">
            <div v-if="categoryLoading" class="settings-loading">
              <i class="fas fa-spinner fa-spin"></i>
              Loading {{ activeCategory }} settings...
            </div>
            
            <div v-else-if="currentSettings">
              <div
                v-for="field in getFieldsForCategory(activeCategory)"
                :key="field.key"
                class="settings-row"
              >
                <label class="settings-label">
                  {{ field.label }}
                  <span v-if="field.required" class="required">*</span>
                </label>
                
                <!-- Text Input -->
                <input
                  v-if="field.type === 'text' || field.type === 'email'"
                  v-model="currentSettings[field.key]"
                  :type="field.type"
                  class="settings-input"
                  :placeholder="field.placeholder || ''"
                  :required="field.required"
                  @input="markAsChanged"
                />
                
                <!-- Number Input -->
                <input
                  v-else-if="field.type === 'number'"
                  v-model.number="currentSettings[field.key]"
                  type="number"
                  class="settings-input"
                  :step="field.step || '1'"
                  :min="field.min"
                  :max="field.max"
                  :required="field.required"
                  @input="markAsChanged"
                />
                
                <!-- Textarea -->
                <textarea
                  v-else-if="field.type === 'textarea'"
                  v-model="currentSettings[field.key]"
                  class="settings-textarea"
                  :rows="field.rows || 3"
                  :placeholder="field.placeholder || ''"
                  :required="field.required"
                  @input="markAsChanged"
                ></textarea>
                
                <!-- Select -->
                <select
                  v-else-if="field.type === 'select'"
                  v-model="currentSettings[field.key]"
                  class="settings-select"
                  :required="field.required"
                  @change="markAsChanged"
                >
                  <option
                    v-for="option in field.options"
                    :key="option"
                    :value="option"
                  >
                    {{ option }}
                  </option>
                </select>
                
                <!-- Boolean/Checkbox -->
                <div v-else-if="field.type === 'boolean'" class="settings-toggle">
                  <input
                    v-model="currentSettings[field.key]"
                    type="checkbox"
                    :id="field.key"
                    class="settings-checkbox"
                    @change="markAsChanged"
                  />
                  <label :for="field.key" class="settings-checkbox-label">
                    {{ field.description || 'Enable this option' }}
                  </label>
                </div>
                
                <!-- Default text input -->
                <input
                  v-else
                  v-model="currentSettings[field.key]"
                  type="text"
                  class="settings-input"
                  @input="markAsChanged"
                />
              </div>
              
              <!-- Save Button for Category -->
              <div class="settings-actions">
                <button
                  class="admin-btn admin-btn-primary"
                  @click="saveCategorySettings"
                  :disabled="categorySaving || !categoryHasChanges"
                >
                  <i class="fas fa-save"></i>
                  {{ categorySaving ? 'Saving...' : `Save ${getCurrentCategoryName()}` }}
                </button>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Success/Error Messages -->
    <div v-if="successMessage" class="admin-alert admin-alert-success">
      <i class="fas fa-check-circle"></i>
      {{ successMessage }}
    </div>
    <div v-if="errorMessage" class="admin-alert admin-alert-error">
      <i class="fas fa-exclamation-circle"></i>
      {{ errorMessage }}
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, computed, watch } from 'vue';
import { settingsService } from '@/admin/services/settings';
import { useToast } from '@/composables/useToast';

// Toast notifications
const { showToast } = useToast();

// Loading states
const loading = ref(false);
const saving = ref(false);
const categoryLoading = ref(false);
const categorySaving = ref(false);

// Messages
const successMessage = ref('');
const errorMessage = ref('');

// Categories and active state
const activeCategory = ref('general');
const categories = ref([
  { key: 'general', name: 'General', description: 'Basic site configuration', icon: 'fas fa-globe' },
  { key: 'payment', name: 'Payment', description: 'Payment and currency settings', icon: 'fas fa-credit-card' },
  { key: 'email', name: 'Email', description: 'Email server and notification settings', icon: 'fas fa-envelope' },
  { key: 'api', name: 'API', description: 'API configuration and limits', icon: 'fas fa-code' }
]);

// Settings data
const allSettings = ref({});
const currentSettings = ref({});
const originalSettings = ref({});

// Change tracking
const hasChanges = ref(false);
const categoryHasChanges = ref(false);

// Computed properties
const getCurrentCategoryIcon = () => {
  const category = categories.value.find(c => c.key === activeCategory.value);
  return category?.icon || 'fas fa-cog';
};

const getCurrentCategoryName = () => {
  const category = categories.value.find(c => c.key === activeCategory.value);
  return category?.name || '';
};

const getCurrentCategoryDescription = () => {
  const category = categories.value.find(c => c.key === activeCategory.value);
  return category?.description || '';
};

const getFieldsForCategory = (categoryKey) => {
  return settingsService.getFieldsSchema(categoryKey);
};

// Methods
const setActiveCategory = async (categoryKey) => {
  if (categoryHasChanges.value) {
    const confirmSwitch = confirm('You have unsaved changes. Do you want to discard them?');
    if (!confirmSwitch) return;
  }
  
  activeCategory.value = categoryKey;
  await loadCategorySettings(categoryKey);
};

const loadCategorySettings = async (categoryKey) => {
  categoryLoading.value = true;
  try {
    const response = await settingsService.getSettingsByCategory(categoryKey);
    if (response.success) {
      const settings = {};
      Object.keys(response.data).forEach(key => {
        const setting = response.data[key];
        settings[key] = settingsService.formatValue(setting.value, setting.type);
      });
      
      currentSettings.value = settings;
      originalSettings.value = { ...settings };
      categoryHasChanges.value = false;
    }
  } catch (error) {
    console.error(`Error loading ${categoryKey} settings:`, error);
    errorMessage.value = `Failed to load ${categoryKey} settings`;
    setTimeout(() => errorMessage.value = '', 5000);
  } finally {
    categoryLoading.value = false;
  }
};

const markAsChanged = () => {
  categoryHasChanges.value = true;
  hasChanges.value = true;
};

const saveCategorySettings = async () => {
  categorySaving.value = true;
  errorMessage.value = '';
  successMessage.value = '';

  try {
    // Validate settings
    const validation = settingsService.validateSettings(activeCategory.value, currentSettings.value);
    if (!validation.isValid) {
      errorMessage.value = Object.values(validation.errors).join(', ');
      return;
    }

    const response = await settingsService.updateSettingsByCategory(activeCategory.value, currentSettings.value);
    
    if (response.success) {
      originalSettings.value = { ...currentSettings.value };
      categoryHasChanges.value = false;
      successMessage.value = `${getCurrentCategoryName()} settings saved successfully!`;

      // Показуємо успішний тост
      showToast(`${getCurrentCategoryName()} settings have been saved successfully`, 'success');

      setTimeout(() => successMessage.value = '', 5000);
    } else {
      throw new Error(response.message || 'Failed to save settings');
    }
  } catch (error) {
    console.error('Error saving category settings:', error);
    errorMessage.value = error.message || 'Failed to save settings. Please try again.';

    // Показуємо помилку в тості
    showToast(`Failed to save ${getCurrentCategoryName()} settings. Please try again.`, 'error');

    setTimeout(() => errorMessage.value = '', 5000);
  } finally {
    categorySaving.value = false;
  }
};

const saveAllSettings = async () => {
  saving.value = true;
  errorMessage.value = '';
  successMessage.value = '';

  try {
    // Save current category first if there are changes
    if (categoryHasChanges.value) {
      await saveCategorySettings();
    }

    successMessage.value = 'All settings saved successfully!';
    hasChanges.value = false;

    // Показуємо успішний тост
    showToast('All settings have been saved successfully', 'success');

    setTimeout(() => successMessage.value = '', 5000);
  } catch (error) {
    console.error('Error saving all settings:', error);
    errorMessage.value = 'Failed to save some settings. Please try again.';

    // Показуємо помилку в тості
    showToast('Failed to save some settings. Please try again.', 'error');

    setTimeout(() => errorMessage.value = '', 5000);
  } finally {
    saving.value = false;
  }
};

const refreshSettings = async () => {
  await loadCategorySettings(activeCategory.value);
};

// Initialize
onMounted(async () => {
  loading.value = true;
  try {
    await loadCategorySettings(activeCategory.value);
  } catch (error) {
    console.error('Error initializing settings:', error);
    errorMessage.value = 'Failed to load settings';
  } finally {
    loading.value = false;
  }
});
</script>

<style scoped>
.admin-page-content {
  padding: 2rem;
  max-width: 1200px;
  margin: 0 auto;
}

.admin-page-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 2rem;
  padding-bottom: 1rem;
  border-bottom: 1px solid #e5e7eb;
}

.admin-page-title h1 {
  font-size: 2rem;
  font-weight: 700;
  color: #1f2937;
  margin: 0 0 0.5rem 0;
}

.admin-page-title i {
  margin-right: 0.5rem;
  color: #3b82f6;
}

.admin-page-subtitle {
  color: #6b7280;
  margin: 0;
}

.admin-page-actions {
  display: flex;
  gap: 1rem;
}

.admin-loading-container {
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 400px;
}

.admin-loading-spinner {
  text-align: center;
  color: #6b7280;
}

.settings-container {
  display: flex;
  flex-direction: column;
  gap: 2rem;
}

.settings-tabs {
  display: flex;
  gap: 0.5rem;
  border-bottom: 1px solid #e5e7eb;
  margin-bottom: 2rem;
}

.settings-tab {
  padding: 1rem 1.5rem;
  border: none;
  background: none;
  color: #6b7280;
  font-weight: 500;
  cursor: pointer;
  border-bottom: 2px solid transparent;
  transition: all 0.2s;
}

.settings-tab:hover {
  color: #3b82f6;
  background-color: #f8fafc;
}

.settings-tab.active {
  color: #3b82f6;
  border-bottom-color: #3b82f6;
}

.settings-tab i {
  margin-right: 0.5rem;
}

.settings-content {
  flex: 1;
}

.settings-card {
  background: white;
  border-radius: 0.5rem;
  box-shadow: 0 1px 3px 0 rgba(0, 0, 0, 0.1);
  overflow: hidden;
}

.settings-card-header {
  padding: 1.5rem;
  border-bottom: 1px solid #e5e7eb;
  background-color: #f8fafc;
}

.settings-card-title {
  font-size: 1.25rem;
  font-weight: 600;
  color: #1f2937;
  margin: 0 0 0.5rem 0;
}

.settings-card-title i {
  margin-right: 0.5rem;
  color: #3b82f6;
}

.settings-card-description {
  color: #6b7280;
  margin: 0;
}

.settings-card-body {
  padding: 1.5rem;
}

.settings-loading {
  text-align: center;
  padding: 2rem;
  color: #6b7280;
}

.settings-loading i {
  margin-right: 0.5rem;
}

.settings-row {
  margin-bottom: 1.5rem;
}

.settings-label {
  display: block;
  font-weight: 500;
  color: #374151;
  margin-bottom: 0.5rem;
}

.required {
  color: #ef4444;
}

.settings-input,
.settings-textarea,
.settings-select {
  width: 100%;
  padding: 0.75rem;
  border: 1px solid #d1d5db;
  border-radius: 0.375rem;
  font-size: 0.875rem;
  transition: border-color 0.2s;
}

.settings-input:focus,
.settings-textarea:focus,
.settings-select:focus {
  outline: none;
  border-color: #3b82f6;
  box-shadow: 0 0 0 3px rgba(59, 130, 246, 0.1);
}

.settings-textarea {
  resize: vertical;
  min-height: 80px;
}

.settings-toggle {
  display: flex;
  align-items: center;
  gap: 0.75rem;
}

.settings-checkbox {
  width: 1rem;
  height: 1rem;
}

.settings-checkbox-label {
  color: #6b7280;
  font-weight: normal;
  margin: 0;
}

.settings-actions {
  margin-top: 2rem;
  padding-top: 1.5rem;
  border-top: 1px solid #e5e7eb;
  display: flex;
  justify-content: flex-end;
}

.admin-btn {
  padding: 0.75rem 1.5rem;
  border: none;
  border-radius: 0.375rem;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s;
  display: inline-flex;
  align-items: center;
  gap: 0.5rem;
}

.admin-btn:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.admin-btn-primary {
  background-color: #3b82f6;
  color: white;
}

.admin-btn-primary:hover:not(:disabled) {
  background-color: #2563eb;
}

.admin-btn-secondary {
  background-color: #6b7280;
  color: white;
}

.admin-btn-secondary:hover:not(:disabled) {
  background-color: #4b5563;
}

.admin-alert {
  padding: 1rem;
  border-radius: 0.375rem;
  margin-top: 1rem;
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.admin-alert-success {
  background-color: #d1fae5;
  color: #065f46;
  border: 1px solid #a7f3d0;
}

.admin-alert-error {
  background-color: #fee2e2;
  color: #991b1b;
  border: 1px solid #fca5a5;
}

@media (max-width: 768px) {
  .admin-page-content {
    padding: 1rem;
  }

  .admin-page-header {
    flex-direction: column;
    gap: 1rem;
  }

  .settings-tabs {
    flex-wrap: wrap;
  }

  .settings-tab {
    padding: 0.75rem 1rem;
  }
}
</style>
