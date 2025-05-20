<template>
  <div class="card admin-stat-card">
    <div class="card-content" :class="color">
      <div class="level is-mobile">
        <div class="level-left">
          <div class="level-item">
            <div>
              <p class="heading">{{ title }}</p>
              <p class="title">{{ value }}</p>
            </div>
          </div>
        </div>
        <div class="level-right">
          <div class="level-item">
            <span class="icon is-large">
              <i :class="['fas', 'fa-' + icon, 'fa-2x']"></i>
            </span>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
defineProps({
  title: {
    type: String,
    required: true
  },
  value: {
    type: [String, Number],
    required: true
  },
  icon: {
    type: String,
    required: true
  },
  color: {
    type: String,
    default: 'is-primary'
  }
});
</script>

<style scoped>
.admin-stat-card {
  border-radius: 8px;
  box-shadow: 0 2px 15px rgba(0, 0, 0, 0.1);
  transition: transform 0.3s ease;
  overflow: hidden;
}

.admin-stat-card:hover {
  transform: translateY(-5px);
  box-shadow: 0 4px 20px rgba(0, 0, 0, 0.15);
}

.card-content {
  padding: var(--space-5, 1.25rem);
  border-radius: 6px;
}

/* Improved gradient backgrounds with better contrast */
.card-content.is-primary {
  background: linear-gradient(135deg, #0d6efd, #084298);
  color: white;
}

.card-content.is-info {
  background: linear-gradient(135deg, #0dcaf0, #055160);
  color: white;
}

.card-content.is-success {
  background: linear-gradient(135deg, #198754, #0f5132);
  color: white;
}

.card-content.is-warning {
  background: linear-gradient(135deg, #cc8a00, #664400);
  color: white; /* Changed to white for better contrast */
}

.card-content.is-danger {
  background: linear-gradient(135deg, #dc3545, #842029);
  color: white;
}

.heading {
  font-size: var(--font-md, 1.125rem);
  font-weight: var(--font-semibold, 600);
  margin-bottom: var(--space-2, 0.5rem);
  letter-spacing: 0.01em;
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.1);
}

.title {
  font-size: var(--font-2xl, 1.875rem);
  font-weight: var(--font-bold, 700);
  letter-spacing: -0.01em;
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.1);
}

.icon {
  opacity: 0.9;
}
</style>
