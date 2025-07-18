<template>
  <div class="admin-page">
    <!-- Page Header -->
    <div class="admin-page-header">
      <div class="admin-page-title-section">
        <h1 class="admin-page-title" style="color: white;">
          <i class="fas fa-shield-alt admin-page-icon" style="color: white;"></i>
          Security & Logs
        </h1>
        <p class="admin-page-subtitle" style="color: white;">Monitor system security, user activities, and application logs</p>
      </div>
      <div class="admin-page-actions">
        <div class="admin-controls-group">
          <div class="admin-control">
            <label class="admin-checkbox">
              <input type="checkbox" v-model="autoRefresh" @change="toggleAutoRefresh">
              <span class="admin-checkbox-label">Auto-refresh</span>
            </label>
          </div>
          <div class="admin-control">
            <select
              v-model="refreshRate"
              @change="updateRefreshRate"
              :disabled="!autoRefresh"
              class="admin-select admin-select-sm">
              <option :value="10000">10s</option>
              <option :value="30000">30s</option>
              <option :value="60000">1m</option>
              <option :value="300000">5m</option>
            </select>
          </div>
          <button
            class="admin-btn admin-btn-primary"
            @click="refreshData"
            :disabled="loading">
            <i class="fas fa-sync-alt" :class="{ 'fa-spin': loading }"></i>
            <span>Refresh</span>
          </button>
        </div>
      </div>
    </div>

    <!-- Navigation Tabs -->
    <div class="admin-tabs">
      <div class="admin-tab-list">
        <button
          class="admin-tab"
          :class="{ 'admin-tab-active': activeTab === 'logs' }"
          @click="activeTab = 'logs'">
          <i class="fas fa-list"></i>
          <span>System Logs</span>
        </button>
        <button
          class="admin-tab"
          :class="{ 'admin-tab-active': activeTab === 'stats' }"
          @click="activeTab = 'stats'">
          <i class="fas fa-chart-bar"></i>
          <span>Statistics</span>
        </button>

      </div>
    </div>

    <!-- System Logs Tab -->
    <div v-if="activeTab === 'logs'" class="admin-tab-content">
      <div class="admin-card">
        <div class="admin-card-header">
          <h3 class="admin-card-title">
            <i class="fas fa-list"></i>
            System Logs
          </h3>
          <div class="admin-card-actions">
            <span class="admin-badge admin-badge-info">{{ logs.length }} logs</span>
          </div>
        </div>
        <div class="admin-card-body">
          <!-- Filters -->
          <div class="admin-filters">
            <div class="admin-filters-row">
              <div class="admin-filter-group">
                <label class="admin-label">Level</label>
                <select v-model="logFilters.level" @change="loadLogs" class="admin-select">
                  <option value="">All Levels</option>
                  <option v-for="level in logLevels" :key="level" :value="level">{{ level }}</option>
                </select>
              </div>
              <div class="admin-filter-group">
                <label class="admin-label">Category</label>
                <select v-model="logFilters.category" @change="loadLogs" class="admin-select">
                  <option value="">All Categories</option>
                  <option v-for="category in logCategories" :key="category" :value="category">{{ category }}</option>
                </select>
              </div>
              <div class="admin-filter-group">
                <label class="admin-label">User Email</label>
                <input
                  class="admin-form-input"
                  type="text"
                  v-model="logFilters.userEmail"
                  @input="debouncedLoadLogs"
                  placeholder="Filter by user email...">
              </div>
              <div class="admin-filter-group">
                <label class="admin-label">IP Address</label>
                <input
                  class="admin-form-input"
                  type="text"
                  v-model="logFilters.ipAddress"
                  @input="debouncedLoadLogs"
                  placeholder="Filter by IP...">
              </div>
              <div class="admin-filter-group">
                <label class="admin-label">From Date</label>
                <input
                  class="admin-form-input"
                  type="date"
                  v-model="logFilters.fromDate"
                  @change="loadLogs">
              </div>
              <div class="admin-filter-group">
                <label class="admin-label">From Time</label>
                <input
                  class="admin-form-input"
                  type="time"
                  v-model="logFilters.fromTime"
                  @change="loadLogs"
                  :disabled="!logFilters.fromDate">
              </div>
              <div class="admin-filter-group">
                <label class="admin-label">To Date</label>
                <input
                  class="admin-form-input"
                  type="date"
                  v-model="logFilters.toDate"
                  @change="loadLogs">
              </div>
              <div class="admin-filter-group">
                <label class="admin-label">To Time</label>
                <input
                  class="admin-form-input"
                  type="time"
                  v-model="logFilters.toTime"
                  @change="loadLogs"
                  :disabled="!logFilters.toDate">
              </div>
            </div>
            <div class="admin-filters-row">
              <div class="admin-filter-group admin-filter-group-wide">
                <label class="admin-label">Search</label>
                <input
                  class="admin-form-input"
                  type="text"
                  v-model="logFilters.search"
                  @input="debouncedLoadLogs"
                  placeholder="Search in messages...">
              </div>
              <div class="admin-filter-actions">
                <button class="admin-btn admin-btn-outline" @click="clearFilters">
                  <i class="fas fa-times"></i>
                  <span>Clear Filters</span>
                </button>
                <button class="admin-btn admin-btn-success" @click="exportLogs">
                  <i class="fas fa-download"></i>
                  <span>Export CSV</span>
                </button>
              </div>
            </div>
          </div>

          <!-- Logs Table -->
          <div class="admin-table-container">
            <div v-if="loading" class="admin-loading">
              <div class="admin-loading-spinner">
                <i class="fas fa-spinner fa-spin"></i>
              </div>
              <p class="admin-loading-text">Loading logs...</p>
            </div>
            <div v-else-if="!logs.data || logs.data.length === 0" class="admin-empty-state">
              <div class="admin-empty-icon">
                <i class="fas fa-inbox"></i>
              </div>
              <h3 class="admin-empty-title">No logs found</h3>
              <p class="admin-empty-description">Try adjusting your filters or check back later</p>
            </div>
            <table v-else class="admin-table">
              <thead class="admin-table-header">
                <tr>
                  <th class="admin-table-th">Timestamp</th>
                  <th class="admin-table-th">Level</th>
                  <th class="admin-table-th">Category</th>
                  <th class="admin-table-th">Message</th>
                  <th class="admin-table-th">User</th>
                  <th class="admin-table-th">IP Address</th>
                  <th class="admin-table-th admin-table-th-actions">Actions</th>
                </tr>
              </thead>
              <tbody class="admin-table-body">
                <tr v-for="log in logs.data" :key="log.id" class="admin-table-row">
                  <td class="admin-table-td">
                    <span class="admin-timestamp">{{ formatDateTime(log.timestamp) }}</span>
                  </td>
                  <td class="admin-table-td">
                    <span class="admin-badge" :class="getLogLevelBadgeClass(log.level)">
                      {{ log.level }}
                    </span>
                  </td>
                  <td class="admin-table-td">
                    <span class="admin-category">{{ log.category }}</span>
                  </td>
                  <td class="admin-table-td">
                    <span class="admin-log-message">{{ log.message }}</span>
                  </td>
                  <td class="admin-table-td">
                    <span class="admin-user">{{ log.userName || 'System' }}</span>
                  </td>
                  <td class="admin-table-td">
                    <span class="admin-ip">{{ log.ipAddress || 'N/A' }}</span>
                  </td>
                  <td class="admin-table-td admin-table-td-actions">
                    <button
                      class="admin-btn admin-btn-sm admin-btn-outline"
                      @click="viewLogDetails(log)"
                      title="View Details">
                      <i class="fas fa-eye"></i>
                    </button>
                  </td>
                </tr>
              </tbody>
            </table>

            <!-- Pagination -->
            <nav class="pagination is-centered" v-if="logs.totalPages > 1">
              <button
                class="pagination-previous"
                @click="changePage(logs.page - 1)"
                :disabled="logs.page <= 1">
                Previous
              </button>
              <button
                class="pagination-next"
                @click="changePage(logs.page + 1)"
                :disabled="logs.page >= logs.totalPages">
                Next
              </button>
              <ul class="pagination-list">
                <li v-for="page in visiblePages" :key="page">
                  <button
                    class="pagination-link"
                    :class="{ 'is-current': page === logs.page }"
                    @click="changePage(page)">
                    {{ page }}
                  </button>
                </li>
              </ul>
            </nav>
          </div>
        </div>
      </div>
    </div>
    
    <!-- Statistics Tab -->
    <div v-if="activeTab === 'stats'" class="admin-tab-content">
      <!-- Real-time Metrics Cards -->
      <div class="admin-stats-grid">
        <div class="admin-stat-card admin-stat-card-primary">
          <div class="admin-stat-icon">
            <i class="fas fa-list"></i>
          </div>
          <div class="admin-stat-content">
            <div class="admin-stat-value">{{ stats.totalLogs || 0 }}</div>
            <div class="admin-stat-label">Total Logs (7 days)</div>
          </div>
        </div>

        <div class="admin-stat-card admin-stat-card-danger">
          <div class="admin-stat-icon">
            <i class="fas fa-exclamation-triangle"></i>
          </div>
          <div class="admin-stat-content">
            <div class="admin-stat-value">{{ stats.errorCount || 0 }}</div>
            <div class="admin-stat-label">Total Errors</div>
          </div>
        </div>

        <div class="admin-stat-card admin-stat-card-warning">
          <div class="admin-stat-icon">
            <i class="fas fa-exclamation-circle"></i>
          </div>
          <div class="admin-stat-content">
            <div class="admin-stat-value">{{ stats.warningCount || 0 }}</div>
            <div class="admin-stat-label">Warnings</div>
          </div>
        </div>

        <div class="admin-stat-card admin-stat-card-info">
          <div class="admin-stat-icon">
            <i class="fas fa-info-circle"></i>
          </div>
          <div class="admin-stat-content">
            <div class="admin-stat-value">{{ stats.infoCount || 0 }}</div>
            <div class="admin-stat-label">Info Logs</div>
          </div>
        </div>
      </div>

      <!-- Additional Stats Row -->
      <div class="admin-stats-grid">
        <div class="admin-stat-card admin-stat-card-warning">
          <div class="admin-stat-icon">
            <i class="fas fa-users"></i>
          </div>
          <div class="admin-stat-content">
            <div class="admin-stat-value">{{ stats.uniqueUsers || 0 }}</div>
            <div class="admin-stat-label">Unique Users</div>
          </div>
        </div>

        <div class="admin-stat-card admin-stat-card-success">
          <div class="admin-stat-icon">
            <i class="fas fa-globe"></i>
          </div>
          <div class="admin-stat-content">
            <div class="admin-stat-value">{{ stats.uniqueIpAddresses || 0 }}</div>
            <div class="admin-stat-label">Unique IP Addresses</div>
          </div>
        </div>
      </div>

      <!-- Charts Section -->
      <div class="admin-charts-grid">
        <div class="admin-card">
          <div class="admin-card-header">
            <h3 class="admin-card-title">
              <i class="fas fa-chart-line"></i>
              Log Activity Trends
            </h3>
          </div>
          <div class="admin-card-body">
            <div v-if="statsLoading" class="admin-loading-center">
              <i class="fas fa-spinner fa-spin"></i>
              <p>Loading chart data...</p>
            </div>
            <div v-else class="admin-chart-container">
              <canvas id="logTrendsChart" width="400" height="200"></canvas>
            </div>
          </div>
        </div>

        <div class="admin-card">
          <div class="admin-card-header">
            <h3 class="admin-card-title">
              <i class="fas fa-chart-pie"></i>
              Log Levels Distribution
            </h3>
          </div>
          <div class="admin-card-body">
            <div v-if="statsLoading" class="admin-loading-center">
              <i class="fas fa-spinner fa-spin"></i>
              <p>Loading chart data...</p>
            </div>
            <div v-else class="admin-chart-container">
              <canvas id="logLevelsChart" width="400" height="200"></canvas>
            </div>
          </div>
        </div>
      </div>

      <!-- Top Categories and Recent Errors -->
      <div class="columns">
        <div class="column is-6">
          <div class="admin-card">
            <div class="admin-card-header">
              <h3 class="admin-card-title">
                <i class="fas fa-tags"></i>
                Top Categories
              </h3>
            </div>
            <div class="admin-card-body">
              <div v-if="statsLoading" class="admin-loading-center">
                <i class="fas fa-spinner fa-spin"></i>
                <p>Loading categories...</p>
              </div>
              <div v-else-if="stats.topCategories && stats.topCategories.length > 0">
                <div v-for="category in stats.topCategories" :key="category.category" class="level mb-3">
                  <div class="level-left">
                    <div class="level-item">
                      <span class="tag is-info">{{ category.category }}</span>
                    </div>
                  </div>
                  <div class="level-right">
                    <div class="level-item">
                      <span class="title is-5" style="color: var(--admin-text);">{{ category.count }}</span>
                    </div>
                  </div>
                </div>
              </div>
              <div v-else class="has-text-centered has-text-grey">
                <p>No category data available</p>
              </div>
            </div>
          </div>
        </div>

        <div class="column is-6">
          <div class="admin-card">
            <div class="admin-card-header">
              <h3 class="admin-card-title">
                <i class="fas fa-exclamation-triangle"></i>
                Recent Errors
              </h3>
            </div>
            <div class="admin-card-body">
              <div v-if="statsLoading" class="admin-loading-center">
                <i class="fas fa-spinner fa-spin"></i>
                <p>Loading errors...</p>
              </div>
              <div v-else-if="stats.recentErrors && stats.recentErrors.length > 0" class="recent-errors-list">
                <div v-for="error in stats.recentErrors" :key="error.timestamp" class="recent-error-item">
                  <div class="error-icon">
                    <i class="fas fa-exclamation-triangle"></i>
                  </div>
                  <div class="error-content">
                    <div class="error-message">{{ error.message }}</div>
                    <div class="error-meta">
                      <span class="error-category">
                        <i class="fas fa-tag"></i>
                        {{ error.category }}
                      </span>
                      <span class="error-time">
                        <i class="fas fa-clock"></i>
                        {{ formatDateTime(error.timestamp) }}
                      </span>
                      <span v-if="error.ipAddress" class="error-ip">
                        <i class="fas fa-globe"></i>
                        {{ error.ipAddress }}
                      </span>
                    </div>
                  </div>
                </div>
              </div>
              <div v-else class="has-text-centered has-text-grey">
                <p>No recent errors</p>
              </div>
            </div>
          </div>
        </div>
      </div>

    </div>

    <!-- Log Details Modal -->
    <div class="modal" :class="{ 'is-active': showLogModal }">
      <div class="modal-background" @click="showLogModal = false"></div>
      <div class="modal-card">
        <header class="modal-card-head">
          <p class="modal-card-title">Log Details</p>
          <button class="delete" @click="showLogModal = false"></button>
        </header>
        <section class="modal-card-body" v-if="selectedLog">
          <div class="field">
            <label class="label">Timestamp</label>
            <p>{{ formatDateTime(selectedLog.timestamp) }}</p>
          </div>
          <div class="field">
            <label class="label">Level</label>
            <span class="tag" :class="getLogLevelClass(selectedLog.level)">{{ selectedLog.level }}</span>
          </div>
          <div class="field">
            <label class="label">Category</label>
            <p>{{ selectedLog.category }}</p>
          </div>
          <div class="field">
            <label class="label">Message</label>
            <p>{{ selectedLog.message }}</p>
          </div>
          <div class="field" v-if="selectedLog.userName">
            <label class="label">User</label>
            <p>{{ selectedLog.userName }} ({{ selectedLog.userEmail }})</p>
          </div>
          <div class="field" v-if="selectedLog.entityId">
            <label class="label">Entity</label>
            <p>{{ selectedLog.entityType }}: {{ selectedLog.entityId }}</p>
          </div>
          <div class="field" v-if="selectedLog.ipAddress">
            <label class="label">IP Address</label>
            <p>{{ selectedLog.ipAddress }}</p>
          </div>
          <div class="field" v-if="selectedLog.userAgent">
            <label class="label">User Agent</label>
            <p class="is-size-7">{{ selectedLog.userAgent }}</p>
          </div>
          <div class="field" v-if="selectedLog.additionalData">
            <label class="label">Additional Data</label>
            <pre class="has-background-light p-3">{{ formatAdditionalData(selectedLog.additionalData) }}</pre>
          </div>
        </section>
        <footer class="modal-card-foot">
          <button class="button" @click="showLogModal = false">Close</button>
        </footer>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, onUnmounted, computed, nextTick, watch } from 'vue';
