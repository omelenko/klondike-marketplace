import { createRouter, createWebHistory } from 'vue-router';
import store from '../store';

// Lazy-loaded components
const Home = () => import('../views/Home.vue');
const Login = () => import('../views/Login.vue');
const Register = () => import('../views/Register.vue');
const Dashboard = () => import('../views/Dashboard.vue');
const Profile = () => import('../views/Profile.vue');
const NotFound = () => import('../views/NotFound.vue');

// Admin components
const AdminLayout = () => import('../admin/layouts/AdminLayout.vue');
const AdminDashboard = () => import('../admin/views/Dashboard.vue');
const AdminUsers = () => import('../admin/views/Users.vue');
const AdminProducts = () => import('../admin/views/Products.vue');
const AdminCategories = () => import('../admin/views/Categories.vue');
const AdminOrders = () => import('../admin/views/Orders.vue');
const AdminSellerRequests = () => import('../admin/views/SellerRequests.vue');
const AdminSettings = () => import('../admin/views/Settings.vue');
const AdminReports = () => import('../admin/views/Reports.vue');

const routes = [
  {
    path: '/',
    name: 'Home',
    component: Home
  },
  {
    path: '/login',
    name: 'Login',
    component: Login,
    meta: { guestOnly: true }
  },
  {
    path: '/register',
    name: 'Register',
    component: Register,
    meta: { guestOnly: true }
  },
  {
    path: '/dashboard',
    name: 'Dashboard',
    component: Dashboard,
    meta: { requiresAuth: true }
  },
  {
    path: '/profile',
    name: 'Profile',
    component: Profile,
    meta: { requiresAuth: true }
  },
  // Admin routes
  {
    path: '/admin',
    component: AdminLayout,
    meta: { requiresAuth: true, requiresAdmin: true },
    children: [
      {
        path: 'dashboard',
        name: 'AdminDashboard',
        component: AdminDashboard
      },
      {
        path: 'users',
        name: 'AdminUsers',
        component: AdminUsers
      },
      {
        path: 'products',
        name: 'AdminProducts',
        component: AdminProducts
      },
      {
        path: 'categories',
        name: 'AdminCategories',
        component: AdminCategories
      },
      {
        path: 'orders',
        name: 'AdminOrders',
        component: AdminOrders
      },
      {
        path: 'seller-requests',
        name: 'AdminSellerRequests',
        component: AdminSellerRequests
      },
      {
        path: 'settings',
        name: 'AdminSettings',
        component: AdminSettings
      },
      {
        path: 'reports',
        name: 'AdminReports',
        component: AdminReports
      },
      {
        path: '',
        redirect: { name: 'AdminDashboard' }
      }
    ]
  },
  {
    path: '/:pathMatch(.*)*',
    name: 'NotFound',
    component: NotFound
  }
];

const router = createRouter({
  history: createWebHistory(),
  routes
});

// Navigation guards
router.beforeEach((to, from, next) => {
  const isLoggedIn = store.getters['auth/isLoggedIn'];
  const isAdmin = store.getters['auth/isAdmin'];

  // Debug logging
  if (isLoggedIn) {
    const user = store.getters['auth/user'];
    console.log('Current user:', user);
    console.log('User role:', user?.role);
    console.log('Is admin?', isAdmin);
    console.log('Trying to access:', to.fullPath);

    // Direct role check for debugging
    const isAdminByDirectCheck = user?.role === 'Admin';
    console.log('Is admin by direct check?', isAdminByDirectCheck);
  }

  // Routes that require authentication
  if (to.matched.some(record => record.meta.requiresAuth)) {
    if (!isLoggedIn) {
      console.log('Not logged in, redirecting to login');
      next({ name: 'Login', query: { redirect: to.fullPath } });
    } else if (to.matched.some(record => record.meta.requiresAdmin)) {
      // Check if user is admin
      const user = store.getters['auth/user'];
      const isAdminByDirectCheck = user?.role === 'Admin';

      if (!isAdmin && !isAdminByDirectCheck) {
        console.log('Not admin, redirecting to dashboard');
        next({ name: 'Dashboard' }); // Redirect non-admin users
      } else {
        console.log('Admin access granted');
        next();
      }
    } else {
      next();
    }
  }
  // Routes for guests only (login, register)
  else if (to.matched.some(record => record.meta.guestOnly)) {
    if (isLoggedIn) {
      // Check if user is admin using both methods
      const user = store.getters['auth/user'];
      const isAdminByDirectCheck = user?.role === 'Admin';
      const shouldGoToAdmin = isAdmin || isAdminByDirectCheck;

      console.log('Guest route, user is logged in');
      console.log('Should redirect to admin?', shouldGoToAdmin);

      next({ name: shouldGoToAdmin ? 'AdminDashboard' : 'Dashboard' });
    } else {
      next();
    }
  } else {
    next();
  }
});

export default router;

