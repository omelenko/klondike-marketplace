import apiService from '@/services/api';
import { showToast } from '@/utils/toast';

export const sellerRequestsService = {
  async getSellerRequests(params = {}) {
    try {
      // Map frontend filter parameters to backend expected parameters
      const apiParams = {
        ...params,
        // Convert status to lowercase if it exists
        status: params.status ? params.status.toLowerCase() : undefined,
        // Convert date filters to ISO format if they exist
        startDate: params.startDate ? new Date(params.startDate).toISOString() : undefined,
        endDate: params.endDate ? new Date(params.endDate).toISOString() : undefined
      };

      // Make the API request
      const response = await apiService.get('/api/sellerrequests', { params: apiParams });

      // Format the response to match what the frontend expects
      return {
        requests: response.data.data.map(request => ({
          id: request.id,
          userId: request.userId,
          userName: `${request.user?.firstName || ''} ${request.user?.lastName || ''}`.trim() || 'Unknown User',
          email: request.user?.email || '',
          storeName: request.company?.name || 'Unknown Business',
          description: request.additionalInformation || '',
          status: request.status.toLowerCase(),
          rejectionReason: request.rejectionReason || '',
          createdAt: new Date(request.createdAt)
        })),
        pagination: {
          total: response.data.total,
          page: response.data.currentPage,
          limit: response.data.perPage,
          totalPages: response.data.lastPage
        }
      };
    } catch (error) {
      console.error('Error fetching seller requests:', error);
      showToast('Failed to load seller requests. Please try again.', 'error');
      throw error;
    }
  },

  async getSellerRequestById(id) {
    try {
      const response = await apiService.get(`/api/sellerrequests/${id}`);

      // Format the response to match what the frontend expects
      return {
        id: response.data.id,
        userId: response.data.userId,
        userName: `${response.data.user?.firstName || ''} ${response.data.user?.lastName || ''}`.trim() || 'Unknown User',
        email: response.data.user?.email || '',
        storeName: response.data.company?.name || 'Unknown Business',
        description: response.data.additionalInformation || '',
        phoneNumber: response.data.user?.phone || '',
        address: response.data.company?.address || '',
        website: response.data.company?.website || '',
        socialMedia: response.data.company?.socialMedia || {},
        businessType: response.data.company?.type || 'Individual',
        categories: response.data.company?.categories?.map(c => c.name) || [],
        documents: response.data.documents?.map(doc => ({
          id: doc.id,
          name: doc.name,
          url: doc.url
        })) || [],
        status: response.data.status.toLowerCase(),
        rejectionReason: response.data.rejectionReason || '',
        createdAt: new Date(response.data.createdAt)
      };
    } catch (error) {
      console.error(`Error fetching seller request ${id}:`, error);
      showToast('Failed to load seller request details. Please try again.', 'error');
      throw error;
    }
  },

  async approveSellerRequest(id) {
    try {
      // Get the current user ID from auth store or session
      const currentUserId = localStorage.getItem('userId') || '00000000-0000-0000-0000-000000000000';

      const response = await apiService.put(`/api/sellerrequests/approve/${id}`, {
        id: id,
        userId: currentUserId
      });

      showToast('Seller request approved successfully', 'success');

      return {
        success: true,
        request: {
          id: id,
          status: 'approved',
          updatedAt: new Date()
        }
      };
    } catch (error) {
      console.error(`Error approving seller request ${id}:`, error);
      showToast('Failed to approve seller request. Please try again.', 'error');
      throw error;
    }
  },

  async rejectSellerRequest(id, reason = '') {
    try {
      // Get the current user ID from auth store or session
      const currentUserId = localStorage.getItem('userId') || '00000000-0000-0000-0000-000000000000';

      const response = await apiService.put(`/api/sellerrequests/reject/${id}`, {
        id: id,
        userId: currentUserId,
        reason: reason
      });

      showToast('Seller request rejected successfully', 'success');

      return {
        success: true,
        request: {
          id: id,
          status: 'rejected',
          rejectionReason: reason,
          updatedAt: new Date()
        }
      };
    } catch (error) {
      console.error(`Error rejecting seller request ${id}:`, error);
      showToast('Failed to reject seller request. Please try again.', 'error');
      throw error;
    }
  },

  // These methods are not implemented in the backend
  async addSellerRequestNote(id, note) {
    throw new Error('addSellerRequestNote is not implemented in the backend');
  },

  async getSellerRequestNotes(id) {
    throw new Error('getSellerRequestNotes is not implemented in the backend');
  },

  async getSellerRequestStats() {
    try {
      const response = await apiService.get('/api/sellerrequests/stats');
      return response.data;
    } catch (error) {
      console.error('Error fetching seller request stats:', error);
      throw error;
    }
  }
};
