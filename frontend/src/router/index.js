import { createRouter, createWebHistory } from 'vue-router';
import store from '../store';

// Lazy-loaded components
const Home = () => import('../views/Home.vue');
const Login = () => import('../views/Login.vue');
const Register = () => import('../views/Register.vue');
const Dashboard = () => import('../views/Dashboard.vue');
const Profile = () => import('../views/Profile.vue');
const Cart = () => import('../views/Cart.vue');
const NotFound = () => import('../views/NotFound.vue');

// Admin components
const AdminLayout = () => import('../admin/layouts/AdminLayout.vue');
const AdminDashboard = () => import('../admin/views/Dashboard.vue');

// Admin Users
const AdminUsers = () => import('../admin/views/users/UserList.vue');
const AdminUserDetail = () => import('../admin/views/users/UserDetail.vue');

// Admin Products
const AdminProducts = () => import('../admin/views/products/ProductList.vue');
const AdminProductDetail = () => import('../admin/views/products/ProductDetail.vue');
const AdminProductForm = () => import('../admin/views/products/ProductForm.vue');

// Admin Categories
const AdminCategories = () => import('../admin/views/categories/CategoryList.vue');
const AdminCategoryDetail = () => import('../admin/views/categories/CategoryDetail.vue');
const AdminCategoryForm = () => import('../admin/views/categories/CategoryForm.vue');

// Admin Orders
const AdminOrders = () => import('../admin/views/orders/OrderList.vue');
const AdminOrderDetail = () => import('../admin/views/orders/OrderDetail.vue');

// Admin Seller Requests
const AdminSellerRequests = () => import('../admin/views/seller-requests/SellerRequestList.vue');
const AdminSellerRequestDetail = () => import('../admin/views/seller-requests/SellerRequestDetail.vue');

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
  {
    path: '/cart',
    name: 'Cart',
    component: Cart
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
        path: 'users/:id',
        name: 'AdminUserDetail',
        component: AdminUserDetail
      },
      {
        path: 'products',
        name: 'AdminProducts',
        component: AdminProducts
      },
      {
        path: 'products/create',
        name: 'AdminProductCreate',
        component: AdminProductForm
      },
      {
        path: 'products/:id',
        name: 'AdminProductDetail',
        component: AdminProductDetail
      },
      {
        path: 'products/:id/edit',
        name: 'AdminProductEdit',
        component: AdminProductForm
      },
      {
        path: 'categories',
        name: 'AdminCategories',
        component: AdminCategories
      },
      {
        path: 'categories/create',
        name: 'AdminCategoryCreate',
        component: AdminCategoryForm
      },
      {
        path: 'categories/:id',
        name: 'AdminCategoryDetail',
        component: AdminCategoryDetail
      },
      {
        path: 'categories/:id/edit',
        name: 'AdminCategoryEdit',
        component: AdminCategoryForm
      },
      {
        path: 'orders',
        name: 'AdminOrders',
        component: AdminOrders
      },
      {
        path: 'orders/:id',
        name: 'AdminOrderDetail',
        component: AdminOrderDetail
      },
      {
        path: 'seller-requests',
        name: 'AdminSellerRequests',
        component: AdminSellerRequests
      },
      {
        path: 'seller-requests/:id',
        name: 'AdminSellerRequestDetail',
        component: AdminSellerRequestDetail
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
      },
      // Catch-all route for admin section
      {
        path: ':pathMatch(.*)*',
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
router.beforeEach(async (to, from, next) => {
  // Start loading state for navigation
  store.dispatch('loading/startRouteChange', 'Navigating...');

  // Cancel any pending requests from the previous route
  if (from.path) {
    const apiService = (await import('@/services/api')).default;
    apiService.cancelRequestsForRoute(from.path);
  }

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
      store.dispatch('loading/finishRouteChange');
      next({ name: 'Login', query: { redirect: to.fullPath } });
    } else if (to.matched.some(record => record.meta.requiresAdmin)) {
      // Check if user is admin
      const user = store.getters['auth/user'];

      // Check role in a consistent way
      const isAdminRole = user?.role === 'Admin' || user?.role === 3;

      if (!isAdmin && !isAdminRole) {
        console.log('Not admin, redirecting to dashboard');
        store.dispatch('loading/finishRouteChange');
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

      // Check role in a consistent way
      const isAdminRole = user?.role === 'Admin' || user?.role === 3;
      const shouldGoToAdmin = isAdmin || isAdminRole;

      console.log('Guest route, user is logged in');
      console.log('Should redirect to admin?', shouldGoToAdmin);

      store.dispatch('loading/finishRouteChange');
      next({ name: shouldGoToAdmin ? 'AdminDashboard' : 'Dashboard' });
    } else {
      next();
    }
  } else {
    next();
  }
});

// After each route change
router.afterEach(() => {
  // End loading state
  store.dispatch('loading/finishRouteChange');
});

export default router;