import { securityService } from '@/admin/services/security';
import { logsService } from '@/admin/services/logs';
import { debounce } from 'lodash';
import { useLogging } from '@/composables/useLogging';
import { useToast } from '@/composables/useToast';
import Chart from 'chart.js/auto';

// Logging
const {
  logPageView,
  logUserAction,
  logError,
  logCriticalAction,
  LOG_CATEGORIES,
  ACTION_TYPES
} = useLogging();

// Toast notifications
const { showToast } = useToast();

// Active tab
const activeTab = ref('logs');

// Watch for tab changes to initialize charts
watch(activeTab, async (newTab) => {
  if (newTab === 'stats' && stats.value && Object.keys(stats.value).length > 0) {
    await nextTick();
    setTimeout(() => {
      initCharts();
    }, 100);
  }
});

// Loading states
const loading = ref(false);

// Real-time updates
const autoRefresh = ref(false);
const refreshInterval = ref(null);
const refreshRate = ref(30000); // 30 seconds
const statsLoading = ref(false);


// Data
const logs = ref({
  data: [],
  totalCount: 0,
  page: 1,
  pageSize: 20,
  totalPages: 1
});
const stats = ref({});
const logLevels = ref([]);
const logCategories = ref([]);
const selectedLog = ref(null);
const showLogModal = ref(false);

