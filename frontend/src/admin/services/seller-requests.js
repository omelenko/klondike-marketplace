import apiService from '@/services/api';
import { useToast } from '@/composables/useToast';

const { showToast } = useToast();

export const sellerRequestsService = {
  async getSellerRequests(params = {}) {
    try {
      console.log('Fetching seller requests with params:', params);

      // Map frontend filter parameters to backend expected parameters
      const apiParams = {
        ...params,
        // Convert status to lowercase if it exists
        status: params.status ? params.status.toLowerCase() : undefined,
        // Convert date filters to ISO format if they exist
        startDate: params.startDate ? new Date(params.startDate).toISOString() : undefined,
        endDate: params.endDate ? new Date(params.endDate).toISOString() : undefined
      };

      const response = await apiService.get('/api/admin/seller-requests', { params: apiParams });
      console.log('Seller requests response:', response.data);

      // Format the response to match what the frontend expects
      return {
        requests: response.data.items.map(request => ({
          id: request.id,
          userId: request.userId,
          userName: `${request.user?.firstName || ''} ${request.user?.lastName || ''}`.trim() || 'Unknown User',
          email: request.user?.email || '',
          storeName: request.company?.name || 'Unknown Business',
          description: request.additionalInformation || '',
          status: this.mapStatusToFrontend(request.status),
          createdAt: new Date(request.createdAt)
        })),
        pagination: {
          total: response.data.total,
          page: response.data.currentPage,
          limit: response.data.pageSize,
          totalPages: response.data.totalPages
        }
      };
    } catch (error) {
      console.error('Error fetching seller requests:', error);
      showToast('Failed to load seller requests', 'error');

      // Return empty data structure instead of mock data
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
  },

  async getSellerRequestById(id) {
    try {
      console.log(`Fetching seller request with ID: ${id}`);
      const response = await apiService.get(`/api/admin/seller-requests/${id}`);
      console.log('Seller request response:', response.data);

      if (!response.data.success || !response.data.request) {
        throw new Error('Invalid response format');
      }

      const request = response.data.request;

      // Format the response to match what the frontend expects
      return {
        id: request.id,
        userId: request.userId,
        userName: `${request.user?.firstName || ''} ${request.user?.lastName || ''}`.trim() || 'Unknown User',
        email: request.user?.email || '',
        phone: request.user?.phone || '',
        storeName: request.company?.name || 'Unknown Business',
        storeDescription: request.company?.description || '',
        businessType: request.company?.type || 'Individual',
        categories: request.company?.categories?.map(c => c.name) || [],
        website: request.company?.website || '',
        socialMedia: request.company?.socialMedia || {},
        additionalInfo: request.additionalInformation || '',
        status: this.mapStatusToFrontend(request.status),
        rejectionReason: request.rejectionReason || null,
        createdAt: new Date(request.createdAt),
        updatedAt: request.updatedAt ? new Date(request.updatedAt) : null,
        approvedAt: request.approvedAt ? new Date(request.approvedAt) : null,
        rejectedAt: request.rejectedAt ? new Date(request.rejectedAt) : null
      };
    } catch (error) {
      console.error(`Error fetching seller request ${id}:`, error);
      showToast(`Failed to load seller request details: ${error.message}`, 'error');

      // Return null instead of mock data
      return null;
    }
  },

  async approveSellerRequest(id) {
    try {
      console.log(`Approving seller request with ID: ${id}`);
      const response = await apiService.put(`/api/admin/seller-requests/approve/${id}`);
      console.log('Approve response:', response.data);

      if (response.data.success) {
        showToast('Seller request approved successfully', 'success');
        return {
          success: true,
          request: {
            ...response.data.request,
            status: this.mapStatusToFrontend(response.data.request.status)
          }
        };
      } else {
        throw new Error(response.data.message || 'Failed to approve seller request');
      }
    } catch (error) {
      console.error(`Error approving seller request ${id}:`, error);
      const errorMessage = error.response?.data?.message || error.message || 'Failed to approve seller request';
      showToast(`Error: ${errorMessage}`, 'error');

      return {
        success: false,
        message: errorMessage
      };
    }
  },

  async rejectSellerRequest(id) {
    try {
      console.log(`Rejecting seller request with ID: ${id}`);
      const response = await apiService.put(`/api/admin/seller-requests/reject/${id}`);
      console.log('Reject response:', response.data);

      if (response.data.success) {
        showToast('Seller request rejected successfully', 'success');
        return {
          success: true,
          request: {
            ...response.data.request,
            status: this.mapStatusToFrontend(response.data.request.status)
          }
        };
      } else {
        throw new Error(response.data.message || 'Failed to reject seller request');
      }
    } catch (error) {
      console.error(`Error rejecting seller request ${id}:`, error);
      const errorMessage = error.response?.data?.message || error.message || 'Failed to reject seller request';
      showToast(`Error: ${errorMessage}`, 'error');

      return {
        success: false,
        message: errorMessage
      };
    }
  },

  async getSellerRequestStats() {
    try {
      // This endpoint might not exist yet, so we'll return mock data for now
      // In a real implementation, we would call the API and return the response
      console.log('Fetching seller request stats');

      // Count the different statuses from the seller requests
      const allRequests = await this.getSellerRequests({ limit: 100 });
      const requests = allRequests.requests || [];

      const stats = {
        total: requests.length,
        pending: requests.filter(r => r.status === 'pending').length,
        approved: requests.filter(r => r.status === 'approved').length,
        rejected: requests.filter(r => r.status === 'rejected').length
      };

      console.log('Calculated seller request stats:', stats);

      return stats;
    } catch (error) {
      console.error('Error fetching seller request stats:', error);
      showToast('Failed to load seller request statistics', 'error');

      // Return empty stats
      return {
        total: 0,
        pending: 0,
        approved: 0,
        rejected: 0
      };
    }
  },

  // Helper method to map backend status to frontend status
  mapStatusToFrontend(status) {
    if (!status) return 'pending';

    // Convert numeric enum to string if needed
    const statusStr = typeof status === 'number'
      ? ['pending', 'approved', 'rejected'][status] || 'pending'
      : status.toString().toLowerCase();

    // Map backend status strings to frontend status strings
    switch (statusStr) {
      case '0':
      case 'pending':
        return 'pending';
      case '1':
      case 'approved':
        return 'approved';
      case '2':
      case 'rejected':
        return 'rejected';
      default:
        console.warn(`Unknown status value: ${status}, defaulting to 'pending'`);
        return 'pending';
    }
  }
};
