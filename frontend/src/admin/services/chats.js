import api from '@/services/api';

export const chatsService = {
  async getChats(params = {}) {
    try {
      const response = await api.get('/api/admin/chats', { params });
      return response.data.data;
    } catch (error) {
      console.error('Error fetching chats:', error);
      throw new Error(error.response?.data?.message || 'Failed to load chats');
    }
  },

  async getChatById(id) {
    try {
      const response = await api.get(`/api/admin/chats/${id}`);
      return response.data.data;
    } catch (error) {
      console.error('Error fetching chat:', error);
      throw new Error(error.response?.data?.message || 'Failed to load chat details');
    }
  }
};
