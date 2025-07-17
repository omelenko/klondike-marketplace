<template>
  <div class="admin-card">
    <div class="admin-card-header">
      <h3 class="admin-card-title">
        <i class="fas fa-users admin-card-icon"></i>
        Company Users
      </h3>
      <div class="admin-card-actions">
        <button class="admin-btn admin-btn-sm admin-btn-primary" @click="showCreateUserModal" :disabled="loading">
          <i class="fas fa-plus"></i>
          Add User
        </button>
        <button class="admin-btn admin-btn-sm admin-btn-secondary" @click="fetchUsers" :disabled="loading">
          <i class="fas fa-sync-alt" :class="{ 'fa-spin': loading }"></i>
        </button>
      </div>
    </div>
    <div class="admin-card-content">
      
      <!-- Loading State with Skeleton -->
      <div v-if="loading" class="loading-state">
        <div class="skeleton-table">
          <div class="skeleton-row" v-for="i in 5" :key="i">
            <div class="skeleton-cell skeleton-avatar"></div>
            <div class="skeleton-cell skeleton-text"></div>
            <div class="skeleton-cell skeleton-text-short"></div>
            <div class="skeleton-cell skeleton-text-short"></div>
          </div>
        </div>
      </div>

      <!-- Error State -->
      <div v-else-if="error" class="error-state">
        <i class="fas fa-exclamation-triangle"></i>
        <span>{{ error }}</span>
        <button
          @click="fetchUsers()"
          class="admin-btn admin-btn-sm admin-btn-primary retry-btn"
          :disabled="loading">
          <i class="fas fa-redo"></i>
          Retry
        </button>
      </div>

      <!-- Empty State -->
      <div v-else-if="!users.length" class="empty-state">
        <i class="fas fa-user-slash"></i>
        <span>No users found for this company</span>
      </div>

      <!-- Users Table -->
      <div v-else class="users-table-wrapper">
        <table class="admin-table users-table">
          <thead>
            <tr>
              <th>User</th>
              <th>Role</th>
              <th>Status</th>
              <th>Joined</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="companyUser in users" :key="companyUser.id" class="user-row">
              <td class="user-cell">
                <div class="user-info">
                  <div class="user-avatar">
                    <i class="fas fa-user"></i>
                  </div>
                  <div class="user-details">
                    <div class="user-name">{{ companyUser.user?.username || 'N/A' }}</div>
                    <div class="user-email">{{ companyUser.user?.email || 'N/A' }}</div>
                  </div>
                </div>
              </td>
              <td class="role-cell">
                <span class="role-badge" :class="getRoleClass(companyUser.user?.role)">
                  <i class="fas" :class="getRoleIcon(companyUser.user?.role)"></i>
                  {{ formatRole(companyUser.user?.role) }}
                </span>
              </td>
              <td class="status-cell">
                <span class="status-badge" :class="getStatusClass(companyUser.user?.isApproved)">
                  <i class="fas" :class="getStatusIcon(companyUser.user?.isApproved)"></i>
                  {{ companyUser.user?.isApproved ? 'Active' : 'Pending' }}
                </span>
              </td>
              <td class="date-cell">
                <div class="date-info">
                  <div class="date-primary">{{ formatDate(companyUser.createdAt) }}</div>
                  <div class="date-secondary">{{ formatTime(companyUser.createdAt) }}</div>
                </div>
              </td>
              <td class="actions-cell">
                <div class="action-buttons">
                  <router-link
                    :to="`/admin/users/${companyUser.userId}`"
                    class="admin-btn admin-btn-xs admin-btn-primary"
                    title="View User">
                    <i class="fas fa-eye"></i>
                  </router-link>
                  <button
                    class="admin-btn admin-btn-xs admin-btn-secondary"
                    @click="editUserRole(companyUser)"
                    title="Edit Role">
                    <i class="fas fa-edit"></i>
                  </button>
                  <button
                    v-if="!companyUser.isOwner"
                    class="admin-btn admin-btn-xs admin-btn-danger"
                    @click="removeUser(companyUser)"
                    title="Remove User">
                    <i class="fas fa-times"></i>
                  </button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <!-- Summary -->
      <div v-if="users.length" class="users-summary">
        <div class="summary-item">
          <span class="summary-label">Total Users:</span>
          <span class="summary-value">{{ users.length }}</span>
        </div>
        <div class="summary-item">
          <span class="summary-label">Active:</span>
          <span class="summary-value">{{ activeUsersCount }}</span>
        </div>
        <div class="summary-item">
          <span class="summary-label">Pending:</span>
          <span class="summary-value">{{ pendingUsersCount }}</span>
        </div>
      </div>

    </div>

    <!-- User Form Modal -->
    <UserFormModal
      v-if="isUserModalOpen"
      :is-open="isUserModalOpen"
      @close="closeUserModal"
      @save="saveUser"
    />
  </div>
</template>

<script setup>
import { ref, computed, onMounted, onUnmounted } from 'vue';
import { companiesService } from '@/admin/services/companies';
import { usersService } from '@/admin/services/users';
import UserFormModal from '@/admin/components/users/UserFormModal.vue';
import { useToast } from '@/composables/useToast';

