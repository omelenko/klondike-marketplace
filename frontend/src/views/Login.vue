<template>
  <div class="login">
    <div class="form-container">
      <h2 class="form-title">Login</h2>

      <div v-if="message" class="alert" :class="successful ? 'alert-success' : 'alert-danger'">
        {{ message }}
      </div>

      <Form @submit="handleLogin" :validation-schema="schema">
        <div class="mb-3">
          <label for="username" class="form-label">Username</label>
          <Field name="username" type="text" class="form-control" id="username" />
          <ErrorMessage name="username" class="error-feedback" />
        </div>

        <div class="mb-3">
          <label for="password" class="form-label">Password</label>
          <Field name="password" type="password" class="form-control" id="password" />
          <ErrorMessage name="password" class="error-feedback" />
        </div>

        <div class="d-grid gap-2">
          <button class="btn btn-primary" type="submit" :disabled="loading">
            <span v-if="loading" class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span>
            Login
          </button>
        </div>
      </Form>

      <div class="mt-3 text-center">
        <p>Don't have an account? <router-link to="/register">Register</router-link></p>
      </div>
    </div>
  </div>
</template>

<script>
import { Form, Field, ErrorMessage } from 'vee-validate';
import * as yup from 'yup';
import { ref } from 'vue';
import { useStore } from 'vuex';
import { useRouter, useRoute } from 'vue-router';

export default {
  name: 'Login',
  components: {
    Form,
    Field,
    ErrorMessage
  },
  setup() {
    const store = useStore();
    const router = useRouter();
    const route = useRoute();

    const loading = ref(false);
    const message = ref('');
    const successful = ref(false);

    const schema = yup.object().shape({
      username: yup.string().required('Username is required'),
      password: yup.string().required('Password is required')
    });

    const handleLogin = async (user) => {
      loading.value = true;
      message.value = '';
      successful.value = false;

      try {
        // Validate input before sending to server
        if (!user.username || !user.password) {
          message.value = 'Username and password are required';
          return;
        }

        // Attempt login - this will throw an error if authentication fails
        // The auth service and store already validate the response
        await store.dispatch('auth/login', user);

        // Log the authentication state
        console.log('Login dispatch completed successfully');

        successful.value = true;

        // Log authentication state for debugging
        console.log('Login successful');
        console.log('Is admin after login:', store.getters['auth/isAdmin']);

        // Verify user is logged in according to store
        if (!store.getters['auth/isLoggedIn']) {
          console.error('Store indicates user is not logged in after successful login');
          message.value = 'Authentication error. Please try again.';
          return;
        }

        // Get user data for direct role check
        const userData = store.getters['auth/user'];
        console.log('User data for redirection:', userData);

        // Check role directly for debugging
        const userRole = userData?.role;
        console.log('User role for redirection:', userRole);

        // Determine if admin based on direct role check and store getter
        const isAdminByRole = userRole === 'Admin';
        const isAdminByGetter = store.getters['auth/isAdmin'];

        console.log('Is admin by direct role check:', isAdminByRole);
        console.log('Is admin by getter:', isAdminByGetter);

        // Redirect to the requested page or dashboard
        let redirectPath;

        if (route.query.redirect) {
          // Use the requested redirect if available
          redirectPath = route.query.redirect;
        } else if (isAdminByRole || isAdminByGetter) {
          // Force admin dashboard if either check indicates admin
          redirectPath = '/admin/dashboard';
        } else {
          // Default to regular dashboard
          redirectPath = '/dashboard';
        }

        console.log('Redirecting to:', redirectPath);
        router.push(redirectPath);
      } catch (error) {
        successful.value = false;
        console.error('Login error:', error);

        // Extract error message from response if available
        if (error.response && error.response.data) {
          message.value = error.response.data.message || 'Authentication failed';
        } else {
          message.value = error.message || 'Invalid username or password';
        }

        // Clear any potentially corrupted auth data
        store.dispatch('auth/logout');
      } finally {
        loading.value = false;
      }
    };

    return {
      loading,
      message,
      successful,
      schema,
      handleLogin
    };
  }
};
</script>


