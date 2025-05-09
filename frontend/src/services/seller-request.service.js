import apiClient from './api.service';

class SellerRequestService {
  // Get all seller requests with optional filtering and pagination
  async getAll(params = {}) {
    return apiClient.get('/seller-requests', { params });
  }

  // Get seller request by ID
  async getById(id) {
    return apiClient.get(`/seller-requests/${id}`);
  }

  // Create new seller request
  async create(requestData) {
    return apiClient.post('/seller-requests', requestData);
  }

  // Approve seller request
  async approve(id) {
    return apiClient.post(`/seller-requests/${id}/approve`);
  }

  // Reject seller request
  async reject(id, reason) {
    return apiClient.post(`/seller-requests/${id}/reject`, { reason });
  }

  // Get seller request statistics
  async getStats() {
    return apiClient.get('/seller-requests/stats');
  }
}

export default new SellerRequestService();
