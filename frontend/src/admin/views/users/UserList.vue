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
    <div class="card mb-4">
      <div class="card-content">
        <div class="columns is-multiline">
          <div class="column is-4">
            <div class="field">
              <label class="label">Search</label>
              <div class="control has-icons-left">
                <input 
                  class="input" 
                  type="text" 
                  placeholder="Name, email, username..." 
                  v-model="filters.search"
                  @keyup.enter="fetchUsers">
                <span class="icon is-small is-left">
                  <i class="fas fa-search"></i>
                </span>
              </div>
            </div>
          </div>
          <div class="column is-4">
            <div class="field">
              <label class="label">Role</label>
              <div class="control">
                <div class="select is-fullwidth">
                  <select v-model="filters.role">
                    <option value="">All Roles</option>
                    <option value="admin">Admin</option>
                    <option value="seller">Seller</option>
                    <option value="customer">Customer</option>
                  </select>
                </div>
              </div>
            </div>
          </div>
          <div class="column is-4">
            <div class="field">
              <label class="label">Status</label>
              <div class="control">
                <div class="select is-fullwidth">
                  <select v-model="filters.status">
                    <option value="">All Statuses</option>
                    <option value="active">Active</option>
                    <option value="inactive">Inactive</option>
                    <option value="banned">Banned</option>
                    <option value="pending">Pending</option>
                  </select>
                </div>
              </div>
            </div>
          </div>
          <div class="column is-12">
            <div class="field is-grouped is-grouped-right">
              <div class="control">
                <button 
                  class="button is-light" 
                  @click="resetFilters">
                  Reset
                </button>
              </div>
              <div class="control">
                <button 
                  class="button is-primary" 
                  @click="fetchUsers"
                  :class="{ 'is-loading': loading }">
                  Apply Filters
                </button>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Users Table -->
    <div class="card">
      <div class="card-content">
        <div v-if="loading && !users.length" class="has-text-centered py-6">
          <span class="icon is-large">
            <i class="fas fa-spinner fa-pulse fa-2x"></i>
          </span>
          <p class="mt-2">Loading users...</p>
        </div>
        <div v-else-if="!users.length" class="has-text-centered py-6">
          <span class="icon is-large">
            <i class="fas fa-users fa-2x"></i>
          </span>
          <p class="mt-2">No users found</p>
          <p class="mt-2">Try adjusting your filters or add a new user</p>
          <div class="mt-4">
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
        <div v-else>
          <div class="table-container">
            <table class="table is-fullwidth is-hoverable">
              <thead>
                <tr>
                  <th>Name</th>
                  <th>Email</th>
                  <th>Username</th>
                  <th>Role</th>
                  <th>Status</th>
                  <th>Registered</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="user in users" :key="user.id">
                  <td>{{ user.firstName }} {{ user.lastName }}</td>
                  <td>{{ user.email }}</td>
                  <td>{{ user.username }}</td>
                  <td>
                    <span class="tag" :class="getRoleClass(user.role)">
                      {{ user.role }}
                    </span>
                  </td>
                  <td>
                    <status-badge 
                      :status="user.status" 
                      type="user" />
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
                        v-if="user.status !== 'banned'"
                        class="button is-warning" 
                        @click="confirmBan(user)"
                        title="Ban User">
                        <span class="icon is-small">
                          <i class="fas fa-ban"></i>
                        </span>
                      </button>
                      <button 
                        v-else
                        class="button is-success" 
                        @click="confirmUnban(user)"
                        title="Unban User">
                        <span class="icon is-small">
                          <i class="fas fa-check"></i>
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
    <div class="modal" :class="{ 'is-active': showUserModal }">
      <div class="modal-background" @click="closeUserModal"></div>
      <div class="modal-card">
        <header class="modal-card-head">
          <p class="modal-card-title">{{ isEditMode ? 'Edit User' : 'Add User' }}</p>
          <button class="delete" aria-label="close" @click="closeUserModal"></button>
        </header>
        <section class="modal-card-body">
          <div class="field">
            <label class="label">First Name*</label>
            <div class="control">
              <input 
                class="input" 
                type="text" 
                v-model="userForm.firstName" 
                required
                placeholder="Enter first name">
            </div>
          </div>
          
          <div class="field">
            <label class="label">Last Name*</label>
            <div class="control">
              <input 
                class="input" 
                type="text" 
                v-model="userForm.lastName" 
                required
                placeholder="Enter last name">
            </div>
          </div>
          
          <div class="field">
            <label class="label">Username*</label>
            <div class="control">
              <input 
                class="input" 
                type="text" 
                v-model="userForm.username" 
                required
                placeholder="Enter username">
            </div>
          </div>
          
          <div class="field">
            <label class="label">Email*</label>
            <div class="control">
              <input 
                class="input" 
                type="email" 
                v-model="userForm.email" 
                required
                placeholder="Enter email">
            </div>
          </div>
          
          <div class="field" v-if="!isEditMode">
            <label class="label">Password*</label>
            <div class="control">
              <input 
                class="input" 
                type="password" 
                v-model="userForm.password" 
                required
                placeholder="Enter password">
            </div>
          </div>
          
          <div class="field">
            <label class="label">Role*</label>
            <div class="control">
              <div class="select is-fullwidth">
                <select v-model="userForm.role" required>
                  <option value="admin">Admin</option>
                  <option value="seller">Seller</option>
                  <option value="customer">Customer</option>
                </select>
              </div>
            </div>
          </div>
          
          <div class="field">
            <label class="label">Status*</label>
            <div class="control">
              <div class="select is-fullwidth">
                <select v-model="userForm.status" required>
                  <option value="active">Active</option>
                  <option value="inactive">Inactive</option>
                  <option value="banned">Banned</option>
                  <option value="pending">Pending</option>
                </select>
              </div>
            </div>
          </div>
        </section>
        <footer class="modal-card-foot">
          <button 
            class="button is-primary" 
            @click="saveUser"
            :class="{ 'is-loading': saving }"
            :disabled="!isFormValid">
            {{ isEditMode ? 'Update User' : 'Create User' }}
          </button>
          <button class="button" @click="closeUserModal">Cancel</button>
        </footer>
      </div>
    </div>

    <!-- Ban Confirmation Modal -->
    <confirm-dialog
      :is-open="showBanModal"
      title="Ban User"
      :message="`Are you sure you want to ban ${userToBan?.firstName} ${userToBan?.lastName}? This will prevent them from logging in.`"
      confirm-text="Ban User"
      cancel-text="Cancel"
      confirm-button-class="is-warning"
      @confirm="banUser"
      @cancel="cancelBan" />

    <!-- Unban Confirmation Modal -->
    <confirm-dialog
      :is-open="showUnbanModal"
      title="Unban User"
      :message="`Are you sure you want to unban ${userToUnban?.firstName} ${userToUnban?.lastName}? This will allow them to log in again.`"
      confirm-text="Unban User"
      cancel-text="Cancel"
      confirm-button-class="is-success"
      @confirm="unbanUser"
      @cancel="cancelUnban" />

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