// Chart instances
const trendsChart = ref(null);
const levelsChart = ref(null);



// Filters
const logFilters = ref({
  level: '',
  category: '',
  search: '',
  userEmail: '',
  ipAddress: '',
  fromDate: '',
  toDate: '',
  fromTime: '',
  toTime: ''
});

// Computed
const visiblePages = computed(() => {
  const pages = [];
  const start = Math.max(1, logs.value.page - 2);
  const end = Math.min(logs.value.totalPages, logs.value.page + 2);

  for (let i = start; i <= end; i++) {
    pages.push(i);
  }

  return pages;
});

// Methods
const loadLogs = async () => {
  loading.value = true;
  try {
    // Комбінуємо дату і час для більш точного фільтрування
    const filterParams = {
      page: logs.value.page,
      pageSize: logs.value.pageSize,
      sortBy: 'Timestamp',
      sortOrder: 'desc',
      level: logFilters.value.level,
      category: logFilters.value.category,
      search: logFilters.value.search,
      userEmail: logFilters.value.userEmail,
      ipAddress: logFilters.value.ipAddress,
      fromDate: logFilters.value.fromDate && logFilters.value.fromTime
        ? `${logFilters.value.fromDate}T${logFilters.value.fromTime}:00`
        : logFilters.value.fromDate,
      toDate: logFilters.value.toDate && logFilters.value.toTime
        ? `${logFilters.value.toDate}T${logFilters.value.toTime}:59`
        : logFilters.value.toDate
    };

    const response = await securityService.getLogsWithFilters(filterParams);
    logs.value.data = response.items || response.data || [];
    logs.value.totalCount = response.totalCount || response.totalItems || 0;
    logs.value.totalPages = response.totalPages || Math.ceil(logs.value.totalCount / logs.value.pageSize);
  } catch (error) {
    console.error('Error loading logs:', error);
    logs.value.data = [];
  } finally {
    loading.value = false;
  }
};

