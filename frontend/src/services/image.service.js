import apiClient from './api.service';

/**
 * Універсальний сервіс для роботи з зображеннями
 */
class ImageService {
  constructor() {
    this.baseURL = '/api/universal';
  }

  /**
   * Завантаження зображення для сутності
   * @param {string} entityType - Тип сутності (user, product, category, company, seller-request)
   * @param {string} entityId - ID сутності
   * @param {File} file - Файл зображення
   * @param {Function} onProgress - Callback для відстеження прогресу
   * @returns {Promise<Object>} Відповідь сервера
   */
  async uploadImage(entityType, entityId, file, onProgress = null) {
    const formData = new FormData();
    formData.append('file', file);

    const config = {
      headers: {
        'Content-Type': 'multipart/form-data',
      },
      onUploadProgress: (progressEvent) => {
        if (onProgress) {
          const percentCompleted = Math.round(
            (progressEvent.loaded * 100) / progressEvent.total
          );
          onProgress(percentCompleted);
        }
      },
    };

    try {
      // Спеціальний endpoint для seller-request
      if (entityType === 'seller-request') {
        const response = await apiClient.post(
          `/api/users/me/seller-requests/${entityId}/images/logo`,
          formData,
          config
        );
        return response.data;
      }

      // Стандартний endpoint для інших типів
      const response = await apiClient.post(
        `${this.baseURL}/images/${entityType}/${entityId}`,
        formData,
        config
      );
      return response.data;
    } catch (error) {
      throw this.handleError(error);
    }
  }

  /**
   * Завантаження мета-зображення для сутності
   * @param {string} entityType - Тип сутності (product, category, company, seller-request)
   * @param {string} entityId - ID сутності
   * @param {File} file - Файл зображення
   * @param {Function} onProgress - Callback для відстеження прогресу
   * @returns {Promise<Object>} Відповідь сервера
   */
  async uploadMetaImage(entityType, entityId, file, onProgress = null) {
    const formData = new FormData();
    formData.append('file', file);

    const config = {
      headers: {
        'Content-Type': 'multipart/form-data',
      },
      onUploadProgress: (progressEvent) => {
        if (onProgress) {
          const percentCompleted = Math.round(
            (progressEvent.loaded * 100) / progressEvent.total
          );
          onProgress(percentCompleted);
        }
      },
    };

    try {
      // Спеціальний endpoint для seller-request
      if (entityType === 'seller-request') {
        const response = await apiClient.post(
          `/api/users/me/seller-requests/${entityId}/images/meta`,
          formData,
          config
        );
        return response.data;
      }

      // Стандартний endpoint для інших типів
      const response = await apiClient.post(
        `${this.baseURL}/meta-images/${entityType}/${entityId}`,
        formData,
        config
      );
      return response.data;
    } catch (error) {
      throw this.handleError(error);
    }
  }

  /**
   * Отримання всіх зображень для сутності (тільки для продуктів)
   * @param {string} entityType - Тип сутності
   * @param {string} entityId - ID сутності
   * @returns {Promise<Object>} Список зображень
   */
  async getImages(entityType, entityId) {
    try {
      const response = await apiClient.get(
        `${this.baseURL}/images/${entityType}/${entityId}`
      );
      return response.data;
    } catch (error) {
      throw this.handleError(error);
    }
  }

  /**
   * Видалення зображення
   * @param {string} imageId - ID зображення
   * @returns {Promise<Object>} Відповідь сервера
   */
  async deleteImage(imageId) {
    try {
      const response = await apiClient.delete(`${this.baseURL}/images/${imageId}`);
      return response.data;
    } catch (error) {
      throw this.handleError(error);
    }
  }

  /**
   * Видалення мета-зображення
   * @param {string} entityType - Тип сутності
   * @param {string} entityId - ID сутності
   * @returns {Promise<Object>} Відповідь сервера
   */
  async deleteMetaImage(entityType, entityId) {
    try {
      const response = await apiClient.delete(
        `${this.baseURL}/meta-images/${entityType}/${entityId}`
      );
      return response.data;
    } catch (error) {
      throw this.handleError(error);
    }
  }

