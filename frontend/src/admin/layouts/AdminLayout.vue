<template>
  <div class="admin-theme">
    <div class="columns is-gapless">
      <!-- Sidebar -->
      <div class="column is-one-quarter">
        <admin-sidebar />
      </div>

      <!-- Main Content -->
      <div class="column is-three-quarters">
        <admin-header />
        <section class="section">
          <div class="container">
            <router-view />
          </div>
        </section>
      </div>
    </div>
  </div>
</template>

<script setup>
import AdminSidebar from '@/admin/components/Sidebar.vue';
import AdminHeader from '@/admin/components/Header.vue';
</script>

<style scoped>
.columns {
  margin: 0;
  min-height: 100vh;
}
</style>
