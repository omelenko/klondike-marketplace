import apiClient from './api.service';

class DashboardService {
  // Get dashboard statistics
  async getStats() {
    try {
      const response = await apiClient.get('/admin/dashboard');
      console.log('Dashboard stats API response:', response);
      return {
        data: response.data.data.stats
      };
    } catch (error) {
      console.error('Failed to fetch dashboard stats:', error);
      throw error;
    }
  }

  // Get recent users
  async getRecentUsers(limit = 5) {
    try {
      return await apiClient.get('/dashboard/recent-users', { params: { limit } });
    } catch (error) {
      console.error('Failed to fetch recent users:', error);
      throw error;
    }
  }

  // Get recent orders
  async getRecentOrders(limit = 5) {
    try {
      const response = await apiClient.get('/admin/dashboard/recent-orders', { params: { limit } });
      console.log('Recent orders API response:', response);
      return {
        data: response.data.data
      };
    } catch (error) {
      console.error('Failed to fetch recent orders:', error);
      throw error;
    }
  }

  // Get recent activities
  async getRecentActivities(limit = 10) {
    try {
      return await apiClient.get('/dashboard/recent-activities', { params: { limit } });
    } catch (error) {
      console.error('Failed to fetch recent activities:', error);
      throw error;
    }
  }

  // Get sales statistics
  async getSalesStats(period = 'month') {
    try {
      return await apiClient.get('/dashboard/sales-stats', { params: { period } });
    } catch (error) {
      console.error('Failed to fetch sales stats:', error);
      throw error;
    }
  }
}

export default new DashboardService();
