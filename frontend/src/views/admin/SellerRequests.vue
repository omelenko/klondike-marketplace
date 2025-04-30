<template>
  <div>
    <div class="level">
      <div class="level-left">
        <div class="level-item">
          <h1 class="title">Seller Applications</h1>
        </div>
      </div>
    </div>
    
    <!-- Search and Filter -->
    <div class="box">
      <div class="field has-addons">
        <div class="control is-expanded">
          <input class="input" type="text" placeholder="Search applications..." v-model="searchQuery">
        </div>
        <div class="control">
          <button class="button is-info" @click="searchApplications">
            <span class="icon"><i class="fas fa-search"></i></span>
          </button>
        </div>
      </div>
      
      <div class="columns">
        <div class="column">
          <div class="field">
            <label class="label">Status</label>
            <div class="control">
              <div class="select is-fullwidth">
                <select v-model="filters.status">
                  <option value="">All Statuses</option>
                  <option value="pending">Pending</option>
                  <option value="approved">Approved</option>
                  <option value="rejected">Rejected</option>
                </select>
              </div>
            </div>
          </div>
        </div>
        
        <div class="column">
          <div class="field">
            <label class="label">Date Range</label>
            <div class="control">
              <div class="select is-fullwidth">
                <select v-model="filters.dateRange">
                  <option value="">All Time</option>
                  <option value="today">Today</option>
                  <option value="yesterday">Yesterday</option>
                  <option value="last7days">Last 7 Days</option>
                  <option value="last30days">Last 30 Days</option>
                  <option value="thisMonth">This Month</option>
                  <option value="lastMonth">Last Month</option>
                </select>
              </div>
            </div>
          </div>
        </div>
        
        <div class="column">
          <div class="field">
            <label class="label">Sort By</label>
            <div class="control">
              <div class="select is-fullwidth">
                <select v-model="filters.sortBy">
                  <option value="createdAt">Date</option>
                  <option value="applicantName">Applicant Name</option>
                  <option value="status">Status</option>
                </select>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
    
    <!-- Applications Table -->
    <div class="box">
      <table class="table is-fullwidth is-striped">
        <thead>
          <tr>
            <th>ID</th>
            <th>Applicant</th>
            <th>Company Name</th>
            <th>Date Applied</th>
            <th>Status</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="application in applications" :key="application.id">
            <td>{{ application.id }}</td>
            <td>{{ application.applicantName }}</td>
            <td>{{ application.companyName }}</td>
            <td>{{ formatDate(application.createdAt) }}</td>
            <td>
              <span class="tag" :class="getStatusTagClass(application.status)">
                {{ application.status }}
              </span>
            </td>
            <td>
              <div class="buttons are-small">
                <button class="button is-info" @click="viewApplication(application)">
                  <span class="icon"><i class="fas fa-eye"></i></span>
                </button>
                <button 
                  v-if="application.status === 'pending'"
                  class="button is-success" 
                  @click="approveApplication(application)"
                >
                  <span class="icon"><i class="fas fa-check"></i></span>
                </button>
                <button 
                  v-if="application.status === 'pending'"
                  class="button is-danger" 
                  @click="rejectApplication(application)"
                >
                  <span class="icon"><i class="fas fa-times"></i></span>
                </button>
              </div>
            </td>
          </tr>
        </tbody>
      </table>
      
      <!-- Pagination -->
      <nav class="pagination is-centered" role="navigation" aria-label="pagination">
        <a class="pagination-previous" :disabled="currentPage === 1" @click="changePage(currentPage - 1)">Previous</a>
        <a class="pagination-next" :disabled="currentPage === totalPages" @click="changePage(currentPage + 1)">Next</a>
        <ul class="pagination-list">
          <li v-for="page in paginationItems" :key="page.value">
            <a 
              v-if="page.type === 'page'" 
              class="pagination-link" 
              :class="{ 'is-current': page.value === currentPage }"
              @click="changePage(page.value)"
            >
              {{ page.value }}
            </a>
            <span v-else class="pagination-ellipsis">&hellip;</span>
          </li>
        </ul>
      </nav>
    </div>
    
    <!-- View Application Modal -->
    <div class="modal" :class="{ 'is-active': showViewModal }">
      <div class="modal-background" @click="showViewModal = false"></div>
      <div class="modal-card">
        <header class="modal-card-head">
          <p class="modal-card-title">Application Details - #{{ selectedApplication?.id }}</p>
          <button class="delete" aria-label="close" @click="showViewModal = false"></button>
        </header>
        <section class="modal-card-body" v-if="selectedApplication">
          <div class="columns">
            <div class="column">
              <h3 class="title is-5">Applicant Information</h3>
              <p><strong>Name:</strong> {{ selectedApplication.applicantName }}</p>
              <p><strong>Email:</strong> {{ selectedApplication.email }}</p>
              <p><strong>Phone:</strong> {{ selectedApplication.phone }}</p>
              <p><strong>Date Applied:</strong> {{ formatDate(selectedApplication.createdAt) }}</p>
            </div>
            <div class="column">
              <h3 class="title is-5">Company Information</h3>
              <p><strong>Company Name:</strong> {{ selectedApplication.companyName }}</p>
              <p><strong>Business Type:</strong> {{ selectedApplication.businessType }}</p>
              <p><strong>Registration Number:</strong> {{ selectedApplication.registrationNumber }}</p>
              <p><strong>Years in Business:</strong> {{ selectedApplication.yearsInBusiness }}</p>
            </div>
          </div>
          
          <hr>
          
          <h3 class="title is-5">Business Address</h3>
          <p>{{ selectedApplication.address.street }}</p>
          <p>{{ selectedApplication.address.city }}, {{ selectedApplication.address.region }} {{ selectedApplication.address.postalCode }}</p>
          
          <hr>
          
          <h3 class="title is-5">Business Description</h3>
          <p>{{ selectedApplication.description }}</p>
          
          <hr>
          
          <h3 class="title is-5">Product Categories</h3>
          <div class="tags">
            <span class="tag is-medium" v-for="(category, index) in selectedApplication.categories" :key="index">
              {{ category }}
            </span>
          </div>
          
          <hr>
          
          <h3 class="title is-5">Application Status</h3>
          <div class="field">
            <div class="control">
              <div class="select is-fullwidth">
                <select v-model="selectedApplication.status" :disabled="selectedApplication.status !== 'pending'">
                  <option value="pending">Pending</option>
                  <option value="approved">Approved</option>
                  <option value="rejected">Rejected</option>
                </select>
              </div>
            </div>
          </div>
          
          <div class="field" v-if="selectedApplication.status !== 'pending'">
            <label class="label">Decision Date</label>
            <div class="control">
              <input class="input" type="text" :value="formatDate(selectedApplication.decisionDate)" disabled>
            </div>
          </div>
          
          <div class="field" v-if="selectedApplication.status === 'rejected'">
            <label class="label">Rejection Reason</label>
            <div class="control">
              <textarea class="textarea" v-model="selectedApplication.rejectionReason" :disabled="true"></textarea>
            </div>
          </div>
        </section>
        <footer class="modal-card-foot">
          <div class="buttons" v-if="selectedApplication && selectedApplication.status === 'pending'">
            <button class="button is-success" @click="approveApplication(selectedApplication)">Approve</button>
            <button class="button is-danger" @click="showRejectModal = true; showViewModal = false">Reject</button>
          </div>
          <button class="button" @click="showViewModal = false">Close</button>
        </footer>
      </div>
    </div>
    
    <!-- Reject Application Modal -->
    <div class="modal" :class="{ 'is-active': showRejectModal }">
      <div class="modal-background" @click="showRejectModal = false"></div>
      <div class="modal-card">
        <header class="modal-card-head">
          <p class="modal-card-title">Reject Application - #{{ selectedApplication?.id }}</p>
          <button class="delete" aria-label="close" @click="showRejectModal = false"></button>
        </header>
        <section class="modal-card-body" v-if="selectedApplication">
          <div class="field">
            <label class="label">Rejection Reason</label>
            <div class="control">
              <textarea class="textarea" placeholder="Please provide a reason for rejection" v-model="rejectionReason"></textarea>
            </div>
          </div>
        </section>
        <footer class="modal-card-foot">
          <button class="button is-danger" @click="confirmReject">Confirm Rejection</button>
          <button class="button" @click="showRejectModal = false">Cancel</button>
        </footer>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue';

