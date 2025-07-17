<template>
  <div class="admin-modal" :class="{ 'admin-modal-active': isOpen }">
    <div class="admin-modal-background" @click="$emit('close')"></div>
    <div class="admin-modal-content">
      <div class="admin-modal-header">
        <h3 class="admin-modal-title">{{ user ? 'Edit User' : 'Add User' }}</h3>
        <button class="admin-modal-close" @click="$emit('close')">
          <i class="fas fa-times"></i>
        </button>
      </div>
      <div class="admin-modal-body">
        <form @submit.prevent="submitForm" class="admin-user-form">
          <!-- Basic Info -->
          <div class="admin-form-row">
            <div class="admin-form-group">
              <label class="admin-form-label">First Name</label>
              <input
                class="admin-form-input"
                type="text"
                placeholder="First name"
                v-model="form.firstName"
                required>
            </div>
            <div class="admin-form-group">
              <label class="admin-form-label">Last Name</label>
              <input
                class="admin-form-input"
                type="text"
                placeholder="Last name"
                v-model="form.lastName"
                required>
            </div>
          </div>

          <div class="admin-form-group">
            <label class="admin-form-label">Email</label>
            <input
              class="admin-form-input"
              type="email"
              placeholder="Email address"
              v-model="form.email"
              required>
          </div>

          <div class="admin-form-group">
            <label class="admin-form-label">Username</label>
            <input
              class="admin-form-input"
              type="text"
              placeholder="Username"
              v-model="form.username"
              required>
          </div>

          <!-- Password (only for new users) -->
          <div class="admin-form-group" v-if="!user">
            <label class="admin-form-label">Password</label>
            <input
              class="admin-form-input"
              type="password"
              placeholder="Password"
              v-model="form.password"
              required>
          </div>

          <!-- Role and Status -->
          <div class="admin-form-row">
            <div class="admin-form-group">
              <label class="admin-form-label">Role</label>
              <select class="admin-form-select" v-model="form.role" required>
                <option
                  v-for="role in availableRoles"
                  :key="role.value"
                  :value="role.value">
                  {{ role.label }}
                </option>
              </select>
            </div>
            <div class="admin-form-group">
              <label class="admin-form-label">Status</label>
              <select class="admin-form-select" v-model="form.status" required>
                <option value="active">Active</option>
                <option value="inactive">Inactive</option>
                <option value="pending">Pending</option>
                <option value="banned">Banned</option>
              </select>
            </div>
          </div>

          <!-- Phone and Address -->
          <div class="admin-form-group">
            <label class="admin-form-label">Phone</label>
            <input
              class="admin-form-input"
              type="tel"
              placeholder="Phone number"
              v-model="form.phone">
          </div>

          <div class="admin-form-group">
            <label class="admin-form-label">Address</label>
            <textarea
              class="admin-form-textarea"
              placeholder="Address"
              v-model="form.address"
              rows="2"></textarea>
          </div>
        </form>
      </div>
      <div class="admin-modal-footer">
        <button class="admin-btn admin-btn-primary" @click="submitForm" :disabled="isSubmitting">
          <span v-if="isSubmitting">
            <i class="fas fa-spinner fa-spin"></i>
            <span>Saving...</span>
          </span>
          <span v-else>Save</span>
        </button>
        <button class="admin-btn admin-btn-secondary" @click="$emit('close')">Cancel</button>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, watch, computed } from 'vue';
import { useStore } from 'vuex';

const props = defineProps({
  isOpen: {
    type: Boolean,
    required: true
  },
  user: {
    type: Object,
    default: null
  }
});

const emit = defineEmits(['close', 'save']);

// Store
const store = useStore();

// Computed properties
const isAdmin = computed(() => store.getters['auth/isAdmin']);
const isModerator = computed(() => store.getters['auth/isModerator']);

// Available roles based on current user's role
const availableRoles = computed(() => {
  if (isAdmin.value) {
    return [
      { value: 'Admin', label: 'Admin' },
      { value: 'Moderator', label: 'Moderator' },
      { value: 'Seller', label: 'Seller' },
      { value: 'Customer', label: 'Customer' }
    ];
  } else if (isModerator.value) {
    return [
      { value: 'Seller', label: 'Seller' },
      { value: 'Customer', label: 'Customer' }
    ];
  } else {
    return [
      { value: 'Customer', label: 'Customer' }
    ];
  }
});

// Form state
const form = reactive({
  id: null,
  firstName: '',
  lastName: '',
  email: '',
  username: '',
  password: '',
  role: 'Customer',
  status: 'active',
  phone: '',
  address: ''
});

// Submission state
const isSubmitting = ref(false);