const loadStats = async () => {
  statsLoading.value = true;
  try {
    // Отримуємо статистику за останні 7 днів
    const fromDate = new Date(Date.now() - 7 * 24 * 60 * 60 * 1000).toISOString();
    const toDate = new Date().toISOString();

    const response = await securityService.getStatistics({
      fromDate: fromDate,
      toDate: toDate
    });

    stats.value = response.data || response;
    console.log('📊 Loaded stats:', stats.value);

    // Ініціалізуємо графіки після завантаження даних
    await nextTick();
    initCharts();
  } catch (error) {
    console.error('Error loading stats:', error);
    // Fallback до порожніх даних
    stats.value = {
      totalLogs: 0,
      errorCount: 0,
      warningCount: 0,
      infoCount: 0,
      uniqueUsers: 0,
      uniqueIpAddresses: 0,
      topCategories: [],
      recentErrors: [],
      logsByLevel: {},
      logsByCategory: {},
      logsByDay: {},
      logsByHour: {}
    };
  } finally {
    statsLoading.value = false;
  }
};

const loadLogLevels = async () => {
  try {
    const response = await logsService.getLogLevels();
    logLevels.value = response.data;
  } catch (error) {
    console.error('Error loading log levels:', error);
  }
};

const loadLogCategories = async () => {
  try {
    const response = await logsService.getLogCategories();
    logCategories.value = response.data;
  } catch (error) {
    console.error('Error loading log categories:', error);
  }
};

