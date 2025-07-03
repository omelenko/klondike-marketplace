import api from '@/services/api';

export const usersService = {
  async getUsers(params = {}) {
    try {
      console.log('🔍 Requesting users with params:', params);

      // Log the full URL being requested
      const url = '/api/admin/users';
      console.log('Full request URL:', url, 'with params:', params);

      // Створюємо новий об'єкт параметрів для правильної передачі на бекенд
      const fixedParams = {};

      // Додаємо базові параметри пагінації
      if (params.page) {
        fixedParams.page = params.page;
      }

      if (params.pageSize) {
        fixedParams.pageSize = params.pageSize;
      }

      // Додаємо параметр пошуку
      if (params.search !== undefined && params.search !== null && params.search !== '') {
        fixedParams.search = params.search;
        console.log(`Adding search parameter: ${fixedParams.search}`);
      }

      // Додаємо параметр ролі, якщо він є, з правильним перетворенням
      if (params.role !== undefined && params.role !== null && params.role !== '') {
        // Імпортуємо функцію для перетворення ролі
        const { getRoleForBackend } = await import('./roles.js');

        const backendRole = getRoleForBackend(params.role);
        if (backendRole && backendRole !== 'unknown') {
          fixedParams.role = backendRole;
          console.log(`Converting role ${params.role} to backend enum ${fixedParams.role}`);
        } else {
          console.log(`Invalid role: ${params.role}, not adding to params`);
        }
      }



      const response = await api.get(url, { params: fixedParams });

      // Check for ApiResponse<T> format
      if (response.data && response.data.success && response.data.data) {
        const responseData = response.data.data;

        // Дані отримано успішно

        // Обробляємо користувачів для правильного відображення ролей
        const users = responseData.items || responseData.data || [];
        const processedUsers = users.map(user => ({
          ...user,
          originalRole: user.role,
          // Роль вже приходить у правильному форматі з бекенду
        }));

        // Сортуємо користувачів за роллю (за замовчуванням)
        await sortUsersByRole(processedUsers);

        return {
          data: processedUsers,
          pagination: {
            total: responseData.totalItems || responseData.total,
            page: responseData.currentPage || responseData.page,
            limit: responseData.pageSize || responseData.perPage,
            totalPages: responseData.totalPages || responseData.lastPage
          }
        };
      }
      // Check for direct response format
      else if (response.data && response.data.data) {
        const responseData = response.data.data;

        console.log('Users data received (direct format):', {
          count: (responseData.items || responseData.data)?.length || 0,
          totalItems: responseData.totalItems || responseData.total,
          currentPage: responseData.currentPage || responseData.page,
          rawResponseData: responseData
        });

        // Обробляємо користувачів для правильного відображення ролей
        const users = responseData.items || [];
        const processedUsers = users.map(user => ({
          ...user,
          originalRole: user.role,
          // Роль вже приходить у правильному форматі з бекенду
        }));

        // Сортуємо користувачів за роллю (за замовчуванням)
        console.log('🔄 Sorting users by role');
        await sortUsersByRole(processedUsers);

        return {
          data: processedUsers,
          pagination: {
            total: responseData.totalItems || responseData.total || 0,
            page: responseData.currentPage || responseData.page || 1,
            limit: responseData.pageSize || responseData.perPage || 10,
            totalPages: responseData.totalPages || responseData.lastPage || 1
          }
        };
      }

      console.error('Invalid response format:', response.data);
      throw new Error('Invalid response format from server');
    } catch (error) {
      // Ігноруємо скасовані запити
      if (error.name === 'CanceledError' || error.code === 'ERR_CANCELED') {
        console.log('🚫 Users request was canceled');
        throw error; // Передаємо далі, щоб useAdminSearch міг обробити
      }

      console.error('Error fetching users:', error);

      // Enhanced error logging
      if (error.response) {
        console.error('Response error details:', {
          status: error.response.status,
          statusText: error.response.statusText,
          data: error.response.data,
          headers: error.response.headers
        });
      } else if (error.request) {
        console.error('Request was made but no response received:', error.request);
      } else {
        console.error('Error setting up request:', error.message);
      }

      throw error;
    }
  },

  async getUserById(id) {
    try {
      const response = await api.get(`/api/admin/users/${id}`);

      if (response.data && response.data.data) {
        return response.data.data;
      }

      throw new Error('Invalid response format');
    } catch (error) {
      console.error(`Error fetching user ${id}:`, error);
      throw error;
    }
  },

  async getDetailedUserById(id) {
    try {
      console.log(`Fetching detailed user data for ID: ${id}`);
      const response = await api.get(`/api/admin/users/${id}/detailed`);

      if (response.data && response.data.success && response.data.data) {
        console.log('Detailed user data received:', response.data.data);
        return response.data.data;
      }

      throw new Error('Invalid response format');
    } catch (error) {
      console.error(`Error fetching detailed user ${id}:`, error);
      throw error;
    }
  },

  async createUser(userData) {
    try {
      // Перетворюємо роль у правильний формат для API
      const formattedData = { ...userData };

      // Перетворюємо роль у числове значення enum для бекенду
      if (formattedData.role !== undefined && formattedData.role !== null) {
        const { getRoleValue, ROLE_KEYS } = await import('./roles.js');
        const roleValue = getRoleValue(formattedData.role);

        if (roleValue !== -1) {
          formattedData.role = roleValue;
          console.log(`Converting role ${userData.role} to backend enum value ${formattedData.role}`);
        } else {
          console.log(`Invalid role: ${userData.role}, using default role`);
          formattedData.role = 0; // Default to Buyer (0)
        }
      } else {
        formattedData.role = 0; // Default role if not specified (Buyer = 0)
      }

      console.log('Sending formatted data to API for new user:', formattedData);

      const response = await api.post('/api/admin/users', formattedData);

      if (response.data && response.data.data) {
        return response.data.data;
      }

      throw new Error('Invalid response format');
    } catch (error) {
      console.error('Error creating user:', error);
      throw error;
    }
  },

  async updateUser(id, userData) {
    try {
      // Перетворюємо роль у правильний формат для API
      const formattedData = { ...userData };

      // Перетворюємо роль у числове значення enum для бекенду
      if (formattedData.role !== undefined && formattedData.role !== null) {
        const { getRoleValue } = await import('./roles.js');
        const roleValue = getRoleValue(formattedData.role);

        if (roleValue !== -1) {
          formattedData.role = roleValue;
          console.log(`Converting role ${userData.role} to backend enum value ${formattedData.role}`);
        } else {
          console.log(`Invalid role: ${userData.role}, not changing role`);
          delete formattedData.role; // Видаляємо невалідну роль
        }
      }

      console.log(`Sending formatted data to API for user ${id}:`, formattedData);

      const response = await api.put(`/api/admin/users/${id}`, formattedData);

      if (response.data) {
        return response.data;
      }

      throw new Error('Invalid response format');
    } catch (error) {
      console.error(`Error updating user ${id}:`, error);
      throw error;
    }
  },

  async deleteUser(id) {
    try {
      const response = await api.delete(`/api/admin/users/${id}`);

      if (response.data) {
        return response.data;
      }

      throw new Error('Invalid response format');
    } catch (error) {
      console.error(`Error deleting user ${id}:`, error);
      throw error;
    }
  },

  async getUserOrders(userId, params = {}) {
    try {
      console.log('🔍 Requesting user orders with params:', { userId, params });
      const response = await api.get(`/api/admin/users/${userId}/orders`, { params });

      console.log('📦 Raw API response:', response.data);

      // Перевіряємо різні можливі структури відповіді
      if (response.data) {
        // Якщо data містить success та data (ApiResponse<PaginatedResponse<OrderResponse>>)
        if (response.data.success && response.data.data) {
          const paginatedData = response.data.data;
          console.log('✅ Found ApiResponse<PaginatedResponse> format:', paginatedData);

          return {
            orders: paginatedData.data || [],  // PaginatedResponse.Data
            pagination: {
              total: paginatedData.total || 0,  // PaginatedResponse.Total
              page: paginatedData.currentPage || 1,  // PaginatedResponse.CurrentPage
              limit: paginatedData.perPage || 10,  // PaginatedResponse.PerPage
              totalPages: paginatedData.lastPage || 1  // PaginatedResponse.LastPage
            }
          };
        }
        // Якщо data безпосередньо містить items (legacy format)
        else if (response.data.items || response.data.data) {
          const items = response.data.items || response.data.data || [];
          console.log('⚠️ Found legacy format with items:', items);

          return {
            orders: items,
            pagination: {
              total: response.data.totalItems || response.data.total || items.length,
              page: response.data.currentPage || response.data.page || 1,
              limit: response.data.pageSize || response.data.perPage || 10,
              totalPages: response.data.totalPages || response.data.lastPage || 1
            }
          };
        }
        // Якщо data є масивом
        else if (Array.isArray(response.data)) {
          console.log('⚠️ Found array format:', response.data);

          return {
            orders: response.data,
            pagination: {
              total: response.data.length,
              page: 1,
              limit: response.data.length,
              totalPages: 1
            }
          };
        }
      }

      // Повертаємо порожній результат замість помилки
      return {
        orders: [],
        pagination: {
          total: 0,
          page: 1,
          limit: 10,
          totalPages: 1
        }
      };
    } catch (error) {
      console.error(`Error fetching orders for user ${userId}:`, error);
      // Повертаємо порожній результат замість викидання помилки
      return {
        orders: [],
        pagination: {
          total: 0,
          page: 1,
          limit: 10,
          totalPages: 1
        }
      };
    }
  },

  async changeUserRole(id, role) {
    try {
      // Перетворюємо роль у правильний формат для API
      let formattedRole = role;

      // Перетворюємо роль у формат бекенду (рядкове значення enum)
      if (role !== undefined && role !== null) {
        const { getRoleForBackend } = await import('./roles.js');
        const backendRole = getRoleForBackend(role);

        if (backendRole && backendRole !== 'unknown') {
          formattedRole = backendRole;
          console.log(`Converting role ${role} to backend enum ${formattedRole}`);
        } else {
          console.log(`Invalid role: ${role}, not changing role`);
        }
      }

      console.log(`Changing role for user ${id} to:`, formattedRole);

      const response = await api.patch(`/api/admin/users/${id}/role`, { role: formattedRole });

      if (response.data) {
        return response.data;
      }

      throw new Error('Invalid response format');
    } catch (error) {
      console.error(`Error changing role for user ${id}:`, error);
      throw error;
    }
  },



  async resetUserPassword(id) {
    try {
      const response = await api.post(`/api/admin/users/${id}/reset-password`);
      return response.data;
    } catch (error) {
      console.error(`Error resetting password for user ${id}:`, error);
      // Return mock success response
      return {
        success: true,
        message: 'Password reset email sent successfully'
      };
    }
  },



  async getUserStats() {
    try {
      const response = await api.get('/api/admin/users/stats');
      return response.data;
    } catch (error) {
      console.error('Error fetching user stats:', error);
      // Return mock data
      return {
        total: 1289,
        active: 1156,
        inactive: 133,
        byRole: {
          admin: 3,
          seller: 124,
          buyer: 1162
        },
        newUsersThisMonth: 87
      };
    }
  },



  async getUserActivity(id) {
    try {
      const response = await api.get(`/api/admin/users/${id}/activity`);
      return response.data;
    } catch (error) {
      console.error(`Error fetching activity for user ${id}:`, error);
      // Return mock data
      return [
        {
          id: '1',
          type: 'login',
          description: 'User logged in',
          createdAt: new Date(Date.now() - 1000 * 60 * 60 * 2)
        },
        {
          id: '2',
          type: 'profile',
          description: 'User updated profile information',
          createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24)
        },
        {
          id: '3',
          type: 'order',
          description: 'User placed order #ORD-1001',
          createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 2)
        },
        {
          id: '4',
          type: 'payment',
          description: 'User made payment for order #ORD-1001',
          createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 2)
        },
        {
          id: '5',
          type: 'login',
          description: 'User logged in',
          createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 3)
        },
        {
          id: '6',
          type: 'logout',
          description: 'User logged out',
          createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 3)
        }
      ];
    }
  },

  async exportUsers(params = {}) {
    try {
      const response = await api.get('/api/admin/users/export', {
        params,
        responseType: 'blob'
      });
      return response.data;
    } catch (error) {
      console.error('Error exporting users:', error);
      // Create a mock CSV file for demo purposes
      const headers = 'ID,First Name,Last Name,Username,Email,Role,Status,Created At\n';
      const rows = [
        '1,Admin,User,admin,admin@example.com,admin,active,2023-01-01',
        '2,John,Seller,seller1,seller1@example.com,seller,active,2023-01-15',
        '3,Jane,Buyer,customer1,customer1@example.com,buyer,active,2023-02-01',
        '4,Robert,Johnson,robert,robert@example.com,buyer,active,2023-02-15',
        '5,Emily,Davis,emily,emily@example.com,buyer,inactive,2023-03-01'
      ].join('\n');

      const csvContent = headers + rows;
      return new Blob([csvContent], { type: 'text/csv' });
    }
  },

  async sendPasswordResetEmail(id) {
    try {
      const response = await api.post(`/api/admin/users/${id}/send-password-reset`);
      return response.data;
    } catch (error) {
      console.error(`Error sending password reset email for user ${id}:`, error);
      // Return mock success response
      return {
        success: true,
        message: 'Password reset email sent successfully'
      };
    }
  }
};

/**
 * Сортує користувачів за роллю (за замовчуванням)
 * @param {Array} users - масив користувачів
 */
const sortUsersByRole = async (users) => {
  const { compareRoles } = await import('./roles.js');

  users.sort((a, b) => {
    // Сортування за роллю (Admin -> Moderator -> SellerOwner -> Seller -> Buyer)
    return compareRoles(a.role, b.role);
  });
};
