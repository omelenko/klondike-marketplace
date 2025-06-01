<template>
  <div class="company-list">
    <div class="level">
      <div class="level-left">
        <div class="level-item">
          <h1 class="title">Companies</h1>
        </div>
      </div>
      <div class="level-right">
        <div class="level-item">
          <div class="field has-addons">
            <div class="control">
              <input
                class="input"
                type="text"
                placeholder="Search companies..."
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

    <!-- Filters -->
    <div class="box">
      <div class="columns">
        <div class="column is-3">
          <div class="field">
            <label class="label">Status</label>
            <div class="control">
              <div class="select is-fullwidth">
                <select v-model="filters.status" @change="search">
                  <option value="">All Statuses</option>
                  <option value="pending">Pending</option>
                  <option value="approved">Approved</option>
                  <option value="rejected">Rejected</option>
                </select>
              </div>
            </div>
          </div>
        </div>
        <div class="column is-3">
          <div class="field">
            <label class="label">Sort By</label>
            <div class="control">
              <div class="select is-fullwidth">
                <select v-model="sortBy" @change="search">
                  <option value="createdAt">Created Date</option>
                  <option value="name">Name</option>
                  <option value="status">Status</option>
                </select>
              </div>
            </div>
          </div>
        </div>
        <div class="column is-3">
          <div class="field">
            <label class="label">Order</label>
            <div class="control">
              <div class="select is-fullwidth">
                <select v-model="sortOrder" @change="search">
                  <option value="desc">Descending</option>
                  <option value="asc">Ascending</option>
                </select>
              </div>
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
      <p class="mt-3">Loading companies...</p>
    </div>

    <!-- Error -->
    <div class="notification is-danger" v-else-if="error">
      <button class="delete" @click="error = null"></button>
      {{ error }}
    </div>

    <!-- Companies Table -->
    <div class="card" v-else-if="companies.length > 0">
      <div class="card-content">
        <div class="table-container">
          <table class="table is-fullwidth is-hoverable">
            <thead>
              <tr>
                <th>Name</th>
                <th>Contact</th>
                <th>Location</th>
                <th>Status</th>
                <th>Approved</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="company in companies" :key="company.id">
                <td>
                  <div class="media">
                    <div class="media-left" v-if="company.imageUrl">
                      <figure class="image is-48x48">
                        <img :src="company.imageUrl" :alt="company.name" class="is-rounded">
                      </figure>
                    </div>
                    <div class="media-content">
                      <p class="title is-6">{{ company.name }}</p>
                      <p class="subtitle is-7">{{ company.slug }}</p>
                    </div>
                  </div>
                </td>
                <td>
                  <p>{{ company.contactEmail }}</p>
                  <p class="has-text-grey is-size-7">{{ company.contactPhone }}</p>
                </td>
                <td>
                  <p>{{ company.addressCity }}, {{ company.addressRegion }}</p>
                  <p class="has-text-grey is-size-7">{{ company.addressStreet }}</p>
                </td>
                <td>
                  <span class="tag" :class="getStatusClass(company.isApproved)">
                    {{ company.isApproved ? 'Approved' : 'Pending' }}
                  </span>
                  <span v-if="company.isFeatured" class="tag is-info ml-1">Featured</span>
                </td>
                <td>
                  <span v-if="company.approvedAt">{{ formatDate(company.approvedAt) }}</span>
                  <span v-else class="has-text-grey">Not approved</span>
                </td>
                <td>
                  <div class="buttons">
                    <router-link
                      :to="{ name: 'AdminCompanyDetail', params: { id: company.id } }"
                      class="button is-small is-info">
                      <span class="icon">
                        <i class="fas fa-eye"></i>
                      </span>
                      <span>View</span>
                    </router-link>
                    <button
                      v-if="!company.isApproved"
                      class="button is-small is-success"
                      @click="approveCompany(company.id)"
                      :disabled="actionLoading">
                      <span class="icon">
                        <i class="fas fa-check"></i>
                      </span>
                      <span>Approve</span>
                    </button>
                    <button
                      v-if="!company.isApproved"
                      class="button is-small is-danger"
                      @click="rejectCompany(company.id)"
                      :disabled="actionLoading">
                      <span class="icon">
                        <i class="fas fa-times"></i>
                      </span>
                      <span>Reject</span>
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
      <p><strong>No companies found.</strong></p>
      <p>Try adjusting your search criteria or filters.</p>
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
import { companiesService } from '@/admin/services/companies';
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
const companies = ref([]);
const loading = ref(false);
const error = ref(null);
const actionLoading = ref(false);
const searchQuery = ref('');
const showPendingOnly = ref(false);

