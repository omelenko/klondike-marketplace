import api from './api';

/**
 * Service for working with public settings
 */
class PublicSettingsService {
  /**
   * Get all public settings grouped by category
   * @returns {Promise<Object>} Public settings grouped by category
   */
  async getAllPublicSettings() {
    try {
      const response = await api.get('/api/settings/public');
      return response.data;
    } catch (error) {
      console.error('Error fetching public settings:', error);
      // Return default settings if API fails
      return {
        success: true,
        data: {
          general: {},
          payment: {},
          api: {}
        }
      };
    }
  }

  /**
   * Get public settings for a specific category
   * @param {string} category - Category name (general, payment, api, email)
   * @returns {Promise<Object>} Public settings for the category
   */
  async getPublicSettingsByCategory(category) {
    try {
      const response = await api.get(`/api/settings/public/${category}`);
      return response.data;
    } catch (error) {
      console.error(`Error fetching public settings for category ${category}:`, error);
      // Return default settings based on category
      return this.getDefaultSettingsForCategory(category);
    }
  }

  /**
   * Get general public settings (site name, description, etc.)
   * @returns {Promise<Object>} General public settings
   */
  async getGeneralSettings() {
    return this.getPublicSettingsByCategory('general');
  }

  /**
   * Get payment public settings (currency, limits, etc.)
   * @returns {Promise<Object>} Payment public settings
   */
  async getPaymentSettings() {
    return this.getPublicSettingsByCategory('payment');
  }

  /**
   * Get API public settings (version, documentation, etc.)
   * @returns {Promise<Object>} API public settings
   */
  async getApiSettings() {
    return this.getPublicSettingsByCategory('api');
  }

  /**
   * Get default settings for a category when API fails
   * @param {string} category - Category name
   * @returns {Object} Default settings
   */
  getDefaultSettingsForCategory(category) {
    const defaults = {
      general: {
        success: true,
        data: {
          site_name: 'Klondike Marketplace',
          site_description: 'Your trusted online marketplace for buying and selling products',
          contact_email: 'contact@klondike.com',
          date_format: 'DD/MM/YYYY',
          enable_registration: 'true',
          enable_seller_registration: 'true',
          products_per_page: '20'
        }
      },
      payment: {
        success: true,
        data: {
          default_currency: 'UAH',
          min_order_amount: '10.0',
          max_order_amount: '50000.0'
        }
      },
      api: {
        success: true,
        data: {
          api_version: 'v1',
          enabled: 'true',
          api_documentation_enabled: 'true'
        }
      },
      email: {
        success: true,
        data: {}
      }
    };

    return defaults[category] || { success: true, data: {} };
  }

  /**
   * Check if user registration is enabled
   * @returns {Promise<boolean>} True if registration is enabled
   */
  async isRegistrationEnabled() {
    try {
      const settings = await this.getGeneralSettings();
      return settings.data?.enable_registration === 'true';
    } catch (error) {
      console.error('Error checking registration status:', error);
      return true; // Default to enabled
    }
  }

  /**
   * Check if seller registration is enabled
   * @returns {Promise<boolean>} True if seller registration is enabled
   */
  async isSellerRegistrationEnabled() {
    try {
      const settings = await this.getGeneralSettings();
      return settings.data?.enable_seller_registration === 'true';
    } catch (error) {
      console.error('Error checking seller registration status:', error);
      return true; // Default to enabled
    }
  }

  /**
   * Get site information (name, description, contact)
   * @returns {Promise<Object>} Site information
   */
  async getSiteInfo() {
    try {
      const settings = await this.getGeneralSettings();
      return {
        name: settings.data?.site_name || 'Klondike Marketplace',
        description: settings.data?.site_description || 'Your trusted online marketplace',
        contactEmail: settings.data?.contact_email || 'contact@klondike.com',
        dateFormat: settings.data?.date_format || 'DD/MM/YYYY',
        productsPerPage: parseInt(settings.data?.products_per_page || '20')
      };
    } catch (error) {
      console.error('Error getting site info:', error);
      return {
        name: 'Klondike Marketplace',
        description: 'Your trusted online marketplace',
        contactEmail: 'contact@klondike.com',
        dateFormat: 'DD/MM/YYYY',
        productsPerPage: 20
      };
    }
  }

  /**
   * Get payment configuration
   * @returns {Promise<Object>} Payment configuration
   */
  async getPaymentConfig() {
    try {
      const settings = await this.getPaymentSettings();
      return {
        currency: settings.data?.default_currency || 'UAH',
        minOrderAmount: parseFloat(settings.data?.min_order_amount || '10.0'),
        maxOrderAmount: parseFloat(settings.data?.max_order_amount || '50000.0')
      };
    } catch (error) {
      console.error('Error getting payment config:', error);
      return {
        currency: 'UAH',
        minOrderAmount: 10.0,
        maxOrderAmount: 50000.0
      };
    }
  }
}

export default new PublicSettingsService();
