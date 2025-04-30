import api from '../api';

export const usersService = {
  async getUsers(params = {}) {
    const response = await api.get('/api/admin/users', { params });
    return response.data;
  },

  async getUserById(id) {
    const response = await api.get(`/api/admin/users/${id}`);
    return response.data;
  },

  async createUser(userData) {
    const response = await api.post('/api/admin/users', userData);
    return response.data;
  },

  async updateUser(id, userData) {
    const response = await api.put(`/api/admin/users/${id}`, userData);
    return response.data;
  },

  async deleteUser(id) {
    const response = await api.delete(`/api/admin/users/${id}`);
    return response.data;
  },

  async changeUserRole(id, role) {
    const response = await api.patch(`/api/admin/users/${id}/role`, { role });
    return response.data;
  },

  async getUserOrders(id, params = {}) {
    const response = await api.get(`/api/admin/users/${id}/orders`, { params });
    return response.data;
  },

  async resetUserPassword(id) {
    const response = await api.post(`/api/admin/users/${id}/reset-password`);
    return response.data;
  }
};