const refreshData = async () => {
  // Логуємо ручне оновлення даних
  await logUserAction(LOG_CATEGORIES.ADMIN_ACTIONS, ACTION_TYPES.READ, null, 'SecurityLogs', {
    action: 'manual_refresh_security_data',
    activeTab: activeTab.value,
    timestamp: new Date().toISOString()
  });

  await Promise.all([
    loadLogs(),
    activeTab.value === 'stats' ? loadStats() : Promise.resolve()
  ]);

  // Ініціалізуємо графіки після завантаження даних, якщо ми на вкладці статистики
  if (activeTab.value === 'stats') {
    await nextTick();
    initCharts();
  }
};

// Real-time update methods
const toggleAutoRefresh = () => {
  if (autoRefresh.value) {
    startAutoRefresh();
  } else {
    stopAutoRefresh();
  }
};

const startAutoRefresh = () => {
  if (refreshInterval.value) {
    clearInterval(refreshInterval.value);
  }

  refreshInterval.value = setInterval(async () => {
    await refreshData();
  }, refreshRate.value);

  console.log(`Auto-refresh started with ${refreshRate.value / 1000}s interval`);
};

const stopAutoRefresh = () => {
  if (refreshInterval.value) {
    clearInterval(refreshInterval.value);
    refreshInterval.value = null;
  }
  console.log('Auto-refresh stopped');
};

const updateRefreshRate = () => {
  if (autoRefresh.value) {
    stopAutoRefresh();
    startAutoRefresh();
  }
};

const changePage = (page) => {
  logs.value.page = page;
  loadLogs();
};

const clearFilters = async () => {
  // Логуємо очищення фільтрів
  await logUserAction(LOG_CATEGORIES.ADMIN_ACTIONS, ACTION_TYPES.UPDATE, null, 'SecurityFilters', {
    action: 'clear_security_filters',
    previousFilters: { ...logFilters.value },
    timestamp: new Date().toISOString()
  });

  logFilters.value = {
    level: '',
    category: '',
    search: '',
    userEmail: '',
    ipAddress: '',
    fromDate: '',
    toDate: '',
    fromTime: '',
    toTime: ''
  };
  logs.value.page = 1;
  loadLogs();

  // Показуємо успішний тост
  showToast('Filters have been cleared successfully', 'success');
};

// Debounced search
const debouncedLoadLogs = debounce(loadLogs, 300);

// Export logs
const exportLogs = async () => {
  // Логуємо експорт логів
  await logCriticalAction(LOG_CATEGORIES.ADMIN_ACTIONS, ACTION_TYPES.READ, null, 'SecurityLogs', {
    action: 'export_security_logs',
    filters: { ...logFilters.value },
    format: 'csv',
    timestamp: new Date().toISOString()
  });

  try {
    await securityService.exportLogs(logFilters.value, 'csv');

    // Логуємо успішний експорт
    await logUserAction(LOG_CATEGORIES.ADMIN_ACTIONS, 'EXPORT_SUCCESS', null, 'SecurityLogs', {
      action: 'security_logs_exported_successfully',
      filters: { ...logFilters.value },
      format: 'csv'
    });

    // Показуємо успішний тост
    showToast('Security logs have been exported successfully', 'success');
  } catch (error) {
    console.error('Error exporting logs:', error);

    // Логуємо помилку експорту
    await logError(LOG_CATEGORIES.ADMIN_ACTIONS, error, {
      action: 'export_security_logs_failed',
      filters: { ...logFilters.value }
    });

    // Показуємо помилку в тості
    showToast('Failed to export security logs. Please try again.', 'error');
  }
};