// Mock data - would be replaced with API calls
const applications = ref([
  {
    id: 'APP-12345',
    applicantName: 'John Smith',
    email: 'john.smith@example.com',
    phone: '(555) 123-4567',
    companyName: 'Smith Electronics',
    businessType: 'Retail',
    registrationNumber: 'REG-98765',
    yearsInBusiness: 5,
    address: {
      street: '123 Main St',
      city: 'Anytown',
      region: 'CA',
      postalCode: '12345'
    },
    description: 'We specialize in selling high-quality electronic devices and accessories.',
    categories: ['Electronics', 'Accessories', 'Gadgets'],
    createdAt: new Date(2023, 10, 15),
    status: 'pending',
    decisionDate: null,
    rejectionReason: null
  },
  {
    id: 'APP-12346',
    applicantName: 'Jane Doe',
    email: 'jane.doe@example.com',
    phone: '(555) 234-5678',
    companyName: 'Doe Fashion',
    businessType: 'Retail',
    registrationNumber: 'REG-87654',
    yearsInBusiness: 3,
    address: {
      street: '456 Oak Ave',
      city: 'Somewhere',
      region: 'NY',
      postalCode: '67890'
    },
    description: 'We offer trendy and affordable fashion items for all ages.',
    categories: ['Clothing', 'Accessories', 'Footwear'],
    createdAt: new Date(2023, 10, 14),
    status: 'approved',
    decisionDate: new Date(2023, 10, 16),
    rejectionReason: null
  },
  {
    id: 'APP-12347',
    applicantName: 'Mike Johnson',
    email: 'mike.johnson@example.com',
    phone: '(555) 345-6789',
    companyName: 'Johnson Furniture',
    businessType: 'Manufacturing',
    registrationNumber: 'REG-76543',
    yearsInBusiness: 10,
    address: {
      street: '789 Pine St',
      city: 'Elsewhere',
      region: 'TX',
      postalCode: '54321'
    },
    description: 'We design and manufacture high-quality furniture for homes and offices.',
    categories: ['Furniture', 'Home Decor', 'Office Supplies'],
    createdAt: new Date(2023, 10, 13),
    status: 'rejected',
    decisionDate: new Date(2023, 10, 17),
    rejectionReason: 'Incomplete documentation provided. Missing business license and tax information.'
  },
  {
    id: 'APP-12348',
    applicantName: 'Sarah Williams',
    email: 'sarah.williams@example.com',
    phone: '(555) 456-7890',
    companyName: 'Williams Bakery',
    businessType: 'Food & Beverage',
    registrationNumber: 'REG-65432',
    yearsInBusiness: 2,
    address: {
      street: '321 Maple Dr',
      city: 'Nowhere',
      region: 'FL',
      postalCode: '98765'
    },
    description: 'We bake and sell fresh bread, pastries, and cakes using traditional recipes.',
    categories: ['Food', 'Bakery', 'Desserts'],
    createdAt: new Date(2023, 10, 12),
    status: 'pending',
    decisionDate: null,
    rejectionReason: null
  },
  {
    id: 'APP-12349',
    applicantName: 'David Brown',
    email: 'david.brown@example.com',
    phone: '(555) 567-8901',
    companyName: 'Brown Books',
    businessType: 'Retail',
    registrationNumber: 'REG-54321',
    yearsInBusiness: 7,
    address: {
      street: '654 Cedar Ln',
      city: 'Someplace',
      region: 'WA',
      postalCode: '43210'
    },
    description: 'We sell new and used books, as well as rare and collectible editions.',
    categories: ['Books', 'Magazines', 'Stationery'],
    createdAt: new Date(2023, 10, 11),
    status: 'approved',
    decisionDate: new Date(2023, 10, 18),
    rejectionReason: null
  }
]);