// Debounce функція для оптимізації пошуку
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

const props = defineProps({
  companyId: {
    type: String,
    required: true
  }
});

// Reactive data
const users = ref([]);
const loading = ref(false);
const error = ref(null);

// Modal state
const isUserModalOpen = ref(false);

// Toast notifications
const { showToast } = useToast();

// Computed properties
const activeUsersCount = computed(() => {
  return users.value.filter(user => user.isApproved).length;
});

const pendingUsersCount = computed(() => {
  return users.value.filter(user => !user.isApproved).length;
});

// Methods
const fetchUsers = async (page = 1, searchTerm = '') => {
  loading.value = true;
  error.value = null;

  try {
    const params = {
      page,
      pageSize: 15
    };

    if (searchTerm.trim()) {
      params.filter = searchTerm.trim();
    }

    const response = await companiesService.getCompanyUsers(props.companyId, params);

    console.log('CompanyUsersTable received response:', response);

    // Обробляємо відповідь з новою структурою ApiResponse<PaginatedResponse<CompanyUserResponse>>
    if (response && response.success && response.data) {
      users.value = response.data.data || [];
      console.log('Users loaded:', users.value.length);
    } else {
      console.error('Invalid response structure:', response);
      users.value = [];
      error.value = 'Invalid response format from server';
    }
  } catch (err) {
    console.error('Error fetching users:', err);
    error.value = err.message || 'Failed to load company users';
    users.value = [];
  } finally {
    loading.value = false;
  }
};

const formatRole = (role) => {
  if (role === null || role === undefined) return 'Unknown';

  // Role is an enum number: Buyer=0, Seller=1, SellerOwner=2, Moderator=3, Admin=4
  switch (role) {
    case 0: return 'Buyer';
    case 1: return 'Seller';
    case 2: return 'Seller Owner';
    case 3: return 'Moderator';
    case 4: return 'Admin';
    default: return 'Unknown';
  }
};

const getRoleClass = (role) => {
  switch (role) {
    case 4: return 'role-admin';      // Admin
    case 3: return 'role-moderator';  // Moderator
    case 2: return 'role-owner';      // SellerOwner
    case 1: return 'role-seller';     // Seller
    case 0: return 'role-buyer';      // Buyer
    default: return 'role-unknown';
  }
};

const getRoleIcon = (role) => {
  switch (role) {
    case 4: return 'fa-crown';        // Admin
    case 3: return 'fa-shield-alt';   // Moderator
    case 2: return 'fa-user-tie';     // SellerOwner
    case 1: return 'fa-store';        // Seller
    case 0: return 'fa-user';         // Buyer
    default: return 'fa-question';
  }
};

const getStatusClass = (isApproved) => {
  return isApproved ? 'status-active' : 'status-pending';
};

const getStatusIcon = (isApproved) => {
  return isApproved ? 'fa-check-circle' : 'fa-clock';
};

const formatDate = (dateString) => {
  if (!dateString) return 'N/A';
  return new Date(dateString).toLocaleDateString('uk-UA');
};

const formatTime = (dateString) => {
  if (!dateString) return '';
  return new Date(dateString).toLocaleTimeString('uk-UA', { 
    hour: '2-digit', 
    minute: '2-digit' 
  });
};

const editUserRole = (user) => {
  // TODO: Implement role editing
  console.log('Edit role for user:', user);
};

const removeUser = (user) => {
  if (confirm(`Are you sure you want to remove ${user.username} from this company?`)) {
    // TODO: Implement user removal
    console.log('Remove user:', user);
  }
};

// Debounced search function
const debouncedSearch = debounce((searchTerm) => {
  fetchUsers(1, searchTerm);
}, 300);

// Search functionality
const searchUsers = (searchTerm) => {
  if (searchTerm.trim() === '') {
    fetchUsers();
  } else {
    debouncedSearch(searchTerm);
  }
};

// Modal functions
const showCreateUserModal = () => {
  isUserModalOpen.value = true;
};

const closeUserModal = () => {
  isUserModalOpen.value = false;
};

const saveUser = async (userData) => {
  try {
    loading.value = true;

    // Створюємо користувача з роллю Seller
    const userToCreate = {
      ...userData,
      role: 'Seller'
    };

    // Створюємо користувача
    const response = await usersService.createUser(userToCreate);

    if (response && response.success && response.data) {
      const newUserId = response.data.id;

      // Додаємо користувача до компанії
      await companiesService.addUserToCompany(props.companyId, {
        userId: newUserId,
        isOwner: false
      });

      showToast(`User "${userData.username}" has been created and added to the company`, 'success');

      // Оновлюємо список користувачів
      await fetchUsers();

      // Закриваємо модальне вікно
      closeUserModal();
    } else {
      throw new Error('Failed to create user');
    }
  } catch (err) {
    console.error('Error creating user:', err);
    showToast(`Failed to create user "${userData.username}". Please try again.`, 'error');
  } finally {
    loading.value = false;
  }
};

