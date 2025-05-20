<template>
  <div class="modal" :class="{ 'is-active': isOpen }">
    <div class="modal-background" @click="$emit('close')"></div>
    <div class="modal-card">
      <header class="modal-card-head">
        <p class="modal-card-title">{{ user ? 'Edit User' : 'Add User' }}</p>
        <button class="delete" aria-label="close" @click="$emit('close')"></button>
      </header>
      <section class="modal-card-body">
        <form @submit.prevent="submitForm">
          <!-- Basic Info -->
          <div class="columns">
            <div class="column is-6">
              <div class="field">
                <label class="label">First Name</label>
                <div class="control">
                  <input
                    class="input"
                    type="text"
                    placeholder="First name"
                    v-model="form.firstName">
                </div>
                <p v-if="validationErrors.firstName" class="help is-danger">{{ validationErrors.firstName }}</p>
              </div>
            </div>
            <div class="column is-6">
              <div class="field">
                <label class="label">Last Name</label>
                <div class="control">
                  <input
                    class="input"
                    type="text"
                    placeholder="Last name"
                    v-model="form.lastName">
                </div>
                <p v-if="validationErrors.lastName" class="help is-danger">{{ validationErrors.lastName }}</p>
              </div>
            </div>
          </div>

          <div class="field">
            <label class="label">Email*</label>
            <div class="control">
              <input
                class="input"
                type="email"
                placeholder="Email address"
                v-model="form.email"
                required>
            </div>
            <p v-if="validationErrors.email" class="help is-danger">{{ validationErrors.email }}</p>
          </div>

          <div class="field">
            <label class="label">Username*</label>
            <div class="control">
              <input
                class="input"
                type="text"
                placeholder="Username"
                v-model="form.username"
                required>
            </div>
            <p v-if="validationErrors.username" class="help is-danger">{{ validationErrors.username }}</p>
          </div>

          <!-- Password field - shown for new users or optional for existing users -->
          <div class="field">
            <label class="label">{{ user ? 'Password (leave empty to keep current)' : 'Password*' }}</label>
            <div class="control">
              <input
                class="input"
                type="password"
                placeholder="Password"
                v-model="form.password"
                :required="!user">
            </div>
            <p v-if="validationErrors.password" class="help is-danger">{{ validationErrors.password }}</p>
          </div>

          <!-- Role -->
          <div class="field">
            <label class="label">Role*</label>
            <div class="control">
              <div class="select is-fullwidth">
                <select v-model="form.role" required>
                  <option value="Admin">Admin</option>
                  <option value="Moderator">Moderator</option>
                  <option value="Seller">Seller</option>
                  <option value="Buyer">Buyer</option>
                </select>
              </div>
            </div>
            <p v-if="validationErrors.role" class="help is-danger">{{ validationErrors.role }}</p>
          </div>

          <!-- Phone -->
          <div class="field">
            <label class="label">Phone</label>
            <div class="control">
              <input
                class="input"
                type="tel"
                placeholder="Phone number"
                v-model="form.phone">
            </div>
          </div>
        </form>
      </section>
      <footer class="modal-card-foot">
        <button class="button is-primary" @click="submitForm" :disabled="isSubmitting || !isFormValid">
          <span v-if="isSubmitting">
            <span class="icon">
              <i class="fas fa-spinner fa-spin"></i>
            </span>
            <span>Saving...</span>
          </span>
          <span v-else>Save</span>
        </button>
        <button class="button" @click="$emit('close')">Cancel</button>
      </footer>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, computed, watch } from 'vue';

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

// Form state
const form = reactive({
  id: null,
  firstName: '',
  lastName: '',
  email: '',
  username: '',
  password: '',
  role: 'Buyer',
  phone: ''
});

// Validation errors
const validationErrors = reactive({
  firstName: '',
  lastName: '',
  email: '',
  username: '',
  password: '',
  role: ''
});

// Submission state
const isSubmitting = ref(false);