  /**
   * Встановлення головного зображення (тільки для продуктів)
   * @param {string} entityType - Тип сутності
   * @param {string} entityId - ID сутності
   * @param {string} imageId - ID зображення
   * @returns {Promise<Object>} Відповідь сервера
   */
  async setMainImage(entityType, entityId, imageId) {
    try {
      const response = await apiClient.patch(
        `${this.baseURL}/images/${entityType}/${entityId}/main/${imageId}`
      );
      return response.data;
    } catch (error) {
      throw this.handleError(error);
    }
  }

  /**
   * Валідація файлу зображення
   * @param {File} file - Файл для валідації
   * @param {Object} options - Опції валідації
   * @returns {Object} Результат валідації
   */
  validateImageFile(file, options = {}) {
    const {
      maxSize = 5 * 1024 * 1024, // 5MB
      allowedTypes = ['image/jpeg', 'image/png', 'image/gif', 'image/webp'],
      maxWidth = 2048,
      maxHeight = 2048,
    } = options;

    const errors = [];

    // Перевірка типу файлу
    if (!allowedTypes.includes(file.type)) {
      errors.push(`Дозволені тільки файли типів: ${allowedTypes.join(', ')}`);
    }

    // Перевірка розміру файлу
    if (file.size > maxSize) {
      errors.push(`Розмір файлу не повинен перевищувати ${maxSize / 1024 / 1024}MB`);
    }

    return {
      isValid: errors.length === 0,
      errors,
    };
  }

  /**
   * Отримання URL зображення через UniversalImage контролер
   * @param {string} entityType - Тип сутності (product, category, company, user)
   * @param {string} entityId - ID сутності
   * @param {string} imageType - Тип зображення (main, meta, avatar, collection)
   * @param {string} imageId - ID конкретного зображення (для ProductImage)
   * @returns {string} URL зображення
   */
  getImageUrl(entityType, entityId, imageType = 'main', imageId = null) {
    let url = `${this.baseURL}/images/${entityType}/${entityId}/url?imageType=${imageType}`;
    if (imageId) {
      url += `&imageId=${imageId}`;
    }
    return url;
  }

  /**
   * Отримання URL головного зображення товару
   * @param {string} productId - ID товару
   * @returns {string} URL головного зображення
   */
  getProductMainImageUrl(productId) {
    return this.getImageUrl('product', productId, 'main');
  }

  /**
   * Отримання URL конкретного зображення товару
   * @param {string} productId - ID товару
   * @param {string} imageId - ID зображення
   * @returns {string} URL зображення
   */
  getProductImageUrl(productId, imageId) {
    return this.getImageUrl('product', productId, 'collection', imageId);
  }

  /**
   * Створення превью зображення
   * @param {File} file - Файл зображення
   * @returns {Promise<string>} Data URL превью
   */
  createImagePreview(file) {
    return new Promise((resolve, reject) => {
      const reader = new FileReader();
      reader.onload = (e) => resolve(e.target.result);
      reader.onerror = reject;
      reader.readAsDataURL(file);
    });
  }

  /**
   * Обробка помилок API
   * @param {Error} error - Помилка
   * @returns {Object} Оброблена помилка
   */
  handleError(error) {
    if (error.response) {
      // Помилка від сервера
      return {
        message: error.response.data?.message || 'Помилка сервера',
        status: error.response.status,
        errors: error.response.data?.errors || [],
      };
    } else if (error.request) {
      // Помилка мережі
      return {
        message: 'Помилка мережі. Перевірте підключення до інтернету.',
        status: 0,
        errors: [],
      };
    } else {
      // Інша помилка
      return {
        message: error.message || 'Невідома помилка',
        status: 0,
        errors: [],
      };
    }
  }
}

export default new ImageService();
