<template>
  <div class="modal" :class="{ 'is-active': isOpen }">
    <div class="modal-background" @click="$emit('close')"></div>
    <div class="modal-card">
      <header class="modal-card-head">
        <p class="modal-card-title">Seller Application Details</p>
        <button class="delete" aria-label="close" @click="$emit('close')"></button>
      </header>
      <section class="modal-card-body" v-if="request">
        <!-- Application Status -->
        <div v-if="!isValidRequest" class="notification is-danger">
          <p class="has-text-centered">
            <strong>Error: Unable to load complete seller request data</strong>
          </p>
        </div>
        <div v-else class="notification" :class="getStatusNotificationClass(request.status)">
          <p class="has-text-centered">
            <strong>Status: {{ formatStatus(request.status) }}</strong>
            <span v-if="request.status.toLowerCase() === 'rejected' && request.rejectionReason">
              <br>Reason: {{ request.rejectionReason }}
            </span>
          </p>
        </div>

        <template v-if="isValidRequest">
          <!-- Applicant Information -->
          <div class="box">
            <h3 class="subtitle is-5">Applicant Information</h3>
            <div class="columns">
              <div class="column is-6">
                <p><strong>Name:</strong> {{ request.userName }}</p>
                <p><strong>Email:</strong> {{ request.email }}</p>
                <p><strong>Phone:</strong> {{ request.phoneNumber || 'N/A' }}</p>
              </div>
              <div class="column is-6">
                <p><strong>User ID:</strong> {{ request.userId }}</p>
                <p><strong>Application Date:</strong> {{ formatDate(request.createdAt) }}</p>
                <p v-if="request.status.toLowerCase() !== 'pending'">
                  <strong>Decision Date:</strong> {{ formatDate(request.updatedAt) }}
                </p>
              </div>
            </div>
          </div>

          <!-- Store Information -->
          <div class="box">
            <h3 class="subtitle is-5">Store Information</h3>
            <div class="columns">
              <div class="column is-6">
                <p><strong>Store Name:</strong> {{ request.storeName }}</p>
                <p><strong>Store Description:</strong> {{ request.description || 'N/A' }}</p>
                <p><strong>Business Type:</strong> {{ request.businessType || 'N/A' }}</p>
              </div>
              <div class="column is-6">
                <p><strong>Website:</strong> {{ request.website || 'N/A' }}</p>
                <p><strong>Categories:</strong> {{ request.categories ? request.categories.join(', ') : 'N/A' }}</p>
                <p><strong>Address:</strong> {{ request.address ? request.address : 'N/A' }}</p>
              </div>
            </div>
          </div>

          <!-- Additional Information -->
          <div class="box" v-if="request.description">
            <h3 class="subtitle is-5">Additional Information</h3>
            <p>{{ request.description }}</p>
          </div>

          <!-- Documents -->
          <div class="box" v-if="request.documents && request.documents.length > 0">
            <h3 class="subtitle is-5">Documents</h3>
            <div class="content">
              <ul>
                <li v-for="doc in request.documents" :key="doc.id">
                  <a :href="doc.url" target="_blank">{{ doc.name }}</a>
                </li>
              </ul>
            </div>
          </div>
        </template>

        <!-- Rejection Form -->
        <div class="box" v-if="request.status.toLowerCase() === 'pending' && isRejecting">
          <h3 class="subtitle is-5">Rejection Reason</h3>
          <div class="field">
            <div class="control">
              <textarea
                class="textarea"
                placeholder="Please provide a reason for rejection"
                v-model="rejectionReason"
                rows="3"
                required></textarea>
            </div>
          </div>
          <div class="field is-grouped">
            <div class="control">
              <button
                class="button is-danger"
                @click="confirmReject"
                :disabled="!rejectionReason.trim()">
                Confirm Rejection
              </button>
            </div>
            <div class="control">
              <button class="button is-light" @click="isRejecting = false">
                Cancel
              </button>
            </div>
          </div>
        </div>
      </section>
      <footer class="modal-card-foot" v-if="isValidRequest && request.status.toLowerCase() === 'pending'">
        <div class="buttons">
          <button
            class="button is-success"
            @click="$emit('approve', request.id)"
            v-if="!isRejecting">
            <span class="icon"><i class="fas fa-check"></i></span>
            <span>Approve Application</span>
          </button>
          <button
            class="button is-danger"
            @click="isRejecting = true"
            v-if="!isRejecting">
            <span class="icon"><i class="fas fa-times"></i></span>
            <span>Reject Application</span>
          </button>
          <button class="button" @click="$emit('close')">Close</button>
        </div>
      </footer>
      <footer class="modal-card-foot" v-else>
        <button class="button" @click="$emit('close')">Close</button>
      </footer>
    </div>
  </div>
</template>

<script setup>
import { ref, defineProps, defineEmits, watch, computed } from 'vue';

const props = defineProps({
  isOpen: {
    type: Boolean,
    required: true
  },
  request: {
    type: Object,
    default: null
  }
});

const emit = defineEmits(['close', 'approve', 'reject']);

// Check if the request data is valid and complete
const isValidRequest = computed(() => {
  if (!props.request) return false;

  // Check for required fields
  return (
    props.request.id &&
    props.request.userId &&
    props.request.status &&
    typeof props.request.status === 'string'
  );
});

// Rejection state
const isRejecting = ref(false);
const rejectionReason = ref('');

// Format date
const formatDate = (dateString) => {
  if (!dateString) return 'N/A';

  const date = new Date(dateString);
  return new Intl.DateTimeFormat('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  }).format(date);
};

// Format status
const formatStatus = (status) => {
  if (!status) return 'Unknown';

  // Convert snake_case to Title Case
  return status
    .split('_')
    .map(word => word.charAt(0).toUpperCase() + word.slice(1))
    .join(' ');
};

// Format address - not used anymore, but kept for compatibility
const formatAddress = (address) => {
  if (!address) return 'N/A';

  if (typeof address === 'string') {
    return address;
  }

  if (typeof address === 'object') {
    const parts = [];
    if (address.street) parts.push(address.street);
    if (address.city) parts.push(address.city);
    if (address.state) parts.push(address.state);
    if (address.zipCode) parts.push(address.zipCode);
    if (address.country) parts.push(address.country);

    return parts.length > 0 ? parts.join(', ') : 'N/A';
  }

  return 'N/A';
};

// Get status notification class
const getStatusNotificationClass = (status) => {
  if (!status) return 'is-light';

  const lowerStatus = status.toLowerCase();
  switch (lowerStatus) {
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

// Confirm rejection
const confirmReject = () => {
  if (rejectionReason.value.trim() && props.request) {
    emit('reject', props.request.id, rejectionReason.value);
  }
};

// Reset form when modal closes
watch(() => props.isOpen, (isOpen) => {
  if (!isOpen) {
    isRejecting.value = false;
    rejectionReason.value = '';
  }
});
</script>

<style scoped>
.modal-card {
  width: 90%;
  max-width: 800px;
}

.subtitle {
  margin-bottom: 1rem;
}

.box {
  margin-bottom: 1.5rem;
}

.box:last-child {
  margin-bottom: 0;
}

.notification {
  margin-bottom: 1.5rem;
}
</style>
