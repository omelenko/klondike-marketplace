import api from '@/services/api';
import authService from '@/services/auth.service';

// Константи для рівнів логування
export const LOG_LEVELS = {
  DEBUG: 'DEBUG',
  INFO: 'INFO', 
  WARNING: 'WARNING',
  ERROR: 'ERROR',
  CRITICAL: 'CRITICAL'
};

// Константи для категорій логування
export const LOG_CATEGORIES = {
  // Admin Panel Categories
  ADMIN_DASHBOARD: 'ADMIN_DASHBOARD',
  USER_MANAGEMENT: 'USER_MANAGEMENT',
  PRODUCT_MANAGEMENT: 'PRODUCT_MANAGEMENT',
  ORDER_MANAGEMENT: 'ORDER_MANAGEMENT',
  CATEGORY_MANAGEMENT: 'CATEGORY_MANAGEMENT',
  SELLER_MANAGEMENT: 'SELLER_MANAGEMENT',
  SECURITY: 'SECURITY',
  
  // Public Frontend Categories
  AUTHENTICATION: 'AUTHENTICATION',
  AUTHORIZATION: 'AUTHORIZATION',
  PRODUCT_CATALOG: 'PRODUCT_CATALOG',
  SHOPPING_CART: 'SHOPPING_CART',
  CHECKOUT: 'CHECKOUT',
  USER_PROFILE: 'USER_PROFILE',
  WISHLIST: 'WISHLIST',
  REVIEWS: 'REVIEWS',
  
  // System Categories
  API: 'API',
  DATABASE: 'DATABASE',
  SYSTEM: 'SYSTEM',
  PERFORMANCE: 'PERFORMANCE',
  VALIDATION: 'VALIDATION',
  BUSINESS_LOGIC: 'BUSINESS_LOGIC',
  CONFIGURATION: 'CONFIGURATION',
  DATA_LOSS: 'DATA_LOSS',
  SYSTEM_FAILURE: 'SYSTEM_FAILURE'
};

// Константи для типів дій
export const ACTION_TYPES = {
  // CRUD операції
  CREATE: 'CREATE',
  READ: 'READ',
  UPDATE: 'UPDATE',
  DELETE: 'DELETE',
  
  // Аутентифікація
  LOGIN: 'LOGIN',
  LOGOUT: 'LOGOUT',
  LOGIN_FAILED: 'LOGIN_FAILED',
  PASSWORD_CHANGE: 'PASSWORD_CHANGE',
  PASSWORD_RESET: 'PASSWORD_RESET',
  
  // Користувачі
  USER_BLOCK: 'USER_BLOCK',
  USER_UNBLOCK: 'USER_UNBLOCK',
  ROLE_CHANGE: 'ROLE_CHANGE',
  
  // Продукти
  PRODUCT_STATUS_CHANGE: 'PRODUCT_STATUS_CHANGE',
  PRODUCT_PRICE_CHANGE: 'PRODUCT_PRICE_CHANGE',
  BULK_OPERATION: 'BULK_OPERATION',
  
  // Замовлення
  ORDER_STATUS_CHANGE: 'ORDER_STATUS_CHANGE',
  ORDER_CANCEL: 'ORDER_CANCEL',
  REFUND: 'REFUND',
  
  // Безпека
  SUSPICIOUS_ACTIVITY: 'SUSPICIOUS_ACTIVITY',
  IP_BLOCK: 'IP_BLOCK',
  EXPORT_DATA: 'EXPORT_DATA',
  CLEAR_LOGS: 'CLEAR_LOGS',
  
  // Система
  PAGE_VIEW: 'PAGE_VIEW',
  SEARCH: 'SEARCH',
  FILTER: 'FILTER',
  EXPORT: 'EXPORT',
  IMPORT: 'IMPORT'
};

class LoggingService {
  constructor() {
    this.isEnabled = true;
    this.batchSize = 10;
    this.batchTimeout = 5000; // 5 секунд
    this.logQueue = [];
    this.batchTimer = null;
    this.retryAttempts = 3;
    this.retryDelay = 1000; // 1 секунда
  }

  // Основний метод для логування
  async log(level, category, message, actionType = null, entityId = null, entityType = null, additionalData = null) {
    if (!this.isEnabled) return;

    try {
      const logEntry = this.createLogEntry(level, category, message, actionType, entityId, entityType, additionalData);
      
      // Для критичних логів відправляємо одразу
      if (level === LOG_LEVELS.CRITICAL || level === LOG_LEVELS.ERROR) {
        await this.sendLogImmediately(logEntry);
      } else {
        // Інші логи додаємо в чергу для batch відправки
        this.addToQueue(logEntry);
      }
    } catch (error) {
      console.error('Logging failed:', error);
    }
  }

  // Створення запису логу
  createLogEntry(level, category, message, actionType, entityId, entityType, additionalData) {
    const currentUser = authService.getCurrentUser();
    const httpContext = this.getHttpContext();
    
    return {
      level,
      category,
      message,
      actionType,
      userId: currentUser?.id || null,
      entityId,
      entityType,
      additionalData: additionalData ? JSON.stringify(additionalData) : null,
      ipAddress: httpContext.ipAddress,
      userAgent: httpContext.userAgent,
      url: httpContext.url,
      timestamp: new Date().toISOString()
    };
  }

