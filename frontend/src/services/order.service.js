import apiClient from './api.service';

class OrderService {
  // Get all orders with optional filtering and pagination
  async getAll(params = {}) {
    return apiClient.get('/orders', { params });
  }

  // Get order by ID
  async getById(id) {
    return apiClient.get(`/orders/${id}`);
  }

  // Create new order
  async create(orderData) {
    return apiClient.post('/orders', orderData);
  }

  // Update existing order
  async update(id, orderData) {
    return apiClient.put(`/orders/${id}`, orderData);
  }

  // Delete order
  async delete(id) {
    return apiClient.delete(`/orders/${id}`);
  }

  // Update order status
  async updateStatus(id, status) {
    return apiClient.patch(`/orders/${id}/status`, { status });
  }

  // Get order statistics
  async getStats() {
    return apiClient.get('/orders/stats');
  }

  // User checkout methods
  async checkout(orderData) {
    return apiClient.post('/users/me/cart/checkout', orderData);
  }

  // Apply coupon to order
  async applyCoupon(orderId, couponCode) {
    return apiClient.post('/users/me/coupons/apply', {
      orderId,
      couponCode
    });
  }

  // Get payment by order ID
  async getPaymentByOrderId(orderId) {
    return apiClient.get(`/users/me/payments/order/${orderId}`);
  }

  // Initiate payment
  async initiatePayment(userId, orderId, paymentMethod) {
    // Mapping frontend payment method to backend PaymentMethod enum
    const paymentMethodMapping = {
      'card': 0,           // PaymentMethod.Card
      'paypal': 1,         // PaymentMethod.PayPal
      'bank': 2,           // PaymentMethod.BankTransfer
      'cash': 2,           // PaymentMethod.BankTransfer for cash
      'on-delivery': 2,    // PaymentMethod.BankTransfer for cash on delivery
      'prepaid': 0         // PaymentMethod.Card for prepaid
    };

    const backendPaymentMethod = paymentMethodMapping[paymentMethod] !== undefined
      ? paymentMethodMapping[paymentMethod]
      : 0; // Default to Card

    console.log('Payment method mapping:', {
      frontend: paymentMethod,
      backend: backendPaymentMethod
    });

    return apiClient.post('/users/me/payments', {
      userId,
      orderId,
      paymentMethod: backendPaymentMethod,
      amountCurrency: 'UAH', // Default currency
      amountAmount: 0 // Will be calculated on backend
    });
  }

  // Get user orders
  async getUserOrders(userId, params = {}) {
    return apiClient.get(`/api/users/me/orders`, { params: { userId, ...params } });
  }

  // Admin methods
  async getAllAdmin(params = {}) {
    return apiClient.get('/admin/orders', { params });
  }

  async getByIdAdmin(id) {
    return apiClient.get(`/admin/orders/${id}`);
  }

  async getOrderItems(id, params = {}) {
    return apiClient.get(`/admin/orders/${id}/items`, { params });
  }

  async updateOrderStatus(id, status) {
    return apiClient.patch(`/admin/orders/${id}/status`, { status });
  }

  async updatePaymentStatus(id, paymentStatus) {
    return apiClient.patch(`/admin/orders/${id}/payment-status`, { paymentStatus });
  }

  async addOrderNote(id, note) {
    return apiClient.post(`/admin/orders/${id}/notes`, { note });
  }

  async getOrderNotes(id) {
    return apiClient.get(`/admin/orders/${id}/notes`);
  }

  async deleteAdmin(id) {
    return apiClient.delete(`/admin/orders/${id}`);
  }
}

export default new OrderService();
