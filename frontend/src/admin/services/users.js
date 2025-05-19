import api from '@/services/api';
import { useToast } from '@/composables/useToast';

const { showToast } = useToast();

export const usersService = {
  async getUsers(params = {}) {
    try {
      // Clean up params - remove empty values to avoid sending unnecessary parameters
      const cleanParams = Object.entries(params).reduce((acc, [key, value]) => {
        if (value !== null && value !== undefined && value !== '') {
          acc[key] = value;
        }
        return acc;
      }, {});

      // Handle date parameters properly
      if (cleanParams.lastLoginFrom) {
        try {
          // Ensure it's a valid date
          const date = new Date(cleanParams.lastLoginFrom);
          if (!isNaN(date.getTime())) {
            // Format as YYYY-MM-DD
            cleanParams.lastLoginFrom = date.toISOString().split('T')[0];
          } else {
            console.warn('Invalid lastLoginFrom date, removing from params');
            delete cleanParams.lastLoginFrom;
          }
        } catch (e) {
          console.warn('Error processing lastLoginFrom date:', e);
          delete cleanParams.lastLoginFrom;
        }
      }

      if (cleanParams.lastLoginTo) {
        try {
          // Ensure it's a valid date
          const date = new Date(cleanParams.lastLoginTo);
          if (!isNaN(date.getTime())) {
            // Format as YYYY-MM-DD
            cleanParams.lastLoginTo = date.toISOString().split('T')[0];
          } else {
            console.warn('Invalid lastLoginTo date, removing from params');
            delete cleanParams.lastLoginTo;
          }
        } catch (e) {
          console.warn('Error processing lastLoginTo date:', e);
          delete cleanParams.lastLoginTo;
        }
      }

      // Handle role parameter - ensure it's properly formatted
      if (cleanParams.role) {
        // Keep the role as is - don't modify the case
        // This ensures we send exactly what was selected in the dropdown
        console.log('👤 Role parameter for API:', cleanParams.role);

        // Log additional debug info
        console.log('📝 Original role value:', params.role);
        console.log('🔍 Clean role value:', cleanParams.role);

        // Ensure the role is preserved exactly as selected
        // This is critical for the backend to process it correctly
        const originalRole = cleanParams.role;

        // Store the role value directly without any transformation
        cleanParams.role = originalRole;

        console.log('✅ Final role value being sent to API:', cleanParams.role);
      }

      console.log('📤 Fetching users with params:', JSON.stringify(cleanParams));

      // Make the API request
      const response = await api.get('/api/admin/users', { params: cleanParams });
      console.log('📥 Response received:', response.status);

      // Ensure we have a consistent response structure
      const data = response.data;
      console.log('📊 Response data received with users count:', data?.users?.length || 'unknown');

      // If role filter was applied, check if the response contains filtered users
      if (cleanParams.role) {
        console.log('🔍 Checking response for role-filtered users');
        const roleFilteredCount = data?.users?.filter(
          user => user.role?.toLowerCase() === cleanParams.role.toLowerCase()
        )?.length || 0;

        console.log(`👥 Users with role "${cleanParams.role}" in response: ${roleFilteredCount}`);
      }

      // Check if the response has the expected structure
      if (!data) {
        console.error('Empty response received from API');
        throw new Error('Empty response received from API');
      }

      // Normalize response structure
      if (!data.users && data.items) {
        data.users = data.items;
      }

      if (!data.pagination && data.meta) {
        data.pagination = data.meta;
      }

      // Ensure users is always an array
      if (!Array.isArray(data.users)) {
        console.warn('API response does not contain users array, using empty array');
        data.users = [];
      }

      // Ensure pagination is always present
      if (!data.pagination) {
        console.warn('API response does not contain pagination, using default');
        data.pagination = {
          total: data.users.length,
          page: params.page || 1,
          limit: params.limit || 10,
          totalPages: Math.ceil(data.users.length / (params.limit || 10))
        };
      }

      return data;
    } catch (error) {
      console.error('Error fetching users:', error);

      // Provide more detailed error message
      let errorMessage = 'Error fetching users. Please try again.';

      if (error.response) {
        // The request was made and the server responded with a status code
        // that falls out of the range of 2xx
        console.error('Response error data:', error.response.data);
        console.error('Response error status:', error.response.status);

        if (error.response.data && error.response.data.message) {
          errorMessage = `Error: ${error.response.data.message}`;
        } else if (error.response.status === 401) {
          errorMessage = 'Authentication error. Please log in again.';
        } else if (error.response.status === 403) {
          errorMessage = 'You do not have permission to access this resource.';
        } else if (error.response.status === 404) {
          errorMessage = 'The requested resource was not found.';
        } else if (error.response.status >= 500) {
          errorMessage = 'Server error. Please try again later.';
        }
      } else if (error.request) {
        // The request was made but no response was received
        console.error('No response received:', error.request);
        errorMessage = 'No response from server. Please check your connection.';
      } else {
        // Something happened in setting up the request that triggered an Error
        console.error('Request setup error:', error.message);
        errorMessage = `Request error: ${error.message}`;
      }

      showToast(errorMessage, 'error');

      // Return a standardized empty response instead of throwing
      return {
        users: [],
        pagination: {
          total: 0,
          page: params.page || 1,
          limit: params.limit || 10,
          totalPages: 0
        }
      };
    }
  },

  async getUserById(id) {
    try {
      const response = await api.get(`/api/admin/users/${id}`);
      return response.data;
    } catch (error) {
      console.error(`Error fetching user ${id}:`, error);
      showToast('Error fetching user details. Please try again.', 'error');
      throw error;
    }
  },

  async createUser(userData) {
    try {
      console.log('Original userData before cleaning:', {
        ...userData,
        password: userData.password ? '[REDACTED]' : undefined
      });

      // Generate username from firstName and lastName if username is empty
      if (!userData.username && (userData.firstName || userData.lastName)) {
        userData.username = `${userData.firstName || ''} ${userData.lastName || ''}`.trim();
        console.log('Generated username from firstName and lastName:', userData.username);
      }

      // Create a clean payload - remove empty values and handle special fields
      const cleanPayload = Object.entries(userData).reduce((acc, [key, value]) => {
        // Handle password field specially - for new users, password is required
        if (key === 'password') {
          // Only include password if it has a value
          if (value && typeof value === 'string' && value.trim() !== '') {
            acc[key] = value;
            console.log('Including password in payload (value redacted)');
          } else {
            console.log('Password field is empty or invalid - this may cause an error for new users');
          }
          return acc;
        }

        // Skip empty strings, null, or undefined values for other fields
        if (value === null || value === undefined || value === '') {
          return acc;
        }

        // Handle email specially if it's an object
        if (key === 'email') {
          if (typeof value === 'object') {
            if (value.Value) {
              acc[key] = value.Value;
              console.log('Extracted email from object.Value:', acc[key]);
            } else if (value.value) {
              acc[key] = value.value;
              console.log('Extracted email from object.value:', acc[key]);
            } else {
              // Try to find any property that might contain the email
              const emailKeys = Object.keys(value).filter(k =>
                typeof value[k] === 'string' &&
                /\S+@\S+\.\S+/.test(value[k])
              );

              if (emailKeys.length > 0) {
                acc[key] = value[emailKeys[0]];
                console.log(`Extracted email from object.${emailKeys[0]}:`, acc[key]);
              } else {
                // If we can't find a valid email, use the stringified object
                acc[key] = JSON.stringify(value);
                console.log('Could not extract email from object, using stringified version:', acc[key]);
              }
            }
          } else {
            acc[key] = value;
            console.log('Using email as string:', acc[key]);
          }
          return acc;
        }

        // Handle role specially to ensure proper casing
        if (key === 'role' && typeof value === 'string') {
          // Normalize role to proper case
          const normalizedRole = value.charAt(0).toUpperCase() + value.slice(1).toLowerCase();
          const validRoles = ['Admin', 'Moderator', 'Seller', 'Buyer'];

          if (validRoles.includes(normalizedRole)) {
            acc[key] = normalizedRole;
            console.log('Using normalized role:', acc[key]);
          } else {
            // Try to match the role regardless of case
            const matchedRole = validRoles.find(role =>
              role.toLowerCase() === normalizedRole.toLowerCase()
            );

            if (matchedRole) {
              acc[key] = matchedRole;
              console.log('Using case-matched role:', acc[key]);
            } else {
              acc[key] = value; // Keep original if no match
              console.log('Using original role value:', acc[key]);
            }
          }
          return acc;
        }

        // Include all other non-empty values
        acc[key] = value;
        return acc;
      }, {});

      // Log the final payload with all fields for debugging
      const debugPayload = { ...cleanPayload };
      if (debugPayload.password) {
        debugPayload.password = '[REDACTED]';
      }
      console.log('Creating user with clean payload:', debugPayload);
      console.log('Password field included in payload:', Object.prototype.hasOwnProperty.call(cleanPayload, 'password'));

      const response = await api.post('/api/admin/users', cleanPayload);

      console.log('Create response:', response.data);

      return response.data.user;
    } catch (error) {
      console.error('Error creating user:', error);

      // Log the full error details for debugging
      if (error.response) {
        console.error('Error response data:', error.response.data);
        console.error('Error response status:', error.response.status);
        console.error('Error response headers:', error.response.headers);
      } else if (error.request) {
        console.error('Error request:', error.request);
      } else {
        console.error('Error message:', error.message);
      }

      // Provide more detailed error messages based on the response
      let errorMessage = 'Error creating user. Please try again.';

      if (error.response) {
        if (error.response.status === 400) {
          errorMessage = error.response.data?.message || 'Invalid user data. Please check your inputs.';
        } else if (error.response.status === 409) {
          errorMessage = 'A user with this email or username already exists.';
        } else if (error.response.status === 403) {
          errorMessage = 'You do not have permission to create users.';
        } else if (error.response.status >= 500) {
          errorMessage = 'Server error. Please try again later.';
        }
      } else if (error.request) {
        errorMessage = 'No response from server. Please check your connection.';
      }

      throw new Error(errorMessage);
    }
  },

  async updateUser(id, userData) {
    try {
      console.log('Original userData before cleaning:', {
        ...userData,
        password: userData.password ? '[REDACTED]' : undefined
      });

      // Generate username from firstName and lastName if username is empty
      if (!userData.username && (userData.firstName || userData.lastName)) {
        userData.username = `${userData.firstName || ''} ${userData.lastName || ''}`.trim();
        console.log('Generated username from firstName and lastName:', userData.username);
      }

      // Create a clean payload - remove empty values and handle special fields
      const cleanPayload = Object.entries(userData).reduce((acc, [key, value]) => {
        // Skip the password field completely unless it has a non-empty value
        if (key === 'password') {
          // Only include password if it has a value
          if (value && typeof value === 'string' && value.trim() !== '') {
            acc[key] = value;
            console.log('Including password in payload (value redacted)');
          } else {
            console.log('Password field is empty or invalid - OMITTING from payload');
          }
          return acc;
        }

        // Skip empty strings, null, or undefined values for other fields
        if (value === null || value === undefined || value === '') {
          return acc;
        }

        // Handle email specially if it's an object
        if (key === 'email') {
          if (typeof value === 'object') {
            if (value.Value) {
              acc[key] = value.Value;
              console.log('Extracted email from object.Value:', acc[key]);
            } else if (value.value) {
              acc[key] = value.value;
              console.log('Extracted email from object.value:', acc[key]);
            } else {
              // Try to find any property that might contain the email
              const emailKeys = Object.keys(value).filter(k =>
                typeof value[k] === 'string' &&
                /\S+@\S+\.\S+/.test(value[k])
              );

              if (emailKeys.length > 0) {
                acc[key] = value[emailKeys[0]];
                console.log(`Extracted email from object.${emailKeys[0]}:`, acc[key]);
              } else {
                // If we can't find a valid email, use the stringified object
                acc[key] = JSON.stringify(value);
                console.log('Could not extract email from object, using stringified version:', acc[key]);
              }
            }
          } else {
            acc[key] = value;
            console.log('Using email as string:', acc[key]);
          }
          return acc;
        }

        // Handle role specially to ensure proper casing
        if (key === 'role' && typeof value === 'string') {
          // Normalize role to proper case
          const normalizedRole = value.charAt(0).toUpperCase() + value.slice(1).toLowerCase();
          const validRoles = ['Admin', 'Moderator', 'Seller', 'Buyer'];

          if (validRoles.includes(normalizedRole)) {
            acc[key] = normalizedRole;
            console.log('Using normalized role:', acc[key]);
          } else {
            // Try to match the role regardless of case
            const matchedRole = validRoles.find(role =>
              role.toLowerCase() === normalizedRole.toLowerCase()
            );

            if (matchedRole) {
              acc[key] = matchedRole;
              console.log('Using case-matched role:', acc[key]);
            } else {
              acc[key] = value; // Keep original if no match
              console.log('Using original role value:', acc[key]);
            }
          }
          return acc;
        }

        // Include all other non-empty values
        acc[key] = value;
        return acc;
      }, {});

      // Always include the ID
      cleanPayload.id = id;

      // Log the final payload with all fields for debugging
      const debugPayload = { ...cleanPayload };
      if (debugPayload.password) {
        debugPayload.password = '[REDACTED]';
      }
      console.log(`Updating user ${id} with clean payload:`, debugPayload);
      console.log('Password field included in payload:', Object.prototype.hasOwnProperty.call(cleanPayload, 'password'));

      const response = await api.put(`/api/admin/users/${id}`, cleanPayload);

      console.log('Update response:', response.data);

      return response.data.user;
    } catch (error) {
      console.error(`Error updating user ${id}:`, error);

      // Log the full error details for debugging
      if (error.response) {
        console.error('Error response data:', error.response.data);
        console.error('Error response status:', error.response.status);
        console.error('Error response headers:', error.response.headers);
      } else if (error.request) {
        console.error('Error request:', error.request);
      } else {
        console.error('Error message:', error.message);
      }

      // Provide more detailed error messages based on the response
      let errorMessage = 'Error updating user. Please try again.';

      if (error.response) {
        if (error.response.status === 400) {
          errorMessage = error.response.data?.message || 'Invalid user data. Please check your inputs.';
        } else if (error.response.status === 404) {
          errorMessage = 'User not found.';
        } else if (error.response.status === 403) {
          errorMessage = 'You do not have permission to update this user.';
        } else if (error.response.status >= 500) {
          errorMessage = 'Server error. Please try again later.';
        }
      } else if (error.request) {
        errorMessage = 'No response from server. Please check your connection.';
      }

      throw new Error(errorMessage);
    }
  },

  async deleteUser(id) {
    try {
      const response = await api.delete(`/api/admin/users/${id}`);
      showToast('User deleted successfully!', 'success');
      return response.data;
    } catch (error) {
      console.error(`Error deleting user ${id}:`, error);
      const errorMessage = error.response?.data?.message || 'Error deleting user. Please try again.';
      showToast(errorMessage, 'error');
      throw error;
    }
  },

  async changeUserRole(id, role) {
    try {
      // We'll use the update user endpoint since we don't have a specific role endpoint
      const response = await api.put(`/api/admin/users/${id}`, { role });
      showToast(`User role changed to ${role} successfully!`, 'success');
      return response.data;
    } catch (error) {
      console.error(`Error changing role for user ${id}:`, error);
      const errorMessage = error.response?.data?.message || 'Error changing user role. Please try again.';
      showToast(errorMessage, 'error');
      throw error;
    }
  },

  async getUserOrders(id, params = {}) {
    try {
      const response = await api.get(`/api/admin/users/${id}/orders`, { params });
      return response.data;
    } catch (error) {
      console.error(`Error fetching orders for user ${id}:`, error);
      showToast('Error fetching user orders. Please try again.', 'error');
      throw error;
    }
  },

  async resetUserPassword(id) {
    try {
      const response = await api.post(`/api/admin/users/${id}/reset-password`);
      showToast('Password reset email sent successfully!', 'success');
      return response.data;
    } catch (error) {
      console.error(`Error resetting password for user ${id}:`, error);
      const errorMessage = error.response?.data?.message || 'Error resetting password. Please try again.';
      showToast(errorMessage, 'error');
      throw error;
    }
  },



  async getUserStats() {
    try {
      const response = await api.get('/api/admin/users/stats');
      return response.data;
    } catch (error) {
      console.error('Error fetching user stats:', error);
      showToast('Error fetching user statistics. Please try again.', 'error');
      throw error;
    }
  },



  async getUserActivity(id) {
    try {
      const response = await api.get(`/api/admin/users/${id}/activity`);
      return response.data;
    } catch (error) {
      console.error(`Error fetching activity for user ${id}:`, error);
      showToast('Error fetching user activity. Please try again.', 'error');

      // Return empty array as fallback
      return [];
    }
  },

  async exportUsers(params = {}) {
    try {
      const response = await api.get('/api/admin/users/export', {
        params,
        responseType: 'blob'
      });
      showToast('Users exported successfully!', 'success');
      return response.data;
    } catch (error) {
      console.error('Error exporting users:', error);
      showToast('Error exporting users. Please try again.', 'error');
      throw error;
    }
  },

  async sendPasswordResetEmail(id) {
    try {
      const response = await api.post(`/api/admin/users/${id}/send-password-reset`);
      showToast('Password reset email sent successfully!', 'success');
      return response.data;
    } catch (error) {
      console.error(`Error sending password reset email for user ${id}:`, error);
      const errorMessage = error.response?.data?.message || 'Error sending password reset email. Please try again.';
      showToast(errorMessage, 'error');
      throw error;
    }
  }
};
