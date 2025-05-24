import apiService from './api';

class SellerRequestService {
  /**
   * Отримує заявки на отримання статусу продавця для поточного користувача
   * @param {Object} params - Параметри запиту
   * @returns {Promise<Object>} - Об'єкт з заявками та інформацією про пагінацію
   */
  async getUserSellerRequests(params = {}) {
    try {
      const response = await apiService.get('/api/users/me/seller-requests', { params });

      if (response.data && response.data.success && response.data.data) {
        return {
          requests: response.data.data.items || [],
          pagination: {
            total: response.data.data.totalItems || 0,
            page: response.data.data.currentPage || 1,
            limit: response.data.data.pageSize || 10,
            totalPages: response.data.data.totalPages || 1
          }
        };
      }

      console.error('Invalid response format:', response.data);
      throw new Error('Invalid response format from server');
    } catch (error) {
      console.error('Error fetching user seller requests:', error);
      // Return empty data if API fails
      return {
        requests: [],
        pagination: {
          total: 0,
          page: 1,
          limit: 10,
          totalPages: 0
        }
      };
    }
  }

  /**
   * Отримує заявку на отримання статусу продавця за ID
   * @param {string} id - ID заявки
   * @returns {Promise<Object>} - Об'єкт з даними заявки
   */
  async getUserSellerRequestById(id) {
    try {
      const response = await apiService.get(`/api/users/me/seller-requests/${id}`);

      if (response.data && response.data.success && response.data.data) {
        return response.data.data;
      }

      console.error('Invalid response format:', response.data);
      throw new Error('Invalid response format from server');
    } catch (error) {
      console.error(`Error fetching user seller request ${id}:`, error);
      // Return null if API fails
      return null;
    }
  }

  /**
   * Створює нову заявку на отримання статусу продавця
   * @param {Object} data - Дані заявки
   * @returns {Promise<Object>} - Об'єкт з даними створеної заявки
   */
  async createSellerRequest(data) {
    try {
      const response = await apiService.post('/api/users/me/seller-requests', data);

      if (response.data && response.data.success && response.data.data) {
        return response.data.data;
      }

      console.error('Invalid response format:', response.data);
      throw new Error('Invalid response format from server');
    } catch (error) {
      console.error('Error creating seller request:', error);
      throw error;
    }
  }
}

export const sellerRequestService = new SellerRequestService();
export default sellerRequestService;
