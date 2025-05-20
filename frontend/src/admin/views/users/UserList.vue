<template>
  <div class="user-list">
    <div class="level">
      <div class="level-left">
        <div class="level-item">
          <h1 class="title">Users</h1>
        </div>
      </div>
      <div class="level-right">
        <div class="level-item">
          <button
            class="button is-primary"
            @click="openCreateModal">
            <span class="icon">
              <i class="fas fa-plus"></i>
            </span>
            <span>Add User</span>
          </button>
        </div>
      </div>
    </div>

    <!-- Filters -->
    <user-filters @filter-changed="handleFilterChange" />

    <!-- Users Table -->
    <div class="card">
      <div class="card-content">
        <div v-if="loading && !users.length" class="has-text-centered py-6">
          <span class="icon is-large">
            <i class="fas fa-spinner fa-pulse fa-2x"></i>
          </span>
          <p class="mt-2">Loading users...</p>
        </div>
        <div v-else-if="error" class="has-text-centered py-6">
          <div class="error-state">
            <span class="icon is-large">
              <i class="fas fa-exclamation-triangle fa-2x"></i>
            </span>
            <h3 class="title is-5 mt-4">Error Loading Users</h3>
            <p class="subtitle is-6 mt-2">{{ error }}</p>
            <div class="mt-4 buttons is-centered">
              <button
                class="button is-light"
                @click="resetFilters">
                <span class="icon">
                  <i class="fas fa-undo"></i>
                </span>
                <span>Reset Filters</span>
              </button>
              <button
                class="button is-primary"
                @click="fetchUsers(currentPage)">
                <span class="icon">
                  <i class="fas fa-sync"></i>
                </span>
                <span>Try Again</span>
              </button>
            </div>
          </div>
        </div>
        <div v-else-if="!filteredUsers.length" class="has-text-centered py-6">
          <div class="empty-state">
            <span class="icon is-large">
              <i class="fas fa-search fa-2x"></i>
            </span>
            <h3 class="title is-5 mt-4">No users found</h3>
            <p class="subtitle is-6 mt-2">
              <template v-if="hasActiveFilters">
                No results match your current filters.
                <template v-if="activeFilters.role">
                  <br><strong>Role filter:</strong> {{ activeFilters.role }}
                </template>
                <template v-if="activeFilters.search">
                  <br><strong>Search term:</strong> {{ activeFilters.search }}
                </template>
              </template>
              <template v-else>
                There are no users in the system yet.
              </template>
            </p>
            <div class="mt-4 buttons is-centered">
              <button
                v-if="hasActiveFilters"
                class="button is-light"
                @click="resetFilters">
                <span class="icon">
                  <i class="fas fa-undo"></i>
                </span>
                <span>Reset Filters</span>
              </button>
              <button
                class="button is-primary"
                @click="openCreateModal">
                <span class="icon">
                  <i class="fas fa-plus"></i>
                </span>
                <span>Add User</span>
              </button>
            </div>
          </div>
        </div>
        <div v-else>
          <div class="table-container">
            <table class="table is-fullwidth is-hoverable">
              <thead>
                <tr>
                  <th>Name</th>
                  <th>Email</th>
                  <th>Username</th>
                  <th>Role</th>
                  <th>Registered</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="user in filteredUsers" :key="user.id">
                  <td>{{ user.firstName }} {{ user.lastName }}</td>
                  <td>{{ user.email }}</td>
                  <td>{{ user.username }}</td>
                  <td>
                    <span class="tag" :class="getRoleClass(user.role)">
                      {{ user.role }}
                    </span>
                  </td>
                  <td>{{ formatDate(user.createdAt) }}</td>
                  <td>
                    <div class="buttons are-small">
                      <router-link
                        :to="`/admin/users/${user.id}`"
                        class="button is-info"
                        title="View">
                        <span class="icon is-small">
                          <i class="fas fa-eye"></i>
                        </span>
                      </router-link>
                      <button
                        class="button is-primary"
                        @click="openEditModal(user)"
                        title="Edit">
                        <span class="icon is-small">
                          <i class="fas fa-edit"></i>
                        </span>
                      </button>

                      <button
                        class="button is-danger"
                        @click="confirmDelete(user)"
                        title="Delete">
                        <span class="icon is-small">
                          <i class="fas fa-trash"></i>
                        </span>
                      </button>
                    </div>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>

          <!-- Pagination -->
          <pagination
            :current-page="currentPage"
            :total-pages="totalPages"
            @page-changed="handlePageChange" />
        </div>
      </div>
    </div>

    <!-- User Form Modal -->
    <user-form-modal
      :is-open="showUserModal"
      :user="isEditMode ? selectedUser : null"
      @close="closeUserModal"
      @save="saveUser" />


    <!-- Delete Confirmation Modal -->
    <confirm-dialog
      :is-open="showDeleteModal"
      title="Delete User"
      :message="`Are you sure you want to delete ${userToDelete?.firstName} ${userToDelete?.lastName}? This action cannot be undone.`"
      confirm-text="Delete"
      cancel-text="Cancel"
      @confirm="deleteUser"
      @cancel="cancelDelete" />
  </div>
