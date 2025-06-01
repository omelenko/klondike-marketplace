<template>
  <div class="home-page">
    <!-- Hero Banner -->
    <div class="hero-banner">
      <div class="banner-container">
        <img src="@/assets/images/spring-banner.jpg" alt="Spring Banner" class="banner-image" />
        <div class="banner-text">
          <h2>ЗУСТРІЧАЙ ВЕШНЮ ПРАВИЛЬНО</h2>
        </div>
        <button class="banner-nav-btn banner-next">
          <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
            <path d="M9 18l6-6-6-6"></path>
          </svg>
        </button>
      </div>
    </div>
    
    <!-- Categories Section -->
    <section class="categories-section">
      <div class="container">
        <h2 class="section-title">Розділи на сервісі</h2>
          <HomeCategories />
      </div>
    </section>
    
    <!-- Featured Products -->
    <section class="featured-section">
      <div class="container">
        <TopProducts />
      </div>
    </section>
    
    <!-- Household Appliances -->
    <section class="appliances-section">
      <div class="container">
        <HouseholdAppliances />
      </div>
    </section>
    
    <!-- Recommended Products -->
    <section class="recommended-section">
      <div class="container">
        <RecommendedProducts />
      </div>
    </section>
  </div>
</template>

<script setup>
import TopProducts from '@/components/home/TopProducts.vue';
import RecommendedProducts from '@/components/home/RecommendedProducts.vue';
import HouseholdAppliances from '@/components/home/HouseholdAppliances.vue';
import HomeCategories from '@/components/home/HomeCategories.vue';
</script>

<style scoped>
.home-page {
  padding-bottom: 32px;
}

.hero-banner {
  margin-bottom: 32px;
}

.banner-container {
  position: relative;
  border-radius: 8px;
  overflow: hidden;
  max-width: 1200px;
  margin: 0 auto;
}

.banner-image {
  width: 100%;
  height: auto;
  max-height: 400px;
  object-fit: cover;
  display: block;
}

.banner-text {
  position: absolute;
  top: 50%;
  right: 10%;
  transform: translateY(-50%);
  color: white;
  text-align: right;
}

.banner-text h2 {
  font-size: 32px;
  font-weight: 700;
  text-shadow: 1px 1px 3px rgba(0, 0, 0, 0.5);
  max-width: 300px;
  line-height: 1.2;
}

.banner-nav-btn {
  position: absolute;
  top: 50%;
  transform: translateY(-50%);
  background: rgba(255, 255, 255, 0.8);
  border: none;
  width: 40px;
  height: 40px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
}

.banner-next {
  right: 16px;
}

.section-title {
  font-size: 24px;
  font-weight: 600;
  margin-bottom: 24px;
  color: #333;
  text-align: center;
}

.categories-section,
.featured-section,
.appliances-section,
.recommended-section {
  margin-bottom: 48px;
}

.categories-grid {
  display: grid;
  grid-template-columns: repeat(5, 1fr);
  gap: 16px;
  margin: 0 auto;
  max-width: 1200px;
}

.category-item {
  display: flex;
  flex-direction: column;
  align-items: center;
  text-align: center;
  margin-bottom: 16px;
}

.category-icon {
  width: 80px;
  height: 80px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  margin-bottom: 8px;
}

.category-icon img {
  width: 40px;
  height: 40px;
  object-fit: contain;
}

.blue-bg {
  background-color: #d4e6f1;
}

.yellow-bg {
  background-color: #fcf3cf;
}

.category-name {
  font-size: 12px;
  font-weight: 500;
  max-width: 120px;
  line-height: 1.2;
}

.products-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(200px, 1fr));
  gap: 24px;
}

.container {
  max-width: 1200px;
  margin: 0 auto;
  padding: 0 16px;
}

@media (max-width: 1024px) {
  .categories-grid {
    grid-template-columns: repeat(4, 1fr);
  }
}

@media (max-width: 768px) {
  .categories-grid {
    grid-template-columns: repeat(3, 1fr);
  }
  
  .section-title {
    font-size: 20px;
  }
  
  .banner-text h2 {
    font-size: 24px;
  }
}

@media (max-width: 480px) {
  .categories-grid {
    grid-template-columns: repeat(2, 1fr);
  }
}

.appliances-section,
.recommended-section {
  margin-bottom: 48px;
}
</style>
