import apiClient from './api';

class ReviewService {
  // Get all reviews with optional filtering and pagination
  async getAll(params = {}) {
    return await apiClient.get('/reviews', { params });
  }

  // Get review by ID
  async getById(id) {
    return await apiClient.get(`/reviews/${id}`);
  }

  // Get reviews by product ID
  async getByProductId(productId, params = {}) {
    return await apiClient.get(`/products/${productId}/reviews`, { params });
  }

  // Create new review
  async create(reviewData) {
    return await apiClient.post('/reviews', reviewData);
  }

  // Update existing review
  async update(id, reviewData) {
    return await apiClient.put(`/reviews/${id}`, reviewData);
  }

  // Delete review
  async delete(id) {
    return await apiClient.delete(`/reviews/${id}`);
  }

  // Get category reviews
  getCategoryReviews(categorySlug, params = {}) {
    return apiClient.get(`/categories/${categorySlug}/reviews`, { params });
  }
}

export default new ReviewService();