const viewLogDetails = async (log) => {
  // Логуємо перегляд деталей логу
  await logUserAction(LOG_CATEGORIES.ADMIN_ACTIONS, ACTION_TYPES.READ, log.id, 'SecurityLog', {
    action: 'view_log_details',
    logId: log.id,
    logLevel: log.level,
    logCategory: log.category,
    timestamp: new Date().toISOString()
  });

  selectedLog.value = log;
  showLogModal.value = true;
};



const formatDateTime = (date) => {
  return new Date(date).toLocaleString();
};

const formatDateRange = () => {
  if (!stats.value.dateRange) return 'N/A';
  const from = new Date(stats.value.dateRange.from).toLocaleDateString();
  const to = new Date(stats.value.dateRange.to).toLocaleDateString();
  return `${from} - ${to}`;
};

const formatLastUpdated = () => {
  return new Date().toLocaleString();
};

const formatAdditionalData = (data) => {
  try {
    return JSON.stringify(JSON.parse(data), null, 2);
  } catch {
    return data;
  }
};

const getLogLevelClass = (level) => {
  switch (level?.toUpperCase()) {
    case 'CRITICAL': return 'is-danger';
    case 'ERROR': return 'is-danger';
    case 'WARNING': return 'is-warning';
    case 'INFO': return 'is-info';
    default: return 'is-light';
  }
};

const getLogLevelBadgeClass = (level) => {
  switch (level?.toUpperCase()) {
    case 'CRITICAL': return 'admin-badge-danger';
    case 'ERROR': return 'admin-badge-danger';
    case 'WARNING': return 'admin-badge-warning';
    case 'INFO': return 'admin-badge-info';
    case 'DEBUG': return 'admin-badge-secondary';
    default: return 'admin-badge-secondary';
  }
};

// Chart initialization functions
const initCharts = () => {
  if (!stats.value || statsLoading.value) {
    console.log('🚫 Cannot init charts - no stats or still loading:', { stats: stats.value, loading: statsLoading.value });
    return;
  }

  console.log('📊 Initializing charts with stats:', stats.value);

  setTimeout(() => {
    initTrendsChart();
    initLevelsChart();
  }, 100);
};

const initTrendsChart = () => {
  const canvas = document.getElementById('logTrendsChart');
  if (!canvas) {
    console.log('🚫 Trends chart canvas not found');
    return;
  }
  if (!stats.value.logsByDay) {
    console.log('🚫 No logsByDay data:', stats.value);
    return;
  }

  console.log('📈 Initializing trends chart with data:', stats.value.logsByDay);

  // Destroy existing chart
  if (trendsChart.value) {
    trendsChart.value.destroy();
  }

  const ctx = canvas.getContext('2d');
  const logsByDay = stats.value.logsByDay || {};

  // Prepare data for the last 7 days
  const days = [];
  const data = [];

  for (let i = 6; i >= 0; i--) {
    const date = new Date();
    date.setDate(date.getDate() - i);
    const dateStr = date.toISOString().split('T')[0];
    days.push(date.toLocaleDateString('uk-UA', { month: 'short', day: 'numeric' }));
    data.push(logsByDay[dateStr] || 0);
  }

  trendsChart.value = new Chart(ctx, {
    type: 'line',
    data: {
      labels: days,
      datasets: [
        {
          label: 'Total Logs',
          data: data,
          borderColor: 'rgb(54, 162, 235)',
          backgroundColor: 'rgba(54, 162, 235, 0.1)',
          tension: 0.1,
          fill: true
        }
      ]
    },
    options: {
      responsive: true,
      maintainAspectRatio: false,
      plugins: {
        legend: {
          position: 'top',
        },
        title: {
          display: false
        }
      },
      scales: {
        y: {
          beginAtZero: true,
          grid: {
            color: 'rgba(0, 0, 0, 0.1)'
          }
        },
        x: {
          grid: {
            color: 'rgba(0, 0, 0, 0.1)'
          }
        }
      }
    }
  });
};

const initLevelsChart = () => {
  const canvas = document.getElementById('logLevelsChart');
  if (!canvas) {
    console.log('🚫 Levels chart canvas not found');
    return;
  }
  if (!stats.value.logsByLevel) {
    console.log('🚫 No logsByLevel data:', stats.value);
    return;
  }

  console.log('🥧 Initializing levels chart with data:', stats.value.logsByLevel);

  // Destroy existing chart
  if (levelsChart.value) {
    levelsChart.value.destroy();
  }

  const ctx = canvas.getContext('2d');
  const logsByLevel = stats.value.logsByLevel || {};

  const labels = Object.keys(logsByLevel);
  const data = Object.values(logsByLevel);
  const colors = labels.map(level => {
    switch (level.toUpperCase()) {
      case 'ERROR':
      case 'CRITICAL':
        return 'rgba(255, 99, 132, 0.8)';
      case 'WARNING':
        return 'rgba(255, 205, 86, 0.8)';
      case 'INFO':
        return 'rgba(54, 162, 235, 0.8)';
      case 'DEBUG':
        return 'rgba(153, 102, 255, 0.8)';
      default:
        return 'rgba(201, 203, 207, 0.8)';
    }
  });

  levelsChart.value = new Chart(ctx, {
    type: 'doughnut',
    data: {
      labels: labels,
      datasets: [{
        data: data,
        backgroundColor: colors,
        borderColor: colors.map(color => color.replace('0.8', '1')),
        borderWidth: 2
      }]
    },
    options: {
      responsive: true,
      maintainAspectRatio: false,
      plugins: {
        legend: {
          position: 'bottom',
        },
        title: {
          display: false
        }
      }
    }
  });
};



