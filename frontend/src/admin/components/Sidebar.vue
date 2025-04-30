<template>
  <nav class="panel sidebar">
    <p class="panel-heading">Admin Panel</p>

    <router-link to="/admin" class="panel-block" active-class="is-active">
      <span class="panel-icon"><i class="fas fa-tachometer-alt"></i></span> Dashboard
    </router-link>

    <router-link to="/admin/products" class="panel-block" active-class="is-active">
      <span class="panel-icon"><i class="fas fa-cogs"></i></span> Products
    </router-link>

    <router-link to="/admin/categories" class="panel-block" active-class="is-active">
      <span class="panel-icon"><i class="fas fa-folder"></i></span> Categories
    </router-link>

    <router-link to="/admin/users" class="panel-block" active-class="is-active">
      <span class="panel-icon"><i class="fas fa-users"></i></span> Users
    </router-link>

    <router-link to="/admin/orders" class="panel-block" active-class="is-active">
      <span class="panel-icon"><i class="fas fa-box"></i></span> Orders
    </router-link>

    <router-link to="/admin/seller-requests" class="panel-block" active-class="is-active">
      <span class="panel-icon"><i class="fas fa-file-alt"></i></span> Seller Applications
    </router-link>

    <router-link to="/admin/reports" class="panel-block" active-class="is-active">
      <span class="panel-icon"><i class="fas fa-chart-bar"></i></span> Reports
    </router-link>

    <router-link to="/admin/settings" class="panel-block" active-class="is-active">
      <span class="panel-icon"><i class="fas fa-cog"></i></span> Settings
    </router-link>

    <div class="panel-block">
      <button class="button is-danger is-fullwidth" @click="logout">
        <span class="icon"><i class="fas fa-sign-out-alt"></i></span>
        <span>Logout</span>
      </button>
    </div>
  </nav>
</template>

<script setup>
import { useStore } from 'vuex';
import { useRouter } from 'vue-router';

const store = useStore();
const router = useRouter();

const logout = async () => {
  await store.dispatch('auth/logout');
  router.push('/login');
};
</script>

<style scoped>
.sidebar {
  height: 100%;
  min-height: 100vh;
}

.panel-block {
  display: flex;
  align-items: center;
  padding: 0.75rem;
  cursor: pointer;
  transition: background-color 0.2s;
}

.panel-block.is-active {
  background-color: #555555;
  font-weight: bold;
}

.panel-icon {
  margin-right: 0.75rem;
}
</style>