// Initialize
onMounted(() => {
  fetchUsers();
});

// Cleanup
onUnmounted(() => {
  // Очищаємо кеш для цієї компанії при виході з компонента
  companiesService.clearCache(`/api/admin/companies/${props.companyId}/users`);
});
</script>

<style scoped>
.loading-state,
.error-state,
.empty-state {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 0.5rem;
  padding: 2rem;
  color: var(--admin-text-muted);
  font-size: 0.9rem;
}

.error-state {
  color: var(--admin-danger);
}

.users-table-wrapper {
  overflow-x: auto;
  margin-bottom: 1rem;
}

.users-table {
  width: 100%;
  border-collapse: collapse;
}

.users-table th,
.users-table td {
  padding: 0.75rem;
  text-align: left;
  border-bottom: 1px solid var(--admin-border-light);
}

.users-table th {
  background: var(--admin-bg-secondary);
  font-weight: 600;
  color: var(--admin-text-secondary);
  font-size: 0.875rem;
  text-transform: uppercase;
  letter-spacing: 0.05em;
}

.user-row:hover {
  background: var(--admin-bg-tertiary);
}

.user-info {
  display: flex;
  align-items: center;
  gap: 0.75rem;
}

.user-avatar {
  width: 32px;
  height: 32px;
  border-radius: 50%;
  background: var(--admin-bg-tertiary);
  display: flex;
  align-items: center;
  justify-content: center;
  color: var(--admin-text-muted);
  font-size: 0.875rem;
}

.user-details {
  display: flex;
  flex-direction: column;
  gap: 0.25rem;
}

.user-name {
  font-weight: 500;
  color: var(--admin-text-primary);
  font-size: 0.9rem;
}

.user-email {
  font-size: 0.8rem;
  color: var(--admin-text-muted);
}

.role-badge,
.status-badge {
  display: inline-flex;
  align-items: center;
  gap: 0.25rem;
  padding: 0.25rem 0.5rem;
  border-radius: 12px;
  font-size: 0.75rem;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.05em;
}

.role-admin {
  background: var(--admin-danger);
  color: white;
}

.role-moderator {
  background: var(--admin-warning);
  color: var(--admin-text-primary);
}

.role-owner {
  background: var(--admin-info);
  color: white;
}

.role-seller {
  background: var(--admin-primary);
  color: white;
}

.role-buyer {
  background: var(--admin-success);
  color: white;
}

.role-unknown {
  background: var(--admin-bg-tertiary);
  color: var(--admin-text-muted);
}

.status-active {
  background: var(--admin-success);
  color: white;
}

.status-pending {
  background: var(--admin-warning);
  color: var(--admin-text-primary);
}

.date-info {
  display: flex;
  flex-direction: column;
  gap: 0.25rem;
}

.date-primary {
  font-size: 0.85rem;
  color: var(--admin-text-primary);
}

.date-secondary {
  font-size: 0.75rem;
  color: var(--admin-text-muted);
}

.action-buttons {
  display: flex;
  gap: 0.25rem;
}

.users-summary {
  display: flex;
  gap: 1rem;
  padding: 1rem;
  background: var(--admin-bg-secondary);
  border-radius: 6px;
  border: 1px solid var(--admin-border-light);
}

.summary-item {
  display: flex;
  flex-direction: column;
  gap: 0.25rem;
}

.summary-label {
  font-size: 0.75rem;
  color: var(--admin-text-muted);
  text-transform: uppercase;
  letter-spacing: 0.05em;
}

.summary-value {
  font-size: 1.25rem;
  font-weight: 600;
  color: var(--admin-text-primary);
}

@media (max-width: 768px) {
  .users-table th,
  .users-table td {
    padding: 0.5rem;
  }
  
  .user-info {
    gap: 0.5rem;
  }
  
  .user-avatar {
    width: 28px;
    height: 28px;
    font-size: 0.8rem;
  }
  
  .users-summary {
    flex-direction: column;
    gap: 0.5rem;
  }
}

.retry-btn {
  margin-top: 1rem;
}

.error-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 0.5rem;
}

/* Skeleton Loader Styles */
.skeleton-table {
  width: 100%;
}

.skeleton-row {
  display: flex;
  gap: 1rem;
  margin-bottom: 1rem;
  padding: 1rem;
  border-radius: 8px;
  background: #f8f9fa;
}

.skeleton-cell {
  background: linear-gradient(90deg, #e2e8f0 25%, #f1f5f9 50%, #e2e8f0 75%);
  background-size: 200% 100%;
  animation: skeleton-loading 1.5s infinite;
  border-radius: 4px;
}

.skeleton-avatar {
  width: 40px;
  height: 40px;
  border-radius: 50%;
}

.skeleton-text {
  height: 20px;
  flex: 1;
}

.skeleton-text-short {
  height: 20px;
  width: 80px;
}

@keyframes skeleton-loading {
  0% {
    background-position: 200% 0;
  }
  100% {
    background-position: -200% 0;
  }
}
</style>
