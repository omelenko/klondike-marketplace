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
</script>