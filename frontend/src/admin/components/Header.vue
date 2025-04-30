<template>
  <header class="admin-header">
    <nav class="navbar" role="navigation" aria-label="main navigation">
      <div class="navbar-brand">
        <h1 class="navbar-item title is-4">Marketplace Admin</h1>
      </div>

      <div class="navbar-menu">
        <div class="navbar-end">
          <div class="navbar-item has-dropdown is-hoverable">
            <a class="navbar-link">
              <span class="icon"><i class="fas fa-user"></i></span>
              <span>{{ username }}</span>
            </a>

            <div class="navbar-dropdown is-right">
              <a class="navbar-item" @click="logout">
                <span class="icon"><i class="fas fa-sign-out-alt"></i></span>
                <span>Logout</span>
              </a>
            </div>
          </div>
        </div>
      </div>
    </nav>
  </header>
</template>

<script setup>
import { computed } from 'vue';
import { useStore } from 'vuex';
import { useRouter } from 'vue-router';

const store = useStore();
const router = useRouter();
const username = computed(() => store.getters['auth/user']?.username || 'Admin');

const logout = async () => {
  await store.dispatch('auth/logout');
  router.push('/login');
};
</script>

<style scoped>
.admin-header {
  padding: 0.5rem 1.5rem;
  background-color: #333333;
  border-bottom: 1px solid #444444;
}

.navbar {
  background-color: transparent;
}

.navbar-item, .navbar-link {
  color: #ffffff;
}

.navbar-dropdown {
  background-color: #2a2a2a;
  border-color: #444444;
}

.navbar-dropdown .navbar-item:hover {
  background-color: #444444;
  color: #ffffff;
}
</style>
