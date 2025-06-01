import api from '@/services/api';

export const companiesService = {
  async getCompanies(params = {}) {
    try {
      // Очищаємо пусті параметри
      const cleanParams = Object.fromEntries(
        Object.entries(params).filter(([_, value]) => value !== '' && value !== null && value !== undefined)
      );

      const response = await api.get('/api/admin/companies', { params: cleanParams });
      return response.data;
    } catch (error) {
      console.error('Error fetching companies:', error);
      throw new Error(error.response?.data?.message || 'Failed to load companies');
    }
  },

  async getPendingCompanies(params = {}) {
    try {
      // Очищаємо пусті параметри
      const cleanParams = Object.fromEntries(
        Object.entries(params).filter(([_, value]) => value !== '' && value !== null && value !== undefined)
      );

      console.log('🔍 Sending request to pending companies API with params:', cleanParams);
      const response = await api.get('/api/admin/companies/pending', { params: cleanParams });
      console.log('📥 Pending companies API response:', response.data);
      return response.data;
    } catch (error) {
      console.error('❌ Error fetching pending companies:', error);
      console.error('❌ Error response:', error.response?.data);
      throw new Error(error.response?.data?.message || 'Failed to load pending companies');
    }
  },

  async getCompanyById(id) {
    try {
      const response = await api.get(`/api/admin/companies/${id}`);
      return response.data;
    } catch (error) {
      console.error('Error fetching company:', error);
      throw new Error(error.response?.data?.message || 'Failed to load company details');
    }
  },

  async approveCompany(id) {
    try {
      const response = await api.post(`/api/admin/companies/${id}/approve`);
      return response.data;
    } catch (error) {
      console.error('Error approving company:', error);
      throw new Error(error.response?.data?.message || 'Failed to approve company');
    }
  },

  async rejectCompany(id, reason = '') {
    try {
      const response = await api.post(`/api/admin/companies/${id}/reject`, { reason });
      return response.data;
    } catch (error) {
      console.error('Error rejecting company:', error);
      throw new Error(error.response?.data?.message || 'Failed to reject company');
    }
  }
};