</template>

<style scoped>
.button.is-text {
  text-decoration: none;
  padding: 0.5rem;
  height: auto;
  border-radius: 4px;
}

.button.is-text:hover {
  background-color: rgba(0, 0, 0, 0.05);
}

/* Smooth transition for advanced filters */
.column {
  transition: all 0.3s ease;
}

/* Empty state styling */
.empty-state {
  padding: 2rem;
  max-width: 500px;
  margin: 0 auto;
}

.empty-state .icon {
  color: #dbdbdb;
}

.empty-state .title {
  color: #363636;
  margin-bottom: 0.5rem;
}

.empty-state .subtitle {
  color: #7a7a7a;
  margin-bottom: 1.5rem;
}

/* Error state styling */
.error-state {
  padding: 2rem;
  max-width: 500px;
  margin: 0 auto;
}

.error-state .icon {
  color: #f14668;
}

.error-state .title {
  color: #363636;
  margin-bottom: 0.5rem;
}

.error-state .subtitle {
  color: #7a7a7a;
  margin-bottom: 1.5rem;
}
</style>

<script setup>
import { ref, computed, onMounted, watch, nextTick } from 'vue';
import { usersService } from '@/admin/services/users';
import Pagination from '@/admin/components/common/Pagination.vue';
import ConfirmDialog from '@/admin/components/common/ConfirmDialog.vue';
import UserFilters from '@/admin/components/users/UserFilters.vue';
import UserFormModal from '@/admin/components/users/UserFormModal.vue';
import { useToast } from '@/composables/useToast';

// Get toast functionality
const { showToast } = useToast();

// State
const users = ref([]);
const loading = ref(false);
const error = ref(null);
const currentPage = ref(1);
const totalPages = ref(1);
const totalItems = ref(0);
const itemsPerPage = ref(10);

// User form state
const showUserModal = ref(false);
const isEditMode = ref(false);
const selectedUser = ref(null);

// Delete state
const showDeleteModal = ref(false);
const userToDelete = ref(null);

// Current active filters
const activeFilters = ref({});

// Check if any filters are active
const hasActiveFilters = computed(() => {
  return Object.keys(activeFilters.value).length > 0;
});

// Computed property for filtered users (as a backup mechanism)
// This will filter users client-side if the API filtering fails
const filteredUsers = computed(() => {
  // If no filters are active, return all users
  if (!hasActiveFilters.value) {
    return users.value;
  }

  // Start with all users
  let result = [...users.value];

  // Apply role filter if present
  if (activeFilters.value.role) {
    const roleFilter = activeFilters.value.role.toLowerCase();
    console.log('🔍 Applying computed role filter:', roleFilter);

    result = result.filter(user =>
      user.role && user.role.toLowerCase() === roleFilter
    );

    console.log(`👥 Computed filtered users by role "${roleFilter}": ${result.length}`);
  }

  // Apply search filter if present
  if (activeFilters.value.search) {
    const searchFilter = activeFilters.value.search.toLowerCase();
    result = result.filter(user =>
      (user.username && user.username.toLowerCase().includes(searchFilter)) ||
      (user.email && user.email.toLowerCase().includes(searchFilter)) ||
      (user.firstName && user.firstName.toLowerCase().includes(searchFilter)) ||
      (user.lastName && user.lastName.toLowerCase().includes(searchFilter))
    );
  }

  return result;
});

// Handle filter changes from UserFilters component
const handleFilterChange = (filters) => {
  console.log('🔄 Filter changed:', JSON.stringify(filters));

  // First, clear the current filters to ensure reactivity
  activeFilters.value = {};

  // Force a UI update cycle
  nextTick(() => {
    // Create a completely new object using deep clone to ensure reactivity
    activeFilters.value = JSON.parse(JSON.stringify(filters));
    console.log('🔄 Active filters updated:', JSON.stringify(activeFilters.value));

    // Specifically log role filter if present
    if (activeFilters.value.role) {
      console.log('👤 Role filter applied:', activeFilters.value.role);
    }

    // Reset to first page when filters change
    console.log('📊 Calling fetchUsers with page 1');

    // Use nextTick to ensure the activeFilters update has been processed
    nextTick(() => {
      // Reset users array first to force UI update
      users.value = [];

      // Then fetch new data
      fetchUsers(1);
    });
  });
};

