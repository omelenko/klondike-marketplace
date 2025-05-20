import apiService from '@/services/api';

// Cache for API responses
const cache = {
  categories: null,
  categoryTree: null,
  categoryDetails: {},
  lastFetched: {
    categories: null,
    categoryTree: null
  },
  cacheTimeout: 5 * 60 * 1000 // 5 minutes in milliseconds
};

// Check if cache is valid
const isCacheValid = (key) => {
  if (!cache.lastFetched[key]) return false;
  const now = new Date().getTime();
  return (now - cache.lastFetched[key]) < cache.cacheTimeout;
};

export const categoriesService = {
  async getCategories(params = {}) {
    // If no specific filters and cache is valid, use cached data
    const hasFilters = Object.keys(params).length > 0;
    if (!hasFilters && isCacheValid('categories') && cache.categories) {
      return cache.categories;
    }

    try {
      console.log('Fetching categories with params:', params);

      // Try the regular categories endpoint
      try {
        const response = await apiService.get('/api/categories', { params });
        console.log('Categories response:', response.data);

        // Transform the response to match the expected format
        let transformedData;

        if (response.data && Array.isArray(response.data)) {
          // Handle case where API returns array directly
          transformedData = {
            categories: response.data,
            totalCount: response.data.length
          };
        } else if (response.data && response.data.items) {
          // Handle case where API returns items property
          transformedData = {
            categories: response.data.items,
            totalCount: response.data.totalCount || response.data.items.length
          };
        } else if (response.data && response.data.categories) {
          // Handle case where API already returns categories property
          transformedData = response.data;
        } else {
          // Default empty response
          transformedData = {
            categories: [],
            totalCount: 0
          };
        }

        // Cache the response if no filters were applied
        if (!hasFilters) {
          cache.categories = transformedData;
          cache.lastFetched.categories = new Date().getTime();
        }

        return transformedData;
      } catch (error) {
        console.error('Error fetching categories:', error);

        // If regular endpoint fails with 404, try the admin endpoint
        if (error.response && error.response.status === 404) {
          console.warn('Regular categories endpoint not found, trying admin endpoint');
          const adminResponse = await apiService.get('/api/admin/categories', { params });

          // Cache the response if no filters were applied
          if (!hasFilters) {
            cache.categories = adminResponse.data;
            cache.lastFetched.categories = new Date().getTime();
          }

          return adminResponse.data;
        } else {
          // If it's not a 404, rethrow the original error
          throw error;
        }
      }
    } catch (error) {
      console.error('Error fetching categories:', error);

      // Provide a more user-friendly error message
      const errorMessage = error.response?.status === 404
        ? 'Categories endpoint not found. Please check API configuration.'
        : error.response?.status === 403
          ? 'You do not have permission to access categories.'
          : error.response?.status === 401
            ? 'Authentication required. Please log in again.'
            : error.message || 'Failed to fetch categories';

      const enhancedError = new Error(errorMessage);
      enhancedError.originalError = error;
      throw enhancedError;
    }
  },

  async getCategoryById(id) {
    // Check if we have this category in cache
    if (cache.categoryDetails[id]) {
      return cache.categoryDetails[id];
    }

    try {
      const response = await apiService.get(`/api/admin/categories/${id}`);

      // Cache the response
      cache.categoryDetails[id] = response.data;

      return response.data;
    } catch (error) {
      console.error(`Error fetching category ${id}:`, error);
      throw error;
    }
  },

  async createCategory(categoryData) {
    try {
      const response = await apiService.post('/api/admin/categories', categoryData);

      // Invalidate cache
      cache.categories = null;
      cache.categoryTree = null;
      cache.lastFetched.categories = null;
      cache.lastFetched.categoryTree = null;

      return response.data;
    } catch (error) {
      console.error('Error creating category:', error);
      throw error;
    }
  },

  async updateCategory(id, categoryData) {
    try {
      const response = await apiService.put(`/api/admin/categories/${id}`, categoryData);

      // Invalidate cache
      cache.categories = null;
      cache.categoryTree = null;
      cache.lastFetched.categories = null;
      cache.lastFetched.categoryTree = null;

      // Update category details cache if it exists
      if (cache.categoryDetails[id]) {
        cache.categoryDetails[id] = response.data.category || response.data;
      }

      return response.data;
    } catch (error) {
      console.error(`Error updating category ${id}:`, error);
      throw error;
    }
  },

  async deleteCategory(id) {
    try {
      const response = await apiService.delete(`/api/admin/categories/${id}`);

      // Invalidate cache
      cache.categories = null;
      cache.categoryTree = null;
      cache.lastFetched.categories = null;
      cache.lastFetched.categoryTree = null;

      // Remove from category details cache
      if (cache.categoryDetails[id]) {
        delete cache.categoryDetails[id];
      }

      return response.data;
    } catch (error) {
      console.error(`Error deleting category ${id}:`, error);
      throw error;
    }
  },

  async uploadCategoryImage(id, imageFile) {
    try {
      const formData = new FormData();
      formData.append('image', imageFile);

      const response = await apiService.post(`/api/admin/categories/${id}/image`, formData, {
        headers: {
          'Content-Type': 'multipart/form-data'
        }
      });

      // Invalidate specific category in cache
      if (cache.categoryDetails[id]) {
        delete cache.categoryDetails[id];
      }

      return response.data;
    } catch (error) {
      console.error(`Error uploading image for category ${id}:`, error);
      throw error;
    }
  },

  async getCategoryProducts(id, params = {}) {
    try {
      const response = await apiService.get(`/api/admin/categories/${id}/products`, { params });
      return response.data;
    } catch (error) {
      console.error(`Error fetching products for category ${id}:`, error);
      throw error;
    }
  },

  async getCategoryTree() {
    // If cache is valid, use cached data
    if (isCacheValid('categoryTree') && cache.categoryTree) {
      return cache.categoryTree;
    }

    try {
      // First try the admin endpoint
      try {
        const response = await apiService.get('/api/admin/categories/tree');

        // Cache the response
        cache.categoryTree = response.data;
        cache.lastFetched.categoryTree = new Date().getTime();

        return response.data;
      } catch (adminError) {
        // If admin endpoint fails with 404, build tree from regular categories endpoint
        if (adminError.response && adminError.response.status === 404) {
          console.warn('Admin categories tree endpoint not found, building tree from regular categories');

          // Get all categories and build tree manually
          const categoriesResponse = await this.getCategories();
          const allCategories = categoriesResponse.categories || [];

          // Build tree structure
          const tree = this.buildCategoryTree(allCategories);

          // Cache the tree
          cache.categoryTree = tree;
          cache.lastFetched.categoryTree = new Date().getTime();

          return tree;
        } else {
          // If it's not a 404, rethrow the original error
          throw adminError;
        }
      }
    } catch (error) {
      console.error('Error fetching category tree:', error);

      // Provide a more user-friendly error message
      const errorMessage = error.response?.status === 404
        ? 'Category tree endpoint not found. Please check API configuration.'
        : error.response?.status === 403
          ? 'You do not have permission to access the category tree.'
          : error.response?.status === 401
            ? 'Authentication required. Please log in again.'
            : error.message || 'Failed to fetch category tree';

      const enhancedError = new Error(errorMessage);
      enhancedError.originalError = error;
      throw enhancedError;
    }
  },

  // Helper method to build a category tree from a flat list
  buildCategoryTree(categories) {
    // First, create a map of all categories by ID for quick lookup
    const categoryMap = {};
    categories.forEach(category => {
      categoryMap[category.id] = {
        ...category,
        children: []
      };
    });

    // Build the tree structure
    const rootCategories = [];
    categories.forEach(category => {
      const categoryWithChildren = categoryMap[category.id];

      if (!category.parentId) {
        // This is a root category
        rootCategories.push(categoryWithChildren);
      } else if (categoryMap[category.parentId]) {
        // This is a child category, add it to its parent
        categoryMap[category.parentId].children.push(categoryWithChildren);
      } else {
        // Parent doesn't exist, treat as root
        rootCategories.push(categoryWithChildren);
      }
    });

    return rootCategories;
  },

  async moveCategory(id, newParentId) {
    try {
      const response = await apiService.patch(`/api/admin/categories/${id}/move`, { parentId: newParentId });

      // Invalidate cache
      cache.categories = null;
      cache.categoryTree = null;
      cache.lastFetched.categories = null;
      cache.lastFetched.categoryTree = null;

      // Update category details cache if it exists
      if (cache.categoryDetails[id]) {
        delete cache.categoryDetails[id];
      }

      return response.data;
    } catch (error) {
      console.error(`Error moving category ${id}:`, error);
      throw error;
    }
  },

  // Helper method to clear cache
  clearCache() {
    cache.categories = null;
    cache.categoryTree = null;
    cache.categoryDetails = {};
    cache.lastFetched.categories = null;
    cache.lastFetched.categoryTree = null;
  }
};
