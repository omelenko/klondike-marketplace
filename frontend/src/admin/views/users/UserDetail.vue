<template>
  <div class="user-detail">
    <div class="level">
      <div class="level-left">
        <div class="level-item">
          <h1 class="title">User Details</h1>
        </div>
      </div>
      <div class="level-right">
        <div class="level-item">
          <router-link to="/admin/users" class="button is-light">
            <span class="icon">
              <i class="fas fa-arrow-left"></i>
            </span>
            <span>Back to Users</span>
          </router-link>
        </div>
      </div>
    </div>

    <div v-if="loading" class="has-text-centered py-6">
      <span class="icon is-large">
        <i class="fas fa-spinner fa-pulse fa-2x"></i>
      </span>
      <p class="mt-2">Loading user details...</p>
    </div>
    <div v-else-if="error" class="notification is-danger">
      <button class="delete" @click="error = null"></button>
      {{ error }}
    </div>
    <div v-else-if="!user.id" class="notification is-warning">
      <p>User not found.</p>
      <router-link to="/admin/users" class="button is-primary mt-4">
        Back to Users
      </router-link>
    </div>
    <div v-else>
      <!-- User Header -->
      <div class="card mb-4">
        <div class="card-content">
          <div class="columns">
            <div class="column is-8">
              <h2 class="user-title">{{ user.firstName }} {{ user.lastName }}</h2>
              <p class="user-subtitle">{{ user.email }}</p>
            </div>
            <div class="column is-4 has-text-right">
              <div class="buttons is-right">
                <button
                  class="button is-primary"
                  @click="openEditModal">
                  <span class="icon">
                    <i class="fas fa-edit"></i>
                  </span>
                  <span>Edit</span>
                </button>

                <button
                  class="button is-danger"
                  @click="confirmDelete">
                  <span class="icon">
                    <i class="fas fa-trash"></i>
                  </span>
                  <span>Delete</span>
                </button>
              </div>
            </div>
          </div>
        </div>
      </div>

      <div class="columns">
        <!-- User Profile -->
        <div class="column is-4">
          <div class="card">
            <div class="card-header">
              <p class="card-header-title">Profile</p>
            </div>
            <div class="card-content">
              <div class="user-avatar">
                <img
                  :src="user.avatar || 'https://via.placeholder.com/150'"
                  :alt="`${user.firstName} ${user.lastName}`"
                  @error="handleImageError">
              </div>

              <div class="info-group">
                <h3 class="info-label">Username</h3>
                <p class="info-value">{{ user.username }}</p>
              </div>

              <div class="info-group">
                <h3 class="info-label">Role</h3>
                <p class="info-value">
                  <span class="tag" :class="getRoleClass(user.role)">
                    {{ formatRole(user.role) }}
                  </span>
                </p>
              </div>



              <div class="info-group">
                <h3 class="info-label">Registered</h3>
                <p class="info-value">{{ formatDate(user.createdAt) }}</p>
              </div>

              <div class="info-group">
                <h3 class="info-label">Last Login</h3>
                <p class="info-value">{{ user.lastLogin ? formatDate(user.lastLogin) : 'Never' }}</p>
              </div>
            </div>
          </div>

          <div class="card mt-4">
            <div class="card-header">
              <p class="card-header-title">Contact Information</p>
            </div>
            <div class="card-content">
              <div class="info-group">
                <h3 class="info-label">Email</h3>
                <p class="info-value">
                  <a :href="`mailto:${user.email}`">{{ user.email }}</a>
                </p>
              </div>

              <div class="info-group">
                <h3 class="info-label">Phone</h3>
                <p class="info-value">{{ user.phone || 'Not provided' }}</p>
              </div>

              <div class="info-group">
                <h3 class="info-label">Address</h3>
                <address class="address">
                  <p v-if="user.address?.address1">{{ user.address.address1 }}</p>
                  <p v-if="user.address?.address2">{{ user.address.address2 }}</p>
                  <p v-if="user.address?.city || user.address?.state || user.address?.postalCode">
                    {{ user.address?.city || '' }}
                    {{ user.address?.city && user.address?.state ? ',' : '' }}
                    {{ user.address?.state || '' }}
                    {{ user.address?.postalCode ? user.address.postalCode : '' }}
                  </p>
                  <p v-if="user.address?.country">{{ user.address.country }}</p>
                  <p v-if="!user.address?.address1">Not provided</p>
                </address>
              </div>
            </div>
          </div>
        </div>

        <!-- User Activity -->
        <div class="column is-8">
          <div class="card">
            <div class="card-header">
              <p class="card-header-title">Orders</p>
              <div class="card-header-icon">
                <router-link
                  :to="`/admin/orders?userId=${user.id}`"
                  class="button is-small is-primary is-outlined">
                  <span>View All</span>
                  <span class="icon is-small">
                    <i class="fas fa-arrow-right"></i>
                  </span>
                </router-link>
              </div>
            </div>
            <div class="card-content">
              <div v-if="loadingOrders" class="has-text-centered py-4">
                <span class="icon">
                  <i class="fas fa-spinner fa-pulse"></i>
                </span>
                <p class="mt-2">Loading orders...</p>
              </div>
              <div v-else-if="!userOrders.length" class="has-text-centered py-4">
                <span class="icon is-large">
                  <i class="fas fa-shopping-cart fa-2x"></i>
                </span>
                <p class="mt-2">No orders found for this user</p>
              </div>
              <div v-else>
                <div class="table-container">
                  <table class="table is-fullwidth is-hoverable">
                    <thead>
                      <tr>
                        <th>Order ID</th>
                        <th>Date</th>
                        <th>Total</th>
                        <th>Status</th>
                        <th>Payment</th>
                        <th>Actions</th>
                      </tr>
                    </thead>
                    <tbody>
                      <tr v-for="order in userOrders" :key="order.id">
                        <td>{{ order.id }}</td>
                        <td>{{ formatDate(order.createdAt) }}</td>
                        <td>{{ formatCurrency(order.total) }}</td>
                        <td>
                          <status-badge
                            :status="order.status"
                            type="order" />
                        </td>
                        <td>
                          <status-badge
                            :status="order.paymentStatus"
                            type="payment" />
                        </td>
                        <td>
                          <div class="buttons are-small">
                            <router-link
                              :to="`/admin/orders/${order.id}`"
                              class="button is-info"
                              title="View">
                              <span class="icon is-small">
                                <i class="fas fa-eye"></i>
                              </span>
                            </router-link>
                          </div>
                        </td>
                      </tr>
                    </tbody>
                  </table>
                </div>
              </div>
            </div>
          </div>

          <div v-if="user.role === 'seller'" class="card mt-4">
            <div class="card-header">
              <p class="card-header-title">Seller Information</p>
            </div>
            <div class="card-content">
              <div class="info-group">
                <h3 class="info-label">Store Name</h3>
                <p class="info-value">{{ user.sellerInfo?.storeName || 'Not set' }}</p>
              </div>

              <div class="info-group">
                <h3 class="info-label">Store Description</h3>
                <p class="info-value">{{ user.sellerInfo?.storeDescription || 'Not provided' }}</p>
              </div>

              <div class="info-group">
                <h3 class="info-label">Products</h3>
                <p class="info-value">{{ user.sellerInfo?.productCount || 0 }}</p>
              </div>

              <div class="info-group">
                <h3 class="info-label">Sales</h3>
                <p class="info-value">{{ user.sellerInfo?.salesCount || 0 }} orders</p>
              </div>

              <div class="info-group">
                <h3 class="info-label">Revenue</h3>
                <p class="info-value">{{ formatCurrency(user.sellerInfo?.totalRevenue || 0) }}</p>
              </div>
            </div>
          </div>

          <!-- Activity Log -->
          <div class="card mt-4">
            <div class="card-header">
              <p class="card-header-title">Activity Log</p>
            </div>
            <div class="card-content">
              <div v-if="loadingActivity" class="has-text-centered py-4">
                <span class="icon">
                  <i class="fas fa-spinner fa-pulse"></i>
                </span>
                <p class="mt-2">Loading activity...</p>
              </div>
              <div v-else-if="!userActivity.length" class="has-text-centered py-4">
                <p>No activity recorded for this user</p>
              </div>
              <div v-else class="activity-list">
                <div v-for="activity in userActivity" :key="activity.id" class="activity-item">
                  <div class="activity-icon">
                    <span class="icon" :class="getActivityIconClass(activity.type)">
                      <i :class="getActivityIcon(activity.type)"></i>
                    </span>
                  </div>
                  <div class="activity-content">
                    <p class="activity-text">{{ activity.description }}</p>
                    <p class="activity-date">{{ formatDateTime(activity.createdAt) }}</p>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Edit User Modal -->
    <div class="modal" :class="{ 'is-active': showEditModal }">
      <div class="modal-background" @click="closeEditModal"></div>
      <div class="modal-card">
        <header class="modal-card-head">
          <p class="modal-card-title">Edit User</p>
          <button class="delete" aria-label="close" @click="closeEditModal"></button>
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

          <div class="field">
            <label class="label">Phone</label>
            <div class="control">
              <input
                class="input"
                type="tel"
                v-model="userForm.phone"
                placeholder="Enter phone number">
            </div>
          </div>

          <div class="field">
            <label class="label">Role*</label>
            <div class="control">
              <div class="select is-fullwidth">
                <select v-model="userForm.role" required>
                  <option value="admin">Admin</option>
                  <option value="seller">Seller</option>
                  <option value="buyer">Buyer</option>
                </select>
              </div>
            </div>
          </div>



          <div class="field">
            <label class="label">New Password</label>
            <div class="control">
              <input
                class="input"
                type="password"
                v-model="userForm.password"
                placeholder="Leave blank to keep current password">
            </div>
          </div>
        </section>
        <footer class="modal-card-foot">
          <button
            class="button is-primary"
            @click="updateUser"
            :class="{ 'is-loading': saving }"
            :disabled="!isFormValid">
            Update User
          </button>
          <button class="button" @click="closeEditModal">Cancel</button>
        </footer>
      </div>
    </div>



    <!-- Delete Confirmation Modal -->
    <confirm-dialog
      :is-open="showDeleteModal"
      title="Delete User"
      :message="`Are you sure you want to delete ${user.firstName} ${user.lastName}? This action cannot be undone.`"
      confirm-text="Delete"
      cancel-text="Cancel"
      @confirm="deleteUser"
      @cancel="cancelDelete" />
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { usersService } from '@/admin/services/users';
import { ordersService } from '@/admin/services/orders';
import StatusBadge from '@/admin/components/common/StatusBadge.vue';
import ConfirmDialog from '@/admin/components/common/ConfirmDialog.vue';

