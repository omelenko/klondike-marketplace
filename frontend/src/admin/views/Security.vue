<template>
  <div class="admin-security">
    <!-- Page Header -->
    <div class="admin-page-header">
      <div class="admin-page-title">
        <h1 class="admin-page-heading">
          <i class="fas fa-shield-alt admin-heading-icon"></i>
          Security & Logs
        </h1>
        <p class="admin-page-subtitle">Monitor system security, user activities, and application logs</p>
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
        <button
          class="admin-tab"
          :class="{ 'admin-tab-active': activeTab === 'settings' }"
          @click="activeTab = 'settings'">
          <i class="fas fa-shield-alt"></i>
          <span>Security Settings</span>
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
            <div class="admin-stat-label">Total Logs</div>
          </div>
        </div>

        <div class="admin-stat-card admin-stat-card-danger">
          <div class="admin-stat-icon">
            <i class="fas fa-exclamation-triangle"></i>
          </div>
          <div class="admin-stat-content">
            <div class="admin-stat-value">{{ stats.logsByLevel?.ERROR || 0 }}</div>
            <div class="admin-stat-label">Errors Today</div>
          </div>
        </div>

        <div class="admin-stat-card admin-stat-card-warning">
          <div class="admin-stat-icon">
            <i class="fas fa-shield-alt"></i>
          </div>
          <div class="admin-stat-content">
            <div class="admin-stat-value">{{ stats.securityEvents || 0 }}</div>
            <div class="admin-stat-label">Security Events</div>
          </div>
        </div>

        <div class="admin-stat-card admin-stat-card-success">
          <div class="admin-stat-icon">
            <i class="fas fa-users"></i>
          </div>
          <div class="admin-stat-content">
            <div class="admin-stat-value">{{ stats.activeUsers || 0 }}</div>
            <div class="admin-stat-label">Active Users</div>
          </div>
        </div>
      </div>

      <div class="columns">
        <div class="column is-6">
          <div class="card">
            <div class="card-header">
              <p class="card-header-title">
                <span class="icon">
                  <i class="fas fa-chart-pie"></i>
                </span>
                Log Distribution
              </p>
            </div>
            <div class="card-content">
              <div v-if="statsLoading" class="has-text-centered">
                <span class="icon is-large">
                  <i class="fas fa-spinner fa-pulse fa-2x"></i>
                </span>
                <p>Loading statistics...</p>
              </div>
              <div v-else>
                <div class="field">
                  <label class="label">Total Logs</label>
                  <p class="title is-4">{{ stats.totalLogs || 0 }}</p>
                </div>
                <div class="field">
                  <label class="label">Date Range</label>
                  <p class="subtitle is-6">{{ formatDateRange() }}</p>
                </div>
                <div class="field">
                  <label class="label">Last Updated</label>
                  <p class="subtitle is-6">{{ formatLastUpdated() }}</p>
                </div>
              </div>
            </div>
          </div>
        </div>

        <div class="column is-6">
          <div class="card">
            <div class="card-header">
              <p class="card-header-title">Logs by Level</p>
            </div>
            <div class="card-content">
              <div v-if="statsLoading" class="has-text-centered">
                <span class="icon is-large">
                  <i class="fas fa-spinner fa-pulse fa-2x"></i>
                </span>
              </div>
              <div v-else>
                <div v-for="(count, level) in stats.logsByLevel" :key="level" class="field">
                  <div class="level">
                    <div class="level-left">
                      <div class="level-item">
                        <span class="tag" :class="getLogLevelClass(level)">{{ level }}</span>
                      </div>
                    </div>
                    <div class="level-right">
                      <div class="level-item">
                        <span class="title is-5">{{ count }}</span>
                      </div>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <div class="columns">
        <div class="column is-12">
          <div class="card">
            <div class="card-header">
              <p class="card-header-title">Logs by Category</p>
            </div>
            <div class="card-content">
              <div v-if="statsLoading" class="has-text-centered">
                <span class="icon is-large">
                  <i class="fas fa-spinner fa-pulse fa-2x"></i>
                </span>
              </div>
              <div v-else class="columns is-multiline">
                <div v-for="(count, category) in stats.logsByCategory" :key="category" class="column is-3">
                  <div class="box has-text-centered">
                    <p class="title is-4">{{ count }}</p>
                    <p class="subtitle is-6">{{ category }}</p>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    
    <!-- Security Settings -->
    <div v-if="activeTab === 'settings'" class="security-content">
      <div class="card">
        <div class="card-header">
          <p class="card-header-title">Security Settings</p>
        </div>
        <div class="card-content">
          <div class="field">
            <label class="label">Log Retention Period (days)</label>
            <div class="control">
              <input class="input" type="number" v-model="securitySettings.logRetentionDays" min="1" max="365">
            </div>
            <p class="help">Logs older than this will be automatically deleted</p>
          </div>

          <div class="field">
            <div class="control">
              <label class="checkbox">
                <input type="checkbox" v-model="securitySettings.enableAuditLogging">
                Enable detailed audit logging
              </label>
            </div>
          </div>

          <div class="field">
            <div class="control">
              <label class="checkbox">
                <input type="checkbox" v-model="securitySettings.enableSecurityAlerts">
                Enable security alerts
              </label>
            </div>
          </div>

          <div class="field">
            <div class="control">
              <button class="button is-primary" @click="saveSecuritySettings" :class="{ 'is-loading': savingSettings }">
                <span class="icon"><i class="fas fa-save"></i></span>
                <span>Save Settings</span>
              </button>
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
import { ref, onMounted, onUnmounted, computed } from 'vue';
import { securityService } from '@/admin/services/security';
import { logsService } from '@/admin/services/logs';
import { debounce } from 'lodash';
import { useLogging } from '@/composables/useLogging';
import { useToast } from '@/composables/useToast';

// Logging
const {
  logPageView,
  logUserAction,
  LOG_CATEGORIES,
  ACTION_TYPES
} = useLogging();

// Toast notifications
const { showToast } = useToast();

// Active tab
const activeTab = ref('logs');

// Loading states
const loading = ref(false);

// Real-time updates
const autoRefresh = ref(false);
const refreshInterval = ref(null);
const refreshRate = ref(30000); // 30 seconds
const statsLoading = ref(false);
const savingSettings = ref(false);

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

const securitySettings = ref({
  logRetentionDays: 30,
  enableAuditLogging: true,
  enableSecurityAlerts: true
});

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
    const response = await logsService.getLogStats();
    stats.value = response.data;
  } catch (error) {
    console.error('Error loading stats:', error);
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

const saveSecuritySettings = async () => {
  savingSettings.value = true;
  try {
    // This would be implemented when we have a proper security settings API
    console.log('Saving security settings:', securitySettings.value);
    alert('Security settings saved successfully!');
  } catch (error) {
    console.error('Error saving security settings:', error);
    alert('Error saving security settings. Please try again.');
  } finally {
    savingSettings.value = false;
  }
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

onMounted(async () => {
  // Логуємо перегляд сторінки Security & Logs
  await logPageView('Security & Logs', {
    timestamp: new Date().toISOString()
  });

  await Promise.all([
    loadLogLevels(),
    loadLogCategories(),
    loadLogs()
  ]);
});

onUnmounted(() => {
  // Зупиняємо auto-refresh при виході зі сторінки
  stopAutoRefresh();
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
}
</style>
