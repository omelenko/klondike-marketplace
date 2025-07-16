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
          <HomeCategories 
          :categories="categories"
          />
      </div>
    </section>
    
    <!-- Featured Products -->
    <section class="featured-section">
      <div class="container">
        <h2 class="section-title">ТОП товари</h2>
        <ProductGrid
          :fetch-params="{ type: 'top', status: 1, pageSize: 8 }"
          :grid-columns="4"
          empty-message="Топ товари поки що недоступні"
        />
      </div>
    </section>

    <!-- Recommended Products -->
    <section class="recommended-section">
      <div class="container">
        <h2 class="section-title">Рекомендації на основі ваших переглядів</h2>
        <ProductGrid
          :fetch-params="{ type: 'recommended', status: 1, pageSize: 4 }"
          :grid-columns="4"
          empty-message="Рекомендовані товари поки що недоступні"
        />
      </div>
    </section>

    <!-- Household Appliances -->
    <section class="appliances-section">
      <div class="container">
        <div class="section-header">
          <h2 class="section-title">Побутова техніка</h2>
          <a href="/catalog/category-460bfd9b" class="view-all">Більше товарів з категорії</a>
        </div>
        <ProductGrid
          :fetch-params="{ categorySlug: 'category-460bfd9b', status: 1, pageSize: 8 }"
          :grid-columns="4"
          empty-message="Побутова техніка поки що недоступна"
        />
      </div>
    </section>

    <!-- Recent Reviews -->
    <section class="reviews-section">
      <div class="container">
        <h2 class="section-title">Останні відгуки покупців</h2>
        <ReviewGrid
          api-endpoint="/api/reviews/recent"
          :auto-fetch="true"
          :show-pagination="false"
          :page-size="6"
          :show-user-info="true"
          empty-message="Поки що немає відгуків"
        />
      </div>
    </section>
  </div>
</template>

<script>
import CategoryService from '@/services/category.service';
import ProductGrid from '@/components/common/ProductGrid.vue';
import ReviewGrid from '@/components/common/RatingGrid.vue';
import HomeCategories from '@/components/home/HomeCategories.vue';
import RandomProducts from '@/components/home/RandomProducts.vue';
import TopProductsGrid from '@/components/products/TopProductsGrid.vue';
import { loggingService, LOG_CATEGORIES, ACTION_TYPES } from '@/services/logging.service';

export default
{
  components: {
    ProductGrid,
    ReviewGrid,
    HomeCategories,
    RandomProducts,
    TopProductsGrid
  },
  data()
  {
    return {
      categories: [],
      error: null,
    };
  },
  async mounted()
  {
    // Логуємо перегляд головної сторінки
    await loggingService.logPageView('Home Page', {
      timestamp: new Date().toISOString(),
      userAgent: navigator.userAgent
    });

    await this.fetchCategories();
  },
  methods: {
    async fetchCategories(params = {pageSize: 18}) {
      try {
        // Логуємо завантаження категорій на головній сторінці
        await loggingService.info(LOG_CATEGORIES.PRODUCT_CATALOG, 'Loading home page categories', ACTION_TYPES.READ, null, 'Category', {
          action: 'fetch_home_categories',
          params
        });

        const response = await CategoryService.getAllRootCategories(params);
        console.log(response);
        this.categories = response.data.data;
        this.error = null;

        // Логуємо успішне завантаження
        await loggingService.info(LOG_CATEGORIES.PRODUCT_CATALOG, 'Home page categories loaded successfully', 'CATEGORIES_LOADED', null, 'Category', {
          action: 'home_categories_loaded',
          categoriesCount: this.categories.length
        });
      } catch (error) {
        this.error = 'Failed to load categories. Please try again.';
        console.error(error);

        // Логуємо помилку завантаження категорій
        await loggingService.logError(LOG_CATEGORIES.PRODUCT_CATALOG, error, {
          action: 'fetch_home_categories_failed',
          params
        });
      }
    }
  }
};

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
  text-align: left;
}

.section-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 24px;
}

.view-all {
  text-decoration: none;
  font-size: 14px;
  font-weight: 500;
}

.view-all:hover {
  text-decoration: underline;
}

.featured-section,
.appliances-section,
.recommended-section {
  margin-bottom: 48px;
}

.blue-bg {
  background-color: #d4e6f1;
}

.yellow-bg {
  background-color: #fcf3cf;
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

@media (max-width: 768px) {
  
  .section-title {
    font-size: 20px;
  }
  
  .banner-text h2 {
    font-size: 24px;
  }
}

.categories-section {
  margin-bottom: 48px;
}

.appliances-section,
.recommended-section,
.top-products-section,
.top-category-products-section {
  margin-bottom: 48px;
}

.top-products-section {
  background: #f8f9fa;
  padding: 40px 0;
}

.top-category-products-section {
  background: white;
  padding: 40px 0;
}
</style>