const route = useRoute();
const router = useRouter();

// State
const loading = ref(true);
const loadingOrders = ref(false);
const loadingActivity = ref(false);
const error = ref(null);
const user = ref({});
const userOrders = ref([]);
const userActivity = ref([]);

// Edit user state
const showEditModal = ref(false);
const saving = ref(false);
const userForm = reactive({
  firstName: '',
  lastName: '',
  username: '',
  email: '',
  phone: '',
  role: '',
  password: ''
});



// Delete state
const showDeleteModal = ref(false);

// Computed properties
const userId = computed(() => route.params.id);

const isFormValid = computed(() => {
  return userForm.firstName && userForm.lastName && userForm.username && userForm.email && userForm.role;
});

// Fetch user data
const fetchUser = async () => {
  loading.value = true;
  error.value = null;

  try {
    const data = await usersService.getUserById(userId.value);
    user.value = data;
  } catch (err) {
    console.error('Error fetching user:', err);
    error.value = 'Failed to load user data. Please try again.';
  } finally {
    loading.value = false;
  }
};

// Fetch user orders
const fetchUserOrders = async () => {
  loadingOrders.value = true;

  try {
    const response = await ordersService.getOrdersByCustomer(userId.value, { limit: 5 });

    if (response.orders) {
      userOrders.value = response.orders;
    } else {
      userOrders.value = [];
    }
  } catch (err) {
    console.error('Error fetching user orders:', err);
  } finally {
    loadingOrders.value = false;
  }
};

