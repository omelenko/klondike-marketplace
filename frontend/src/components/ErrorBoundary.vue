<template>
  <div>
    <div v-if="error" class="error-boundary">
      <div class="error-container">
        <div class="error-icon">
          <i class="fas fa-exclamation-triangle"></i>
        </div>
        <h2 class="error-title">Something went wrong</h2>
        <p class="error-message">{{ errorMessage }}</p>
        <div class="error-actions">
          <button class="button is-primary" @click="retry">
            <span class="icon"><i class="fas fa-sync-alt"></i></span>
            <span>Try Again</span>
          </button>
          <button class="button is-light" @click="reset">
            <span class="icon"><i class="fas fa-home"></i></span>
            <span>Go to Dashboard</span>
          </button>
        </div>
        <div v-if="showDetails" class="error-details">
          <pre>{{ errorDetails }}</pre>
        </div>
        <button class="button is-small is-text" @click="toggleDetails">
          {{ showDetails ? 'Hide Details' : 'Show Details' }}
        </button>
      </div>
    </div>
    <slot v-else></slot>
  </div>
</template>

<script setup>
import { ref, computed, onErrorCaptured, provide } from 'vue';
import { useRouter } from 'vue-router';

const props = defineProps({
  fallback: {
    type: Function,
    default: null
  }
});

const router = useRouter();
const error = ref(null);
const errorInfo = ref(null);
const showDetails = ref(false);

const errorMessage = computed(() => {
  if (!error.value) return '';
  
  // Provide a user-friendly message based on error type
  if (error.value.message?.includes('Network Error')) {
    return 'Network error. Please check your internet connection and try again.';
  }
  
  if (error.value.response?.status === 404) {
    return 'The requested resource was not found.';
  }
  
  if (error.value.response?.status === 403) {
    return 'You do not have permission to access this resource.';
  }
  
  if (error.value.response?.status === 401) {
    return 'Your session has expired. Please log in again.';
  }
  
  if (error.value.response?.status >= 500) {
    return 'Server error. Please try again later.';
  }
  
  return error.value.message || 'An unexpected error occurred.';
});

const errorDetails = computed(() => {
  if (!error.value) return '';
  
  let details = '';
  
  if (error.value.stack) {
    details += `Error Stack:\n${error.value.stack}\n\n`;
  }
  
  if (errorInfo.value) {
    details += `Component: ${errorInfo.value.component}\n`;
    details += `Props: ${JSON.stringify(errorInfo.value.props, null, 2)}\n`;
  }
  
  if (error.value.response) {
    details += `Response Status: ${error.value.response.status}\n`;
    details += `Response Data: ${JSON.stringify(error.value.response.data, null, 2)}\n`;
  }
  
  return details;
});

const toggleDetails = () => {
  showDetails.value = !showDetails.value;
};

const retry = () => {
  error.value = null;
  errorInfo.value = null;
  
  // If a specific retry function is provided, call it
  if (props.fallback && typeof props.fallback === 'function') {
    props.fallback();
  } else {
    // Otherwise, just reload the current route
    router.go(0);
  }
};

const reset = () => {
  error.value = null;
  errorInfo.value = null;
  router.push('/admin/dashboard');
};

// Capture errors from child components
onErrorCaptured((err, instance, info) => {
  console.error('Error captured by boundary:', err);

  error.value = err;
  errorInfo.value = {
    component: instance?.$options?.name || 'Unknown',
    props: instance?.$props || {},
    info
  };

  // Prevent the error from propagating further
  return false;
});

// Provide error handling methods to child components
provide('errorBoundary', {
  setError: (err) => {
    error.value = err;
  },
  clearError: () => {
    error.value = null;
    errorInfo.value = null;
  }
});
</script>

<style scoped>
.error-boundary {
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 400px;
  padding: 2rem;
  background-color: var(--admin-bg-primary, #f8fafc);
}

.error-container {
  max-width: 600px;
  padding: 2rem;
  text-align: center;
  background-color: var(--admin-white, white);
  border-radius: var(--admin-radius-xl, 12px);
  box-shadow: var(--admin-shadow-lg, 0 10px 25px rgba(0, 0, 0, 0.1));
  border: 1px solid var(--admin-border-color, #e5e7eb);
}

.error-icon {
  font-size: 3rem;
  color: var(--admin-danger, #ef4444);
  margin-bottom: 1rem;
}

.error-title {
  font-size: var(--admin-text-2xl, 1.5rem);
  font-weight: var(--admin-font-bold, 700);
  margin-bottom: 1rem;
  color: var(--admin-gray-900, #111827);
}

.error-message {
  margin-bottom: 1.5rem;
  color: var(--admin-gray-600, #6b7280);
  font-size: var(--admin-text-base, 1rem);
  line-height: 1.5;
}

.error-actions {
  display: flex;
  justify-content: center;
  gap: 1rem;
  margin-bottom: 1.5rem;
  flex-wrap: wrap;
}

.error-actions .button {
  padding: var(--admin-space-md, 0.75rem) var(--admin-space-lg, 1rem);
  border-radius: var(--admin-radius-md, 6px);
  font-weight: var(--admin-font-medium, 500);
  transition: all var(--admin-transition-normal, 0.2s ease);
  border: 1px solid transparent;
  text-decoration: none;
  display: inline-flex;
  align-items: center;
  gap: 0.5rem;
}

.error-actions .button.is-primary {
  background-color: var(--admin-primary, #3b82f6);
  color: white;
  border-color: var(--admin-primary, #3b82f6);
}

.error-actions .button.is-primary:hover {
  background-color: var(--admin-primary-dark, #2563eb);
  border-color: var(--admin-primary-dark, #2563eb);
}

.error-actions .button.is-light {
  background-color: var(--admin-gray-100, #f3f4f6);
  color: var(--admin-gray-700, #374151);
  border-color: var(--admin-gray-300, #d1d5db);
}

.error-actions .button.is-light:hover {
  background-color: var(--admin-gray-200, #e5e7eb);
  border-color: var(--admin-gray-400, #9ca3af);
}

.error-details {
  margin-top: 1.5rem;
  margin-bottom: 1rem;
  text-align: left;
  background-color: var(--admin-gray-50, #f9fafb);
  padding: 1rem;
  border-radius: var(--admin-radius-md, 6px);
  border: 1px solid var(--admin-border-light, #f3f4f6);
  overflow: auto;
  max-height: 200px;
}

.error-details pre {
  white-space: pre-wrap;
  font-family: var(--admin-font-mono, 'Courier New', monospace);
  font-size: var(--admin-text-sm, 0.875rem);
  color: var(--admin-gray-700, #374151);
  margin: 0;
}

.button.is-small.is-text {
  background: none;
  border: none;
  color: var(--admin-primary, #3b82f6);
  font-size: var(--admin-text-sm, 0.875rem);
  text-decoration: underline;
  cursor: pointer;
  padding: 0.5rem;
}

.button.is-small.is-text:hover {
  color: var(--admin-primary-dark, #2563eb);
}
</style>