// Computed property to check if form is valid
const isFormValid = computed(() => {
  // Check if we can generate a username from firstName and lastName
  const canGenerateUsername = form.firstName || form.lastName;

  // Username is valid if it exists or can be generated
  const usernameValid = !!form.username || canGenerateUsername;

  // Email validation
  let emailValid = false;
  if (form.email) {
    // Handle email if it's an object
    const emailValue = typeof form.email === 'object' && form.email && form.email.Value
      ? form.email.Value
      : form.email;

    // Validate email format
    emailValid = /\S+@\S+\.\S+/.test(emailValue);
  }

  // Role is required
  const roleValid = !!form.role;

  // Password is only required for new users
  const passwordValid = props.user ? true : !!form.password;

  return usernameValid && emailValid && roleValid && passwordValid;
});

// Validate form
const validateForm = () => {
  // Reset validation errors
  Object.keys(validationErrors).forEach(key => {
    validationErrors[key] = '';
  });

  let isValid = true;

  // Check if we can generate a username from firstName and lastName
  const canGenerateUsername = form.firstName || form.lastName;

  // Validate username only if we can't generate one
  if (!form.username && !canGenerateUsername) {
    validationErrors.username = 'Username is required (or provide first/last name)';
    isValid = false;
  }

  // Validate email
  if (!form.email) {
    validationErrors.email = 'Email is required';
    isValid = false;
  } else {
    // Handle email if it's an object
    const emailValue = typeof form.email === 'object' && form.email && form.email.Value
      ? form.email.Value
      : form.email;

    // Validate email format
    if (!/\S+@\S+\.\S+/.test(emailValue)) {
      validationErrors.email = 'Email is not valid';
      isValid = false;
    }
  }

  // Validate role
  if (!form.role) {
    validationErrors.role = 'Role is required';
    isValid = false;
  }

  // Password is only required for new users
  if (!props.user && !form.password) {
    validationErrors.password = 'Password is required for new users';
    isValid = false;
  }

  return isValid;
};

// Submit form
const submitForm = async () => {
  // Validate form
  if (!validateForm()) return;

  isSubmitting.value = true;

  try {
    // Generate username from firstName and lastName if username is empty
    if (!form.username && (form.firstName || form.lastName)) {
      form.username = `${form.firstName || ''} ${form.lastName || ''}`.trim();
      console.log('Generated username from firstName and lastName:', form.username);
    }

    // Create a clean form object - only include non-empty values
    const userData = Object.entries(form).reduce((acc, [key, value]) => {
      // Skip password field completely - we'll handle it separately
      if (key === 'password') {
        return acc;
      }

      // For required fields, always include them
      if (['email', 'role', 'id'].includes(key)) {
        acc[key] = value;
        return acc;
      }

      // For username, include it if it's not empty
      if (key === 'username' && value) {
        acc[key] = value;
        return acc;
      }

      // For optional fields, only include if they have a value
      if (value !== null && value !== undefined && value !== '') {
        acc[key] = value;
      }
      return acc;
    }, {});

    // Only include password if it's not empty AND has a value
    // This is critical to avoid sending empty password strings
    if (form.password && form.password.trim() !== '') {
      console.log('Including password in payload (value redacted)');
      userData.password = form.password;
    } else {
      console.log('Password field is empty - OMITTING from payload');
    }

    // Ensure ID is included for updates
    if (props.user && props.user.id) {
      userData.id = props.user.id;
    }

    // Handle email if it's an object
    if (userData.email && typeof userData.email === 'object' && userData.email.Value) {
      userData.email = userData.email.Value;
    }

    // Log the final payload with all fields for debugging
    const debugPayload = { ...userData };
    if (debugPayload.password) {
      debugPayload.password = '[REDACTED]';
    }
    console.log('Submitting user data:', debugPayload);
    console.log('Password field included in payload:', Object.prototype.hasOwnProperty.call(userData, 'password'));

    emit('save', userData);
  } catch (error) {
    console.error('Error submitting form:', error);
    // Reset submission state in case of error
    isSubmitting.value = false;
  }

  // Note: We don't reset isSubmitting here because the parent component
  // should handle the success case and close the modal, which will trigger
  // the resetForm function via the watch on isOpen
};

