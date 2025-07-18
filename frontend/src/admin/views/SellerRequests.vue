<template>
  <div class="admin-page">
    <div class="admin-page-header">
      <div class="admin-page-title-section">
        <h1 class="admin-page-title" style="color: white;">
          <i class="fas fa-store admin-page-icon" style="color: white;"></i>
          Seller Requests
        </h1>
        <p class="admin-page-subtitle" style="color: white;">Review and manage seller application requests</p>
      </div>
    </div>

    <!-- Filters -->
    <seller-request-filters @filter-changed="applyFilters" />

    <!-- Seller Requests Table -->
    <seller-request-table
      :requests="sellerRequests"
      :loading="loading"
      @view="viewRequestDetails"
      @approve="approveRequest"
      @reject="rejectRequest" />

    <!-- Pagination -->
    <div class="pagination-wrapper">
      <pagination
        :current-page="currentPage"
        :total-pages="totalPages"
        @page-changed="changePage" />
    </div>

    <!-- Request Details Modal -->
    <seller-request-details-modal
      :is-open="isRequestDetailsModalOpen"
      :request="selectedRequest"
      @close="closeRequestDetailsModal"
      @approve="approveRequest"
      @reject="rejectRequest" />
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import SellerRequestFilters from '@/admin/components/seller-requests/SellerRequestFilters.vue';
import SellerRequestTable from '@/admin/components/seller-requests/SellerRequestTable.vue';
import SellerRequestDetailsModal from '@/admin/components/seller-requests/SellerRequestDetailsModal.vue';
import Pagination from '@/admin/components/common/Pagination.vue';
import { sellerRequestsService } from '@/admin/services/sellerRequests';
import { useLogging } from '@/composables/useLogging';

// Logging
const {
  logPageView,
  logUserAction,
  logError,
  logCriticalAction,
  logAdminAction,
  LOG_CATEGORIES,
  ACTION_TYPES
} = useLogging();

// State
const sellerRequests = ref([]);
const loading = ref(false);
const currentPage = ref(1);
const totalPages = ref(1);
const filters = ref({});
const isRequestDetailsModalOpen = ref(false);
const selectedRequest = ref(null);

// Fetch seller requests with pagination and filters
const fetchSellerRequests = async () => {
  loading.value = true;
  try {
    const response = await sellerRequestsService.getSellerRequests({
      page: currentPage.value,
      ...filters.value
    });
    sellerRequests.value = response.items;
    totalPages.value = response.totalPages;
  } catch (error) {
    console.error('Error fetching seller requests:', error);
  } finally {
    loading.value = false;
  }
};

// Change page
const changePage = (page) => {
  currentPage.value = page;
  fetchSellerRequests();
};

// Apply filters
const applyFilters = (newFilters) => {
  filters.value = newFilters;
  currentPage.value = 1; // Reset to first page when filters change
  fetchSellerRequests();
};

// View request details
const viewRequestDetails = async (requestId) => {
  loading.value = true;

  // Логуємо перегляд деталей заявки
  await logUserAction(LOG_CATEGORIES.SELLER_MANAGEMENT, ACTION_TYPES.READ, requestId, 'SellerRequest', {
    action: 'view_seller_request_details',
    requestId
  });

  try {
    const requestDetails = await sellerRequestsService.getSellerRequestById(requestId);

    // Логуємо успішне завантаження деталей
    await logUserAction(LOG_CATEGORIES.SELLER_MANAGEMENT, 'DETAILS_LOADED', requestId, 'SellerRequest', {
      action: 'seller_request_details_loaded',
      requestId,
      userName: requestDetails.userName || 'Unknown',
      companyName: requestDetails.companyName || 'Unknown',
      status: requestDetails.status
    });

    selectedRequest.value = requestDetails;
    isRequestDetailsModalOpen.value = true;
  } catch (error) {
    console.error('Error fetching seller request details:', error);

    // Логуємо помилку завантаження деталей
    await logError(LOG_CATEGORIES.SELLER_MANAGEMENT, error, {
      action: 'fetch_seller_request_details_failed',
      requestId
    });
  } finally {
    loading.value = false;
  }
};

