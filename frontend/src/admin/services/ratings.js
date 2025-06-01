import api from '@/services/api';

export const ratingsService = {
  async getRatings(params = {}) {
    try {
      const response = await api.get('/api/admin/ratings', { params });
      return response.data.data;
    } catch (error) {
      console.error('Error fetching ratings:', error);
      throw new Error(error.response?.data?.message || 'Failed to load ratings');
    }
  },

  async deleteRating(id) {
    try {
      const response = await api.delete(`/api/admin/ratings/${id}`);
      return response.data;
    } catch (error) {
      console.error('Error deleting rating:', error);
      throw new Error(error.response?.data?.message || 'Failed to delete rating');
    }
  }
};