// Pagination
const currentPage = ref(1);
const itemsPerPage = ref(10);
const totalItems = ref(25);

const totalPages = computed(() => Math.ceil(totalItems.value / itemsPerPage.value));

const paginationItems = computed(() => {
  const items = [];
  const maxVisiblePages = 5;
  
  if (totalPages.value <= maxVisiblePages) {
    // Show all pages
    for (let i = 1; i <= totalPages.value; i++) {
      items.push({ type: 'page', value: i });
    }
  } else {
    // Always show first page
    items.push({ type: 'page', value: 1 });
    
    // Calculate start and end of visible pages
    let startPage = Math.max(2, currentPage.value - Math.floor(maxVisiblePages / 2));
    let endPage = Math.min(totalPages.value - 1, startPage + maxVisiblePages - 3);
    
    // Adjust if we're near the beginning
    if (startPage > 2) {
      items.push({ type: 'ellipsis' });
    }
    
    // Add visible pages
    for (let i = startPage; i <= endPage; i++) {
      items.push({ type: 'page', value: i });
    }
    
    // Adjust if we're near the end
    if (endPage < totalPages.value - 1) {
      items.push({ type: 'ellipsis' });
    }
    
    // Always show last page
    items.push({ type: 'page', value: totalPages.value });
  }
  
  return items;
});

