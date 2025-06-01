<template>
  <div class="address-list">
    <div class="level">
      <div class="level-left">
        <div class="level-item">
          <h1 class="title">Addresses</h1>
        </div>
      </div>
      <div class="level-right">
        <div class="level-item">
          <div class="field has-addons">
            <div class="control">
              <input
                class="input"
                type="text"
                placeholder="Search addresses..."
                v-model="searchQuery"
                @input="debouncedSearch"
              />
            </div>
            <div class="control">
              <button class="button is-info" @click="search">
                <span class="icon">
                  <i class="fas fa-search"></i>
                </span>
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Loading -->
    <div class="has-text-centered" v-if="loading">
      <span class="icon is-large">
        <i class="fas fa-spinner fa-pulse fa-3x"></i>
      </span>
      <p class="mt-3">Loading addresses...</p>
    </div>

    <!-- Error -->
    <div class="notification is-danger" v-else-if="error">
      <button class="delete" @click="error = null"></button>
      {{ error }}
    </div>

    <!-- Addresses Table -->
    <div class="card" v-else-if="addresses.length > 0">
      <div class="card-content">
        <div class="table-container">
          <table class="table is-fullwidth is-hoverable">
            <thead>
              <tr>
                <th>User</th>
                <th>Street</th>
                <th>City</th>
                <th>State</th>
                <th>Postal Code</th>
                <th>Country</th>
                <th>Type</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="address in addresses" :key="address.id">
                <td>
                  <router-link :to="{ name: 'AdminUserDetail', params: { id: address.userId } }">
                    {{ address.userName }}
                  </router-link>
                </td>
                <td>{{ address.street }}</td>
                <td>{{ address.city }}</td>
                <td>{{ address.state }}</td>
                <td>{{ address.postalCode }}</td>
                <td>{{ address.country }}</td>
                <td>
                  <span class="tag" :class="getTypeClass(address.type)">
                    {{ formatType(address.type) }}
                  </span>
                </td>
                <td>
                  <div class="buttons">
                    <button
                      class="button is-small is-danger"
                      @click="deleteAddress(address.id)"
                      :disabled="actionLoading">
                      <span class="icon">
                        <i class="fas fa-trash"></i>
                      </span>
                      <span>Delete</span>
                    </button>
                  </div>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>

    <!-- No Data -->
    <div class="notification is-warning" v-else>
      <p><strong>No addresses found.</strong></p>
      <p>Try adjusting your search criteria.</p>
    </div>

    <!-- Pagination -->
    <nav class="pagination is-centered" v-if="pagination.totalPages > 1">
      <button
        class="pagination-previous"
        :disabled="pagination.currentPage === 1"
        @click="changePage(pagination.currentPage - 1)">
        Previous
      </button>
      <button
        class="pagination-next"
        :disabled="pagination.currentPage === pagination.totalPages"
        @click="changePage(pagination.currentPage + 1)">
        Next
      </button>
      <ul class="pagination-list">
        <li v-for="page in visiblePages" :key="page">
          <button
            class="pagination-link"
            :class="{ 'is-current': page === pagination.currentPage }"
            @click="changePage(page)">
            {{ page }}
          </button>
        </li>
      </ul>
    </nav>
  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue';
import { addressesService } from '@/admin/services/addresses';
// Utility function for debouncing
const debounce = (func, wait) => {
  let timeout;
  return function executedFunction(...args) {
    const later = () => {
      clearTimeout(timeout);
      func(...args);
    };
    clearTimeout(timeout);
    timeout = setTimeout(later, wait);
  };
};

// Reactive data
const addresses = ref([]);
const loading = ref(false);
const error = ref(null);
const actionLoading = ref(false);
const searchQuery = ref('');

const sortBy = ref('createdAt');
const sortOrder = ref('desc');

// Pagination
const pagination = ref({
  currentPage: 1,
  totalPages: 1,
  totalItems: 0,
  pageSize: 15
});

// Computed
const visiblePages = computed(() => {
  const current = pagination.value.currentPage;
  const total = pagination.value.totalPages;
  const pages = [];

  for (let i = Math.max(1, current - 2); i <= Math.min(total, current + 2); i++) {
    pages.push(i);
  }

  return pages;
});

// Methods
const fetchAddresses = async () => {
  loading.value = true;
  error.value = null;

  try {
    const params = {
      search: searchQuery.value,
      orderBy: sortBy.value,
      descending: sortOrder.value === 'desc',
      page: pagination.value.currentPage,
      pageSize: pagination.value.pageSize
    };

    const response = await addressesService.getAddresses(params);
    addresses.value = response.data;
    pagination.value = {
      currentPage: response.currentPage,
      totalPages: response.totalPages,
      totalItems: response.totalItems,
      pageSize: response.pageSize
    };
  } catch (err) {
    error.value = err.message || 'Failed to load addresses';
  } finally {
    loading.value = false;
  }
};

const search = () => {
  pagination.value.currentPage = 1;
  fetchAddresses();
};

const debouncedSearch = debounce(search, 300);

const changePage = (page) => {
  pagination.value.currentPage = page;
  fetchAddresses();
};

const deleteAddress = async (id) => {
  if (!confirm('Are you sure you want to delete this address?')) {
    return;
  }

  actionLoading.value = true;
  try {
    await addressesService.deleteAddress(id);
    await fetchAddresses(); // Refresh data
  } catch (err) {
    error.value = err.message || 'Failed to delete address';
  } finally {
    actionLoading.value = false;
  }
};

// Utility methods
const formatType = (type) => {
  return type?.charAt(0).toUpperCase() + type?.slice(1) || 'Unknown';
};

const getTypeClass = (type) => {
  switch (type?.toLowerCase()) {
    case 'billing': return 'is-info';
    case 'shipping': return 'is-success';
    default: return 'is-light';
  }
};

// Lifecycle
onMounted(() => {
  fetchAddresses();
});
</script>

<style scoped>
.address-list {
  padding: 1rem;
}

.table-container {
  overflow-x: auto;
}

.buttons {
  display: flex;
  gap: 0.5rem;
}
</style>