// Reset form
const resetForm = () => {
  form.id = null;
  form.firstName = '';
  form.lastName = '';
  form.email = '';
  form.username = '';
  form.password = '';
  form.role = 'Buyer';
  form.phone = '';

  // Reset validation errors
  Object.keys(validationErrors).forEach(key => {
    validationErrors[key] = '';
  });
};

// Watch for user changes to update form
watch(() => props.user, (newUser) => {
  if (newUser) {
    // Reset form first to clear any previous data
    resetForm();

    console.log('Received user data for form:', {
      ...newUser,
      password: newUser.password ? '[REDACTED]' : undefined,
      email: typeof newUser.email === 'object' ? `Email object: ${JSON.stringify(newUser.email)}` : newUser.email
    });

    // Populate form with user data
    form.id = newUser.id;

    // Handle firstName and lastName (optional fields)
    form.firstName = newUser.firstName || '';
    form.lastName = newUser.lastName || '';

    // Handle email (could be a string or an object with Value property)
    if (typeof newUser.email === 'object' && newUser.email) {
      if (newUser.email.Value) {
        form.email = newUser.email.Value;
        console.log('Extracted email from object.Value:', form.email);
      } else if (newUser.email.value) {
        form.email = newUser.email.value;
        console.log('Extracted email from object.value:', form.email);
      } else {
        // Try to find any property that might contain the email
        const emailKeys = Object.keys(newUser.email).filter(key =>
          typeof newUser.email[key] === 'string' &&
          /\S+@\S+\.\S+/.test(newUser.email[key])
        );

        if (emailKeys.length > 0) {
          form.email = newUser.email[emailKeys[0]];
          console.log(`Extracted email from object.${emailKeys[0]}:`, form.email);
        } else {
          form.email = JSON.stringify(newUser.email);
          console.log('Could not extract email from object, using stringified version:', form.email);
        }
      }
    } else {
      form.email = newUser.email || '';
      console.log('Using email as string:', form.email);
    }

    // Handle username
    form.username = newUser.username || '';

    // Always reset password field
    form.password = '';

    // Ensure role is properly set with correct casing
    if (newUser.role) {
      // Log the original role value
      console.log('Original role value:', newUser.role);

      // Convert role to proper case if needed
      let normalizedRole;

      if (typeof newUser.role === 'string') {
        normalizedRole = newUser.role.charAt(0).toUpperCase() + newUser.role.slice(1).toLowerCase();
      } else {
        console.log('Role is not a string:', newUser.role);
        normalizedRole = 'Buyer'; // Default to Buyer if role is not a string
      }

      // Check if the normalized role is one of our valid options
      const validRoles = ['Admin', 'Moderator', 'Seller', 'Buyer'];

      if (validRoles.includes(normalizedRole)) {
        form.role = normalizedRole;
        console.log('Using normalized role:', form.role);
      } else {
        // Try to match the role regardless of case
        const matchedRole = validRoles.find(role =>
          role.toLowerCase() === normalizedRole.toLowerCase()
        );

        if (matchedRole) {
          form.role = matchedRole;
          console.log('Using case-matched role:', form.role);
        } else {
          form.role = 'Buyer';
          console.log('Role not recognized, defaulting to Buyer');
        }
      }
    } else {
      form.role = 'Buyer';
      console.log('No role provided, defaulting to Buyer');
    }

    form.phone = newUser.phone || '';

    console.log('Form populated with user data:', {
      id: form.id,
      firstName: form.firstName,
      lastName: form.lastName,
      email: form.email,
      username: form.username,
      role: form.role,
      phone: form.phone,
      password: '[hidden]'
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
.modal-card {
  width: 80%;
  max-width: 600px;
}

.help.is-danger {
  color: #f14668;
  font-size: 0.75rem;
  margin-top: 0.25rem;
}

.field {
  margin-bottom: 1rem;
}

.label {
  color: #363636;
  font-weight: 600;
}

.input, .select select, .textarea {
  color: #222;
}
</style>