// Search and filters
const searchQuery = ref('');
const filters = ref({
  status: '',
  dateRange: '',
  sortBy: 'createdAt'
});

// Modals
const showViewModal = ref(false);
const showRejectModal = ref(false);
const selectedApplication = ref(null);
const rejectionReason = ref('');

// Methods
const formatDate = (date) => {
  if (!date) return 'N/A';
  
  return new Intl.DateTimeFormat('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric'
  }).format(date);
};

const getStatusTagClass = (status) => {
  switch (status) {
    case 'pending':
      return 'is-warning';
    case 'approved':
      return 'is-success';
    case 'rejected':
      return 'is-danger';
    default:
      return 'is-light';
  }
};

const searchApplications = () => {
  // Here you would call your API with search parameters
  console.log('Searching for:', searchQuery.value, 'with filters:', filters.value);
};

const changePage = (page) => {
  currentPage.value = page;
  // Here you would fetch the data for the new page
};

const viewApplication = (application) => {
  selectedApplication.value = { ...application };
  showViewModal.value = true;
};

const approveApplication = (application) => {
  // Here you would call your API to approve the application
  console.log('Approving application:', application.id);
  
  // Mock implementation - update in local array
  const index = applications.value.findIndex(a => a.id === application.id);
  if (index !== -1) {
    applications.value[index].status = 'approved';
    applications.value[index].decisionDate = new Date();
  }
  
  showViewModal.value = false;
};

const rejectApplication = (application) => {
  selectedApplication.value = { ...application };
  rejectionReason.value = '';
  showRejectModal.value = true;
};

const confirmReject = () => {
  // Here you would call your API to reject the application
  console.log('Rejecting application:', selectedApplication.value.id);
  console.log('Rejection reason:', rejectionReason.value);
  
  // Mock implementation - update in local array
  const index = applications.value.findIndex(a => a.id === selectedApplication.value.id);
  if (index !== -1) {
    applications.value[index].status = 'rejected';
    applications.value[index].decisionDate = new Date();
    applications.value[index].rejectionReason = rejectionReason.value;
  }
  
  showRejectModal.value = false;
};

onMounted(() => {
  // Here you would fetch initial data from your API
  // Example: fetchApplications();
});
</script>

<style scoped>
.level {
  margin-bottom: 1.5rem;
}

.pagination {
  margin-top: 1.5rem;
}
</style>
