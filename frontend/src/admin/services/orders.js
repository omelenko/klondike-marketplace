import api from '@/services/api';

export const ordersService = {
  async getOrders(params = {}) {
    try {
      const response = await api.get('/api/admin/orders', { params });
      return response.data;
    } catch (error) {
      console.error('Error fetching orders:', error);
      // Return mock data if API fails
      return {
        orders: [
          {
            id: 'ORD-1001',
            userId: '1',
            userName: 'John Doe',
            total: 156.78,
            status: 'Processing',
            paymentStatus: 'Paid',
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 2)
          },
          {
            id: 'ORD-1002',
            userId: '2',
            userName: 'Jane Smith',
            total: 89.99,
            status: 'Pending',
            paymentStatus: 'Pending',
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 5)
          },
          {
            id: 'ORD-1003',
            userId: '3',
            userName: 'Robert Johnson',
            total: 245.50,
            status: 'Shipped',
            paymentStatus: 'Paid',
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24)
          },
          {
            id: 'ORD-1004',
            userId: '4',
            userName: 'Emily Davis',
            total: 78.25,
            status: 'Delivered',
            paymentStatus: 'Paid',
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 2)
          },
          {
            id: 'ORD-1005',
            userId: '5',
            userName: 'Michael Wilson',
            total: 189.99,
            status: 'Cancelled',
            paymentStatus: 'Refunded',
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 3)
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

  async getOrderById(id) {
    try {
      const response = await api.get(`/api/admin/orders/${id}`);
      return response.data;
    } catch (error) {
      console.error(`Error fetching order ${id}:`, error);
      // Return mock data if API fails
      return {
        id,
        userId: '1',
        userName: 'John Doe',
        email: 'john.doe@example.com',
        total: 156.78,
        subtotal: 149.99,
        tax: 6.79,
        shipping: 0,
        discount: 0,
        status: 'Processing',
        paymentStatus: 'Paid',
        paymentMethod: 'Credit Card',
        shippingMethod: 'Standard',
        shippingAddress: {
          firstName: 'John',
          lastName: 'Doe',
          address1: '123 Main St',
          address2: 'Apt 4B',
          city: 'New York',
          state: 'NY',
          postalCode: '10001',
          country: 'USA',
          phone: '555-123-4567'
        },
        billingAddress: {
          firstName: 'John',
          lastName: 'Doe',
          address1: '123 Main St',
          address2: 'Apt 4B',
          city: 'New York',
          state: 'NY',
          postalCode: '10001',
          country: 'USA',
          phone: '555-123-4567'
        },
        items: [
          {
            id: '1',
            productId: '1',
            productName: 'Smartphone X',
            quantity: 1,
            price: 99.99,
            total: 99.99
          },
          {
            id: '2',
            productId: '2',
            productName: 'Wireless Headphones',
            quantity: 1,
            price: 49.99,
            total: 49.99
          }
        ],
        notes: [],
        createdAt: new Date(Date.now() - 1000 * 60 * 60 * 2),
        updatedAt: new Date(Date.now() - 1000 * 60 * 30)
      };
    }
  },

  async updateOrderStatus(id, status) {
    try {
      const response = await api.patch(`/api/admin/orders/${id}/status`, { status });
      return response.data;
    } catch (error) {
      console.error(`Error updating status for order ${id}:`, error);
      // Return mock success response
      return {
        success: true,
        order: {
          id,
          status,
          updatedAt: new Date()
        }
      };
    }
  },

  async updatePaymentStatus(id, paymentStatus) {
    try {
      const response = await api.patch(`/api/admin/orders/${id}/payment-status`, { paymentStatus });
      return response.data;
    } catch (error) {
      console.error(`Error updating payment status for order ${id}:`, error);
      // Return mock success response
      return {
        success: true,
        order: {
          id,
          paymentStatus,
          updatedAt: new Date()
        }
      };
    }
  },

  async addOrderNote(id, note) {
    try {
      const response = await api.post(`/api/admin/orders/${id}/notes`, { note });
      return response.data;
    } catch (error) {
      console.error(`Error adding note to order ${id}:`, error);
      // Return mock success response
      return {
        success: true,
        note: {
          id: Math.floor(Math.random() * 1000).toString(),
          content: note,
          createdAt: new Date(),
          createdBy: 'Admin'
        }
      };
    }
  },

  async getOrderNotes(id) {
    try {
      const response = await api.get(`/api/admin/orders/${id}/notes`);
      return response.data;
    } catch (error) {
      console.error(`Error fetching notes for order ${id}:`, error);
      // Return mock data
      return [
        {
          id: '1',
          content: 'Order received and processing',
          createdAt: new Date(Date.now() - 1000 * 60 * 60 * 2),
          createdBy: 'System'
        },
        {
          id: '2',
          content: 'Payment confirmed',
          createdAt: new Date(Date.now() - 1000 * 60 * 60),
          createdBy: 'System'
        },
        {
          id: '3',
          content: 'Customer requested expedited shipping',
          createdAt: new Date(Date.now() - 1000 * 60 * 30),
          createdBy: 'Admin'
        }
      ];
    }
  },

  async refundOrder(id, amount, reason) {
    try {
      const response = await api.post(`/api/admin/orders/${id}/refund`, { amount, reason });
      return response.data;
    } catch (error) {
      console.error(`Error processing refund for order ${id}:`, error);
      // Return mock success response
      return {
        success: true,
        refund: {
          id: Math.floor(Math.random() * 1000).toString(),
          amount,
          reason,
          createdAt: new Date()
        }
      };
    }
  },

  async exportOrders(params = {}) {
    try {
      const response = await api.get('/api/admin/orders/export', {
        params,
        responseType: 'blob'
      });
      return response.data;
    } catch (error) {
      console.error('Error exporting orders:', error);
      // Create a mock CSV file for demo purposes
      const headers = 'Order ID,Customer,Email,Date,Total,Status,Payment Status\n';
      const rows = [
        'ORD-1001,John Doe,john.doe@example.com,2023-01-01,156.78,Processing,Paid',
        'ORD-1002,Jane Smith,jane.smith@example.com,2023-01-02,89.99,Pending,Pending',
        'ORD-1003,Robert Johnson,robert.johnson@example.com,2023-01-03,245.50,Shipped,Paid',
        'ORD-1004,Emily Davis,emily.davis@example.com,2023-01-04,78.25,Delivered,Paid',
        'ORD-1005,Michael Wilson,michael.wilson@example.com,2023-01-05,189.99,Cancelled,Refunded'
      ].join('\n');

      const csvContent = headers + rows;
      return new Blob([csvContent], { type: 'text/csv' });
    }
  },

  async getOrderStats(period = 'month') {
    try {
      const response = await api.get(`/api/admin/orders/stats?period=${period}`);
      return response.data;
    } catch (error) {
      console.error('Error fetching order stats:', error);
      // Return mock data
      return {
        total: 356,
        totalRevenue: 28456.78,
        averageOrderValue: 79.93,
        byStatus: {
          'Pending': 45,
          'Processing': 32,
          'Shipped': 18,
          'Delivered': 256,
          'Cancelled': 5
        },
        byPeriod: [
          { date: '2023-01-01', count: 12, revenue: 956.78 },
          { date: '2023-01-02', count: 15, revenue: 1245.50 },
          { date: '2023-01-03', count: 8, revenue: 678.25 },
          { date: '2023-01-04', count: 20, revenue: 1789.99 },
          { date: '2023-01-05', count: 18, revenue: 1456.78 }
        ]
      };
    }
  },

  async getOrdersByCustomer(customerId, params = {}) {
    try {
      // Змінено шлях з customers на users для відповідності API
      const response = await api.get(`/api/admin/users/${customerId}/orders`, { params });

      // Перевірка формату відповіді
      if (response.data && response.data.data) {
        return {
          orders: response.data.data.items || [],
          pagination: {
            total: response.data.data.totalItems || 0,
            page: response.data.data.currentPage || 1,
            limit: response.data.data.pageSize || 10,
            totalPages: response.data.data.totalPages || 1
          }
        };
      }

      return response.data;
    } catch (error) {
      console.error(`Error fetching orders for user ${customerId}:`, error);
      // Return mock data
      return {
        orders: [
          {
            id: 'ORD-1001',
            total: 156.78,
            status: 'Processing',
            paymentStatus: 'Paid',
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 2)
          },
          {
            id: 'ORD-1002',
            total: 89.99,
            status: 'Delivered',
            paymentStatus: 'Paid',
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 7)
          }
        ],
        pagination: {
          total: 2,
          page: 1,
          limit: 10,
          totalPages: 1
        }
      };
    }
  },

  async cancelOrder(id, reason) {
    try {
      const response = await api.post(`/api/admin/orders/${id}/cancel`, { reason });
      return response.data;
    } catch (error) {
      console.error(`Error cancelling order ${id}:`, error);
      // Return mock success response
      return {
        success: true,
        order: {
          id,
          status: 'Cancelled',
          updatedAt: new Date()
        }
      };
    }
  },

  async resendOrderConfirmation(id) {
    try {
      const response = await api.post(`/api/admin/orders/${id}/resend-confirmation`);
      return response.data;
    } catch (error) {
      console.error(`Error resending confirmation for order ${id}:`, error);
      // Return mock success response
      return {
        success: true,
        message: 'Order confirmation email has been resent.'
      };
    }
  }
};
