<template>
  <div class="profile">
    <div class="form-container">
      <h2 class="form-title">My Profile</h2>
      
      <div v-if="message" class="alert" :class="successful ? 'alert-success' : 'alert-danger'">
        {{ message }}
      </div>
      
      <Form @submit="handleUpdate" :validation-schema="schema" :initial-values="initialValues">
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
          <Field name="username" type="text" class="form-control" id="username" disabled />
        </div>
        
        <div class="mb-3">
          <label for="email" class="form-label">Email</label>
          <Field name="email" type="email" class="form-control" id="email" disabled />
        </div>
        
        <div class="mb-3">
          <label for="currentPassword" class="form-label">Current Password</label>
          <Field name="currentPassword" type="password" class="form-control" id="currentPassword" />
          <ErrorMessage name="currentPassword" class="error-feedback" />
        </div>
        
        <div class="mb-3">
          <label for="newPassword" class="form-label">New Password (leave blank to keep current)</label>
          <Field name="newPassword" type="password" class="form-control" id="newPassword" />
          <ErrorMessage name="newPassword" class="error-feedback" />
        </div>
        
        <div class="mb-3">
          <label for="confirmNewPassword" class="form-label">Confirm New Password</label>
          <Field name="confirmNewPassword" type="password" class="form-control" id="confirmNewPassword" />
          <ErrorMessage name="confirmNewPassword" class="error-feedback" />
        </div>
        
        <div class="d-grid gap-2">
          <button class="btn btn-primary" type="submit" :disabled="loading">
            <span v-if="loading" class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span>
            Update Profile
          </button>
        </div>
      </Form>
    </div>
  </div>
</template>

<script>
import { Form, Field, ErrorMessage } from 'vee-validate';
import * as yup from 'yup';
import { ref, computed } from 'vue';
import { useStore } from 'vuex';
import apiClient from '../services/api.service';

export default {
  name: 'Profile',
  components: {
    Form,
    Field,
    ErrorMessage
  },
  setup() {
    const store = useStore();
    const user = computed(() => store.getters['auth/user']);
    
    const loading = ref(false);
    const message = ref('');
    const successful = ref(false);
    
    const initialValues = {
      firstName: user.value.firstName || '',
      lastName: user.value.lastName || '',
      username: user.value.username || '',
      email: user.value.email || '',
      currentPassword: '',
      newPassword: '',
      confirmNewPassword: ''
    };
    
    const schema = yup.object().shape({
      firstName: yup.string().required('First name is required'),
      lastName: yup.string().required('Last name is required'),
      currentPassword: yup.string().required('Current password is required'),
      newPassword: yup.string().when('currentPassword', {
        is: value => value && value.length > 0,
        then: () => yup.string()
          .min(6, 'Password must be at least 6 characters')
          .matches(
            /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{6,}$/,
            'Password must contain at least one uppercase letter, one lowercase letter, one number, and one special character'
          ),
        otherwise: () => yup.string()
      }),
      confirmNewPassword: yup.string().when('newPassword', {
        is: value => value && value.length > 0,
        then: () => yup.string()
          .required('Confirm password is required')
          .oneOf([yup.ref('newPassword')], 'Passwords must match'),
        otherwise: () => yup.string()
      })
    });
    
    const handleUpdate = async (data) => {
      loading.value = true;
      message.value = '';
      
      try {
        const response = await apiClient.put('/auth/profile', {
          firstName: data.firstName,
          lastName: data.lastName,
          currentPassword: data.currentPassword,
          newPassword: data.newPassword || null
        });
        
        // Update user in store
        store.commit('auth/loginSuccess', { 
          user: response.data.user,
          token: localStorage.getItem('token')
        });
        
        successful.value = true;
        message.value = 'Profile updated successfully!';
      } catch (error) {
        successful.value = false;
        message.value = (error.response && error.response.data && error.response.data.message) || 
                        'Failed to update profile. Please try again.';
      } finally {
        loading.value = false;
      }
    };
    
    return {
      loading,
      message,
      successful,
      schema,
      initialValues,
      handleUpdate
    };
  }
};
</script>
