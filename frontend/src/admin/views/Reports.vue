<template>
  <div class="admin-reports">
    <h1 class="title">Reports & Analytics</h1>
    
    <!-- Date Range Selector -->
    <div class="box">
      <div class="columns">
        <div class="column is-3">
          <div class="field">
            <label class="label">Start Date</label>
            <div class="control">
              <input type="date" class="input" v-model="startDate">
            </div>
          </div>
        </div>
        <div class="column is-3">
          <div class="field">
            <label class="label">End Date</label>
            <div class="control">
              <input type="date" class="input" v-model="endDate">
            </div>
          </div>
        </div>
        <div class="column is-3">
          <div class="field">
            <label class="label">Report Type</label>
            <div class="control">
              <div class="select is-fullwidth">
                <select v-model="reportType">
                  <option value="sales">Sales Report</option>
                  <option value="products">Product Performance</option>
                  <option value="customers">Customer Analytics</option>
                </select>
              </div>
            </div>
          </div>
        </div>
        <div class="column is-3">
          <div class="field">
            <label class="label">&nbsp;</label>
            <div class="control">
              <button class="button is-primary is-fullwidth" @click="generateReport">
                Generate Report
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>
    
    <!-- Report Content -->
    <div class="box" v-if="reportGenerated">
      <h2 class="subtitle">{{ reportTitle }}</h2>
      
      <!-- Sales Report -->
      <div v-if="reportType === 'sales'" class="report-content">
        <div class="columns">
          <div class="column is-8">
            <div class="chart-container">
              <canvas ref="salesChart"></canvas>
            </div>
          </div>
          <div class="column is-4">
            <div class="summary-box">
              <div class="summary-item">
                <span class="summary-label">Total Sales:</span>
                <span class="summary-value">{{ formatCurrency(salesSummary.total) }}</span>
              </div>
              <div class="summary-item">
                <span class="summary-label">Average Order Value:</span>
                <span class="summary-value">{{ formatCurrency(salesSummary.averageOrder) }}</span>
              </div>
              <div class="summary-item">
                <span class="summary-label">Total Orders:</span>
                <span class="summary-value">{{ salesSummary.orderCount }}</span>
              </div>
              <div class="summary-item">
                <span class="summary-label">Conversion Rate:</span>
                <span class="summary-value">{{ salesSummary.conversionRate }}%</span>
              </div>
            </div>
          </div>
        </div>
      </div>
      
      <!-- Product Performance Report -->
      <div v-if="reportType === 'products'" class="report-content">
        <div class="table-container">
          <table class="table is-fullwidth">
            <thead>
              <tr>
                <th>Product</th>
                <th>Units Sold</th>
                <th>Revenue</th>
                <th>Profit</th>
                <th>Conversion Rate</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="(product, index) in productPerformance" :key="index">
                <td>{{ product.name }}</td>
                <td>{{ product.unitsSold }}</td>
                <td>{{ formatCurrency(product.revenue) }}</td>
                <td>{{ formatCurrency(product.profit) }}</td>
                <td>{{ product.conversionRate }}%</td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
      
      <!-- Customer Analytics Report -->
      <div v-if="reportType === 'customers'" class="report-content">
        <div class="columns">
          <div class="column is-6">
            <div class="chart-container">
              <canvas ref="customerChart"></canvas>
            </div>
          </div>
          <div class="column is-6">
            <div class="summary-box">
              <div class="summary-item">
                <span class="summary-label">New Customers:</span>
                <span class="summary-value">{{ customerAnalytics.newCustomers }}</span>
              </div>
              <div class="summary-item">
                <span class="summary-label">Returning Customers:</span>
                <span class="summary-value">{{ customerAnalytics.returningCustomers }}</span>
              </div>
              <div class="summary-item">
                <span class="summary-label">Average Lifetime Value:</span>
                <span class="summary-value">{{ formatCurrency(customerAnalytics.averageLifetimeValue) }}</span>
              </div>
              <div class="summary-item">
                <span class="summary-label">Churn Rate:</span>
                <span class="summary-value">{{ customerAnalytics.churnRate }}%</span>
              </div>
            </div>
          </div>
        </div>
      </div>
      
      <!-- Export Buttons -->
      <div class="buttons is-right mt-4">
        <button class="button is-info" @click="exportPDF">
          <span class="icon"><i class="fas fa-file-pdf"></i></span>
          <span>Export as PDF</span>
        </button>
        <button class="button is-success" @click="exportCSV">
          <span class="icon"><i class="fas fa-file-csv"></i></span>
          <span>Export as CSV</span>
        </button>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue';
import Chart from 'chart.js/auto';

// Date range
const startDate = ref(new Date(new Date().setMonth(new Date().getMonth() - 1)).toISOString().split('T')[0]);
const endDate = ref(new Date().toISOString().split('T')[0]);
const reportType = ref('sales');
const reportGenerated = ref(false);

