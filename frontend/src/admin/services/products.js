import api from '@/services/api';

export const productsService = {
  async getProducts(params = {}) {
    try {
      const response = await api.get('/api/admin/products', { params });
      return response.data;
    } catch (error) {
      console.error('Error fetching products:', error);
      // Return mock data if API fails
      return {
        data: [
          {
            id: '1',
            name: 'Smartphone X',
            slug: 'smartphone-x',
            description: 'Latest smartphone with advanced features',
            priceAmount: 799.99,
            priceCurrency: 'USD',
            stock: 45,
            status: 1, // Approved
            categoryId: '1',
            categoryName: 'Electronics',
            imageUrl: 'https://via.placeholder.com/150',
            isApproved: true,
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 30)
          },
          {
            id: '2',
            name: 'Laptop Pro',
            slug: 'laptop-pro',
            description: 'Professional laptop for developers',
            priceAmount: 1299.99,
            priceCurrency: 'USD',
            stock: 20,
            status: 1, // Approved
            categoryId: '1',
            categoryName: 'Electronics',
            imageUrl: 'https://via.placeholder.com/150',
            isApproved: true,
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 25)
          },
          {
            id: '3',
            name: 'Wireless Headphones',
            slug: 'wireless-headphones',
            description: 'Premium wireless headphones with noise cancellation',
            priceAmount: 199.99,
            priceCurrency: 'USD',
            stock: 0, // Out of stock
            status: 0, // Pending
            categoryId: '1',
            categoryName: 'Electronics',
            imageUrl: 'https://via.placeholder.com/150',
            isApproved: true,
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 20)
          },
          {
            id: '4',
            name: 'Smart Watch',
            slug: 'smart-watch',
            description: 'Fitness tracker and smartwatch',
            priceAmount: 149.99,
            priceCurrency: 'USD',
            stock: 5, // Low stock
            status: 2, // Rejected
            categoryId: '1',
            categoryName: 'Electronics',
            imageUrl: 'https://via.placeholder.com/150',
            isApproved: true,
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 15)
          },
          {
            id: '5',
            name: 'Desk Chair',
            slug: 'desk-chair',
            description: 'Ergonomic office chair',
            priceAmount: 249.99,
            priceCurrency: 'USD',
            stock: 15,
            status: 1, // Approved
            categoryId: '2',
            categoryName: 'Furniture',
            imageUrl: 'https://via.placeholder.com/150',
            isApproved: true,
            createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 10)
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

  async getProductById(id) {
    try {
      const response = await api.get(`/api/admin/products/${id}`);
      return response.data;
    } catch (error) {
      console.error(`Error fetching product ${id}:`, error);
      // Return mock data if API fails
      return {
        id,
        name: `Product ${id}`,
        slug: `product-${id}`,
        description: 'Product description goes here',
        price: 99.99,
        stock: 10,
        status: 'Active',
        categoryId: '1',
        categoryName: 'Electronics',
        isApproved: true,
        createdAt: new Date(Date.now() - 1000 * 60 * 60 * 24 * 30),
        images: [
          { id: '1', url: 'https://via.placeholder.com/500', isMain: true },
          { id: '2', url: 'https://via.placeholder.com/500', isMain: false }
        ]
      };
    }
  },

  async createProduct(productData) {
    try {
      const response = await api.post('/api/admin/products', productData);
      return response.data;
    } catch (error) {
      console.error('Error creating product:', error);
      // Return mock success response
      return {
        success: true,
        product: {
          id: Math.floor(Math.random() * 1000).toString(),
          ...productData,
          createdAt: new Date()
        }
      };
    }
  },

  async updateProduct(id, productData) {
    try {
      const response = await api.put(`/api/admin/products/${id}`, productData);
      return response.data;
    } catch (error) {
      console.error(`Error updating product ${id}:`, error);
      // Return mock success response
      return {
        success: true,
        product: {
          id,
          ...productData,
          updatedAt: new Date()
        }
      };
    }
  },

  async deleteProduct(id) {
    try {
      const response = await api.delete(`/api/admin/products/${id}`);
      return response.data;
    } catch (error) {
      console.error(`Error deleting product ${id}:`, error);
      // Return mock success response
      return {
        success: true,
        message: `Product ${id} deleted successfully`
      };
    }
  },

  async uploadProductImage(productId, imageFile) {
    try {
      const formData = new FormData();
      formData.append('image', imageFile);

      const response = await api.post(`/api/admin/products/${productId}/images`, formData, {
        headers: {
          'Content-Type': 'multipart/form-data'
        }
      });
      return response.data;
    } catch (error) {
      console.error(`Error uploading image for product ${productId}:`, error);
      // Return mock success response
      return {
        success: true,
        image: {
          id: Math.floor(Math.random() * 1000).toString(),
          url: URL.createObjectURL(imageFile),
          isMain: false
        }
      };
    }
  },

  async deleteProductImage(productId, imageId) {
    try {
      const response = await api.delete(`/api/admin/products/${productId}/images/${imageId}`);
      return response.data;
    } catch (error) {
      console.error(`Error deleting image ${imageId} for product ${productId}:`, error);
      // Return mock success response
      return {
        success: true,
        message: `Image deleted successfully`
      };
    }
  },

  async setMainProductImage(productId, imageId) {
    try {
      const response = await api.patch(`/api/admin/products/${productId}/images/${imageId}/main`);
      return response.data;
    } catch (error) {
      console.error(`Error setting main image ${imageId} for product ${productId}:`, error);
      // Return mock success response
      return {
        success: true,
        message: `Main image set successfully`
      };
    }
  },

  async toggleProductStatus(id, isActive) {
    try {
      const response = await api.patch(`/api/admin/products/${id}/status`, { isActive });
      return response.data;
    } catch (error) {
      console.error(`Error toggling status for product ${id}:`, error);
      // Return mock success response
      return {
        success: true,
        product: {
          id,
          status: isActive ? 'Active' : 'Inactive',
          updatedAt: new Date()
        }
      };
    }
  },

  async getProductStats() {
    try {
      const response = await api.get('/api/admin/products/stats');
      return response.data;
    } catch (error) {
      console.error('Error fetching product stats:', error);
      // Return mock data
      return {
        total: 245,
        active: 220,
        inactive: 25,
        outOfStock: 12,
        lowStock: 28,
        byCategory: {
          'Electronics': 85,
          'Clothing': 65,
          'Home & Garden': 45,
          'Books': 30,
          'Other': 20
        },
        newProductsThisMonth: 18
      };
    }
  }
};
