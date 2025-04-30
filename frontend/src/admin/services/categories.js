import api from '../api';

export const categoriesService = {
  async getCategories() {
    const response = await api.get('/api/admin/categories');
    return response.data;
  },

  async getCategoryById(id) {
    const response = await api.get(`/api/admin/categories/${id}`);
    return response.data;
  },

  async createCategory(categoryData) {
    const response = await api.post('/api/admin/categories', categoryData);
    return response.data;
  },

  async updateCategory(id, categoryData) {
    const response = await api.put(`/api/admin/categories/${id}`, categoryData);
    return response.data;
  },

  async deleteCategory(id) {
    const response = await api.delete(`/api/admin/categories/${id}`);
    return response.data;
  },

  async getCategoryProducts(id, params = {}) {
    const response = await api.get(`/api/admin/categories/${id}/products`, { params });
    return response.data;
  }
};
