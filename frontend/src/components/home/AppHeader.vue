<template>
  <header class="app-header">
    <div class="header-container">
      <div class="header-left">
        <!-- Logo -->
        <router-link to="/" class="logo-container">
          <img src="../../assets/images/logo.svg" alt="Klondike" class="logo" />
        </router-link>
        
        <!-- Catalog Button -->
        <button class="catalog-btn">
          <span class="catalog-icon">
            <svg width="20" height="20" viewBox="0 0 20 20" fill="currentColor">
              <rect x="3" y="3" width="6" height="6" rx="1" />
              <rect x="11" y="3" width="6" height="6" rx="1" />
              <rect x="3" y="11" width="6" height="6" rx="1" />
              <rect x="11" y="11" width="6" height="6" rx="1" />
            </svg>
          </span>
          Каталог
        </button>
      </div>
      
      <!-- Search -->
      <div class="search-container">
        <input type="text" placeholder="Пошук" class="search-input" />
        <button class="search-btn">
          <svg width="20" height="20" viewBox="0 0 20 20" fill="currentColor">
            <path d="M8 4a4 4 0 100 8 4 4 0 000-8zM2 8a6 6 0 1110.89 3.476l4.817 4.817a1 1 0 01-1.414 1.414l-4.816-4.816A6 6 0 012 8z" />
          </svg>
        </button>
      </div>
      
      <!-- User Actions -->
      <div class="user-actions">
        <!-- Wishlist -->
        <router-link to="/wishlist" class="action-btn">
          <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
            <path d="M20.84 4.61a5.5 5.5 0 0 0-7.78 0L12 5.67l-1.06-1.06a5.5 5.5 0 0 0-7.78 7.78l1.06 1.06L12 21.23l7.78-7.78 1.06-1.06a5.5 5.5 0 0 0 0-7.78z" />
          </svg>
        </router-link>
        
        <!-- Account -->
        <router-link to="/account" class="action-btn">
          <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
            <path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2" />
            <circle cx="12" cy="7" r="4" />
          </svg>
        </router-link>
        
        <!-- Cart -->
        <router-link to="/cart" class="action-btn">
          <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
            <circle cx="9" cy="21" r="1" />
            <circle cx="20" cy="21" r="1" />
            <path d="M1 1h4l2.68 13.39a2 2 0 0 0 2 1.61h9.72a2 2 0 0 0 2-1.61L23 6H6" />
          </svg>
        </router-link>
      </div>
    </div>
  </header>
</template>

<script setup>
</script>

<style scoped>
.app-header {
  background-color: white;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
  padding: 12px 0;
  position: sticky;
  top: 0;
  z-index: 100;
}

.header-container {
  max-width: 1200px;
  margin: 0 auto;
  padding: 0 16px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 16px;
}

.header-left {
  display: flex;
  align-items: center;
  gap: 16px;
}

.logo-container {
  display: block;
}

.logo {
  height: 32px;
}

.catalog-btn {
  display: flex;
  align-items: center;
  gap: 8px;
  background-color: #f0f0f0;
  border: none;
  border-radius: 4px;
  padding: 8px 12px;
  font-weight: 500;
  cursor: pointer;
  transition: background-color 0.2s;
}

.catalog-btn:hover {
  background-color: #e0e0e0;
}

.catalog-icon {
  display: flex;
  align-items: center;
  justify-content: center;
}

.search-container {
  flex: 1;
  max-width: 500px;
  display: flex;
}

.search-input {
  flex: 1;
  border: 1px solid #e5e7eb;
  border-right: none;
  border-radius: 4px 0 0 4px;
  padding: 8px 16px;
  outline: none;
  font-size: 14px;
}

.search-input:focus {
  border-color: #d1d5db;
}

.search-btn {
  background-color: #ff7700;
  color: white;
  border: none;
  border-radius: 0 4px 4px 0;
  padding: 8px 16px;
  cursor: pointer;
  display: flex;
  align-items: center;
  justify-content: center;
  transition: background-color 0.2s;
}

.search-btn:hover {
  background-color: #e56b00;
}

.user-actions {
  display: flex;
  gap: 16px;
}

.action-btn {
  background: none;
  border: none;
  cursor: pointer;
  color: #4b5563;
  display: flex;
  align-items: center;
  justify-content: center;
  transition: color 0.2s;
  position: relative;
}

.action-btn:hover {
  color: #1f2937;
}

@media (max-width: 768px) {
  .header-container {
    flex-wrap: wrap;
  }
  
  .search-container {
    order: 3;
    max-width: none;
    width: 100%;
    margin-top: 12px;
  }
}

@media (max-width: 480px) {
  .catalog-btn span:not(.catalog-icon) {
    display: none;
  }
}
</style>