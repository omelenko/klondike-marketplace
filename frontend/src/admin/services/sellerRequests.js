import api from '../api';

export const sellerRequestsService = {
  async getSellerRequests(params = {}) {
    const response = await api.get('/api/admin/seller-requests', { params });
    return response.data;
  },

  async getSellerRequestById(id) {
    const response = await api.get(`/api/admin/seller-requests/${id}`);
    return response.data;
  },

  async approveSellerRequest(id) {
    const response = await api.post(`/api/admin/seller-requests/${id}/approve`);
    return response.data;
  },

  async rejectSellerRequest(id, reason) {
    const response = await api.post(`/api/admin/seller-requests/${id}/reject`, { reason });
    return response.data;
  }
};
