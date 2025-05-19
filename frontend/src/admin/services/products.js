import api from '@/services/api';

export const productsService = {
  async getProducts(params = {}) {
    try {
      console.log('Original params:', params);

      // Clean up params - remove empty values to avoid sending unnecessary parameters
      const cleanParams = Object.entries(params).reduce((acc, [key, value]) => {
        if (value !== null && value !== undefined && value !== '') {
          acc[key] = value;
        }
        return acc;
      }, {});

      console.log('Cleaned params:', cleanParams);

      // Handle stock filter special cases
      if (cleanParams.stock) {
        switch (cleanParams.stock) {
          case 'in_stock':
            cleanParams.minStock = 1;
            delete cleanParams.stock;
            break;
          case 'low_stock':
            cleanParams.maxStock = 5;
            cleanParams.minStock = 1;
            delete cleanParams.stock;
            break;
          case 'out_of_stock':
            cleanParams.maxStock = 0;
            delete cleanParams.stock;
            break;
        }
      }

      console.log('Sending request to /api/products with params:', cleanParams);

      // Use the products endpoint
      const response = await api.get('/api/products', { params: cleanParams });

      console.log('Response received:', response.data);

      // Ensure we have a consistent response structure
      const data = response.data;

      // Check if the response has the expected structure
      if (!data) {
        console.error('Empty response received from API');
        throw new Error('Empty response received from API');
      }

      // Normalize response structure
      if (!data.products && data.items) {
        data.products = data.items;
      } else if (!data.products && Array.isArray(data)) {
        // Handle case where the API returns an array directly
        data.products = data;
      } else if (!data.products) {
        // If no products array is found, create an empty one
        data.products = [];
      }

      // Ensure products is always an array
      if (!Array.isArray(data.products)) {
        console.warn('API response does not contain products array, using empty array');
        data.products = [];
      }

      // Normalize pagination
      if (!data.pagination && data.meta) {
        data.pagination = data.meta;
      }

      // Ensure pagination is always present
      if (!data.pagination) {
        console.warn('API response does not contain pagination, using default');
        data.pagination = {
          total: data.products.length,
          page: params.page || 1,
          limit: params.limit || 10,
          totalPages: Math.ceil(data.products.length / (params.limit || 10))
        };
      }

      return data;
    } catch (error) {
      console.error('Error fetching products:', error);

      // Provide more detailed error message for debugging
      if (error.response) {
        console.error('Response error data:', error.response.data);
        console.error('Response error status:', error.response.status);
      } else if (error.request) {
        console.error('No response received:', error.request);
      } else {
        console.error('Request setup error:', error.message);
      }

      // Return a standardized empty response instead of mock data
      return {
        products: [],
        pagination: {
          total: 0,
          page: params.page || 1,
          limit: params.limit || 10,
          totalPages: 0
        }
      };
    }
  },

  async getProductById(id) {
    try {
      console.log(`Fetching product with ID: ${id}`);
      const response = await api.get(`/api/products/${id}`);
      console.log('Product data received:', response.data);
      return response.data;
    } catch (error) {
      console.error(`Error fetching product ${id}:`, error);

      // Provide more detailed error message for debugging
      if (error.response) {
        console.error('Response error data:', error.response.data);
        console.error('Response error status:', error.response.status);
      } else if (error.request) {
        console.error('No response received:', error.request);
      } else {
        console.error('Request setup error:', error.message);
      }

      throw error; // Propagate the error to be handled by the component
    }
  },

  async createProduct(productData) {
    try {
      console.log('Creating product with data:', productData);
      const response = await api.post('/api/products', productData);
      console.log('Product created successfully:', response.data);
      return response.data;
    } catch (error) {
      console.error('Error creating product:', error);

      // Provide more detailed error message for debugging
      if (error.response) {
        console.error('Response error data:', error.response.data);
        console.error('Response error status:', error.response.status);
      } else if (error.request) {
        console.error('No response received:', error.request);
      } else {
        console.error('Request setup error:', error.message);
      }

      throw error; // Propagate the error to be handled by the component
    }
  },

  async updateProduct(id, productData) {
    try {
      console.log(`Updating product ${id} with data:`, productData);
      const response = await api.put(`/api/products/${id}`, productData);
      console.log('Product updated successfully:', response.data);
      return response.data;
    } catch (error) {
      console.error(`Error updating product ${id}:`, error);

      // Provide more detailed error message for debugging
      if (error.response) {
        console.error('Response error data:', error.response.data);
        console.error('Response error status:', error.response.status);
      } else if (error.request) {
        console.error('No response received:', error.request);
      } else {
        console.error('Request setup error:', error.message);
      }

      throw error; // Propagate the error to be handled by the component
    }
  },

  async deleteProduct(id) {
    try {
      console.log(`Deleting product with ID: ${id}`);
      const response = await api.delete(`/api/products/${id}`);
      console.log('Product deleted successfully:', response.data);
      return response.data;
    } catch (error) {
      console.error(`Error deleting product ${id}:`, error);

      // Provide more detailed error message for debugging
      if (error.response) {
        console.error('Response error data:', error.response.data);
        console.error('Response error status:', error.response.status);
      } else if (error.request) {
        console.error('No response received:', error.request);
      } else {
        console.error('Request setup error:', error.message);
      }

      throw error; // Propagate the error to be handled by the component
    }
  },

  async uploadProductImage(productId, imageFile) {
    try {
      console.log(`Uploading image for product ${productId}`);
      const formData = new FormData();
      formData.append('image', imageFile);

      const response = await api.post(`/api/productimages`, formData, {
        headers: {
          'Content-Type': 'multipart/form-data'
        },
        params: {
          productId: productId
        }
      });
      console.log('Image uploaded successfully:', response.data);
      return response.data;
    } catch (error) {
      console.error(`Error uploading image for product ${productId}:`, error);

      // Provide more detailed error message for debugging
      if (error.response) {
        console.error('Response error data:', error.response.data);
        console.error('Response error status:', error.response.status);
      } else if (error.request) {
        console.error('No response received:', error.request);
      } else {
        console.error('Request setup error:', error.message);
      }

      throw error; // Propagate the error to be handled by the component
    }
  },

  async deleteProductImage(imageId) {
    try {
      console.log(`Deleting image with ID: ${imageId}`);
      const response = await api.delete(`/api/productimages/${imageId}`);
      console.log('Image deleted successfully:', response.data);
      return response.data;
    } catch (error) {
      console.error(`Error deleting image ${imageId}:`, error);

      // Provide more detailed error message for debugging
      if (error.response) {
        console.error('Response error data:', error.response.data);
        console.error('Response error status:', error.response.status);
      } else if (error.request) {
        console.error('No response received:', error.request);
      } else {
        console.error('Request setup error:', error.message);
      }

      throw error; // Propagate the error to be handled by the component
    }
  },

  async setMainProductImage(productId, imageId) {
    try {
      console.log(`Setting image ${imageId} as main for product ${productId}`);
      const response = await api.patch(`/api/productimages/${imageId}/main`, {
        productId: productId
      });
      console.log('Main image set successfully:', response.data);
      return response.data;
    } catch (error) {
      console.error(`Error setting main image ${imageId} for product ${productId}:`, error);

      // Provide more detailed error message for debugging
      if (error.response) {
        console.error('Response error data:', error.response.data);
        console.error('Response error status:', error.response.status);
      } else if (error.request) {
        console.error('No response received:', error.request);
      } else {
        console.error('Request setup error:', error.message);
      }

      throw error; // Propagate the error to be handled by the component
    }
  },

  async toggleProductStatus(id, status) {
    try {
      console.log(`Updating product ${id} status to: ${status}`);
      const response = await api.patch(`/api/products/${id}/status`, { status });
      console.log('Product status updated successfully:', response.data);
      return response.data;
    } catch (error) {
      console.error(`Error toggling status for product ${id}:`, error);

      // Provide more detailed error message for debugging
      if (error.response) {
        console.error('Response error data:', error.response.data);
        console.error('Response error status:', error.response.status);
      } else if (error.request) {
        console.error('No response received:', error.request);
      } else {
        console.error('Request setup error:', error.message);
      }

      throw error; // Propagate the error to be handled by the component
    }
  },

  async getProductStats() {
    try {
      console.log('Fetching product statistics');
      const response = await api.get('/api/products/stats');
      console.log('Product stats received:', response.data);
      return response.data;
    } catch (error) {
      console.error('Error fetching product stats:', error);

      // Provide more detailed error message for debugging
      if (error.response) {
        console.error('Response error data:', error.response.data);
        console.error('Response error status:', error.response.status);
      } else if (error.request) {
        console.error('No response received:', error.request);
      } else {
        console.error('Request setup error:', error.message);
      }

      // Return basic stats structure for UI to handle
      return {
        total: 0,
        active: 0,
        inactive: 0,
        outOfStock: 0,
        lowStock: 0,
        byCategory: {},
        newProductsThisMonth: 0
      };
    }
  }
};
