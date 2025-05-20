import api from '@/services/api';

export const dashboardService = {
  async getDashboardData() {
    try {
      // Fetch all the data in parallel
      const [statsResponse, ordersResponse, productsResponse, usersResponse, sellerRequestsResponse] = await Promise.all([
        this.getStats(),
        this.getOrdersByStatus(),
        this.getProductStats(),
        this.getUserStats(),
        this.getPendingSellerRequests(3)
      ]);

      // Combine all the data into a single response
      return {
        stats: statsResponse,
        ordersByStatus: ordersResponse,
        salesData: await this.getSalesData('month'),
        recentOrders: await this.getRecentOrders(5),
        sellerRequests: sellerRequestsResponse
      };
    } catch (error) {
      console.error('Error fetching dashboard data:', error);
      throw error;
    }
  },

  async getSalesData(period = 'month') {
    try {
      // Use the orders API to get sales data
      const response = await api.get(`/api/orders`, {
        params: {
          page: 1,
          pageSize: 100,
          orderBy: 'CreatedAt',
          descending: true
        }
      });

      // Process the orders to get sales data by period
      // Handle different response structures
      const orders = response.data.Data || response.data.data || response.data.items || [];

      // If no orders, return empty array
      if (orders.length === 0) {
        return [];
      }

      // Group orders by period and calculate total sales
      const salesData = [];

      if (period === 'week') {
        // Group by day of week
        const days = ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'];
        const dayTotals = new Array(7).fill(0);

        orders.forEach(order => {
          if (order.CreatedAt) {
            const date = new Date(order.CreatedAt);
            const dayIndex = date.getDay();
            // Handle different property names for total
            const orderTotal = order.TotalPriceAmount || order.totalPriceAmount || order.total || 0;
            dayTotals[dayIndex] += parseFloat(orderTotal);
          }
        });

        // Create sales data array
        for (let i = 0; i < 7; i++) {
          salesData.push({
            label: days[i],
            value: dayTotals[i]
          });
        }
      } else if (period === 'month') {
        // Group by day of month
        const dayTotals = {};

        orders.forEach(order => {
          if (order.CreatedAt) {
            const date = new Date(order.CreatedAt);
            const day = date.getDate();
            // Handle different property names for total
            const orderTotal = order.TotalPriceAmount || order.totalPriceAmount || order.total || 0;
            dayTotals[day] = (dayTotals[day] || 0) + parseFloat(orderTotal);
          }
        });

        // Create sales data array
        Object.keys(dayTotals).sort((a, b) => a - b).forEach(day => {
          salesData.push({
            label: day.toString(),
            value: dayTotals[day]
          });
        });
      } else if (period === 'year') {
        // Group by month
        const months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
        const monthTotals = new Array(12).fill(0);

        orders.forEach(order => {
          if (order.CreatedAt) {
            const date = new Date(order.CreatedAt);
            const monthIndex = date.getMonth();
            // Handle different property names for total
            const orderTotal = order.TotalPriceAmount || order.totalPriceAmount || order.total || 0;
            monthTotals[monthIndex] += parseFloat(orderTotal);
          }
        });

        // Create sales data array
        for (let i = 0; i < 12; i++) {
          salesData.push({
            label: months[i],
            value: monthTotals[i]
          });
        }
      }

      return salesData;
    } catch (error) {
      console.error('Error fetching sales data:', error);
      throw error;
    }
  },

  async getOrdersByStatus() {
    try {
      // Use the orders API to get orders
      const response = await api.get(`/api/orders`, {
        params: {
          page: 1,
          pageSize: 100,
          orderBy: 'CreatedAt',
          descending: true
        }
      });

      // Process the orders to get counts by status
      // Handle different response structures
      const orders = response.data.Data || response.data.data || response.data.items || [];

      // If no orders, return empty array
      if (orders.length === 0) {
        return [];
      }

      // Count orders by status
      const statusCounts = {};

      orders.forEach(order => {
        // Handle different property names for status
        const status = order.Status || order.status || 'Unknown';
        statusCounts[status] = (statusCounts[status] || 0) + 1;
      });

      // Convert to array format
      const ordersByStatus = Object.keys(statusCounts).map(status => ({
        status,
        count: statusCounts[status]
      }));

      return ordersByStatus;
    } catch (error) {
      console.error('Error fetching orders by status:', error);
      throw error;
    }
  },

  async getRecentOrders(limit = 5) {
    try {
      const response = await api.get(`/api/orders`, {
        params: {
          page: 1,
          pageSize: limit,
          orderBy: 'CreatedAt',
          descending: true
        }
      });

      // Handle different response structures
      return response.data.Data || response.data.data || response.data.items || [];
    } catch (error) {
      console.error('Error fetching recent orders:', error);
      throw error;
    }
  },

  async getPendingSellerRequests(limit = 5) {
    try {
      const response = await api.get(`/api/seller-requests`, {
        params: {
          page: 1,
          pageSize: limit,
          filter: 'status:Pending',
          orderBy: 'CreatedAt',
          descending: true
        }
      });

      // Handle different response structures
      return response.data.Data || response.data.data || response.data.items || [];
    } catch (error) {
      console.error('Error fetching pending seller requests:', error);
      throw error;
    }
  },

  // Get product stats
  async getProductStats() {
    try {
      const response = await api.get('/api/products', {
        params: {
          page: 1,
          pageSize: 1
        }
      });

      // Handle different response structures
      return response.data.Total || response.data.total || 0;
    } catch (error) {
      console.error('Error fetching product stats:', error);
      throw error;
    }
  },

  // Get user stats
  async getUserStats() {
    try {
      // This endpoint might not exist yet, so we'll handle the error
      const response = await api.get('/api/users', {
        params: {
          page: 1,
          pageSize: 1
        }
      });

      // Handle different response structures
      return response.data.Total || response.data.total || 0;
    } catch (error) {
      console.error('Error fetching user stats:', error);
      return 0;
    }
  },

  // Get all stats separately
  async getStats() {
    try {
      // Fetch stats in parallel
      const [productCount, orderCount, userCount] = await Promise.all([
        this.getProductStats(),
        this.getOrderCount(),
        this.getUserStats()
      ]);

      // Calculate total revenue from orders
      const revenue = await this.getTotalRevenue();

      return {
        products: productCount,
        orders: orderCount,
        users: userCount,
        revenue: revenue
      };
    } catch (error) {
      console.error('Error fetching dashboard stats:', error);
      throw error;
    }
  },

  // Get order count
  async getOrderCount() {
    try {
      const response = await api.get('/api/orders', {
        params: {
          page: 1,
          pageSize: 1
        }
      });

      // Handle different response structures
      return response.data.Total || response.data.total || 0;
    } catch (error) {
      console.error('Error fetching order count:', error);
      return 0;
    }
  },

  // Get total revenue
  async getTotalRevenue() {
    try {
      const response = await api.get('/api/orders', {
        params: {
          page: 1,
          pageSize: 100,
          orderBy: 'CreatedAt',
          descending: true
        }
      });

      // Handle different response structures
      const orders = response.data.Data || response.data.data || response.data.items || [];

      // Calculate total revenue
      const revenue = orders.reduce((total, order) => {
        // Handle different property names for total
        const orderTotal = order.TotalPriceAmount || order.totalPriceAmount || order.total || 0;
        return total + parseFloat(orderTotal);
      }, 0);

      return revenue;
    } catch (error) {
      console.error('Error calculating total revenue:', error);
      return 0;
    }
  },

  // Approve a seller request
  async approveSellerRequest(id) {
    try {
      const response = await api.post(`/api/seller-requests/${id}/approve`);
      return response.data;
    } catch (error) {
      console.error(`Error approving seller request ${id}:`, error);
      throw error;
    }
  },

  // Reject a seller request
  async rejectSellerRequest(id, reason) {
    try {
      const response = await api.post(`/api/seller-requests/${id}/reject`, { reason });
      return response.data;
    } catch (error) {
      console.error(`Error rejecting seller request ${id}:`, error);
      throw error;
    }
  }
};