// Close request details modal
const closeRequestDetailsModal = () => {
  isRequestDetailsModalOpen.value = false;
  selectedRequest.value = null;
};

// Approve seller request
const approveRequest = async (requestId) => {
  loading.value = true;

  // Знаходимо заявку для логування
  const request = sellerRequests.value.find(r => r.id === requestId);

  try {
    // Логуємо критичну дію схвалення заявки продавця
    await logCriticalAction(LOG_CATEGORIES.SELLER_MANAGEMENT, ACTION_TYPES.UPDATE, requestId, 'SellerRequest', {
      action: 'approve_seller_request',
      requestId,
      userName: request?.userName || 'Unknown',
      companyName: request?.companyName || 'Unknown',
      timestamp: new Date().toISOString()
    });

    const result = await sellerRequestsService.approveSellerRequest(requestId);
    console.log('🔥 Approve result:', result);

    // Логуємо успішне схвалення
    await logCriticalAction(LOG_CATEGORIES.SELLER_MANAGEMENT, 'APPROVE_SUCCESS', requestId, 'SellerRequest', {
      action: 'seller_request_approved_successfully',
      requestId,
      userName: request?.userName || 'Unknown',
      companyName: request?.companyName || 'Unknown'
    });

    // Показуємо успішний тост
    showToast(`Seller request from "${request?.userName || 'Unknown'}" has been approved successfully`, 'success');

    fetchSellerRequests();

    // Close the modal if it's open
    if (isRequestDetailsModalOpen.value) {
      closeRequestDetailsModal();
    }
  } catch (error) {
    console.error('❌ Error approving seller request:', error);

    // Логуємо помилку схвалення
    await logError(LOG_CATEGORIES.SELLER_MANAGEMENT, error, {
      action: 'approve_seller_request_failed',
      requestId,
      userName: request?.userName || 'Unknown',
      errorMessage: error.message || 'Unknown error'
    });

    // Показуємо детальну помилку користувачу
    const errorMessage = error.message || 'Unknown error occurred';
    showToast(`Failed to approve seller request: ${errorMessage}`, 'error');
  } finally {
    loading.value = false;
  }
};

// Reject seller request
const rejectRequest = async (requestId, reason) => {
  loading.value = true;

  // Знаходимо заявку для логування
  const request = sellerRequests.value.find(r => r.id === requestId);

  try {
    // Логуємо критичну дію відхилення заявки продавця
    await logCriticalAction(LOG_CATEGORIES.SELLER_MANAGEMENT, ACTION_TYPES.UPDATE, requestId, 'SellerRequest', {
      action: 'reject_seller_request',
      requestId,
      userName: request?.userName || 'Unknown',
      companyName: request?.companyName || 'Unknown',
      reason: reason || 'No reason provided',
      timestamp: new Date().toISOString()
    });

    await sellerRequestsService.rejectSellerRequest(requestId, reason);

    // Логуємо успішне відхилення
    await logCriticalAction(LOG_CATEGORIES.SELLER_MANAGEMENT, 'REJECT_SUCCESS', requestId, 'SellerRequest', {
      action: 'seller_request_rejected_successfully',
      requestId,
      userName: request?.userName || 'Unknown',
      companyName: request?.companyName || 'Unknown',
      reason: reason || 'No reason provided'
    });

    fetchSellerRequests();

    // Close the modal if it's open
    if (isRequestDetailsModalOpen.value) {
      closeRequestDetailsModal();
    }
  } catch (error) {
    console.error('Error rejecting seller request:', error);

    // Логуємо помилку відхилення
    await logError(LOG_CATEGORIES.SELLER_MANAGEMENT, error, {
      action: 'reject_seller_request_failed',
      requestId,
      userName: request?.userName || 'Unknown',
      reason: reason || 'No reason provided'
    });
  } finally {
    loading.value = false;
  }
};

onMounted(async () => {
  // Логуємо перегляд сторінки заявок продавців
  await logPageView('Seller Applications', {
    timestamp: new Date().toISOString()
  });

  fetchSellerRequests();
});
</script>

<style scoped>
.admin-seller-requests {
  padding: 1rem;
}

.pagination-wrapper {
  margin-top: 1.5rem;
  display: flex;
  justify-content: center;
}
</style>
