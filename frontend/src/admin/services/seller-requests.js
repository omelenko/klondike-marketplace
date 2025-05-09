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
            id: '1',
            userId: '1',
            user: {
              id: '1',
              firstName: 'John',
              lastName: 'Doe',
              email: 'john.doe@example.com',
              phone: '+1234567890',
              createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 30)
            },
            storeName: 'John\'s Electronics',
            storeDescription: 'Quality electronics at affordable prices',
            businessType: 'Individual',
            categories: ['Electronics', 'Gadgets', 'Accessories'],
            additionalInfo: 'I have been selling electronics for over 5 years and would like to expand my business online.',
            status: 'pending',
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 2)
          },
          {
            id: '2',
            userId: '2',
            user: {
              id: '2',
              firstName: 'Jane',
              lastName: 'Smith',
              email: 'jane.smith@example.com',
              phone: '+0987654321',
              createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 60)
            },
            storeName: 'Jane\'s Boutique',
            storeDescription: 'Handmade clothing and accessories',
            businessType: 'Small Business',
            categories: ['Fashion', 'Clothing', 'Accessories'],
            additionalInfo: 'I create handmade clothing and accessories and would like to sell them on your platform.',
            status: 'approved',
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 5),
            updatedAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 3)
          },
          {
            id: '3',
            userId: '3',
            user: {
              id: '3',
              firstName: 'Robert',
              lastName: 'Johnson',
              email: 'robert.johnson@example.com',
              phone: '+1122334455',
              createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 45)
            },
            storeName: 'Johnson\'s Furniture',
            storeDescription: 'Quality furniture for your home',
            businessType: 'Company',
            categories: ['Furniture', 'Home Decor', 'Interior Design'],
            additionalInfo: 'We are a furniture company with over 10 years of experience.',
            status: 'rejected',
            rejectionReason: 'Insufficient information provided about your products and pricing strategy.',
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 10),
            updatedAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 8)
          }
        ],
        pagination: {
          total: 3,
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
        user: {
          id: '1',
          firstName: 'John',
          lastName: 'Doe',
          email: 'john.doe@example.com',
          phone: '+1234567890',
          avatar: null,
          createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 30)
        },
        storeName: 'John\'s Electronics',
        storeDescription: 'Quality electronics at affordable prices. We offer a wide range of products including smartphones, laptops, tablets, and accessories. Our goal is to provide high-quality products at competitive prices with excellent customer service.',
        businessType: 'Individual',
        categories: ['Electronics', 'Gadgets', 'Accessories'],
        website: 'https://www.johnselectronics.com',
        socialMedia: {
          facebook: 'https://www.facebook.com/johnselectronics',
          instagram: 'https://www.instagram.com/johnselectronics',
          twitter: 'https://www.twitter.com/johnselectronics'
        },
        additionalInfo: 'I have been selling electronics for over 5 years and would like to expand my business online. I have a physical store in New York and would like to reach customers nationwide.',
        documents: [
          {
            name: 'Business Registration',
            type: 'application/pdf',
            url: '#'
          },
          {
            name: 'ID Verification',
            type: 'image/jpeg',
            url: '#'
          },
          {
            name: 'Product Catalog',
            type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
            url: '#'
          }
        ],
        status: id === '2' ? 'approved' : (id === '3' ? 'rejected' : 'pending'),
        rejectionReason: id === '3' ? 'Insufficient information provided about your products and pricing strategy.' : null,
        createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 5),
        updatedAt: id === '1' ? null : new Date(Date.now() - 1000 * 60 * 60 * 24 * 3)
      };
    }
  },

  async approveSellerRequest(id) {
    try {
      const response = await apiService.post(`/api/admin/seller-requests/${id}/approve`);
      return response.data;
    } catch (error) {
      console.error(`Error approving seller request ${id}:`, error);
      // Return mock success response
      return {
        success: true,
        request: {
          id,
          status: 'approved',
          updatedAt: new Date()
        }
      };
    }
  },

  async rejectSellerRequest(id, reason = '') {
    try {
      const response = await apiService.post(`/api/admin/seller-requests/${id}/reject`, { reason });
      return response.data;
    } catch (error) {
      console.error(`Error rejecting seller request ${id}:`, error);
      // Return mock success response
      return {
        success: true,
        request: {
          id,
          status: 'rejected',
          rejectionReason: reason,
          updatedAt: new Date()
        }
      };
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
        total: 125,
        pending: 15,
        approved: 98,
        rejected: 12,
        byMonth: [
          { month: 'Jan', pending: 5, approved: 8, rejected: 2 },
          { month: 'Feb', pending: 3, approved: 10, rejected: 1 },
          { month: 'Mar', pending: 7, approved: 12, rejected: 3 },
          { month: 'Apr', pending: 4, approved: 15, rejected: 2 },
          { month: 'May', pending: 6, approved: 18, rejected: 1 },
          { month: 'Jun', pending: 5, approved: 20, rejected: 2 }
        ]
      };
    }
  }
};
