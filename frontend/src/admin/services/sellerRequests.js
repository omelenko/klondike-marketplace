import apiService from '@/services/api';

export const sellerRequestsService = {
  async getSellerRequests(params = {}) {
    try {
      const response = await apiService.get('/api/admin/seller-requests', { params });
      return response.data;
    } catch (error) {
      console.error('Error fetching seller requests:', error);
      // Return mock data if API fails
      return {
        requests: [
          {
            id: 'SR-123',
            userId: '1',
            userName: 'David Brown',
            email: 'david.brown@example.com',
            storeName: 'Tech Gadgets',
            description: 'Selling the latest tech gadgets and accessories',
            status: 'Pending',
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 2)
          },
          {
            id: 'SR-122',
            userId: '2',
            userName: 'Sarah Miller',
            email: 'sarah.miller@example.com',
            storeName: 'Fashion Hub',
            description: 'Trendy fashion items for all ages',
            status: 'Pending',
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 5)
          },
          {
            id: 'SR-121',
            userId: '3',
            userName: 'James Wilson',
            email: 'james.wilson@example.com',
            storeName: 'Home Decor',
            description: 'Beautiful home decoration items',
            status: 'Approved',
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 12),
            approvedAt: new Date(Date.now() - 1000 * 60 * 60 * 6),
            approvedBy: 'Admin'
          },
          {
            id: 'SR-120',
            userId: '4',
            userName: 'Emily Davis',
            email: 'emily.davis@example.com',
            storeName: 'Handmade Crafts',
            description: 'Unique handmade crafts and gifts',
            status: 'Rejected',
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24),
            rejectedAt: new Date(Date.now() - 1000 * 60 * 60 * 18),
            rejectedBy: 'Admin',
            rejectionReason: 'Insufficient information provided'
          },
          {
            id: 'SR-119',
            userId: '5',
            userName: 'Michael Wilson',
            email: 'michael.wilson@example.com',
            storeName: 'Sports Gear',
            description: 'Quality sports equipment and apparel',
            status: 'Approved',
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 36),
            approvedAt: new Date(Date.now() - 1000 * 60 * 60 * 24),
            approvedBy: 'Admin'
          }
        ],
        pagination: {
          total: 5,
          page: 1,
          limit: 10,
          totalPages: 1
        }
      };
    }
  },

  async getSellerRequestById(id) {
    try {
      const response = await apiService.get(`/api/admin/seller-requests/${id}`);
      return response.data;
    } catch (error) {
      console.error(`Error fetching seller request ${id}:`, error);
      // Return mock data if API fails
      return {
        id,
        userId: '1',
        userName: 'David Brown',
        email: 'david.brown@example.com',
        storeName: 'Tech Gadgets',
        description: 'Selling the latest tech gadgets and accessories',
        phoneNumber: '555-123-4567',
        address: '123 Main St, New York, NY 10001',
        website: 'https://techgadgets.example.com',
        socialMedia: {
          facebook: 'https://facebook.com/techgadgets',
          instagram: 'https://instagram.com/techgadgets',
          twitter: 'https://twitter.com/techgadgets'
        },
        businessType: 'Individual',
        categories: ['Electronics', 'Accessories'],
        documents: [
          {
            id: '1',
            name: 'Business Registration',
            url: 'https://example.com/documents/business-registration.pdf'
          },
          {
            id: '2',
            name: 'ID Proof',
            url: 'https://example.com/documents/id-proof.pdf'
          }
        ],
        status: 'Pending',
        createdAt: new Date(Date.now() - 1000 * 60 * 60 * 2)
      };
    }
  },

  async approveSellerRequest(id, notes = '') {
    try {
      const response = await apiService.post(`/api/admin/seller-requests/${id}/approve`, { notes });
      return response.data;
    } catch (error) {
      console.error(`Error approving seller request ${id}:`, error);
      // Return mock success response
      return {
        success: true,
        request: {
          id,
          status: 'Approved',
          approvedAt: new Date(),
          approvedBy: 'Admin',
          notes
        }
      };
    }
  },

  async rejectSellerRequest(id, reason, notes = '') {
    try {
      const response = await apiService.post(`/api/admin/seller-requests/${id}/reject`, { reason, notes });
      return response.data;
    } catch (error) {
      console.error(`Error rejecting seller request ${id}:`, error);
      // Return mock success response
      return {
        success: true,
        request: {
          id,
          status: 'Rejected',
          rejectedAt: new Date(),
          rejectedBy: 'Admin',
          rejectionReason: reason,
          notes
        }
      };
    }
  },

  async addSellerRequestNote(id, note) {
    try {
      const response = await apiService.post(`/api/admin/seller-requests/${id}/notes`, { note });
      return response.data;
    } catch (error) {
      console.error(`Error adding note to seller request ${id}:`, error);
      // Return mock success response
      return {
        success: true,
        note: {
          id: Math.floor(Math.random() * 1000).toString(),
          content: note,
          createdAt: new Date(),
          createdBy: 'Admin'
        }
      };
    }
  },

  async getSellerRequestNotes(id) {
    try {
      const response = await apiService.get(`/api/admin/seller-requests/${id}/notes`);
      return response.data;
    } catch (error) {
      console.error(`Error fetching notes for seller request ${id}:`, error);
      // Return mock data
      return [
        {
          id: '1',
          content: 'Application received and under review',
          createdAt: new Date(Date.now() - 1000 * 60 * 60 * 2),
          createdBy: 'System'
        },
        {
          id: '2',
          content: 'Documents verified',
          createdAt: new Date(Date.now() - 1000 * 60 * 60),
          createdBy: 'Admin'
        },
        {
          id: '3',
          content: 'Waiting for final approval',
          createdAt: new Date(Date.now() - 1000 * 60 * 30),
          createdBy: 'Admin'
        }
      ];
    }
  },

  async getSellerRequestStats() {
    try {
      const response = await apiService.get('/api/admin/seller-requests/stats');
      return response.data;
    } catch (error) {
      console.error('Error fetching seller request stats:', error);
      // Return mock data
      return {
        total: 124,
        pending: 45,
        approved: 68,
        rejected: 11,
        byPeriod: [
          { date: '2023-01-01', count: 5 },
          { date: '2023-01-02', count: 8 },
          { date: '2023-01-03', count: 3 },
          { date: '2023-01-04', count: 10 },
          { date: '2023-01-05', count: 7 }
        ]
      };
    }
  }
};
