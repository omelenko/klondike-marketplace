import api from '@/services/api';

export const dashboardService = {
  async getDashboardData() {
    try {
      const response = await api.get('/api/admin/dashboard');
      return response.data;
    } catch (error) {
      console.error('Error fetching dashboard data:', error);

      // Throw a more descriptive error instead of returning mock data
      const errorMessage = error.response?.data?.message || 'Failed to load dashboard data from the server';
      throw new Error(errorMessage);
    }
  },

  async getSalesData(period = 'month') {
    try {
      const response = await api.get(`/api/admin/dashboard/sales?period=${period}`);
      return response.data;
    } catch (error) {
      console.error('Error fetching sales data:', error);

      // Throw a more descriptive error instead of returning mock data
      const errorMessage = error.response?.data?.message || `Failed to load sales data for period: ${period}`;
      throw new Error(errorMessage);
    }
  },

  async getOrdersByStatus() {
    try {
      const response = await api.get('/api/admin/dashboard/orders-by-status');
      return response.data;
    } catch (error) {
      console.error('Error fetching orders by status:', error);

      // Throw a more descriptive error instead of returning mock data
      const errorMessage = error.response?.data?.message || 'Failed to load orders by status data';
      throw new Error(errorMessage);
    }
  },

  async getRecentOrders(limit = 5) {
    try {
      const response = await api.get(`/api/admin/dashboard/recent-orders?limit=${limit}`);
      return response.data;
    } catch (error) {
      console.error('Error fetching recent orders:', error);

      // Throw a more descriptive error instead of returning mock data
      const errorMessage = error.response?.data?.message || 'Failed to load recent orders';
      throw new Error(errorMessage);
    }
  },

  async getPendingSellerRequests(limit = 5) {
    try {
      const response = await api.get(`/api/admin/dashboard/pending-seller-requests?limit=${limit}`);
      return response.data;
    } catch (error) {
      console.error('Error fetching pending seller requests:', error);

      // Throw a more descriptive error instead of returning mock data
      const errorMessage = error.response?.data?.message || 'Failed to load pending seller requests';
      throw new Error(errorMessage);
    }
  }
};
