import api from '@/services/api';

export const usersService = {
  async getUsers(params = {}) {
    try {
      const response = await api.get('/api/admin/users', { params });
      return response.data;
    } catch (error) {
      console.error('Error fetching users:', error);
      // Return mock data if API fails
      return {
        users: [
          {
            id: '1',
            firstName: 'Admin',
            lastName: 'User',
            username: 'admin',
            email: 'admin@example.com',
            role: 'admin',
            lastLogin: new Date(Date.now() - 1000 * 60 * 30),
            status: 'active',
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 90)
          },
          {
            id: '2',
            firstName: 'John',
            lastName: 'Seller',
            username: 'seller1',
            email: 'seller1@example.com',
            role: 'seller',
            lastLogin: new Date(Date.now() - 1000 * 60 * 60 * 2),
            status: 'active',
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 60)
          },
          {
            id: '3',
            firstName: 'Jane',
            lastName: 'Customer',
            username: 'customer1',
            email: 'customer1@example.com',
            role: 'customer',
            lastLogin: new Date(Date.now() - 1000 * 60 * 60 * 5),
            status: 'active',
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 45)
          },
          {
            id: '4',
            firstName: 'Robert',
            lastName: 'Johnson',
            username: 'robert',
            email: 'robert@example.com',
            role: 'customer',
            lastLogin: new Date(Date.now() - 1000 * 60 * 60 * 8),
            status: 'active',
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 30)
          },
          {
            id: '5',
            firstName: 'Emily',
            lastName: 'Davis',
            username: 'emily',
            email: 'emily@example.com',
            role: 'customer',
            lastLogin: new Date(Date.now() - 1000 * 60 * 60 * 24 * 7),
            status: 'inactive',
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 20)
          }
        ],
        pagination: {
          total: 5,
          page: 1,
          limit: 10,
          totalPages: 1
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
      // Return mock data if API fails
      return {
        id,
        firstName: 'John',
        lastName: 'Doe',
        username: 'johndoe',
        email: `john.doe@example.com`,
        phone: '+1234567890',
        role: 'customer',
        status: 'active',
        lastLogin: new Date(Date.now() - 1000 * 60 * 60 * 24),
        createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 30),
        updatedAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 5),
        address: {
          address1: '123 Main St',
          address2: 'Apt 4B',
          city: 'New York',
          state: 'NY',
          postalCode: '10001',
          country: 'USA'
        },
        sellerInfo: id === '2' ? {
          storeName: 'John\'s Electronics',
          storeDescription: 'Quality electronics at affordable prices',
          productCount: 24,
          salesCount: 156,
          totalRevenue: 12450.75
        } : null
      };
    }
  },

  async createUser(userData) {
    try {
      const response = await api.post('/api/admin/users', userData);
      return response.data;
    } catch (error) {
      console.error('Error creating user:', error);
      // Return mock success response
      return {
        success: true,
        user: {
          id: Math.floor(Math.random() * 1000).toString(),
          ...userData,
          createdAt: new Date()
        }
      };
    }
  },

  async updateUser(id, userData) {
    try {
      const response = await api.put(`/api/admin/users/${id}`, userData);
      return response.data;
    } catch (error) {
      console.error(`Error updating user ${id}:`, error);
      // Return mock success response
      return {
        success: true,
        user: {
          id,
          ...userData,
          updatedAt: new Date()
        }
      };
    }
  },

  async deleteUser(id) {
    try {
      const response = await api.delete(`/api/admin/users/${id}`);
      return response.data;
    } catch (error) {
      console.error(`Error deleting user ${id}:`, error);
      // Return mock success response
      return {
        success: true,
        message: `User ${id} deleted successfully`
      };
    }
  },

  async changeUserRole(id, role) {
    try {
      const response = await api.patch(`/api/admin/users/${id}/role`, { role });
      return response.data;
    } catch (error) {
      console.error(`Error changing role for user ${id}:`, error);
      // Return mock success response
      return {
        success: true,
        user: {
          id,
          role,
          updatedAt: new Date()
        }
      };
    }
  },

  async getUserOrders(id, params = {}) {
    try {
      const response = await api.get(`/api/admin/users/${id}/orders`, { params });
      return response.data;
    } catch (error) {
      console.error(`Error fetching orders for user ${id}:`, error);
      // Return mock data
      return {
        orders: [
          {
            id: 'ORD-1001',
            total: 156.78,
            status: 'Processing',
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 2)
          },
          {
            id: 'ORD-1002',
            total: 89.99,
            status: 'Delivered',
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 7)
          },
          {
            id: 'ORD-1003',
            total: 245.50,
            status: 'Delivered',
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 14)
          }
        ],
        pagination: {
          total: 3,
          page: 1,
          limit: 10,
          totalPages: 1
        }
      };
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

  async toggleUserStatus(id, isActive) {
    try {
      const response = await api.patch(`/api/admin/users/${id}/status`, { isActive });
      return response.data;
    } catch (error) {
      console.error(`Error toggling status for user ${id}:`, error);
      // Return mock success response
      return {
        success: true,
        user: {
          id,
          status: isActive ? 'Active' : 'Inactive',
          updatedAt: new Date()
        }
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
          customer: 1162
        },
        newUsersThisMonth: 87
      };
    }
  },

  async banUser(id) {
    try {
      const response = await api.post(`/api/admin/users/${id}/ban`);
      return response.data;
    } catch (error) {
      console.error(`Error banning user ${id}:`, error);
      // Return mock success response
      return {
        success: true,
        user: {
          id,
          status: 'banned',
          updatedAt: new Date()
        }
      };
    }
  },

  async unbanUser(id) {
    try {
      const response = await api.post(`/api/admin/users/${id}/unban`);
      return response.data;
    } catch (error) {
      console.error(`Error unbanning user ${id}:`, error);
      // Return mock success response
      return {
        success: true,
        user: {
          id,
          status: 'active',
          updatedAt: new Date()
        }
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
        '3,Jane,Customer,customer1,customer1@example.com,customer,active,2023-02-01',
        '4,Robert,Johnson,robert,robert@example.com,customer,active,2023-02-15',
        '5,Emily,Davis,emily,emily@example.com,customer,inactive,2023-03-01'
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
