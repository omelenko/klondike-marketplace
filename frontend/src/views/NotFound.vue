<template>
  <div class="not-found text-center py-5">
    <h1 class="display-1">404</h1>
    <h2 class="mb-4">Page Not Found</h2>
    <p class="lead mb-4">The page you are looking for does not exist or has been moved.</p>
    <router-link to="/" class="btn btn-primary">Go to Home</router-link>
  </div>
</template>

<script>
export default {
  name: 'NotFound'
}
</script>

<style scoped>
.not-found {
  max-width: 600px;
  margin: 0 auto;
}
</style>
