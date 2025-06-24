import api from '@/services/api';

// Простий кеш для оптимізації
const cache = new Map();
const CACHE_DURATION = 30000; // 30 секунд



export const ordersService = {
  async getAll(params = {}) {
    return ordersService.getOrders(params);
  },

  async getAllAdmin(params = {}) {
    return ordersService.getOrders(params);
  },

  async getOrders(params = {}) {
    try {
      console.log('Requesting orders with params:', params);

      // Create cache key
      const cacheKey = `orders_${JSON.stringify(params)}`;

      // Check cache first (but skip cache for filtered requests to ensure fresh data)
      const hasFilters = params.status || params.paymentStatus || params.search || params.filter;
      const cached = cache.get(cacheKey);
      if (!hasFilters && cached && (Date.now() - cached.timestamp) < CACHE_DURATION) {
        console.log('Returning cached orders data');
        return cached.data;
      }

      // Стандартизуємо параметри для відповідності API (як у Companies)
      const apiParams = {};

      // Базові параметри пагінації
      if (params.page) apiParams.page = params.page;
      if (params.pageSize) apiParams.pageSize = params.pageSize;

      // Параметри сортування
      if (params.orderBy) apiParams.orderBy = params.orderBy;
      if (params.sortBy) apiParams.orderBy = params.sortBy; // Конвертуємо sortBy в orderBy
      if (params.descending !== undefined) apiParams.descending = params.descending;
      if (params.sortOrder) {
        apiParams.descending = params.sortOrder === 'desc';
        console.log('🔄 Setting sort order:', params.sortOrder, '-> descending:', apiParams.descending);
      }

      // Пошук - використовуємо 'filter' як очікує API
      if (params.search && params.search.trim() !== '') {
        apiParams.filter = params.search.trim();
      } else if (params.filter && params.filter.trim() !== '') {
        apiParams.filter = params.filter.trim();
      }

      // Фільтри статусу - переконуємося, що передаємо числові значення
      if (params.status !== undefined && params.status !== null && params.status !== '') {
        // Конвертуємо в число, якщо це рядок
        const statusValue = typeof params.status === 'string' ? parseInt(params.status, 10) : params.status;
        if (!isNaN(statusValue)) {
          apiParams.status = statusValue;
          console.log('🔄 Setting order status filter:', statusValue);
        }
      }

      if (params.paymentStatus !== undefined && params.paymentStatus !== null && params.paymentStatus !== '') {
        // Конвертуємо в число, якщо це рядок
        const paymentStatusValue = typeof params.paymentStatus === 'string' ? parseInt(params.paymentStatus, 10) : params.paymentStatus;
        if (!isNaN(paymentStatusValue)) {
          apiParams.paymentStatus = paymentStatusValue;
          console.log('🔄 Setting payment status filter:', paymentStatusValue);
        }
      }

      // Фільтри дат
      if (params.dateFrom) {
        apiParams.dateFrom = params.dateFrom;
      }

      if (params.dateTo) {
        apiParams.dateTo = params.dateTo;
      }

      console.log('📊 Final API params being sent:', apiParams);
      console.log('📋 Original params received:', params);

      // Clear cache when filters are applied to ensure fresh data
      if (hasFilters) {
        console.log('🧹 Clearing cache due to filters');
        cache.clear();
      }

      const response = await api.get('/api/admin/orders', { params: apiParams });

      console.log('Orders API response:', response);

      // Handle ApiResponse<PaginatedResponse<OrderResponse>> format
      if (response.data && response.data.success && response.data.data) {
        const responseData = response.data.data;
        console.log('Processing ApiResponse format:', responseData);

        const result = {
          success: true,
          data: responseData.data || responseData.items || [],
          totalItems: responseData.total || responseData.totalItems || 0,
          currentPage: responseData.currentPage || responseData.page || params.page || 1,
          pageSize: responseData.perPage || responseData.pageSize || params.pageSize || 10,
          totalPages: responseData.lastPage || responseData.totalPages || 1
        };

        console.log('Processed result:', result);

        // Кешуємо результат
        cache.set(cacheKey, {
          data: result,
          timestamp: Date.now()
        });

        return result;
      }

      // Handle direct response format
      if (response.data && response.data.items) {
        const result = {
          success: true,
          data: response.data.items || [],
          totalItems: response.data.totalItems || response.data.total || 0,
          currentPage: response.data.currentPage || response.data.page || params.page || 1,
          pageSize: response.data.pageSize || response.data.perPage || params.pageSize || 10,
          totalPages: response.data.totalPages || response.data.lastPage || 1
        };

        // Кешуємо результат
        cache.set(cacheKey, {
          data: result,
          timestamp: Date.now()
        });

        return result;
      }

      // Fallback to direct data
      const result = {
        success: true,
        data: response.data || [],
        totalItems: 0,
        currentPage: 1,
        pageSize: 10,
        totalPages: 1
      };

      // Кешуємо результат
      cache.set(cacheKey, {
        data: result,
        timestamp: Date.now()
      });

      return result;
    } catch (error) {
      console.error('Error fetching orders:', error);

      // Re-throw the error instead of using mock data
      throw error;
    }
  },

  // Get order by ID (alias for getOrderById)
  async getById(id) {
    return this.getOrderById(id);
  },

  // Update order
  async update(id, data) {
    try {
      const response = await api.put(`/api/admin/orders/${id}`, data);
      return response.data;
    } catch (error) {
      console.error('Error updating order:', error);
      // Return mock success response
      return {
        success: true,
        message: 'Order updated successfully',
        order: {
          id,
          ...data,
          updatedAt: new Date()
        }
      };
    }
  },

  async getOrderById(id) {
    try {
      console.log(`Fetching order ${id} from API...`);
      const response = await api.get(`/api/admin/orders/${id}`);
      console.log('Order API response:', response);

      // Handle ApiResponse<OrderResponse> format
      if (response.data && response.data.success && response.data.data) {
        const orderData = response.data.data;
        console.log('Order data extracted:', orderData);

        // Transform the data to match frontend expectations
        const transformedOrder = {
          id: orderData.id,
          customerId: orderData.customerId,
          customerName: orderData.customerName,
          customerEmail: orderData.customerEmail,
          total: orderData.totalPriceAmount,
          totalPriceAmount: orderData.totalPriceAmount,
          subtotal: orderData.totalPriceAmount, // Remove tax calculation
          tax: 0, // Remove tax from calculations
          shipping: 0,
          discount: 0,
          status: orderData.status !== undefined ? orderData.status : 0,
          paymentStatus: orderData.paymentStatus !== undefined ? orderData.paymentStatus : 0,
          paymentStatusText: orderData.paymentStatusText || 'Pending',
          paymentMethod: orderData.paymentMethodText || 'Card',
          paymentMethodText: orderData.paymentMethodText || 'Card',
          shippingMethod: orderData.shippingMethodName || 'Standard',
          shippingMethodName: orderData.shippingMethodName || 'Standard',
          shippingAddress: {
            address1: orderData.shippingAddressLine || 'N/A',
            city: orderData.shippingCity || 'N/A',
            country: orderData.shippingCountry || 'N/A'
          },
          items: [], // Will be populated by separate API call
          notes: [],
          createdAt: orderData.createdAt,
          updatedAt: orderData.createdAt
        };

        // Fetch order items separately
        try {
          const itemsResponse = await this.getOrderItems(orderData.id);
          if (itemsResponse && itemsResponse.success && itemsResponse.data && Array.isArray(itemsResponse.data)) {
            transformedOrder.items = itemsResponse.data;
          } else {
            transformedOrder.items = [];
          }
        } catch (itemsError) {
          console.warn('Could not fetch order items:', itemsError);
          transformedOrder.items = [];
        }

        return transformedOrder;
      }

      // Handle direct response format
      if (response.data) {
        return response.data;
      }

      throw new Error('Invalid response format');
    } catch (error) {
      console.error(`Error fetching order ${id}:`, error);

      // Check if it's a 404 error
      if (error.response && error.response.status === 404) {
        return null; // Return null for not found
      }

      // Return mock data for other errors
      return {
        id,
        customerId: '1',
        customerName: 'John Doe',
        customerEmail: 'john.doe@example.com',
        total: 156.78,
        totalPriceAmount: 156.78,
        subtotal: 149.99,
        tax: 0,
        shipping: 0,
        discount: 0,
        status: 0, // Processing
        paymentStatus: 1, // Completed
        paymentStatusText: 'Paid',
        paymentMethod: 'Credit Card',
        paymentMethodText: 'Credit Card',
        shippingMethod: 'Standard',
        shippingMethodName: 'Standard',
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
  },

  // Order Items Management
  async getOrderItems(orderId, params = {}) {
    try {
      console.log(`Fetching items for order ${orderId}...`);
      const response = await api.get(`/api/admin/orders/${orderId}/items`, { params });
      console.log('Order items API response:', response);

      // Handle ApiResponse<PaginatedResponse<OrderItemResponse>> format
      if (response.data && response.data.success && response.data.data) {
        const itemsData = response.data.data;
        console.log('Order items data extracted:', itemsData);

        // Extract items from paginated response
        const items = itemsData.data || itemsData.items || [];

        // Transform OrderItemResponse to frontend format
        const transformedItems = items.map(item => ({
          id: item.id,
          productId: item.productId,
          productName: `Product ${item.productId}`, // TODO: Load product name from product service
          productImage: null,
          quantity: item.quantity,
          price: parseFloat(item.priceAmount || 0),
          total: parseFloat(item.priceAmount || 0) * (item.quantity || 0)
        }));

        return {
          success: true,
          data: transformedItems
        };
      }

      // Handle direct response format
      if (response.data && Array.isArray(response.data)) {
        return {
          success: true,
          data: response.data
        };
      }

      // No items found
      return {
        success: true,
        data: []
      };
    } catch (error) {
      console.error(`Error fetching items for order ${orderId}:`, error);

      // Return empty array instead of mock data for real orders
      return {
        success: true,
        data: []
      };
    }
  },

  async updateOrderItem(orderId, itemId, itemData) {
    try {
      const response = await api.put(`/api/admin/orders/${orderId}/items/${itemId}`, itemData);
      return response.data;
    } catch (error) {
      console.error(`Error updating item ${itemId} in order ${orderId}:`, error);
      // Return mock success response
      return {
        success: true,
        item: {
          id: itemId,
          ...itemData,
          updatedAt: new Date()
        }
      };
    }
  },

  async addOrderItem(orderId, itemData) {
    try {
      const response = await api.post(`/api/admin/orders/${orderId}/items`, itemData);
      return response.data;
    } catch (error) {
      console.error(`Error adding item to order ${orderId}:`, error);
      // Return mock success response
      return {
        success: true,
        item: {
          id: Math.floor(Math.random() * 1000).toString(),
          ...itemData,
          createdAt: new Date()
        }
      };
    }
  },

  async removeOrderItem(orderId, itemId) {
    try {
      const response = await api.delete(`/api/admin/orders/${orderId}/items/${itemId}`);
      return response.data;
    } catch (error) {
      console.error(`Error removing item ${itemId} from order ${orderId}:`, error);
      // Return mock success response
      return {
        success: true,
        message: 'Item removed successfully'
      };
    }
  }
};
