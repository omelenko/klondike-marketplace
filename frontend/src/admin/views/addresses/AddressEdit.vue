<template>
  <div class="address-edit">
    <div class="level">
      <div class="level-left">
        <div class="level-item">
          <nav class="breadcrumb">
            <ul>
              <li><router-link to="/admin/addresses">Addresses</router-link></li>
              <li><router-link :to="{ name: 'AdminAddressDetail', params: { id: $route.params.id } }">Address Details</router-link></li>
              <li class="is-active"><a>Edit</a></li>
            </ul>
          </nav>
        </div>
      </div>
    </div>

    <!-- Loading -->
    <div class="has-text-centered" v-if="initialLoading">
      <span class="icon is-large">
        <i class="fas fa-spinner fa-pulse fa-3x"></i>
      </span>
      <p class="mt-3">Loading address...</p>
    </div>

    <div v-else class="columns">
      <div class="column is-8">
        <div class="card">
          <div class="card-header">
            <p class="card-header-title">Edit Address</p>
          </div>
          <div class="card-content">
            <!-- Error Display -->
            <div class="notification is-danger" v-if="error">
              <button class="delete" @click="error = null"></button>
              {{ error }}
            </div>

            <form @submit.prevent="updateAddress">
              <div class="field">
                <label class="label">User (Optional)</label>
                <div class="control">
                  <div class="select is-fullwidth">
                    <select v-model="form.userId">
                      <option value="">Select a user (optional)</option>
                      <option v-for="user in users" :key="user.id" :value="user.id">
                        {{ user.name }} ({{ user.email }})
                      </option>
                    </select>
                  </div>
                </div>
                <p class="help">Leave empty to create an unassigned address</p>
              </div>

              <div class="field">
                <label class="label">Region *</label>
                <div class="control">
                  <input 
                    class="input" 
                    type="text" 
                    v-model="form.region" 
                    placeholder="Enter region"
                    required>
                </div>
              </div>

              <div class="field">
                <label class="label">City *</label>
                <div class="control">
                  <input 
                    class="input" 
                    type="text" 
                    v-model="form.city" 
                    placeholder="Enter city"
                    required>
                </div>
              </div>

              <div class="field">
                <label class="label">Street *</label>
                <div class="control">
                  <input 
                    class="input" 
                    type="text" 
                    v-model="form.street" 
                    placeholder="Enter street address"
                    required>
                </div>
              </div>

              <div class="field">
                <label class="label">Postal Code</label>
                <div class="control">
                  <input 
                    class="input" 
                    type="text" 
                    v-model="form.postalCode" 
                    placeholder="Enter postal code">
                </div>
              </div>

              <div class="field is-grouped">
                <div class="control">
                  <button 
                    type="submit" 
                    class="button is-primary"
                    :class="{ 'is-loading': loading }"
                    :disabled="loading || !isFormValid || !hasChanges">
                    <span class="icon"><i class="fas fa-save"></i></span>
                    <span>Update Address</span>
                  </button>
                </div>
                <div class="control">
                  <button 
                    type="button" 
                    class="button"
                    @click="goBack"
                    :disabled="loading">
                    <span class="icon"><i class="fas fa-arrow-left"></i></span>
                    <span>Cancel</span>
                  </button>
                </div>
              </div>
            </form>
          </div>
        </div>
      </div>

      <div class="column is-4">
        <div class="card">
          <div class="card-header">
            <p class="card-header-title">Address Preview</p>
          </div>
          <div class="card-content">
            <div class="content">
              <p><strong>Full Address:</strong></p>
              <div class="box has-background-light">
                <p>{{ formatPreviewAddress() }}</p>
              </div>
              
              <p><strong>Assigned User:</strong></p>
              <p v-if="selectedUser">
                {{ selectedUser.name }} ({{ selectedUser.email }})
              </p>
              <p v-else class="has-text-grey">No user assigned</p>
            </div>
          </div>
        </div>

        <div class="card mt-4">
          <div class="card-header">
            <p class="card-header-title">Original Address</p>
          </div>
          <div class="card-content">
            <div class="content">
              <p><strong>Original:</strong></p>
              <div class="box has-background-info-light">
                <p>{{ formatOriginalAddress() }}</p>
              </div>
              
              <p><strong>Original User:</strong></p>
              <p v-if="originalAddress.userName">
                {{ originalAddress.userName }}
              </p>
              <p v-else class="has-text-grey">No user assigned</p>
            </div>
          </div>
        </div>

        <div class="card mt-4" v-if="hasChanges">
          <div class="card-header">
            <p class="card-header-title has-text-warning">
              <span class="icon"><i class="fas fa-exclamation-triangle"></i></span>
              <span>Unsaved Changes</span>
            </p>
          </div>
          <div class="card-content">
            <div class="content">
              <p class="has-text-warning">You have unsaved changes. Don't forget to save!</p>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { addressesService } from '@/admin/services/addresses';
