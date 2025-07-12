<template>
  <ul class="tree-children">
    <li v-for="category in categories" :key="category.id" class="tree-item">
      <div class="tree-node">
        <div class="node-content">
          <span class="icon node-toggle" @click="toggleNode(category.id)">
            <i 
              v-if="category.children && category.children.length > 0" 
              class="fas" 
              :class="expandedNodes.includes(category.id) ? 'fa-chevron-down' : 'fa-chevron-right'">
            </i>
            <i v-else class="fas fa-circle fa-xs"></i>
          </span>
          <figure class="image is-24x24 mr-2">
            <img
              :src="getCategoryImageUrl(category)"
              :alt="category.name"
              @error="handleImageError($event, category)"
              loading="lazy">
          </figure>
          <span class="node-name">{{ category.name }}</span>
          <span class="node-count">({{ category.productCount || 0 }})</span>
        </div>
        <div class="node-actions">
          <div class="buttons are-small">
            <router-link 
              :to="`/admin/categories/${category.id}`" 
              class="button is-info is-small" 
              title="View">
              <span class="icon is-small">
                <i class="fas fa-eye"></i>
              </span>
            </router-link>
            <router-link 
              :to="`/admin/categories/${category.id}/edit`" 
              class="button is-primary is-small" 
              title="Edit">
              <span class="icon is-small">
                <i class="fas fa-edit"></i>
              </span>
            </router-link>
            <button 
              class="button is-danger is-small" 
              @click="deleteCategory(category)"
              title="Delete">
              <span class="icon is-small">
                <i class="fas fa-trash"></i>
              </span>
            </button>
          </div>
        </div>
      </div>
      <div v-if="expandedNodes.includes(category.id) && category.children && category.children.length > 0">
        <category-tree-node 
          :categories="category.children" 
          :expanded-nodes="expandedNodes"
          @toggle-node="toggleNode"
          @delete-category="deleteCategory" />
      </div>
    </li>
  </ul>
</template>

<script setup>
const props = defineProps({
  categories: {
    type: Array,
    required: true
  },
  expandedNodes: {
    type: Array,
    default: () => []
  }
});

const emit = defineEmits(['toggle-node', 'delete-category']);

// Image loading state
const placeholderImage = '/placeholder-category.svg';
const imageCache = new Map();
const loadingImages = new Set();

// Toggle node expansion
const toggleNode = (categoryId) => {
  emit('toggle-node', categoryId);
};

// Delete category
const deleteCategory = (category) => {
  emit('delete-category', category);
};

// Category image methods
const getCategoryImageUrl = (category) => {
  if (!category.id) {
    return placeholderImage;
  }

  // Якщо є пряме посилання на зображення, використовуємо його
  if (category.image) {
    return category.image;
  }

  // Перевіряємо кеш
  const cacheKey = `category_${category.id}`;
  if (imageCache.has(cacheKey)) {
    return imageCache.get(cacheKey);
  }

  // Завантажуємо асинхронно
  loadCategoryImage(category.id);

  return placeholderImage;
};

const loadCategoryImage = async (categoryId) => {
  if (!categoryId) return;

  const cacheKey = `category_${categoryId}`;

  if (loadingImages.has(cacheKey) || imageCache.has(cacheKey)) {
    return;
  }

  loadingImages.add(cacheKey);

  try {
    const apiUrl = import.meta.env.VUE_APP_API_URL || 'http://localhost:5296';
    const response = await fetch(`${apiUrl}/api/universal/images/category/${categoryId}/url?imageType=main`);

    if (response.ok) {
      const data = await response.json();

      let imageUrl = null;
      if (data.success && data.data) {
        imageUrl = data.data;
      } else if (data.data) {
        imageUrl = data.data;
      } else if (typeof data === 'string') {
        imageUrl = data;
      }

      if (imageUrl) {
        imageCache.set(cacheKey, imageUrl);
      } else {
        imageCache.set(cacheKey, placeholderImage);
      }
    } else {
      imageCache.set(cacheKey, placeholderImage);
    }
  } catch (error) {
    console.error('CategoryTreeNode - Error loading category image:', categoryId, error);
    imageCache.set(cacheKey, placeholderImage);
  } finally {
    loadingImages.delete(cacheKey);
  }
};

// Handle image error
const handleImageError = (event, category) => {
  console.log('CategoryTreeNode - Image loading error for category:', category.id, event.target.src);

  if (event.target.src !== placeholderImage) {
    event.target.src = placeholderImage;
  }
};
</script>

<style scoped>
.tree-children {
  list-style: none;
  padding-left: 2rem;
  margin-top: 0.5rem;
}

.tree-item {
  margin-bottom: 0.5rem;
}

.tree-node {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0.5rem;
  border-radius: 4px;
  transition: background-color 0.2s;
}

.tree-node:hover {
  background-color: #f5f5f5;
}

.node-content {
  display: flex;
  align-items: center;
}

.node-toggle {
  cursor: pointer;
  width: 20px;
  display: flex;
  justify-content: center;
}

.node-name {
  font-weight: 500;
  margin-right: 0.5rem;
}

.node-count {
  color: #7a7a7a;
  font-size: 0.9rem;
}

.node-actions {
  opacity: 0;
  transition: opacity 0.2s;
}

.tree-node:hover .node-actions {
  opacity: 1;
}

.mr-2 {
  margin-right: 0.5rem;
}

.button.is-primary {
  background-color: #ff7700;
}

.button.is-primary:hover {
  background-color: #e66a00;
}
</style>
