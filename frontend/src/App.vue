<template>
  <div class="app-container">
    <nav class="navbar navbar-expand-lg navbar-light bg-light mb-4">
      <div class="container">
        <router-link class="navbar-brand" to="/">Marketplace</router-link>
        <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#navbarNav">
          <span class="navbar-toggler-icon"></span>
        </button>
        <div class="collapse navbar-collapse" id="navbarNav">
          <ul class="navbar-nav me-auto">
            <li class="nav-item">
              <router-link class="nav-link" to="/">Home</router-link>
            </li>
          </ul>
          <ul class="navbar-nav" v-if="!isLoggedIn">
            <li class="nav-item">
              <router-link class="nav-link" to="/login">Login</router-link>
            </li>
            <li class="nav-item">
              <router-link class="nav-link" to="/register">Register</router-link>
            </li>
          </ul>
          <ul class="navbar-nav" v-else>
            <li class="nav-item dropdown">
              <a class="nav-link dropdown-toggle" href="#" id="navbarDropdown" role="button" data-bs-toggle="dropdown">
                {{ currentUser.username }}
              </a>
              <ul class="dropdown-menu dropdown-menu-end">
                <li><router-link class="dropdown-item" :to="dashboardLink">Dashboard</router-link></li>
                <li><router-link class="dropdown-item" to="/profile">Profile</router-link></li>
                <li><hr class="dropdown-divider"></li>
                <li><a class="dropdown-item" href="#" @click.prevent="logout">Logout</a></li>
              </ul>
            </li>
          </ul>
        </div>
      </div>
    </nav>

    <div class="container">
      <router-view></router-view>
    </div>
  </div>
</template>

<script>
import { computed } from 'vue';
import { useStore } from 'vuex';
import { useRouter } from 'vue-router';

export default {
  name: 'App',
  setup() {
    const store = useStore();
    const router = useRouter();

    const isLoggedIn = computed(() => store.getters['auth/isLoggedIn']);
    const currentUser = computed(() => store.getters['auth/user']);

    const dashboardLink = computed(() => {
      if (!currentUser.value) return '/';

      // Check if admin using both direct role check and getter
      const isAdminByRole = currentUser.value.role === 'Admin';
      const isAdminByGetter = store.getters['auth/isAdmin'];
      const isAdmin = isAdminByRole || isAdminByGetter;

      console.log('App.vue - User role:', currentUser.value.role);
      console.log('App.vue - Is admin by role?', isAdminByRole);
      console.log('App.vue - Is admin by getter?', isAdminByGetter);

      return isAdmin ? '/admin/dashboard' : '/dashboard';
    });

    const logout = async () => {
      await store.dispatch('auth/logout');
      router.push('/login');
    };

    return {
      isLoggedIn,
      currentUser,
      dashboardLink,
      logout
    };
  }
};
</script>

<style>
.app-container {
  min-height: 100vh;
  display: flex;
  flex-direction: column;
}
</style>