// Fetch users
const fetchUsers = async (page = 1) => {
  console.log('🚀 fetchUsers called with page:', page);

  // Set loading state
  loading.value = true;
  error.value = null;
  currentPage.value = page;

  try {
    // First, clear the current users array to ensure UI updates
    users.value = [];

    // Force a UI update before proceeding
    await nextTick();

    // Create a fresh copy of active filters to avoid reference issues
    const currentFilters = JSON.parse(JSON.stringify(activeFilters.value));

    // Combine pagination with active filters
    const params = {
      page: currentPage.value,
      limit: itemsPerPage.value,
      ...currentFilters
    };

    console.log('📤 Fetching users with params:', JSON.stringify(params));
    console.log('🔍 Active filters at fetch time:', JSON.stringify(currentFilters));

    // If role filter is present, specifically log it
    if (params.role) {
      console.log('👤 Using role filter:', params.role);
    }

    // Make the API request
    const response = await usersService.getUsers(params);

    // The service now handles error cases and returns a standardized response
    console.log('📥 Response received with status:', response.status || 'unknown');
    console.log('📊 User count in response:', response.users?.length || 0);

    // Wait for next tick to ensure Vue's reactivity system is ready
    await nextTick();

    // Create a completely new array to ensure reactivity
    // Use JSON parse/stringify for deep cloning to break all references
    const newUsers = Array.isArray(response.users)
      ? JSON.parse(JSON.stringify(response.users))
      : [];

    console.log('🔄 New users array created with length:', newUsers.length);

    // Assign the new array to the reactive ref
    users.value = newUsers;
    console.log('✅ Updated users array with length:', users.value.length);

    // Update pagination information
    if (response.pagination) {
      totalPages.value = response.pagination.totalPages || 1;
      totalItems.value = response.pagination.total || 0;
      currentPage.value = response.pagination.page || 1;
      console.log('📄 Pagination updated:', {
        totalPages: totalPages.value,
        totalItems: totalItems.value,
        currentPage: currentPage.value
      });
    } else {
      // Default values if pagination is not provided
      totalPages.value = 1;
      totalItems.value = users.value.length;
      currentPage.value = 1;
      console.log('⚠️ Using default pagination values');
    }

    // If we got an empty array but no error was thrown, check if filters are active
    if (users.value.length === 0 && hasActiveFilters.value) {
      console.log('⚠️ No users found with current filters');
      console.log('🔍 Active filters that returned no results:', JSON.stringify(currentFilters));
    }

    // Force a final UI update
    await nextTick();
    console.log('🏁 fetchUsers completed successfully');

  } catch (err) {
    console.error('❌ Error in fetchUsers function:', err);
    error.value = err.message || 'An unexpected error occurred';
    users.value = [];
    totalPages.value = 1;
    totalItems.value = 0;
  } finally {
    loading.value = false;
  }
};

// Reset filters - now just emits an empty filter event
const resetFilters = () => {
  handleFilterChange({});
};

// Handle page change
const handlePageChange = (page) => {
  fetchUsers(page);
};

// Format date
const formatDate = (dateString) => {
  if (!dateString) return '';

  return new Intl.DateTimeFormat('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric'
  }).format(new Date(dateString));
};

// Get role class
const getRoleClass = (role) => {
  if (!role) return 'is-light';

  switch (role.toLowerCase()) {
    case 'admin':
      return 'is-danger';
    case 'seller':
      return 'is-info';
    case 'buyer':
      return 'is-success';
    case 'moderator':
      return 'is-warning';
    default:
      console.warn(`Unknown role: ${role}`);
      return 'is-light';
  }
};

// Open create modal
const openCreateModal = () => {
  isEditMode.value = false;
  selectedUser.value = null;
  showUserModal.value = true;
};

// Open edit modal
const openEditModal = (user) => {
  isEditMode.value = true;
  selectedUser.value = { ...user }; // Create a copy to avoid reference issues
  showUserModal.value = true;
};

// Close user modal
const closeUserModal = () => {
  showUserModal.value = false;
  selectedUser.value = null;
};