// Filters
const filters = ref({
  status: ''
});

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
const fetchCompanies = async () => {
  loading.value = true;
  error.value = null;

  try {
    const params = {
      filter: searchQuery.value,
      page: pagination.value.currentPage,
      pageSize: pagination.value.pageSize
    };

    console.log('🔍 Fetching companies with params:', params);

    // Використовуємо різні endpoints залежно від того, чи показуємо тільки pending
    const response = showPendingOnly.value
      ? await companiesService.getPendingCompanies(params)
      : await companiesService.getCompanies(params);

    console.log('📥 Raw API response:', response);

    // Спрощена обробка - перевіряємо всі можливі варіанти структури
    let companiesData = [];
    let paginationData = {};

    if (response) {
      // Варіант 1: { success: true, data: { data: [...], total: ..., etc } } - ПРАВИЛЬНИЙ!
      if (response.success && response.data && response.data.data) {
        companiesData = response.data.data;
        paginationData = response.data;
      }
      // Варіант 2: { success: true, data: { Data: [...], Total: ..., etc } }
      else if (response.success && response.data && response.data.Data) {
        companiesData = response.data.Data;
        paginationData = response.data;
      }
      // Варіант 3: { Data: [...], Total: ..., etc } (пряма відповідь)
      else if (response.Data) {
        companiesData = response.Data;
        paginationData = response;
      }
      // Варіант 4: [...] (масив даних)
      else if (Array.isArray(response)) {
        companiesData = response;
      }
      // Варіант 5: { data: [...] }
      else if (response.data && Array.isArray(response.data)) {
        companiesData = response.data;
      }
    }

    console.log('📋 Final companies data:', companiesData);
    console.log('📊 Final pagination data:', paginationData);

    // Встановлюємо дані
    companies.value = companiesData;

    // Встановлюємо пагінацію (API повертає з малих літер!)
    pagination.value = {
      currentPage: paginationData.currentPage || paginationData.CurrentPage || 1,
      totalPages: paginationData.lastPage || paginationData.LastPage || 1,
      totalItems: paginationData.total || paginationData.Total || companiesData.length,
      pageSize: paginationData.perPage || paginationData.PerPage || 15
    };

    console.log('✅ Final state:', {
      companiesCount: companies.value.length,
      pagination: pagination.value
    });
  } catch (err) {
    error.value = err.message || 'Failed to load companies';
  } finally {
    loading.value = false;
  }
};

const approveCompany = async (id) => {
  if (!confirm('Are you sure you want to approve this company?')) {
    return;
  }

  actionLoading.value = true;
  try {
    await companiesService.approveCompany(id);
    await fetchCompanies(); // Refresh data
  } catch (err) {
    error.value = err.message || 'Failed to approve company';
  } finally {
    actionLoading.value = false;
  }
};

const rejectCompany = async (id) => {
  if (!confirm('Are you sure you want to reject this company?')) {
    return;
  }

  actionLoading.value = true;
  try {
    await companiesService.rejectCompany(id);
    await fetchCompanies(); // Refresh data
  } catch (err) {
    error.value = err.message || 'Failed to reject company';
  } finally {
    actionLoading.value = false;
  }
};

const search = () => {
  pagination.value.currentPage = 1;
  fetchCompanies();
};

const debouncedSearch = debounce(search, 300);

const changePage = (page) => {
  pagination.value.currentPage = page;
  fetchCompanies();
};

// Utility methods
const formatDate = (dateString) => {
  return new Date(dateString).toLocaleDateString();
};

const formatStatus = (status) => {
  return status.charAt(0).toUpperCase() + status.slice(1);
};

const getStatusClass = (isApproved) => {
  return isApproved ? 'is-success' : 'is-warning';
};

const truncateText = (text, length) => {
  if (!text) return '';
  return text.length > length ? text.substring(0, length) + '...' : text;
};

// Lifecycle
onMounted(() => {
  fetchCompanies();
});
</script>

<style scoped>
.company-list {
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