import { usersService } from '@/admin/services/users';

const route = useRoute();
const router = useRouter();

// Reactive data
const loading = ref(false);
const initialLoading = ref(true);
const error = ref(null);
const users = ref([]);
const originalAddress = ref({});

const form = ref({
  userId: '',
  region: '',
  city: '',
  street: '',
  postalCode: ''
});

// Computed
const isFormValid = computed(() => {
  return form.value.region.trim() && 
         form.value.city.trim() && 
         form.value.street.trim();
});

const selectedUser = computed(() => {
  if (!form.value.userId) return null;
  return users.value.find(user => user.id === form.value.userId);
});

const hasChanges = computed(() => {
  const original = originalAddress.value;
  const current = form.value;
  
  return (
    current.userId !== (original.userId || '') ||
    current.region !== (original.addressVO?.region || original.region || '') ||
    current.city !== (original.addressVO?.city || original.city || '') ||
    current.street !== (original.addressVO?.street || original.street || '') ||
    current.postalCode !== (original.addressVO?.postalCode || original.postalCode || '')
  );
});

// Methods
const loadAddress = async () => {
  try {
    const response = await addressesService.getAddressById(route.params.id);
    originalAddress.value = response;
    
    // Populate form with current data
    const addressData = response.addressVO || response;
    form.value = {
      userId: response.userId || '',
      region: addressData.region || '',
      city: addressData.city || '',
      street: addressData.street || '',
      postalCode: addressData.postalCode || ''
    };
  } catch (err) {
    error.value = err.message || 'Failed to load address';
  }
};

const loadUsers = async () => {
  try {
    const response = await usersService.getUsers({ pageSize: 1000 }); // Get all users
    users.value = response.data || [];
  } catch (err) {
    console.error('Failed to load users:', err);
    // Don't show error for users loading failure
  }
};

const updateAddress = async () => {
  loading.value = true;
  error.value = null;

  try {
    const addressData = {
      userId: form.value.userId || null,
      region: form.value.region.trim(),
      city: form.value.city.trim(),
      street: form.value.street.trim(),
      postalCode: form.value.postalCode.trim() || null
    };

    await addressesService.updateAddress(route.params.id, addressData);
    router.push({ name: 'AdminAddressDetail', params: { id: route.params.id } });
  } catch (err) {
    error.value = err.message || 'Failed to update address';
  } finally {
    loading.value = false;
  }
};

const goBack = () => {
  router.push({ name: 'AdminAddressDetail', params: { id: route.params.id } });
};

const formatPreviewAddress = () => {
  const parts = [];
  if (form.value.street.trim()) parts.push(form.value.street.trim());
  if (form.value.city.trim()) parts.push(form.value.city.trim());
  if (form.value.region.trim()) parts.push(form.value.region.trim());
  if (form.value.postalCode.trim()) parts.push(form.value.postalCode.trim());
  
  return parts.length > 0 ? parts.join(', ') : 'Enter address details...';
};

const formatOriginalAddress = () => {
  const original = originalAddress.value;
  const addressData = original.addressVO || original;
  const parts = [];
  
  if (addressData.street) parts.push(addressData.street);
  if (addressData.city) parts.push(addressData.city);
  if (addressData.region) parts.push(addressData.region);
  if (addressData.postalCode) parts.push(addressData.postalCode);
  
  return parts.length > 0 ? parts.join(', ') : 'No address data';
};

// Lifecycle
onMounted(async () => {
  await Promise.all([loadAddress(), loadUsers()]);
  initialLoading.value = false;
});
</script>

<style scoped>
.address-edit {
  padding: 1rem;
}

.box.has-background-light {
  background-color: #f5f5f5 !important;
  min-height: 3rem;
  display: flex;
  align-items: center;
}

.box.has-background-info-light {
  background-color: #e7f3ff !important;
  min-height: 3rem;
  display: flex;
  align-items: center;
}

.has-text-grey {
  color: #7a7a7a !important;
}

.notification.is-danger {
  margin-bottom: 1rem;
}

.field .help {
  color: #7a7a7a;
  font-size: 0.875rem;
}

.has-text-warning {
  color: #ff9800 !important;
}
</style>