// Save user
const saveUser = async (userData) => {
  try {
    // Log the user data being saved (without password)
    const debugPayload = { ...userData };
    if (debugPayload.password) {
      debugPayload.password = '[REDACTED]';
    }
    console.log('Saving user data:', debugPayload);
    console.log('Password field included in payload:', Object.prototype.hasOwnProperty.call(userData, 'password'));

    if (isEditMode.value) {
      // Update existing user
      const updatedUser = await usersService.updateUser(userData.id, userData);
      showToast('✅ User updated successfully', 'success');

      console.log('Updated user data received from server:', updatedUser);

      // Refresh the list to get updated data from the server
      await fetchUsers(currentPage.value);

      // Close modal only after successful update
      closeUserModal();
    } else {
      // Create new user
      const newUser = await usersService.createUser(userData);
      showToast('✅ User created successfully', 'success');

      console.log('New user data received from server:', newUser);

      // Refresh the list to get updated data from the server
      await fetchUsers(1);

      // Close modal only after successful creation
      closeUserModal();
    }
  } catch (error) {
    console.error('Error saving user:', error);

    // Get detailed error message
    let errorMessage = 'An unexpected error occurred';

    if (error.message) {
      errorMessage = error.message;
    } else if (error.response?.data?.message) {
      errorMessage = error.response.data.message;
    }

    // Check for specific error about password field
    if (errorMessage.includes('Password field')) {
      errorMessage = 'Password field should be removed when not updating password. Please try again.';
      console.error('Password field error detected. This should not happen with the current implementation.');
    }

    // Show error toast
    showToast(`❌ ${errorMessage}`, 'error');

    // Don't close the modal on error so the user can fix the issue
  }
};





// Confirm delete
const confirmDelete = (user) => {
  userToDelete.value = user;
  showDeleteModal.value = true;
};

// Cancel delete
const cancelDelete = () => {
  showDeleteModal.value = false;
  userToDelete.value = null;
};

// Delete user
const deleteUser = async () => {
  if (!userToDelete.value) return;

  try {
    await usersService.deleteUser(userToDelete.value.id);

    // Refresh the list to get updated data from the server
    // If we're on the last page and there's only one user, go to the previous page
    if (users.value.length === 1 && currentPage.value > 1) {
      await fetchUsers(currentPage.value - 1);
    } else {
      await fetchUsers(currentPage.value);
    }

    showDeleteModal.value = false;
    userToDelete.value = null;
  } catch (error) {
    console.error('Error deleting user:', error);
    // Error handling is done in the service
  }
};

// Add a deep watch for the users array to help debug reactivity issues
watch(users, (newUsers, oldUsers) => {
  console.log('👥 Users array changed!');
  console.log('📊 New users count:', newUsers.length);
  console.log('📊 Old users count:', oldUsers.length);

  // Log the first few users for debugging
  if (newUsers.length > 0) {
    console.log('👤 First new user:', newUsers[0]);
  }
}, { deep: true });

// Add a watch for activeFilters to track changes
watch(activeFilters, (newFilters, oldFilters) => {
  console.log('🔍 Active filters changed!');
  console.log('🆕 New filters:', JSON.stringify(newFilters));
  console.log('🔄 Old filters:', JSON.stringify(oldFilters));

  // If role filter changed, log it specifically
  if (newFilters.role !== oldFilters.role) {
    console.log('👤 Role filter changed from', oldFilters.role || 'none', 'to', newFilters.role || 'none');
  }
}, { deep: true });

// Add a watch for filteredUsers to track changes
watch(filteredUsers, (newFilteredUsers, oldFilteredUsers) => {
  console.log('🔍 Filtered users changed!');
  console.log('📊 New filtered users count:', newFilteredUsers.length);
  console.log('📊 Old filtered users count:', oldFilteredUsers.length);

  // If role filter is active, log the filtered users by role
  if (activeFilters.value.role) {
    console.log(`👥 Users filtered by role "${activeFilters.value.role}": ${newFilteredUsers.length}`);
  }
});

// Lifecycle hooks
onMounted(() => {
  console.log('UserList component mounted');
  fetchUsers();
});
</script>

<style scoped>
.user-list {
  padding: 1rem;
}

.title {
  margin-bottom: 1.5rem;
}

.mb-4 {
  margin-bottom: 1.5rem;
}

.mt-2 {
  margin-top: 0.5rem;
}

.mt-4 {
  margin-top: 1.5rem;
}

.py-6 {
  padding-top: 3rem;
  padding-bottom: 3rem;
}

.table th {
  font-weight: 600;
  color: #363636;
  background-color: #f9f9f5;
}

.button.is-primary {
  background-color: #ff7700;
}

.button.is-primary:hover {
  background-color: #e66a00;
}
</style>
