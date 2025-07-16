import api from '@/services/api';

export const settingsService = {
  /**
   * Отримати всі налаштування для адмін панелі
   */
  async getAllSettings() {
    try {
      const response = await api.get('/api/settings/admin');
      return response.data;
    } catch (error) {
      console.error('Error fetching all settings:', error);
      throw error;
    }
  },

  /**
   * Отримати налаштування за категорією
   */
  async getSettingsByCategory(category) {
    try {
      const response = await api.get(`/api/settings/admin/${category}`);
      return response.data;
    } catch (error) {
      console.error(`Error fetching ${category} settings:`, error);
      throw error;
    }
  },

  /**
   * Оновити налаштування за категорією
   */
  async updateSettingsByCategory(category, settings) {
    try {
      const response = await api.put(`/api/settings/admin/${category}`, settings);
      return response.data;
    } catch (error) {
      console.error(`Error updating ${category} settings:`, error);
      throw error;
    }
  },

  /**
   * Оновити окреме налаштування
   */
  async updateSingleSetting(category, key, value, description = null, isPublic = false) {
    try {
      const response = await api.put(`/api/settings/admin/${category}/${key}`, {
        value: value.toString(),
        description,
        isPublic
      });
      return response.data;
    } catch (error) {
      console.error(`Error updating setting ${key}:`, error);
      throw error;
    }
  },

  /**
   * Видалити налаштування
   */
  async deleteSetting(category, key) {
    try {
      const response = await api.delete(`/api/settings/admin/${category}/${key}`);
      return response.data;
    } catch (error) {
      console.error(`Error deleting setting ${key}:`, error);
      throw error;
    }
  },

  // Методи для зворотної сумісності
  async getGeneralSettings() {
    return this.getSettingsByCategory('general');
  },

  async updateGeneralSettings(settings) {
    return this.updateSettingsByCategory('general', settings);
  },

  async getPaymentSettings() {
    return this.getSettingsByCategory('payment');
  },

  async updatePaymentSettings(settings) {
    return this.updateSettingsByCategory('payment', settings);
  },

  async getEmailSettings() {
    return this.getSettingsByCategory('email');
  },

  async updateEmailSettings(settings) {
    return this.updateSettingsByCategory('email', settings);
  },

  async getApiSettings() {
    return this.getSettingsByCategory('api');
  },

  async updateApiSettings(settings) {
    return this.updateSettingsByCategory('api', settings);
  },

  /**
   * Валідація налаштувань
   */
  validateSettings(category, settings) {
    const errors = {};

    switch (category) {
      case 'general':
        if (!settings.site_name || settings.site_name.trim().length < 2) {
          errors.site_name = 'Site name must be at least 2 characters long';
        }
        if (!settings.contact_email || !this.isValidEmail(settings.contact_email)) {
          errors.contact_email = 'Valid contact email is required';
        }
        break;

      case 'payment':
        if (!settings.default_currency || settings.default_currency.length !== 3) {
          errors.default_currency = 'Currency must be a 3-letter code (e.g., UAH, USD)';
        }
        if (settings.min_order_amount && parseFloat(settings.min_order_amount) < 0) {
          errors.min_order_amount = 'Minimum order amount cannot be negative';
        }
        if (settings.max_order_amount && parseFloat(settings.max_order_amount) <= 0) {
          errors.max_order_amount = 'Maximum order amount must be positive';
        }
        break;

      case 'email':
        if (settings.smtp_host && !settings.smtp_host.trim()) {
          errors.smtp_host = 'SMTP host is required';
        }
        if (settings.smtp_port && (parseInt(settings.smtp_port) < 1 || parseInt(settings.smtp_port) > 65535)) {
          errors.smtp_port = 'SMTP port must be between 1 and 65535';
        }
        if (settings.from_email && !this.isValidEmail(settings.from_email)) {
          errors.from_email = 'Valid from email is required';
        }
        break;

      case 'api':
        if (settings.rate_limit && parseInt(settings.rate_limit) < 1) {
          errors.rate_limit = 'Rate limit must be at least 1';
        }
        break;
    }

    return {
      isValid: Object.keys(errors).length === 0,
      errors
    };
  },

  /**
   * Перевірка валідності email
   */
  isValidEmail(email) {
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return emailRegex.test(email);
  },

  /**
   * Форматування значення для відображення
   */
  formatValue(value, type) {
    switch (type) {
      case 'Boolean':
        return value === 'true' || value === true;
      case 'Integer':
        return parseInt(value) || 0;
      case 'Decimal':
        return parseFloat(value) || 0.0;
      default:
        return value || '';
    }
  },

  /**
   * Отримання схеми полів для категорії
   */
  getFieldsSchema(category) {
    const schemas = {
      general: [
        { key: 'site_name', label: 'Site Name', type: 'text', required: true },
        { key: 'site_description', label: 'Site Description', type: 'textarea', required: false },
        { key: 'contact_email', label: 'Contact Email', type: 'email', required: true },
        { key: 'enable_registration', label: 'Enable Registration', type: 'boolean', required: false },
        { key: 'enable_seller_registration', label: 'Enable Seller Registration', type: 'boolean', required: false },
        { key: 'products_per_page', label: 'Products Per Page', type: 'number', required: false },
        { key: 'date_format', label: 'Date Format', type: 'select', options: ['DD/MM/YYYY', 'MM/DD/YYYY', 'YYYY-MM-DD'], required: false }
      ],
      payment: [
        { key: 'default_currency', label: 'Default Currency', type: 'select', options: ['UAH', 'USD', 'EUR'], required: true },
        { key: 'min_order_amount', label: 'Minimum Order Amount', type: 'number', step: '0.01', required: false },
        { key: 'max_order_amount', label: 'Maximum Order Amount', type: 'number', step: '0.01', required: false },
        { key: 'commission_rate', label: 'Commission Rate (%)', type: 'number', step: '0.1', required: false }
      ],
      email: [
        { key: 'smtp_host', label: 'SMTP Host', type: 'text', required: false },
        { key: 'smtp_port', label: 'SMTP Port', type: 'number', required: false },
        { key: 'from_email', label: 'From Email', type: 'email', required: false },
        { key: 'from_name', label: 'From Name', type: 'text', required: false },
        { key: 'email_notifications_enabled', label: 'Enable Email Notifications', type: 'boolean', required: false }
      ],
      api: [
        { key: 'api_version', label: 'API Version', type: 'text', required: false },
        { key: 'enabled', label: 'API Enabled', type: 'boolean', required: false },
        { key: 'api_documentation_enabled', label: 'API Documentation Enabled', type: 'boolean', required: false },
        { key: 'rate_limit', label: 'Rate Limit (per minute)', type: 'number', required: false }
      ]
    };

    return schemas[category] || [];
  }
};