// Submit form
const submitForm = async () => {
  isSubmitting.value = true;
  
  try {
    // Create a clean form object
    const userData = { ...form };
    
    // Remove password if editing user
    if (props.user && !userData.password) {
      delete userData.password;
    }
    
    emit('save', userData);
  } catch (error) {
    console.error('Error submitting form:', error);
  } finally {
    isSubmitting.value = false;
  }
};

// Reset form
const resetForm = () => {
  form.id = null;
  form.firstName = '';
  form.lastName = '';
  form.email = '';
  form.username = '';
  form.password = '';
  form.role = 'Customer';
  form.status = 'active';
  form.phone = '';
  form.address = '';
};

// Watch for user changes to update form
watch(() => props.user, (newUser) => {
  if (newUser) {
    // Populate form with user data
    Object.keys(form).forEach(key => {
      if (key in newUser && key !== 'password') {
        form[key] = newUser[key];
      }
    });
  } else {
    resetForm();
  }
}, { immediate: true });

// Watch for modal open/close
watch(() => props.isOpen, (isOpen) => {
  if (!isOpen) {
    resetForm();
  }
});
</script>

<style scoped>
.admin-modal {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background: rgba(0, 0, 0, 0.5);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 1000;
  opacity: 0;
  visibility: hidden;
  transition: all 0.3s ease;
}

.admin-modal.admin-modal-active {
  opacity: 1;
  visibility: visible;
}

.admin-modal-background {
  position: absolute;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background: transparent;
}

.admin-modal-content {
  background: white;
  border-radius: 12px;
  box-shadow: 0 20px 60px rgba(0, 0, 0, 0.2);
  max-width: 600px;
  width: 90%;
  max-height: 90vh;
  overflow-y: auto;
  position: relative;
  transform: scale(0.9);
  transition: transform 0.3s ease;
}

.admin-modal.admin-modal-active .admin-modal-content {
  transform: scale(1);
}

.admin-modal-header {
  padding: 1.5rem 2rem;
  border-bottom: 1px solid #e5e7eb;
  display: flex;
  align-items: center;
  justify-content: space-between;
  background: #f8f9fa;
  border-radius: 12px 12px 0 0;
}

.admin-modal-title {
  font-size: 1.25rem;
  font-weight: 600;
  color: #1f2937;
  margin: 0;
}

.admin-modal-close {
  background: none;
  border: none;
  font-size: 1.5rem;
  color: #6b7280;
  cursor: pointer;
  padding: 0.5rem;
  border-radius: 6px;
  transition: all 0.2s ease;
}

.admin-modal-close:hover {
  background: #e5e7eb;
  color: #374151;
}

.admin-modal-body {
  padding: 2rem;
}

.admin-user-form {
  display: flex;
  flex-direction: column;
  gap: 1.5rem;
}

.admin-form-group {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.admin-form-label {
  font-weight: 500;
  color: #374151;
  font-size: 0.875rem;
}

.admin-form-input,
.admin-form-select {
  padding: 0.75rem;
  border: 1px solid #d1d5db;
  border-radius: 6px;
  font-size: 0.875rem;
  transition: all 0.2s ease;
  background: white;
}

.admin-form-input:focus,
.admin-form-select:focus {
  outline: none;
  border-color: #3b82f6;
  box-shadow: 0 0 0 3px rgba(59, 130, 246, 0.1);
}

.admin-form-row {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 1.5rem;
}

.admin-form-actions {
  display: flex;
  gap: 1rem;
  justify-content: flex-end;
  padding-top: 1.5rem;
  border-top: 1px solid #e5e7eb;
  margin-top: 1.5rem;
}

.admin-btn {
  padding: 0.75rem 1.5rem;
  border-radius: 6px;
  font-weight: 500;
  font-size: 0.875rem;
  cursor: pointer;
  transition: all 0.2s ease;
  border: none;
  display: inline-flex;
  align-items: center;
  gap: 0.5rem;
}

.admin-btn-primary {
  background: #3b82f6;
  color: white;
}

.admin-btn-primary:hover:not(:disabled) {
  background: #2563eb;
}

.admin-btn-secondary {
  background: #f3f4f6;
  color: #374151;
  border: 1px solid #d1d5db;
}

.admin-btn-secondary:hover:not(:disabled) {
  background: #e5e7eb;
}

.admin-btn:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

@media (max-width: 768px) {
  .admin-modal-content {
    width: 95%;
    margin: 1rem;
  }

  .admin-modal-header,
  .admin-modal-body {
    padding: 1.5rem;
  }

  .admin-form-row {
    grid-template-columns: 1fr;
  }

  .admin-form-actions {
    flex-direction: column;
  }
}
</style>