  // Отримання HTTP контексту
  getHttpContext() {
    return {
      ipAddress: this.getClientIP(),
      userAgent: navigator.userAgent,
      url: window.location.href,
      referrer: document.referrer
    };
  }

  // Отримання IP адреси клієнта (приблизно)
  getClientIP() {
    // В реальному додатку це буде отримуватися з backend
    return 'CLIENT_IP';
  }

  // Методи для різних рівнів логування
  async debug(category, message, actionType = null, entityId = null, entityType = null, additionalData = null) {
    await this.log(LOG_LEVELS.DEBUG, category, message, actionType, entityId, entityType, additionalData);
  }

  async info(category, message, actionType = null, entityId = null, entityType = null, additionalData = null) {
    await this.log(LOG_LEVELS.INFO, category, message, actionType, entityId, entityType, additionalData);
  }

  async warning(category, message, actionType = null, entityId = null, entityType = null, additionalData = null) {
    await this.log(LOG_LEVELS.WARNING, category, message, actionType, entityId, entityType, additionalData);
  }

  async error(category, message, actionType = null, entityId = null, entityType = null, additionalData = null) {
    await this.log(LOG_LEVELS.ERROR, category, message, actionType, entityId, entityType, additionalData);
  }

  async critical(category, message, actionType = null, entityId = null, entityType = null, additionalData = null) {
    await this.log(LOG_LEVELS.CRITICAL, category, message, actionType, entityId, entityType, additionalData);
  }

  // Спеціальні методи для часто використовуваних сценаріїв
  async logPageView(pageName, additionalData = null) {
    await this.info(LOG_CATEGORIES.SYSTEM, `Page viewed: ${pageName}`, ACTION_TYPES.PAGE_VIEW, null, 'Page', additionalData);
  }

  async logUserAction(category, action, entityId = null, entityType = null, additionalData = null) {
    const message = `User performed ${action}${entityType ? ` on ${entityType}` : ''}${entityId ? ` (ID: ${entityId})` : ''}`;
    await this.info(category, message, action, entityId, entityType, additionalData);
  }

  async logError(category, error, context = null) {
    const message = `Error occurred: ${error.message || error}`;
    const additionalData = {
      error: error.toString(),
      stack: error.stack,
      context
    };
    await this.error(category, message, 'ERROR', null, 'Error', additionalData);
  }

  async logCriticalAction(category, action, entityId = null, entityType = null, additionalData = null) {
    const message = `Critical action performed: ${action}${entityType ? ` on ${entityType}` : ''}${entityId ? ` (ID: ${entityId})` : ''}`;
    await this.critical(category, message, action, entityId, entityType, additionalData);
  }

  // Додавання в чергу для batch відправки
  addToQueue(logEntry) {
    this.logQueue.push(logEntry);
    
    if (this.logQueue.length >= this.batchSize) {
      this.sendBatch();
    } else if (!this.batchTimer) {
      this.batchTimer = setTimeout(() => {
        this.sendBatch();
      }, this.batchTimeout);
    }
  }

  // Відправка логу одразу
  async sendLogImmediately(logEntry) {
    try {
      await api.post('/api/admin/logs', {
        level: logEntry.level,
        category: logEntry.category,
        message: logEntry.message,
        actionType: logEntry.actionType,
        userId: logEntry.userId,
        entityId: logEntry.entityId,
        entityType: logEntry.entityType,
        additionalData: logEntry.additionalData,
        ipAddress: logEntry.ipAddress,
        userAgent: logEntry.userAgent
      });
    } catch (error) {
      console.error('Failed to send log immediately:', error);
      // Додаємо в чергу як fallback
      this.addToQueue(logEntry);
    }
  }

  // Відправка batch логів
  async sendBatch() {
    if (this.logQueue.length === 0) return;

    const logsToSend = [...this.logQueue];
    this.logQueue = [];

    if (this.batchTimer) {
      clearTimeout(this.batchTimer);
      this.batchTimer = null;
    }

    try {
      // Відправляємо кожен лог окремо, оскільки у нас немає batch endpoint
      for (const logEntry of logsToSend) {
        await api.post('/api/admin/logs', {
          level: logEntry.level,
          category: logEntry.category,
          message: logEntry.message,
          actionType: logEntry.actionType,
          userId: logEntry.userId,
          entityId: logEntry.entityId,
          entityType: logEntry.entityType,
          additionalData: logEntry.additionalData,
          ipAddress: logEntry.ipAddress,
          userAgent: logEntry.userAgent
        });
      }
    } catch (error) {
      console.error('Failed to send log batch:', error);
      // Повертаємо логи в чергу для повторної спроби
      this.logQueue.unshift(...logsToSend);
    }
  }

  // Форсована відправка всіх логів з черги
  async flush() {
    if (this.logQueue.length > 0) {
      await this.sendBatch();
    }
  }

  // Увімкнення/вимкнення логування
  enable() {
    this.isEnabled = true;
  }

  disable() {
    this.isEnabled = false;
  }

  // Очищення черги
  clearQueue() {
    this.logQueue = [];
    if (this.batchTimer) {
      clearTimeout(this.batchTimer);
      this.batchTimer = null;
    }
  }
}

// Створюємо єдиний екземпляр сервісу
export const loggingService = new LoggingService();

// Автоматична відправка логів при закритті сторінки
window.addEventListener('beforeunload', () => {
  loggingService.flush();
});

export default loggingService;
