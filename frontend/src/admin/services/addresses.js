import api from '@/services/api';

export const addressesService = {
  async getAddresses(params = {}) {
    try {
      const response = await api.get('/api/admin/addresses', { params });
      return response.data.data;
    } catch (error) {
      console.error('Error fetching addresses:', error);
      throw new Error(error.response?.data?.message || 'Failed to load addresses');
    }
  },

  async deleteAddress(id) {
    try {
      const response = await api.delete(`/api/admin/addresses/${id}`);
      return response.data;
    } catch (error) {
      console.error('Error deleting address:', error);
      throw new Error(error.response?.data?.message || 'Failed to delete address');
    }
  }
};