// Chart references
const salesChart = ref(null);
const customerChart = ref(null);

// Mock data
const salesSummary = ref({
  total: 45678.90,
  averageOrder: 123.45,
  orderCount: 370,
  conversionRate: 3.2
});

const productPerformance = ref([
  { name: 'Product A', unitsSold: 120, revenue: 5980.00, profit: 2390.00, conversionRate: 4.5 },
  { name: 'Product B', unitsSold: 85, revenue: 4250.00, profit: 1700.00, conversionRate: 3.8 },
  { name: 'Product C', unitsSold: 210, revenue: 8400.00, profit: 3360.00, conversionRate: 5.2 },
  { name: 'Product D', unitsSold: 65, revenue: 3250.00, profit: 1300.00, conversionRate: 2.9 },
  { name: 'Product E', unitsSold: 150, revenue: 7500.00, profit: 3000.00, conversionRate: 4.1 }
]);

const customerAnalytics = ref({
  newCustomers: 120,
  returningCustomers: 250,
  averageLifetimeValue: 540.25,
  churnRate: 2.8
});

// Computed properties
const reportTitle = computed(() => {
  const typeLabels = {
    'sales': 'Sales Report',
    'products': 'Product Performance Report',
    'customers': 'Customer Analytics Report'
  };
  
  return `${typeLabels[reportType.value]} (${formatDate(startDate.value)} - ${formatDate(endDate.value)})`;
});

// Methods
const formatCurrency = (value) => {
  return new Intl.NumberFormat('en-US', {
    style: 'currency',
    currency: 'USD'
  }).format(value);
};

const formatDate = (dateString) => {
  const date = new Date(dateString);
  return new Intl.DateTimeFormat('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric'
  }).format(date);
};

const generateReport = () => {
  reportGenerated.value = true;
  
  // Wait for DOM update before rendering charts
  setTimeout(() => {
    if (reportType.value === 'sales' && salesChart.value) {
      renderSalesChart();
    } else if (reportType.value === 'customers' && customerChart.value) {
      renderCustomerChart();
    }
  }, 100);
};

const renderSalesChart = () => {
  const ctx = salesChart.value.getContext('2d');
  
  // Sample data
  const labels = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun'];
  const data = [4500, 5200, 4800, 5800, 6200, 7500];
  
  new Chart(ctx, {
    type: 'line',
    data: {
      labels: labels,
      datasets: [{
        label: 'Sales',
        data: data,
        borderColor: '#3B82F6',
        backgroundColor: 'rgba(59, 130, 246, 0.1)',
        tension: 0.3,
        fill: true
      }]
    },
    options: {
      responsive: true,
      maintainAspectRatio: false,
      plugins: {
        legend: {
          display: true,
          position: 'top',
          labels: {
            color: '#f3f4f6'
          }
        }
      },
      scales: {
        x: {
          grid: {
            color: 'rgba(255, 255, 255, 0.1)'
          },
          ticks: {
            color: '#f3f4f6'
          }
        },
        y: {
          grid: {
            color: 'rgba(255, 255, 255, 0.1)'
          },
          ticks: {
            color: '#f3f4f6',
            callback: function(value) {
              return '$' + value;
            }
          }
        }
      }
    }
  });
};

const renderCustomerChart = () => {
  const ctx = customerChart.value.getContext('2d');
  
  new Chart(ctx, {
    type: 'pie',
    data: {
      labels: ['New Customers', 'Returning Customers'],
      datasets: [{
        data: [customerAnalytics.value.newCustomers, customerAnalytics.value.returningCustomers],
        backgroundColor: ['#3B82F6', '#10B981'],
        borderWidth: 1
      }]
    },
    options: {
      responsive: true,
      maintainAspectRatio: false,
      plugins: {
        legend: {
          position: 'bottom',
          labels: {
            color: '#f3f4f6'
          }
        }
      }
    }
  });
};

const exportPDF = () => {
  alert('PDF export functionality would be implemented here');
};

const exportCSV = () => {
  alert('CSV export functionality would be implemented here');
};

onMounted(() => {
  // Initialize with default report
  generateReport();
});
</script>

<style scoped>
.admin-reports {
  padding: 1rem;
}

.chart-container {
  height: 300px;
  position: relative;
}

.summary-box {
  background-color: rgba(255, 255, 255, 0.05);
  border-radius: 8px;
  padding: 1.5rem;
  height: 100%;
}

.summary-item {
  margin-bottom: 1rem;
  display: flex;
  justify-content: space-between;
}

.summary-label {
  color: #9ca3af;
  font-weight: 500;
}

.summary-value {
  font-weight: 600;
  color: #f3f4f6;
}

.mt-4 {
  margin-top: 1.5rem;
}
</style>
