<template>
  <div class="admin-categories">
    <div class="level">
      <div class="level-left">
        <div class="level-item">
          <h1 class="title">Categories</h1>
        </div>
      </div>
      <div class="level-right">
        <div class="level-item">
          <button class="button is-primary" @click="openAddCategoryModal">
            <span class="icon"><i class="fas fa-plus"></i></span>
            <span>Add Category</span>
          </button>
        </div>
      </div>
    </div>

    <!-- Categories Table -->
    <category-table
      :categories="categories"
      :loading="loading"
      @edit="editCategory"
      @delete="confirmDeleteCategory" />

    <!-- Add/Edit Category Modal -->
    <category-form-modal
      :is-open="isCategoryModalOpen"
      :category="selectedCategory"
      @close="closeCategoryModal"
      @save="saveCategory" />

    <!-- Delete Confirmation Modal -->
    <confirm-dialog
      :is-open="isDeleteModalOpen"
      :title="'Delete Category'"
      :message="'Are you sure you want to delete this category? All products in this category will be affected.'"
      @confirm="deleteCategory"
      @cancel="isDeleteModalOpen = false" />
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import CategoryTable from '@/admin/components/categories/CategoryTable.vue';
import CategoryFormModal from '@/admin/components/categories/CategoryFormModal.vue';
import ConfirmDialog from '@/admin/components/common/ConfirmDialog.vue';
import { categoriesService } from '@/admin/services/categories';

// State
const categories = ref([]);
const loading = ref(false);
const isCategoryModalOpen = ref(false);
const isDeleteModalOpen = ref(false);
const selectedCategory = ref(null);

// Fetch categories
const fetchCategories = async () => {
  loading.value = true;
  try {
    const response = await categoriesService.getCategories();
    categories.value = response;
  } catch (error) {
    console.error('Error fetching categories:', error);
  } finally {
    loading.value = false;
  }
};

// Open add category modal
const openAddCategoryModal = () => {
  selectedCategory.value = null; // Reset selected category for adding new
  isCategoryModalOpen.value = true;
};

// Edit category
const editCategory = (category) => {
  selectedCategory.value = { ...category };
  isCategoryModalOpen.value = true;
};

// Close category modal
const closeCategoryModal = () => {
  isCategoryModalOpen.value = false;
  selectedCategory.value = null;
};

// Save category (create or update)
const saveCategory = async (categoryData) => {
  loading.value = true;
  try {
    if (categoryData.id) {
      await categoriesService.updateCategory(categoryData.id, categoryData);
    } else {
      await categoriesService.createCategory(categoryData);
    }
    closeCategoryModal();
    fetchCategories();
  } catch (error) {
    console.error('Error saving category:', error);
  } finally {
    loading.value = false;
  }
};

// Confirm delete category
const confirmDeleteCategory = (category) => {
  selectedCategory.value = category;
  isDeleteModalOpen.value = true;
};

// Delete category
const deleteCategory = async () => {
  if (!selectedCategory.value) return;

  loading.value = true;
  try {
    await categoriesService.deleteCategory(selectedCategory.value.id);
    isDeleteModalOpen.value = false;
    fetchCategories();
  } catch (error) {
    console.error('Error deleting category:', error);
  } finally {
    loading.value = false;
  }
};

onMounted(() => {
  fetchCategories();
});
</script>

<style scoped>
.admin-categories {
  padding: 1rem;
}
</style>
