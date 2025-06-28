<template>
  <div id="reports-app" class="reports-container">
    <!-- Header -->
    <div class="reports-header">
      <div class="header-content">
        <h1 class="page-title">
          <i class="fas fa-chart-bar"></i>
          Reports & Analytics
        </h1>
        <p class="page-description">
          Comprehensive analytics and reporting dashboard for marketplace insights
        </p>
      </div>
      
      <!-- Navigation Tabs -->
      <nav class="reports-nav">
        <router-link 
          v-for="tab in navigationTabs" 
          :key="tab.name"
          :to="tab.path"
          class="nav-tab"
          :class="{ active: $route.name === tab.name }"
        >
          <i :class="tab.icon"></i>
          <span>{{ tab.label }}</span>
        </router-link>
      </nav>
    </div>

    <!-- Main Content -->
    <div class="reports-content">
      <router-view />
    </div>

    <!-- Loading Overlay -->
    <div v-if="isLoading" class="loading-overlay">
      <div class="loading-spinner">
        <i class="fas fa-spinner fa-spin"></i>
        <p>Loading report data...</p>
      </div>
    </div>
  </div>
</template>

<script>
import { ref, computed } from 'vue'
import { useRoute } from 'vue-router'
import { useReportsStore } from '../stores/reportsStore.js'

export default {
  name: 'ReportsApp',
  setup() {
    const route = useRoute()
    const reportsStore = useReportsStore()

    const navigationTabs = ref([
      {
        name: 'Dashboard',
        path: '/',
        label: 'Dashboard',
        icon: 'fas fa-tachometer-alt'
      },
      {
        name: 'Financial',
        path: '/financial',
        label: 'Financial',
        icon: 'fas fa-dollar-sign'
      },
      {
        name: 'Sales',
        path: '/sales',
        label: 'Sales',
        icon: 'fas fa-shopping-cart'
      },
      {
        name: 'Products',
        path: '/products',
        label: 'Products',
        icon: 'fas fa-box'
      },
      {
        name: 'Users',
        path: '/users',
        label: 'Users',
        icon: 'fas fa-users'
      },
      {
        name: 'Orders',
        path: '/orders',
        label: 'Orders',
        icon: 'fas fa-receipt'
      }
    ])

    const isLoading = computed(() => reportsStore.isLoading)

    return {
      navigationTabs,
      isLoading
    }
  }
}
</script>

<style scoped>
.reports-container {
  min-height: 100vh;
  background-color: #f8fafc;
}

.reports-header {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  padding: 2rem 0;
  box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
}

.header-content {
  max-width: 1200px;
  margin: 0 auto;
  padding: 0 2rem;
}

.page-title {
  font-size: 2.5rem;
  font-weight: 700;
  margin: 0 0 0.5rem 0;
  display: flex;
  align-items: center;
  gap: 1rem;
}

.page-description {
  font-size: 1.1rem;
  opacity: 0.9;
  margin: 0;
}

.reports-nav {
  max-width: 1200px;
  margin: 2rem auto 0;
  padding: 0 2rem;
  display: flex;
  gap: 1rem;
  flex-wrap: wrap;
}

.nav-tab {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  padding: 0.75rem 1.5rem;
  background: rgba(255, 255, 255, 0.1);
  border: 1px solid rgba(255, 255, 255, 0.2);
  border-radius: 8px;
  color: white;
  text-decoration: none;
  transition: all 0.3s ease;
  backdrop-filter: blur(10px);
}

.nav-tab:hover {
  background: rgba(255, 255, 255, 0.2);
  transform: translateY(-2px);
}

.nav-tab.active {
  background: rgba(255, 255, 255, 0.3);
  border-color: rgba(255, 255, 255, 0.4);
}

.reports-content {
  max-width: 1200px;
  margin: 0 auto;
  padding: 2rem;
}

.loading-overlay {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background: rgba(0, 0, 0, 0.5);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 1000;
}

.loading-spinner {
  background: white;
  padding: 2rem;
  border-radius: 12px;
  text-align: center;
  box-shadow: 0 10px 25px rgba(0, 0, 0, 0.2);
}

.loading-spinner i {
  font-size: 2rem;
  color: #667eea;
  margin-bottom: 1rem;
}

.loading-spinner p {
  margin: 0;
  color: #64748b;
  font-weight: 500;
}
</style>
