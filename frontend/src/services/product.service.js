import apiClient from './api.service';

class ProductService {
  // Get all products with optional filtering and pagination
  async getAll(params = {}) {
    return apiClient.get('/products', { params });
  }

  // Get product by ID
  async getById(id) {
    return apiClient.get(`/products/${id}`);
  }

  // Create new product
  async create(productData) {
    return apiClient.post('/products', productData);
  }

  // Update existing product
  async update(id, productData) {
    return apiClient.put(`/products/${id}`, productData);
  }

  // Delete product
  async delete(id) {
    return apiClient.delete(`/products/${id}`);
  }

  // Upload product image
  async uploadImage(productId, formData) {
    return apiClient.post(`/productimages/${productId}`, formData, {
      headers: {
        'Content-Type': 'multipart/form-data'
      }
    });
  }

  // Delete product image
  async deleteImage(imageId) {
    return apiClient.delete(`/productimages/${imageId}`);
  }

  // Get product statistics
  async getStats() {
    return apiClient.get('/products/stats');
  }
}

export default new ProductService();