onMounted(async () => {
  // Логуємо перегляд сторінки Security & Logs
  await logPageView('Security & Logs', {
    timestamp: new Date().toISOString()
  });

  await Promise.all([
    loadLogLevels(),
    loadLogCategories(),
    loadLogs(),
    loadStats()
  ]);
});

onUnmounted(() => {
  // Зупиняємо auto-refresh при виході зі сторінки
  stopAutoRefresh();

  // Знищуємо графіки
  if (trendsChart.value) {
    trendsChart.value.destroy();
  }
  if (levelsChart.value) {
    levelsChart.value.destroy();
  }
});
</script>

<style scoped>
.admin-security {
  padding: 1rem;
}

/* Import admin styles */
@import '@/assets/css/admin/admin.css';

.admin-security {
  padding: 0;
}

.admin-page-subtitle {
  color: var(--admin-text-muted);
  font-size: 0.875rem;
  margin-top: 0.25rem;
}

.admin-heading-icon {
  margin-right: 0.5rem;
  color: var(--admin-primary);
}

.admin-controls-group {
  display: flex;
  align-items: center;
  gap: 1rem;
}

.admin-control {
  display: flex;
  align-items: center;
}

.admin-checkbox {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  cursor: pointer;
}

.admin-checkbox input[type="checkbox"] {
  margin: 0;
}

.admin-checkbox-label {
  font-size: 0.875rem;
  color: var(--admin-text);
}

.admin-select-sm {
  font-size: 0.875rem;
  padding: 0.375rem 0.75rem;
}

/* Stats Grid */
.admin-stats-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 1.5rem;
  margin-bottom: 2rem;
}

.admin-stat-card {
  background: var(--admin-card-bg);
  border: 1px solid var(--admin-border);
  border-radius: var(--admin-border-radius);
  padding: 1.5rem;
  display: flex;
  align-items: center;
  gap: 1rem;
  transition: all 0.2s ease;
}

.admin-stat-card:hover {
  transform: translateY(-2px);
  box-shadow: var(--admin-shadow-lg);
}

.admin-stat-card-primary {
  border-left: 4px solid var(--admin-primary);
}

.admin-stat-card-danger {
  border-left: 4px solid var(--admin-danger);
}

.admin-stat-card-warning {
  border-left: 4px solid var(--admin-warning);
}

.admin-stat-card-success {
  border-left: 4px solid var(--admin-success);
}

.admin-stat-card-info {
  border-left: 4px solid var(--admin-info);
}

.admin-stat-icon {
  width: 3rem;
  height: 3rem;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 1.25rem;
  color: white;
}

.admin-stat-card-primary .admin-stat-icon {
  background: var(--admin-primary);
}

.admin-stat-card-danger .admin-stat-icon {
  background: var(--admin-danger);
}

.admin-stat-card-warning .admin-stat-icon {
  background: var(--admin-warning);
}

.admin-stat-card-success .admin-stat-icon {
  background: var(--admin-success);
}

.admin-stat-card-info .admin-stat-icon {
  background: var(--admin-info);
}

.admin-stat-content {
  flex: 1;
}

.admin-stat-value {
  font-size: 2rem;
  font-weight: 700;
  color: var(--admin-text);
  line-height: 1;
}

.admin-stat-label {
  font-size: 0.875rem;
  color: var(--admin-text-muted);
  margin-top: 0.25rem;
}

/* Filters */
.admin-filters {
  background: var(--admin-bg-light);
  border: 1px solid var(--admin-border);
  border-radius: var(--admin-border-radius);
  padding: 1.5rem;
  margin-bottom: 1.5rem;
}

.admin-filters-row {
  display: flex;
  flex-wrap: wrap;
  gap: 1rem;
  align-items: end;
}

.admin-filter-group {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
  min-width: 150px;
}

.admin-filter-group-wide {
  flex: 1;
  min-width: 200px;
}

.admin-filter-actions {
  display: flex;
  gap: 0.75rem;
  margin-left: auto;
}

/* Table Styles */
.admin-table-container {
  background: var(--admin-card-bg);
  border: 1px solid var(--admin-border);
  border-radius: var(--admin-border-radius);
  overflow: hidden;
}

.admin-table {
  width: 100%;
  border-collapse: collapse;
}

.admin-table-header {
  background: var(--admin-bg-light);
}

