<template>
  <div class="filter-panel">
    <div class="filter-panel-header">
      <h3 class="filter-panel-title">{{ title }}</h3>
      <button
        v-if="showClearButton"
        class="button is-small is-text"
        @click="clearFilters">
        Clear Filters
      </button>
    </div>

    <div class="filter-panel-body">
      <slot></slot>
    </div>

    <div v-if="showFooter" class="filter-panel-footer">
      <button
        class="button is-primary"
        @click="applyFilters">
        Apply Filters
      </button>
      <button
        class="button is-light"
        @click="clearFilters">
        Clear
      </button>
    </div>
  </div>
</template>

<script setup>
defineProps({
  title: {
    type: String,
    default: 'Filters'
  },
  showClearButton: {
    type: Boolean,
    default: true
  },
  showFooter: {
    type: Boolean,
    default: false
  }
});

const emit = defineEmits(['apply', 'clear']);

const applyFilters = () => {
  emit('apply');
};

const clearFilters = () => {
  emit('clear');
};
</script>

<style scoped>
.filter-panel {
  background-color: var(--card-bg, #1e293b);
  border-radius: 8px;
  border: 1px solid var(--border-color, #374151);
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.15);
  margin-bottom: var(--space-5, 1.25rem);
}

.filter-panel-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: var(--space-4, 1rem) var(--space-5, 1.25rem);
  border-bottom: 1px solid var(--border-color, #374151);
}

.filter-panel-title {
  font-size: var(--font-md, 1.125rem);
  font-weight: var(--font-semibold, 600);
  margin: 0;
  color: var(--text-primary, #f3f4f6);
  line-height: var(--line-tight, 1.25);
}

.filter-panel-body {
  padding: var(--space-5, 1.25rem);
}

.filter-panel-footer {
  display: flex;
  align-items: center;
  justify-content: flex-end;
  gap: var(--space-3, 0.75rem);
  padding: var(--space-4, 1rem) var(--space-5, 1.25rem);
  border-top: 1px solid var(--border-color, #374151);
}

.button.is-primary {
  background-color: #ff7700;
  padding: var(--space-2, 0.5rem) var(--space-4, 1rem);
  font-size: var(--font-sm, 0.875rem);
  font-weight: var(--font-medium, 500);
  line-height: 1.5;
  border-radius: 6px;
  transition: all 0.2s ease;
}

.button.is-primary:hover {
  background-color: #e66a00;
  transform: translateY(-1px);
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
}

.button.is-text {
  text-decoration: none;
  padding: 0;
  height: auto;
  color: var(--text-muted, #6c757d);
  font-size: var(--font-sm, 0.875rem);
  font-weight: var(--font-medium, 500);
  transition: color 0.2s ease;
}

.button.is-text:hover {
  color: var(--text-primary, #f3f4f6);
}
</style>
