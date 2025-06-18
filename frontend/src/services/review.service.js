import apiClient from './api';

class ReviewService {
  // Existing methods...

  getCategoryReviews(categorySlug, params = {}) {
    return apiClient.get(`/categories/${categorySlug}/reviews`, { params });
  }
}

export default new ReviewService();