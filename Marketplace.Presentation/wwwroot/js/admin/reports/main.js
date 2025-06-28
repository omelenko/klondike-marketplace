// Main Vue.js application for Reports & Analytics
import { createApp } from 'vue'
import ReportsApp from './components/ReportsApp.vue'
import { createRouter, createWebHistory } from 'vue-router'
import { createPinia } from 'pinia'

// Import Chart.js
import {
  Chart as ChartJS,
  CategoryScale,
  LinearScale,
  PointElement,
  LineElement,
  BarElement,
  Title,
  Tooltip,
  Legend,
  ArcElement,
  Filler
} from 'chart.js'

ChartJS.register(
  CategoryScale,
  LinearScale,
  PointElement,
  LineElement,
  BarElement,
  Title,
  Tooltip,
  Legend,
  ArcElement,
  Filler
)

// Router configuration
const routes = [
  {
    path: '/',
    name: 'Dashboard',
    component: () => import('./components/ReportsDashboard.vue')
  },
  {
    path: '/financial',
    name: 'Financial',
    component: () => import('./components/reports/FinancialReport.vue')
  },
  {
    path: '/sales',
    name: 'Sales',
    component: () => import('./components/reports/SalesReport.vue')
  },
  {
    path: '/products',
    name: 'Products',
    component: () => import('./components/reports/ProductsReport.vue')
  },
  {
    path: '/users',
    name: 'Users',
    component: () => import('./components/reports/UsersReport.vue')
  },
  {
    path: '/orders',
    name: 'Orders',
    component: () => import('./components/reports/OrdersReport.vue')
  }
]

const router = createRouter({
  history: createWebHistory('/admin/reports'),
  routes
})

// Pinia store
const pinia = createPinia()

// Create and mount the app
const app = createApp(ReportsApp)
app.use(router)
app.use(pinia)
app.mount('#reports-app')
