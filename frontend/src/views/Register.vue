<template>
  <div class="register">
    <div class="form-container">
      <h2 class="form-title">Create an Account</h2>
      
      <div v-if="message" class="alert" :class="successful ? 'alert-success' : 'alert-danger'">
        {{ message }}
      </div>
      
      <Form @submit="handleRegister" :validation-schema="schema" v-if="!successful">
        <div class="row">
          <div class="col-md-6 mb-3">
            <label for="firstName" class="form-label">First Name</label>
            <Field name="firstName" type="text" class="form-control" id="firstName" />
            <ErrorMessage name="firstName" class="error-feedback" />
          </div>
          
          <div class="col-md-6 mb-3">
            <label for="lastName" class="form-label">Last Name</label>
            <Field name="lastName" type="text" class="form-control" id="lastName" />
            <ErrorMessage name="lastName" class="error-feedback" />
          </div>
        </div>
        
        <div class="mb-3">
          <label for="username" class="form-label">Username</label>
          <Field name="username" type="text" class="form-control" id="username" />
          <ErrorMessage name="username" class="error-feedback" />
        </div>
        
        <div class="mb-3">
          <label for="email" class="form-label">Email</label>
          <Field name="email" type="email" class="form-control" id="email" />
          <ErrorMessage name="email" class="error-feedback" />
        </div>
        
        <div class="mb-3">
          <label for="password" class="form-label">Password</label>
          <Field name="password" type="password" class="form-control" id="password" />
          <ErrorMessage name="password" class="error-feedback" />
        </div>
        
        <div class="mb-3">
          <label for="confirmPassword" class="form-label">Confirm Password</label>
          <Field name="confirmPassword" type="password" class="form-control" id="confirmPassword" />
          <ErrorMessage name="confirmPassword" class="error-feedback" />
        </div>
        
        <div class="d-grid gap-2">
          <button class="btn btn-primary" type="submit" :disabled="loading">
            <span v-if="loading" class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span>
            Register
          </button>
        </div>
      </Form>
      
      <div class="mt-3 text-center" v-if="!successful">
        <p>Already have an account? <router-link to="/login">Login</router-link></p>
      </div>
      
      <div class="text-center mt-3" v-else>
        <router-link to="/login" class="btn btn-primary">Proceed to Login</router-link>
      </div>
    </div>
  </div>
</template>

<script>
import { Form, Field, ErrorMessage } from 'vee-validate';
import * as yup from 'yup';
import { ref } from 'vue';
import { useStore } from 'vuex';

export default {
  name: 'Register',
  components: {
    Form,
    Field,
    ErrorMessage
  },
  setup() {
    const store = useStore();
    
    const loading = ref(false);
    const message = ref('');
    const successful = ref(false);
    
    const schema = yup.object().shape({
      firstName: yup.string().required('First name is required'),
      lastName: yup.string().required('Last name is required'),
      username: yup.string()
        .required('Username is required')
        .min(3, 'Username must be at least 3 characters')
        .max(20, 'Username must not exceed 20 characters'),
      email: yup.string()
        .required('Email is required')
        .email('Email is invalid'),
      password: yup.string()
        .required('Password is required')
        .min(6, 'Password must be at least 6 characters')
        .matches(
          /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{6,}$/,
          'Password must contain at least one uppercase letter, one lowercase letter, one number, and one special character'
        ),
      confirmPassword: yup.string()
        .required('Confirm Password is required')
        .oneOf([yup.ref('password')], 'Passwords must match')
    });
    
    const handleRegister = async (user) => {
      loading.value = true;
      message.value = '';
      
      try {
        await store.dispatch('auth/register', user);
        successful.value = true;
        message.value = 'Registration successful! Please check your email to verify your account.';
      } catch (error) {
        successful.value = false;
        message.value = (error.response && error.response.data && error.response.data.message) || 
                        'Registration failed. Please try again.';
      } finally {
        loading.value = false;
      }
    };
    
    return {
      loading,
      message,
      successful,
      schema,
      handleRegister
    };
  }
};
</script>
