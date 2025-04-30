import apiClient from './api.service';

class CategoryService {
  // Get all categories with optional filtering and pagination
  async getAll(params = {}) {
    return apiClient.get('/categories', { params });
  }

  // Get category by ID
  async getById(id) {
    return apiClient.get(`/categories/${id}`);
  }

  // Create new category
  async create(categoryData) {
    return apiClient.post('/categories', categoryData);
  }

  // Update existing category
  async update(id, categoryData) {
    return apiClient.put(`/categories/${id}`, categoryData);
  }

  // Delete category
  async delete(id) {
    return apiClient.delete(`/categories/${id}`);
  }

  // Get category statistics
  async getStats() {
    return apiClient.get('/categories/stats');
  }
}

export default new CategoryService();
