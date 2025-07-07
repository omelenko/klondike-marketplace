<template>
  <div class="address-detail">
    <div class="level">
      <div class="level-left">
        <div class="level-item">
          <nav class="breadcrumb">
            <ul>
              <li><router-link to="/admin/addresses">Addresses</router-link></li>
              <li class="is-active"><a>Address Details</a></li>
            </ul>
          </nav>
        </div>
      </div>
      <div class="level-right">
        <div class="level-item">
          <button class="button is-primary" @click="fetchAddress" :class="{ 'is-loading': loading }">
            <span class="icon"><i class="fas fa-sync-alt"></i></span>
            <span>Refresh</span>
          </button>
        </div>
      </div>
    </div>

    <!-- Loading -->
    <div class="has-text-centered" v-if="loading && !address.id">
      <span class="icon is-large">
        <i class="fas fa-spinner fa-pulse fa-3x"></i>
      </span>
      <p class="mt-3">Loading address details...</p>
    </div>

    <!-- Error -->
    <div class="notification is-danger" v-else-if="error">
      <button class="delete" @click="error = null"></button>
      {{ error }}
    </div>

    <!-- Address Details -->
    <div v-else-if="address.id">
      <div class="columns">
        <!-- Main Info -->
        <div class="column is-8">
          <div class="card">
            <div class="card-header">
              <p class="card-header-title">Address Information</p>
            </div>
            <div class="card-content">
              <div class="columns">
                <div class="column is-6">
                  <div class="field">
                    <label class="label">User</label>
                    <p class="info-value">
                      <router-link 
                        v-if="address.userId"
                        :to="{ name: 'AdminUserDetail', params: { id: address.userId } }">
                        {{ address.userName || 'Unknown User' }}
                      </router-link>
                      <span v-else class="has-text-grey">No User Assigned</span>
                    </p>
                  </div>
                  <div class="field">
                    <label class="label">Region</label>
                    <p class="info-value">{{ address.addressVO?.region || address.region || 'N/A' }}</p>
                  </div>
                  <div class="field">
                    <label class="label">City</label>
                    <p class="info-value">{{ address.addressVO?.city || address.city || 'N/A' }}</p>
                  </div>
                  <div class="field">
                    <label class="label">Street</label>
                    <p class="info-value">{{ address.addressVO?.street || address.street || 'N/A' }}</p>
                  </div>
                </div>
                <div class="column is-6">
                  <div class="field">
                    <label class="label">Postal Code</label>
                    <p class="info-value">{{ address.addressVO?.postalCode || address.postalCode || 'N/A' }}</p>
                  </div>
                  <div class="field">
                    <label class="label">Created At</label>
                    <p class="info-value">{{ formatDateTime(address.createdAt) }}</p>
                  </div>
                  <div class="field" v-if="address.updatedAt">
                    <label class="label">Updated At</label>
                    <p class="info-value">{{ formatDateTime(address.updatedAt) }}</p>
                  </div>
                </div>
              </div>
              
              <!-- Full Address Display -->
              <div class="field">
                <label class="label">Full Address</label>
                <div class="content">
                  <div class="box has-background-light">
                    <p class="has-text-weight-semibold">
                      {{ formatFullAddress(address) }}
                    </p>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- Actions -->
        <div class="column is-4">
          <div class="card">
            <div class="card-header">
              <p class="card-header-title">Actions</p>
            </div>
            <div class="card-content">
              <div class="buttons is-fullwidth">
                <button 
                  class="button is-primary is-fullwidth"
                  @click="editAddress"
                  :disabled="actionLoading">
                  <span class="icon"><i class="fas fa-edit"></i></span>
                  <span>Edit Address</span>
                </button>
                <button 
                  class="button is-danger is-fullwidth"
                  @click="showDeleteModal = true"
                  :disabled="actionLoading">
                  <span class="icon"><i class="fas fa-trash"></i></span>
                  <span>Delete Address</span>
                </button>
              </div>
            </div>
          </div>

          <!-- Address Stats -->
          <div class="card mt-4">
            <div class="card-header">
              <p class="card-header-title">Information</p>
            </div>
            <div class="card-content">
              <div class="field">
                <label class="label">Address ID</label>
                <p class="info-value is-family-monospace">{{ address.id }}</p>
              </div>
              <div class="field" v-if="address.userId">
                <label class="label">User ID</label>
                <p class="info-value is-family-monospace">{{ address.userId }}</p>
              </div>
              <div class="field">
                <label class="label">Status</label>
                <span class="tag is-success">Active</span>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Delete Modal -->
    <div class="modal" :class="{ 'is-active': showDeleteModal }">
      <div class="modal-background" @click="showDeleteModal = false"></div>
      <div class="modal-card">
        <header class="modal-card-head">
          <p class="modal-card-title">Delete Address</p>
          <button class="delete" @click="showDeleteModal = false"></button>
        </header>
        <section class="modal-card-body">
          <p>Are you sure you want to delete this address? This action cannot be undone.</p>
          <div class="box has-background-light mt-3">
            <p class="has-text-weight-semibold">{{ formatFullAddress(address) }}</p>
          </div>
        </section>
        <footer class="modal-card-foot">
          <button 
            class="button is-danger" 
            @click="deleteAddress"
            :class="{ 'is-loading': actionLoading }">
            Delete Address
          </button>
          <button class="button" @click="showDeleteModal = false">Cancel</button>
        </footer>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { addressesService } from '@/admin/services/addresses';

const route = useRoute();
const router = useRouter();

// Reactive data
const address = ref({});
const loading = ref(false);
const error = ref(null);
const actionLoading = ref(false);
const showDeleteModal = ref(false);

// Methods
const fetchAddress = async () => {
  loading.value = true;
  error.value = null;
  
  try {
    const response = await addressesService.getAddressById(route.params.id);
    address.value = response;
  } catch (err) {
    error.value = err.message || 'Failed to load address details';
  } finally {
    loading.value = false;
  }
};

const editAddress = () => {
  router.push({ name: 'AdminAddressEdit', params: { id: address.value.id } });
};

const deleteAddress = async () => {
  actionLoading.value = true;
  try {
    await addressesService.deleteAddress(address.value.id);
    router.push({ name: 'AdminAddresses' });
  } catch (err) {
    error.value = err.message || 'Failed to delete address';
  } finally {
    actionLoading.value = false;
    showDeleteModal.value = false;
  }
};

// Utility methods
const formatDateTime = (dateString) => {
  return new Date(dateString).toLocaleString();
};

const formatFullAddress = (addr) => {
  if (!addr) return 'N/A';
  
  const parts = [];
  const addressData = addr.addressVO || addr;
  
  if (addressData.street) parts.push(addressData.street);
  if (addressData.city) parts.push(addressData.city);
  if (addressData.region) parts.push(addressData.region);
  if (addressData.postalCode) parts.push(addressData.postalCode);
  
  return parts.length > 0 ? parts.join(', ') : 'N/A';
};

// Lifecycle
onMounted(() => {
  fetchAddress();
});
</script>

<style scoped>
.address-detail {
  padding: 1rem;
}

.info-value {
  font-weight: 500;
  color: #363636;
}

.content p {
  white-space: pre-wrap;
}

.box.has-background-light {
  background-color: #f5f5f5 !important;
}

.is-family-monospace {
  font-family: 'Courier New', monospace;
  font-size: 0.875rem;
}
</style>