<script setup>
import { ref, reactive, computed, onMounted } from 'vue';
import { usersService } from '@/admin/services/users';
import StatusBadge from '@/admin/components/common/StatusBadge.vue';
import Pagination from '@/admin/components/common/Pagination.vue';
import ConfirmDialog from '@/admin/components/common/ConfirmDialog.vue';

// State
const users = ref([]);
const loading = ref(false);
const currentPage = ref(1);
const totalPages = ref(1);
const totalItems = ref(0);
const itemsPerPage = ref(10);

// User form state
const showUserModal = ref(false);
const isEditMode = ref(false);
const saving = ref(false);
const userForm = reactive({
  firstName: '',
  lastName: '',
  username: '',
  email: '',
  password: '',
  role: 'customer',
  status: 'active'
});

// Ban/Unban state
const showBanModal = ref(false);
const showUnbanModal = ref(false);
const userToBan = ref(null);
const userToUnban = ref(null);

// Delete state
const showDeleteModal = ref(false);
const userToDelete = ref(null);

// Filters
const filters = reactive({
  search: '',
  role: '',
  status: ''
});

// Computed properties
const isFormValid = computed(() => {
  if (isEditMode.value) {
    return userForm.firstName && userForm.lastName && userForm.username && userForm.email && userForm.role && userForm.status;
  } else {
    return userForm.firstName && userForm.lastName && userForm.username && userForm.email && userForm.password && userForm.role && userForm.status;
  }
});

