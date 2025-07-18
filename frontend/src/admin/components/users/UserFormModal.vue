<template>
  <Teleport to="body" :disabled="false">
    <div
      v-if="isOpen"
      class="admin-modal admin-modal-active"
      @click.self="$emit('close')"
    >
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



          <!-- Phone and Address -->
          <div class="admin-form-group">
            <label class="admin-form-label">Phone</label>
            <input
              class="admin-form-input"
              type="tel"
              placeholder="Phone number"
              v-model="form.phone">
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
  </Teleport>
</template>

<script setup>
import { ref, reactive, watch, computed, onUnmounted } from 'vue';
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

// Computed properties - видалили availableRoles, оскільки роль автоматично "seller"

// Form state
const form = reactive({
  id: null,
  firstName: '',
  lastName: '',
  email: '',
  username: '',
  password: '',
  phone: ''
});

// Submission state
const isSubmitting = ref(false);

// Submit form
const submitForm = async () => {
  isSubmitting.value = true;
  
  try {
    // Create a clean form object with automatic seller role
    const userData = {
      ...form,
      role: 'seller',  // Автоматично встановлюємо роль seller для користувачів компанії
      status: 'active' // Автоматично встановлюємо статус active
    };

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
  form.phone = '';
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
  if (isOpen) {
    // Prevent body scroll when modal is open
    document.body.classList.add('modal-open');
  } else {
    // Allow body scroll when modal is closed
    document.body.classList.remove('modal-open');
    resetForm();
  }
});

// Cleanup on unmount
onUnmounted(() => {
  document.body.classList.remove('modal-open');
});
</script>

<style scoped>
.admin-modal {
  position: fixed !important;
  top: 0 !important;
  left: 0 !important;
  width: 100vw !important;
  height: 100vh !important;
  background: rgba(0, 0, 0, 0.6) !important;
  display: flex !important;
  align-items: center !important;
  justify-content: center !important;
  z-index: 999999 !important;
  backdrop-filter: blur(2px);
  animation: fadeIn 0.3s ease;
  pointer-events: auto !important;
}

@keyframes fadeIn {
  from {
    opacity: 0;
  }
  to {
    opacity: 1;
  }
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
  background: white !important;
  border-radius: 12px !important;
  box-shadow: 0 20px 60px rgba(0, 0, 0, 0.3) !important;
  max-width: 600px !important;
  width: 90% !important;
  max-height: 90vh !important;
  overflow-y: auto !important;
  position: relative !important;
  z-index: 1000000 !important;
  margin: 2rem !important;
  animation: slideIn 0.3s ease;
  pointer-events: auto !important;
}

@keyframes slideIn {
  from {
    transform: scale(0.9) translateY(-20px);
    opacity: 0;
  }
  to {
    transform: scale(1) translateY(0);
    opacity: 1;
  }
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
  background: white;
  border-radius: 0 0 12px 12px;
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

/* Ensure modal is always on top */
body.modal-open {
  overflow: hidden !important;
}

/* Prevent parent containers from clipping modal */
body.modal-open .admin-layout,
body.modal-open .admin-company-content,
body.modal-open .admin-company-layout,
body.modal-open .admin-company-section,
body.modal-open .admin-card,
body.modal-open .users-table-wrapper {
  overflow: visible !important;
}

/* Reset any conflicting styles */
.admin-modal * {
  box-sizing: border-box;
}

.admin-modal {
  font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif;
}

/* Ensure modal portal is not affected by parent transforms */
.admin-modal {
  transform: none !important;
  contain: none !important;
  isolation: isolate !important;
}

/* Prevent any parent container from affecting modal positioning */
body > .admin-modal {
  position: fixed !important;
  inset: 0 !important;
}

/* Ensure modal content is properly centered regardless of parent layout */
.admin-modal-content {
  position: relative !important;
  transform: none !important;
  margin: auto !important;
}

.admin-modal * {
  box-sizing: border-box;
}

/* Better form styling */
.admin-form-input:invalid {
  border-color: #ef4444;
}

.admin-form-input:valid {
  border-color: #10b981;
}

/* Loading state for submit button */
.admin-btn.loading {
  position: relative;
  color: transparent;
}

.admin-btn.loading::after {
  content: '';
  position: absolute;
  top: 50%;
  left: 50%;
  transform: translate(-50%, -50%);
  width: 16px;
  height: 16px;
  border: 2px solid transparent;
  border-top: 2px solid currentColor;
  border-radius: 50%;
  animation: spin 1s linear infinite;
  color: white;
}

@keyframes spin {
  0% { transform: translate(-50%, -50%) rotate(0deg); }
  100% { transform: translate(-50%, -50%) rotate(360deg); }
}

@media (max-width: 768px) {
  .admin-modal-content {
    width: 95%;
    margin: 1rem;
    max-height: 95vh;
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
