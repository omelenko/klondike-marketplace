import api from '../api';

export const ordersService = {
  async getOrders(params = {}) {
    const response = await api.get('/api/admin/orders', { params });
    return response.data;
  },

  async getOrderById(id) {
    const response = await api.get(`/api/admin/orders/${id}`);
    return response.data;
  },

  async updateOrderStatus(id, status) {
    const response = await api.patch(`/api/admin/orders/${id}/status`, { status });
    return response.data;
  },

  async addOrderNote(id, note) {
    const response = await api.post(`/api/admin/orders/${id}/notes`, { note });
    return response.data;
  },

  async getOrderNotes(id) {
    const response = await api.get(`/api/admin/orders/${id}/notes`);
    return response.data;
  },

  async refundOrder(id, amount, reason) {
    const response = await api.post(`/api/admin/orders/${id}/refund`, { amount, reason });
    return response.data;
  }
};