// Fetch users
const fetchUsers = async (page = 1) => {
  loading.value = true;
  currentPage.value = page;
  
  try {
    const response = await usersService.getUsers({
      page: currentPage.value,
      limit: itemsPerPage.value,
      ...filters
    });
    
    if (response.users) {
      users.value = response.users;
    } else {
      users.value = [];
    }
    
    if (response.pagination) {
      totalPages.value = response.pagination.totalPages;
      totalItems.value = response.pagination.total;
      currentPage.value = response.pagination.page;
    }
  } catch (error) {
    console.error('Error fetching users:', error);
  } finally {
    loading.value = false;
  }
};

// Reset filters
const resetFilters = () => {
  filters.search = '';
  filters.role = '';
  filters.status = '';
  fetchUsers(1);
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
    case 'customer':
      return 'is-success';
    default:
      return 'is-light';
  }
};

// Open create modal
const openCreateModal = () => {
  isEditMode.value = false;
  
  // Reset form
  userForm.firstName = '';
  userForm.lastName = '';
  userForm.username = '';
  userForm.email = '';
  userForm.password = '';
  userForm.role = 'customer';
  userForm.status = 'active';
  
  showUserModal.value = true;
};

// Open edit modal
const openEditModal = (user) => {
  isEditMode.value = true;
  
  // Fill form with user data
  userForm.id = user.id;
  userForm.firstName = user.firstName;
  userForm.lastName = user.lastName;
  userForm.username = user.username;
  userForm.email = user.email;
  userForm.password = '';
  userForm.role = user.role;
  userForm.status = user.status;
  
  showUserModal.value = true;
};

// Close user modal
const closeUserModal = () => {
  showUserModal.value = false;
};

// Save user
const saveUser = async () => {
  if (!isFormValid.value) return;
  
  saving.value = true;
  
  try {
    if (isEditMode.value) {
      // Update existing user
      await usersService.updateUser(userForm.id, userForm);
      
      // Update user in list
      const index = users.value.findIndex(u => u.id === userForm.id);
      if (index !== -1) {
        users.value[index] = { ...users.value[index], ...userForm };
      }
    } else {
      // Create new user
      const newUser = await usersService.createUser(userForm);
      
      // Add to list if on first page
      if (currentPage.value === 1) {
        users.value.unshift(newUser);
      } else {
        // Refresh the list
        fetchUsers(1);
      }
    }
    
    // Close modal
    closeUserModal();
  } catch (error) {
    console.error('Error saving user:', error);
  } finally {
    saving.value = false;
  }
};

// Confirm ban
const confirmBan = (user) => {
  userToBan.value = user;
  showBanModal.value = true;
};

// Cancel ban
const cancelBan = () => {
  showBanModal.value = false;
  userToBan.value = null;
};

// Ban user
const banUser = async () => {
  if (!userToBan.value) return;
  
  try {
    await usersService.banUser(userToBan.value.id);
    
    // Update user in list
    const index = users.value.findIndex(u => u.id === userToBan.value.id);
    if (index !== -1) {
      users.value[index].status = 'banned';
    }
    
    showBanModal.value = false;
    userToBan.value = null;
  } catch (error) {
    console.error('Error banning user:', error);
  }
};

// Confirm unban
const confirmUnban = (user) => {
  userToUnban.value = user;
  showUnbanModal.value = true;
};

// Cancel unban
const cancelUnban = () => {
  showUnbanModal.value = false;
  userToUnban.value = null;
};

// Unban user
const unbanUser = async () => {
  if (!userToUnban.value) return;
  
  try {
    await usersService.unbanUser(userToUnban.value.id);
    
    // Update user in list
    const index = users.value.findIndex(u => u.id === userToUnban.value.id);
    if (index !== -1) {
      users.value[index].status = 'active';
    }
    
    showUnbanModal.value = false;
    userToUnban.value = null;
  } catch (error) {
    console.error('Error unbanning user:', error);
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
    
    // Remove from list
    users.value = users.value.filter(u => u.id !== userToDelete.value.id);
    
    showDeleteModal.value = false;
    userToDelete.value = null;
  } catch (error) {
    console.error('Error deleting user:', error);
  }
};

// Lifecycle hooks
onMounted(() => {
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