// Fetch user activity
const fetchUserActivity = async () => {
  loadingActivity.value = true;

  try {
    const activity = await usersService.getUserActivity(userId.value);
    userActivity.value = activity;
  } catch (err) {
    console.error('Error fetching user activity:', err);
  } finally {
    loadingActivity.value = false;
  }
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

// Format date and time
const formatDateTime = (dateString) => {
  if (!dateString) return '';

  return new Intl.DateTimeFormat('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  }).format(new Date(dateString));
};

// Format currency
const formatCurrency = (value) => {
  return new Intl.NumberFormat('uk-UA', {
    style: 'currency',
    currency: 'UAH'
  }).format(value);
};

// Convert role to a readable string format
const formatRole = (role) => {
  if (!role) return 'Unknown';

  // Convert role to string and handle different role formats
  let roleStr;

  if (typeof role === 'string') {
    roleStr = role;
  } else if (typeof role === 'number') {
    // Map numeric roles to string values
    // Buyer = 0, Seller = 1, SellerOwner = 2, Moderator = 3, Admin = 4
    const roleMap = {
      0: 'Buyer',
      1: 'Seller',
      2: 'Seller Owner',
      3: 'Moderator',
      4: 'Admin'
    };
    roleStr = roleMap[role] || 'Unknown';
  } else if (role && typeof role === 'object') {
    // Handle case when role is an object
    if (role.hasOwnProperty('name')) {
      roleStr = role.name;
    } else if (role.hasOwnProperty('value')) {
      if (typeof role.value === 'string') {
        roleStr = role.value;
      } else if (typeof role.value === 'number') {
        const roleMap = {
          0: 'Buyer',
          1: 'Seller',
          2: 'Seller Owner',
          3: 'Moderator',
          4: 'Admin'
        };
        roleStr = roleMap[role.value] || 'Unknown';
      } else {
        roleStr = 'Unknown';
      }
    } else {
      roleStr = 'Unknown';
    }
  } else {
    roleStr = 'Unknown';
  }

  // Capitalize first letter
  return roleStr.charAt(0).toUpperCase() + roleStr.slice(1);
};

// Get role class
const getRoleClass = (role) => {
  if (!role) return 'is-light';

  // Convert role to string and handle different role formats
  let roleStr;

  if (typeof role === 'string') {
    roleStr = role;
  } else if (typeof role === 'number') {
    // Map numeric roles to string values
    // Buyer = 0, Seller = 1, SellerOwner = 2, Moderator = 3, Admin = 4
    const roleMap = {
      0: 'buyer',
      1: 'seller',
      2: 'sellerowner',
      3: 'moderator',
      4: 'admin'
    };
    roleStr = roleMap[role] || 'unknown';
  } else if (role && typeof role === 'object') {
    // Handle case when role is an object
    if (role.hasOwnProperty('name')) {
      roleStr = role.name;
    } else if (role.hasOwnProperty('value')) {
      if (typeof role.value === 'string') {
        roleStr = role.value;
      } else if (typeof role.value === 'number') {
        const roleMap = {
          0: 'buyer',
          1: 'seller',
          2: 'sellerowner',
          3: 'moderator',
          4: 'admin'
        };
        roleStr = roleMap[role.value] || 'unknown';
      } else {
        roleStr = 'unknown';
      }
    } else {
      roleStr = 'unknown';
    }
  } else {
    roleStr = 'unknown';
  }

  // Convert to lowercase for case-insensitive comparison
  const roleLower = typeof roleStr === 'string' ? roleStr.toLowerCase() : 'unknown';

  switch (roleLower) {
    case 'admin':
      return 'is-danger';
    case 'seller':
    case 'sellerowner':
      return 'is-info';
    case 'buyer':
      return 'is-success';
    case 'moderator':
      return 'is-warning';
    default:
      return 'is-light';
  }
};

// Get activity icon
const getActivityIcon = (type) => {
  switch (type) {
    case 'login':
      return 'fas fa-sign-in-alt';
    case 'logout':
      return 'fas fa-sign-out-alt';
    case 'order':
      return 'fas fa-shopping-cart';
    case 'payment':
      return 'fas fa-credit-card';
    case 'profile':
      return 'fas fa-user-edit';
    case 'product':
      return 'fas fa-box';
    default:
      return 'fas fa-history';
  }
};

// Get activity icon class
const getActivityIconClass = (type) => {
  switch (type) {
    case 'login':
      return 'has-text-success';
    case 'logout':
      return 'has-text-info';
    case 'order':
      return 'has-text-primary';
    case 'payment':
      return 'has-text-success';
    case 'profile':
      return 'has-text-warning';
    case 'product':
      return 'has-text-info';
    default:
      return 'has-text-grey';
  }
};

// Handle image error
const handleImageError = (event) => {
  event.target.src = 'https://via.placeholder.com/150?text=No+Image';
};

// Open edit modal
const openEditModal = () => {
  // Fill form with user data
  userForm.id = user.value.id;
  userForm.firstName = user.value.firstName;
  userForm.lastName = user.value.lastName;
  userForm.username = user.value.username;
  userForm.email = user.value.email;
  userForm.phone = user.value.phone || '';
  userForm.role = user.value.role;
  userForm.password = '';

  showEditModal.value = true;
};

// Close edit modal
const closeEditModal = () => {
  showEditModal.value = false;
};

// Update user
const updateUser = async () => {
  if (!isFormValid.value) return;

  saving.value = true;

  try {
    const userData = {
      firstName: userForm.firstName,
      lastName: userForm.lastName,
      username: userForm.username,
      email: userForm.email,
      phone: userForm.phone,
      role: userForm.role
    };

    // Add password only if it's provided
    if (userForm.password) {
      userData.password = userForm.password;
    }

    const response = await usersService.updateUser(userForm.id, userData);

    if (response && response.success) {
      // Update user data
      user.value = {
        ...user.value,
        ...userData
      };

      // Show success message
      alert('User updated successfully');

      // Close modal
      closeEditModal();
    } else {
      throw new Error('Failed to update user');
    }
  } catch (err) {
    console.error('Error updating user:', err);
    alert('Failed to update user. Please try again.');
  } finally {
    saving.value = false;
  }
};



// Confirm delete
const confirmDelete = () => {
  showDeleteModal.value = true;
};

// Cancel delete
const cancelDelete = () => {
  showDeleteModal.value = false;
};

// Delete user
const deleteUser = async () => {
  try {
    await usersService.deleteUser(userId.value);
    router.push('/admin/users');
  } catch (err) {
    console.error('Error deleting user:', err);
  }
};

// Lifecycle hooks
onMounted(() => {
  fetchUser();
  fetchUserOrders();
  fetchUserActivity();
});
</script>

<style scoped>
.user-detail {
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

.py-4 {
  padding-top: 2rem;
  padding-bottom: 2rem;
}

.py-6 {
  padding-top: 3rem;
  padding-bottom: 3rem;
}

.user-title {
  font-size: 1.5rem;
  font-weight: 600;
  margin-bottom: 0.5rem;
}

.user-subtitle {
  font-size: 1rem;
  color: #7a7a7a;
}

.user-avatar {
  width: 150px;
  height: 150px;
  margin: 0 auto 1.5rem;
  border-radius: 50%;
  overflow: hidden;
}

.user-avatar img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.info-group {
  margin-bottom: 1.5rem;
}

.info-group:last-child {
  margin-bottom: 0;
}

.info-label {
  font-size: 0.9rem;
  font-weight: 600;
  color: #7a7a7a;
  margin-bottom: 0.25rem;
}

.info-value {
  font-size: 1rem;
}

.address {
  font-style: normal;
  line-height: 1.5;
}

.activity-list {
  max-height: 400px;
  overflow-y: auto;
}

.activity-item {
  display: flex;
  padding: 1rem 0;
  border-bottom: 1px solid #f1f1f1;
}

.activity-item:last-child {
  border-bottom: none;
}

.activity-icon {
  margin-right: 1rem;
  width: 40px;
  height: 40px;
  display: flex;
  align-items: center;
  justify-content: center;
  background-color: #f5f5f5;
  border-radius: 50%;
}

.activity-content {
  flex: 1;
}

.activity-text {
  margin-bottom: 0.25rem;
}

.activity-date {
  font-size: 0.8rem;
  color: #7a7a7a;
}

.button.is-primary {
  background-color: #ff7700;
}

.button.is-primary:hover {
  background-color: #e66a00;
}
</style>
