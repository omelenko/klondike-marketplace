<template>
  <section class="categories">
    <div class="categories-grid">
      <div v-for="category in categories" :key="category.id" class="category-item">
        <div class="category-image">
          
        </div>
        <p class="category-name" v-if="category.name">{{ category.name }}</p>
      </div>
    </div>
  </section>
</template>

<script>
import { ref, onMounted } from 'vue';
import { getData } from '../services/api.js';

export default {
  setup() 
  {
    const categories = ref([]); 
    
    const fetchCategories = async () => 
    {
      try 
      {
        const response = await getData('/categories');
        categories.value = response; 
      } 
      catch (error) 
      {
        console.error('Failed to fetch categories:', error);
      }
    };

    onMounted(fetchCategories);

    return { categories };
  },
};
</script>