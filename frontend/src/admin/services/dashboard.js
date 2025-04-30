import api from '../api';

export const dashboardService = {
  async getDashboardData() {
    const response = await api.get('/api/admin/dashboard');
    return response.data;
  },

  async getSalesData(period = 'month') {
    const response = await api.get(`/api/admin/dashboard/sales?period=${period}`);
    return response.data;
  },

  async getOrdersByStatus() {
    const response = await api.get('/api/admin/dashboard/orders-by-status');
    return response.data;
  },

  async getRecentOrders(limit = 5) {
    const response = await api.get(`/api/admin/dashboard/recent-orders?limit=${limit}`);
    return response.data;
  },

  async getPendingSellerRequests(limit = 5) {
    const response = await api.get(`/api/admin/dashboard/pending-seller-requests?limit=${limit}`);
    return response.data;
  }
};
