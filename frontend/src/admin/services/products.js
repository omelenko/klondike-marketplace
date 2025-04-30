import api from '../api';

export const productsService = {
  async getProducts(params = {}) {
    const response = await api.get('/api/admin/products', { params });
    return response.data;
  },

  async getProductById(id) {
    const response = await api.get(`/api/admin/products/${id}`);
    return response.data;
  },

  async createProduct(productData) {
    const response = await api.post('/api/admin/products', productData);
    return response.data;
  },

  async updateProduct(id, productData) {
    const response = await api.put(`/api/admin/products/${id}`, productData);
    return response.data;
  },

  async deleteProduct(id) {
    const response = await api.delete(`/api/admin/products/${id}`);
    return response.data;
  },

  async uploadProductImage(productId, imageFile) {
    const formData = new FormData();
    formData.append('image', imageFile);
    
    const response = await api.post(`/api/admin/products/${productId}/images`, formData, {
      headers: {
        'Content-Type': 'multipart/form-data'
      }
    });
    
    return response.data;
  },

  async deleteProductImage(productId, imageId) {
    const response = await api.delete(`/api/admin/products/${productId}/images/${imageId}`);
    return response.data;
  }
};
