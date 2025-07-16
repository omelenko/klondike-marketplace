import { onMounted, onUnmounted } from 'vue';
import { loggingService, LOG_LEVELS, LOG_CATEGORIES, ACTION_TYPES } from '@/services/logging.service';

export function useLogging() {
  // Основні методи логування
  const log = async (level, category, message, actionType = null, entityId = null, entityType = null, additionalData = null) => {
    await loggingService.log(level, category, message, actionType, entityId, entityType, additionalData);
  };

  const debug = async (category, message, actionType = null, entityId = null, entityType = null, additionalData = null) => {
    await loggingService.debug(category, message, actionType, entityId, entityType, additionalData);
  };

  const info = async (category, message, actionType = null, entityId = null, entityType = null, additionalData = null) => {
    await loggingService.info(category, message, actionType, entityId, entityType, additionalData);
  };

  const warning = async (category, message, actionType = null, entityId = null, entityType = null, additionalData = null) => {
    await loggingService.warning(category, message, actionType, entityId, entityType, additionalData);
  };

  const error = async (category, message, actionType = null, entityId = null, entityType = null, additionalData = null) => {
    await loggingService.error(category, message, actionType, entityId, entityType, additionalData);
  };

  const critical = async (category, message, actionType = null, entityId = null, entityType = null, additionalData = null) => {
    await loggingService.critical(category, message, actionType, entityId, entityType, additionalData);
  };

  // Спеціальні методи
  const logPageView = async (pageName, additionalData = null) => {
    await loggingService.logPageView(pageName, additionalData);
  };

  const logUserAction = async (category, action, entityId = null, entityType = null, additionalData = null) => {
    await loggingService.logUserAction(category, action, entityId, entityType, additionalData);
  };

  const logError = async (category, error, context = null) => {
    await loggingService.logError(category, error, context);
  };

  const logCriticalAction = async (category, action, entityId = null, entityType = null, additionalData = null) => {
    await loggingService.logCriticalAction(category, action, entityId, entityType, additionalData);
  };

  // Методи для Admin Panel
  const logAdminAction = async (action, entityType, entityId = null, additionalData = null) => {
    const category = getAdminCategory(entityType);
    const level = getCriticalityLevel(action);
    
    const message = `Admin ${action} ${entityType}${entityId ? ` (ID: ${entityId})` : ''}`;
    
    if (level === LOG_LEVELS.CRITICAL) {
      await critical(category, message, action, entityId, entityType, additionalData);
    } else if (level === LOG_LEVELS.WARNING) {
      await warning(category, message, action, entityId, entityType, additionalData);
    } else {
      await info(category, message, action, entityId, entityType, additionalData);
    }
  };

  // Методи для Frontend
  const logFrontendAction = async (action, entityType = null, entityId = null, additionalData = null) => {
    const category = getFrontendCategory(action, entityType);
    await info(category, `User ${action}${entityType ? ` ${entityType}` : ''}`, action, entityId, entityType, additionalData);
  };

  // Автоматичне логування помилок
  const logApiError = async (error, endpoint, method = 'GET') => {
    const additionalData = {
      endpoint,
      method,
      status: error.response?.status,
      statusText: error.response?.statusText,
      data: error.response?.data
    };
    
    await logError(LOG_CATEGORIES.API, error, additionalData);
  };

  // Логування продуктивності
  const logPerformance = async (operation, duration, additionalData = null) => {
    const level = duration > 2000 ? LOG_LEVELS.WARNING : LOG_LEVELS.INFO;
    const message = `${operation} took ${duration}ms`;
    
    await log(level, LOG_CATEGORIES.PERFORMANCE, message, 'PERFORMANCE_MEASURE', null, 'Operation', {
      operation,
      duration,
      ...additionalData
    });
  };

  // Логування валідації
  const logValidationError = async (field, error, formData = null) => {
    await warning(LOG_CATEGORIES.VALIDATION, `Validation failed for ${field}: ${error}`, 'VALIDATION_ERROR', null, 'Form', {
      field,
      error,
      formData
    });
  };

  // Утилітарні функції
  const getAdminCategory = (entityType) => {
    const categoryMap = {
      'User': LOG_CATEGORIES.USER_MANAGEMENT,
      'Product': LOG_CATEGORIES.PRODUCT_MANAGEMENT,
      'Order': LOG_CATEGORIES.ORDER_MANAGEMENT,
      'Category': LOG_CATEGORIES.CATEGORY_MANAGEMENT,
      'SellerRequest': LOG_CATEGORIES.SELLER_MANAGEMENT,
      'Security': LOG_CATEGORIES.SECURITY
    };
    
    return categoryMap[entityType] || LOG_CATEGORIES.ADMIN_DASHBOARD;
  };

  const getFrontendCategory = (action, entityType) => {
    if (action.includes('login') || action.includes('logout') || action.includes('auth')) {
      return LOG_CATEGORIES.AUTHENTICATION;
    }
    if (action.includes('cart') || entityType === 'Cart') {
      return LOG_CATEGORIES.SHOPPING_CART;
    }
    if (action.includes('checkout') || action.includes('order')) {
      return LOG_CATEGORIES.CHECKOUT;
    }
    if (action.includes('product') || entityType === 'Product') {
      return LOG_CATEGORIES.PRODUCT_CATALOG;
    }
    if (action.includes('profile') || entityType === 'Profile') {
      return LOG_CATEGORIES.USER_PROFILE;
    }
    if (action.includes('wishlist') || entityType === 'Wishlist') {
      return LOG_CATEGORIES.WISHLIST;
    }
    if (action.includes('review') || entityType === 'Review') {
      return LOG_CATEGORIES.REVIEWS;
    }
    
    return LOG_CATEGORIES.SYSTEM;
  };

  const getCriticalityLevel = (action) => {
    const criticalActions = ['delete', 'remove', 'block', 'ban', 'export_sensitive', 'clear_logs'];
    const warningActions = ['update', 'change_status', 'approve', 'reject', 'change_role', 'change_price'];
    
    if (criticalActions.some(ca => action.toLowerCase().includes(ca))) {
      return LOG_LEVELS.CRITICAL;
    }
    if (warningActions.some(wa => action.toLowerCase().includes(wa))) {
      return LOG_LEVELS.WARNING;
    }
    
    return LOG_LEVELS.INFO;
  };

  // Автоматичне логування перегляду сторінки
  const setupPageLogging = (pageName, additionalData = null) => {
    onMounted(() => {
      logPageView(pageName, additionalData);
    });
  };

  // Обробка помилок з автоматичним логуванням
  const withErrorLogging = (asyncFunction, category = LOG_CATEGORIES.SYSTEM, context = null) => {
    return async (...args) => {
      try {
        return await asyncFunction(...args);
      } catch (error) {
        await logError(category, error, context);
        throw error;
      }
    };
  };

  // Вимірювання продуктивності з логуванням
  const withPerformanceLogging = (asyncFunction, operationName) => {
    return async (...args) => {
      const startTime = performance.now();
      try {
        const result = await asyncFunction(...args);
        const duration = performance.now() - startTime;
        await logPerformance(operationName, duration);
        return result;
      } catch (error) {
        const duration = performance.now() - startTime;
        await logPerformance(`${operationName} (failed)`, duration, { error: error.message });
        throw error;
      }
    };
  };

  return {
    // Основні методи
    log,
    debug,
    info,
    warning,
    error,
    critical,
    
    // Спеціальні методи
    logPageView,
    logUserAction,
    logError,
    logCriticalAction,
    logAdminAction,
    logFrontendAction,
    logApiError,
    logPerformance,
    logValidationError,
    
    // Утилітарні методи
    setupPageLogging,
    withErrorLogging,
    withPerformanceLogging,
    
    // Константи
    LOG_LEVELS,
    LOG_CATEGORIES,
    ACTION_TYPES
  };
}

export default useLogging;