.admin-table-th {
  padding: 1rem;
  text-align: left;
  font-weight: 600;
  color: var(--admin-text);
  border-bottom: 1px solid var(--admin-border);
}

.admin-table-th-actions {
  width: 80px;
  text-align: center;
}

.admin-table-row {
  transition: background-color 0.2s ease;
}

.admin-table-row:hover {
  background: var(--admin-bg-light);
}

.admin-table-td {
  padding: 1rem;
  border-bottom: 1px solid var(--admin-border-light);
  vertical-align: middle;
}

.admin-table-td-actions {
  text-align: center;
}

.admin-timestamp {
  font-family: var(--admin-font-mono);
  font-size: 0.875rem;
  color: var(--admin-text-muted);
}

.admin-category {
  font-weight: 500;
  color: var(--admin-text);
}

.admin-log-message {
  max-width: 300px;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  color: var(--admin-text);
}

.admin-user {
  font-weight: 500;
  color: var(--admin-text);
}

.admin-ip {
  font-family: var(--admin-font-mono);
  font-size: 0.875rem;
  color: var(--admin-text-muted);
}

/* Loading and Empty States */
.admin-loading {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 3rem;
  color: var(--admin-text-muted);
}

.admin-loading-spinner {
  font-size: 2rem;
  margin-bottom: 1rem;
}

.admin-loading-text {
  font-size: 0.875rem;
}

.admin-empty-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 3rem;
  text-align: center;
}

.admin-empty-icon {
  font-size: 3rem;
  color: var(--admin-text-muted);
  margin-bottom: 1rem;
}

.admin-empty-title {
  font-size: 1.25rem;
  font-weight: 600;
  color: var(--admin-text);
  margin-bottom: 0.5rem;
}

.admin-empty-description {
  color: var(--admin-text-muted);
  font-size: 0.875rem;
}

/* Charts */
.admin-charts-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(400px, 1fr));
  gap: 1.5rem;
  margin-bottom: 2rem;
}

.admin-chart-container {
  position: relative;
  height: 300px;
  width: 100%;
}

.admin-loading-center {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  height: 300px;
  color: var(--admin-text-muted);
}

.admin-loading-center i {
  font-size: 2rem;
  margin-bottom: 1rem;
}

/* Recent Errors Styles */
.recent-errors-list {
  display: flex;
  flex-direction: column;
  gap: 1rem;
}

.recent-error-item {
  display: flex;
  align-items: flex-start;
  gap: 1rem;
  padding: 1rem;
  background: var(--admin-bg-light);
  border: 1px solid var(--admin-border);
  border-radius: var(--admin-border-radius);
  border-left: 4px solid var(--admin-danger);
  transition: all 0.2s ease;
}

.recent-error-item:hover {
  background: var(--admin-card-bg);
  box-shadow: var(--admin-shadow-sm);
}

.error-icon {
  flex-shrink: 0;
  width: 2.5rem;
  height: 2.5rem;
  background: var(--admin-danger);
  color: white;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 1rem;
}

.error-content {
  flex: 1;
  min-width: 0;
}

.error-message {
  font-weight: 600;
  color: var(--admin-text);
  margin-bottom: 0.5rem;
  line-height: 1.4;
  word-break: break-word;
}

.error-meta {
  display: flex;
  flex-wrap: wrap;
  gap: 1rem;
  font-size: 0.875rem;
  color: var(--admin-text-muted);
}

.error-category,
.error-time,
.error-ip {
  display: flex;
  align-items: center;
  gap: 0.25rem;
}

.error-category i {
  color: var(--admin-primary);
}

.error-time i {
  color: var(--admin-warning);
}

.error-ip i {
  color: var(--admin-info);
}

/* Badge Styles */
.admin-badge-danger {
  background: var(--admin-danger);
  color: white;
}

.admin-badge-warning {
  background: var(--admin-warning);
  color: white;
}

.admin-badge-info {
  background: var(--admin-info);
  color: white;
}

.admin-badge-secondary {
  background: var(--admin-secondary);
  color: white;
}

/* Modal and Pre Styles */
.modal-card {
  max-width: 800px;
}

.modal-card-body {
  max-height: 70vh;
  overflow-y: auto;
}

pre {
  max-height: 200px;
  overflow-y: auto;
  font-size: 0.875rem;
  background: var(--admin-bg-light);
  border: 1px solid var(--admin-border);
  border-radius: var(--admin-border-radius);
  padding: 1rem;
}

/* Responsive */
@media (max-width: 768px) {
  .admin-stats-grid {
    grid-template-columns: 1fr;
  }

  .admin-filters-row {
    flex-direction: column;
    align-items: stretch;
  }

  .admin-filter-actions {
    margin-left: 0;
    justify-content: flex-start;
  }

  .admin-controls-group {
    flex-direction: column;
    align-items: stretch;
    gap: 0.75rem;
  }

  .error-meta {
    flex-direction: column;
    gap: 0.5rem;
  }

  .recent-error-item {
    flex-direction: column;
    text-align: center;
  }

  .error-icon {
    align-self: center;
  }
}
</style>
