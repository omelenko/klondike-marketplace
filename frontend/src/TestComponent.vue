<template>
  <div class="test-component">
    <h1>Test Component</h1>
    <p>This is a test component to verify Vue parsing works correctly.</p>
  </div>
</template>

<script setup>
import { ref } from 'vue';

const message = ref('Hello World');
</script>

<style scoped>
.test-component {
  padding: 20px;
  background-color: #f0f0f0;
  border-radius: 8px;
}
</style>
