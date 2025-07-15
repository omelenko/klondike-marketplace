import api from './api.service';

class ShippingService {
  /**
   * Отримує всі доступні методи доставки
   * @returns {Promise} - Список методів доставки
   */
  async getShippingMethods() {
    try {
      const response = await api.get('/shipping-methods');
      return response.data;
    } catch (error) {
      console.error('Error fetching shipping methods:', error);
      throw error;
    }
  }

  /**
   * Отримує конкретний метод доставки за ID
   * @param {string} id - ID методу доставки
   * @returns {Promise} - Метод доставки
   */
  async getShippingMethodById(id) {
    try {
      const response = await api.get(`/shipping-methods/${id}`);
      return response.data;
    } catch (error) {
      console.error('Error fetching shipping method:', error);
      throw error;
    }
  }

  /**
   * Розраховує вартість доставки
   * @param {string} methodId - ID методу доставки
   * @param {number} cartTotal - Загальна вартість корзини
   * @returns {Object} - Розрахунок вартості доставки
   */
  calculateShippingCost(method, cartTotal) {
    if (!method) {
      return {
        cost: 0,
        isFree: false,
        method: null
      };
    }

    const cost = parseFloat(method.priceAmount) || 0;
    
    // Самовивіз завжди безкоштовний або дуже дешевий
    const isFree = method.name === 0 || cost === 0; // 0 = SelfPickup

    return {
      cost: isFree ? 0 : cost,
      isFree,
      method,
      estimatedDays: method.estimatedDays,
      name: this.getShippingMethodName(method.name)
    };
  }

  /**
   * Отримує назву методу доставки
   * @param {number} nameEnum - Enum значення назви
   * @returns {string} - Локалізована назва
   */
  getShippingMethodName(nameEnum) {
    const names = {
      0: 'Нова Пошта',
      1: 'Укрпошта', 
      2: 'Кур\'єр',
      3: 'Самовивіз'
    };
    return names[nameEnum] || 'Невідомий метод';
  }

  /**
   * Отримує іконку для методу доставки
   * @param {number} nameEnum - Enum значення назви
   * @returns {string} - CSS клас іконки
   */
  getShippingMethodIcon(nameEnum) {
    const icons = {
      0: 'fas fa-truck', // Нова Пошта
      1: 'fas fa-envelope', // Укрпошта
      2: 'fas fa-motorcycle', // Кур'єр
      3: 'fas fa-store' // Самовивіз
    };
    return icons[nameEnum] || 'fas fa-shipping-fast';
  }

  /**
   * Форматує час доставки
   * @param {number} estimatedDays - Кількість днів
   * @returns {string} - Форматований текст
   */
  formatDeliveryTime(estimatedDays) {
    if (estimatedDays === 0) {
      return 'Сьогодні';
    } else if (estimatedDays === 1) {
      return '1 день';
    } else if (estimatedDays <= 4) {
      return `${estimatedDays} дні`;
    } else {
      return `${estimatedDays} днів`;
    }
  }
}

export default new ShippingService();
