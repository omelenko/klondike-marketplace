<template>
  <div class="user-profile">
    <div class="container">
      <div class="columns">
        <!-- Sidebar -->
        <div class="column is-3">
          <div class="card">
            <div class="card-content">
              <div class="has-text-centered mb-4">
                <figure class="image is-128x128 mx-auto mb-3">
                  <img
                    :src="userAvatar"
                    alt="User avatar"
                    class="is-rounded"
                    @error="handleAvatarError">
                </figure>
                <h3 class="title is-4">{{ user.username }}</h3>
                <p class="subtitle is-6">{{ formatRole(user.role) }}</p>
              </div>
              
              <div class="menu">
                <ul class="menu-list">
                  <li>
                    <a 
                      :class="{ 'is-active': activeTab === 'profile' }"
                      @click="activeTab = 'profile'">
                      <span class="icon"><i class="fas fa-user"></i></span>
                      <span>Профіль</span>
                    </a>
                  </li>
                  <li>
                    <a 
                      :class="{ 'is-active': activeTab === 'orders' }"
                      @click="activeTab = 'orders'">
                      <span class="icon"><i class="fas fa-shopping-bag"></i></span>
                      <span>Мої замовлення</span>
                    </a>
                  </li>
                  <li>
                    <a 
                      :class="{ 'is-active': activeTab === 'wishlist' }"
                      @click="activeTab = 'wishlist'">
                      <span class="icon"><i class="fas fa-heart"></i></span>
                      <span>Список бажань</span>
                    </a>
                  </li>
                  <li>
                    <a 
                      :class="{ 'is-active': activeTab === 'settings' }"
                      @click="activeTab = 'settings'">
                      <span class="icon"><i class="fas fa-cog"></i></span>
                      <span>Налаштування</span>
                    </a>
                  </li>
                  <li v-if="isBuyer">
                    <a 
                      :class="{ 'is-active': activeTab === 'seller-request' }"
                      @click="activeTab = 'seller-request'">
                      <span class="icon"><i class="fas fa-store"></i></span>
                      <span>Стати продавцем</span>
                    </a>
                  </li>
                  <li v-if="isSeller">
                    <a 
                      :class="{ 'is-active': activeTab === 'seller-dashboard' }"
                      @click="activeTab = 'seller-dashboard'">
                      <span class="icon"><i class="fas fa-chart-line"></i></span>
                      <span>Панель продавця</span>
                    </a>
                  </li>
                </ul>
              </div>
            </div>
          </div>
        </div>
        
        <!-- Main Content -->
        <div class="column is-9">
          <!-- Profile Tab -->
          <div v-if="activeTab === 'profile'" class="card">
            <div class="card-header">
              <p class="card-header-title">
                <span class="icon mr-2"><i class="fas fa-user"></i></span>
                Інформація профілю
              </p>
            </div>
            <div class="card-content">
              <div class="content">
                <div class="field">
                  <label class="label">Ім'я користувача</label>
                  <p>{{ user.username }}</p>
                </div>
                
                <div class="field">
                  <label class="label">Email</label>
                  <p>{{ user.email }}</p>
                </div>
                
                <div class="field">
                  <label class="label">Роль</label>
                  <p>{{ formatRole(user.role) }}</p>
                </div>
                
                <div class="field">
                  <label class="label">Дата реєстрації</label>
                  <p>{{ formatDate(user.createdAt) }}</p>
                </div>
              </div>
            </div>
          </div>
          
          <!-- Orders Tab -->
          <div v-else-if="activeTab === 'orders'" class="card">
            <div class="card-header">
              <p class="card-header-title">
                <span class="icon mr-2"><i class="fas fa-shopping-bag"></i></span>
                Мої замовлення
              </p>
            </div>
            <div class="card-content">
              <div v-if="loading" class="has-text-centered py-6">
                <span class="icon is-large">
                  <i class="fas fa-spinner fa-pulse fa-2x"></i>
                </span>
                <p class="mt-2">Завантаження замовлень...</p>
              </div>
              <div v-else-if="!orders.length" class="has-text-centered py-6">
                <span class="icon is-large">
                  <i class="fas fa-shopping-bag fa-2x"></i>
                </span>
                <p class="mt-2">У вас ще немає замовлень</p>
                <router-link to="/products" class="button is-primary mt-4">
                  Перейти до покупок
                </router-link>
              </div>
              <div v-else>
                <!-- Orders list will be implemented later -->
                <p>Список замовлень буде реалізовано пізніше</p>
              </div>
            </div>
          </div>
          
          <!-- Wishlist Tab -->
          <div v-else-if="activeTab === 'wishlist'" class="card">
            <div class="card-header">
              <p class="card-header-title">
                <span class="icon mr-2"><i class="fas fa-heart"></i></span>
                Список бажань
              </p>
            </div>
            <div class="card-content">
              <div v-if="loading" class="has-text-centered py-6">
                <span class="icon is-large">
                  <i class="fas fa-spinner fa-pulse fa-2x"></i>
                </span>
                <p class="mt-2">Завантаження списку бажань...</p>
              </div>
              <div v-else-if="!wishlist.length" class="has-text-centered py-6">
                <span class="icon is-large">
                  <i class="fas fa-heart fa-2x"></i>
                </span>
                <p class="mt-2">Ваш список бажань порожній</p>
                <router-link to="/products" class="button is-primary mt-4">
                  Перейти до покупок
                </router-link>
              </div>
              <div v-else>
                <!-- Wishlist will be implemented later -->
                <p>Список бажань буде реалізовано пізніше</p>
              </div>
            </div>
          </div>
          
          <!-- Settings Tab -->
          <div v-else-if="activeTab === 'settings'" class="card">
            <div class="card-header">
              <p class="card-header-title">
                <span class="icon mr-2"><i class="fas fa-cog"></i></span>
                Налаштування
              </p>
            </div>
            <div class="card-content">
              <!-- Settings form will be implemented later -->
              <p>Налаштування профілю буде реалізовано пізніше</p>
            </div>
          </div>
          
          <!-- Seller Request Tab -->
          <div v-else-if="activeTab === 'seller-request'" class="card">
            <div class="card-header">
              <p class="card-header-title">
                <span class="icon mr-2"><i class="fas fa-store"></i></span>
                Стати продавцем
              </p>
            </div>
            <div class="card-content">
              <div v-if="loading" class="has-text-centered py-6">
                <span class="icon is-large">
                  <i class="fas fa-spinner fa-pulse fa-2x"></i>
                </span>
                <p class="mt-2">Завантаження...</p>
              </div>
              <div v-else-if="sellerRequests.length > 0">
                <div class="notification is-info">
                  <p>
                    <span class="icon"><i class="fas fa-info-circle"></i></span>
                    У вас вже є заявка на отримання статусу продавця.
                  </p>
                </div>
                
                <div 
                  v-for="request in sellerRequests" 
                  :key="request.id" 
                  class="box">
                  <div class="level">
                    <div class="level-left">
                      <div class="level-item">
                        <div>
                          <p class="heading">Статус</p>
                          <p class="title is-5">
                            <span 
                              class="tag" 
                              :class="{
                                'is-warning': request.status === 'pending',
                                'is-success': request.status === 'approved',
                                'is-danger': request.status === 'rejected'
                              }">
                              {{ formatStatus(request.status) }}
                            </span>
                          </p>
                        </div>
                      </div>
                    </div>
                    <div class="level-right">
                      <div class="level-item">
                        <div>
                          <p class="heading">Дата подання</p>
                          <p class="title is-6">{{ formatDate(request.createdAt) }}</p>
                        </div>
                      </div>
                    </div>
                  </div>
                  
                  <div class="content">
                    <p><strong>Назва магазину:</strong> {{ request.storeName }}</p>
                    <p><strong>Опис:</strong> {{ request.storeDescription }}</p>
                    <p><strong>Тип бізнесу:</strong> {{ request.businessType }}</p>
                    
                    <div v-if="request.status === 'rejected'" class="notification is-danger is-light mt-4">
                      <p><strong>Причина відхилення:</strong> {{ request.rejectionReason || 'Не вказано' }}</p>
                    </div>
                  </div>
                </div>
              </div>
              <div v-else>
                <div class="notification is-info">
                  <p>
                    <span class="icon"><i class="fas fa-info-circle"></i></span>
                    Заповніть форму нижче, щоб подати заявку на отримання статусу продавця.
                  </p>
                </div>
                
                <form @submit.prevent="submitSellerRequest">
                  <div class="field">
                    <label class="label">Назва магазину*</label>
                    <div class="control">
                      <input 
                        class="input" 
                        type="text" 
                        v-model="sellerRequestForm.storeName"
                        required
                        placeholder="Введіть назву вашого магазину">
                    </div>
                  </div>
                  
                  <div class="field">
                    <label class="label">Опис магазину*</label>
                    <div class="control">
                      <textarea 
                        class="textarea" 
                        v-model="sellerRequestForm.storeDescription"
                        required
                        placeholder="Опишіть ваш магазин та товари, які ви плануєте продавати"></textarea>
                    </div>
                  </div>
                  
                  <div class="field">
                    <label class="label">Тип бізнесу*</label>
                    <div class="control">
                      <div class="select is-fullwidth">
                        <select v-model="sellerRequestForm.businessType" required>
                          <option value="">Виберіть тип бізнесу</option>
                          <option value="Individual">Фізична особа</option>
                          <option value="Small Business">Малий бізнес</option>
                          <option value="Company">Компанія</option>
                        </select>
                      </div>
                    </div>
                  </div>
                  
                  <div class="field">
                    <label class="label">Категорії товарів*</label>
                    <div class="control">
                      <input 
                        class="input" 
                        type="text" 
                        v-model="sellerRequestForm.categories"
                        required
                        placeholder="Введіть категорії товарів через кому (наприклад: Електроніка, Одяг, Аксесуари)">
                    </div>
                  </div>
                  
                  <div class="field">
                    <label class="label">Додаткова інформація</label>
                    <div class="control">
                      <textarea 
                        class="textarea" 
                        v-model="sellerRequestForm.additionalInfo"
                        placeholder="Додаткова інформація про ваш бізнес, досвід, тощо"></textarea>
                    </div>
                  </div>
                  
                  <div class="field mt-5">
                    <div class="control">
                      <button 
                        type="submit" 
                        class="button is-primary is-fullwidth"
                        :class="{ 'is-loading': submitting }"
                        :disabled="submitting">
                        Подати заявку
                      </button>
                    </div>
                  </div>
                </form>
              </div>
            </div>
          </div>
          
          <!-- Seller Dashboard Tab -->
          <div v-else-if="activeTab === 'seller-dashboard'" class="card">
            <div class="card-header">
              <p class="card-header-title">
                <span class="icon mr-2"><i class="fas fa-chart-line"></i></span>
                Панель продавця
              </p>
            </div>
            <div class="card-content">
              <div class="notification is-info">
                <p>
                  <span class="icon"><i class="fas fa-info-circle"></i></span>
                  Ви можете керувати своїми товарами та замовленнями в панелі продавця.
                </p>
              </div>
              
              <div class="buttons">
                <router-link to="/seller/products" class="button is-primary">
                  <span class="icon"><i class="fas fa-box"></i></span>
                  <span>Мої товари</span>
                </router-link>
                <router-link to="/seller/orders" class="button is-info">
                  <span class="icon"><i class="fas fa-shopping-bag"></i></span>
                  <span>Замовлення</span>
                </router-link>
                <router-link to="/seller/dashboard" class="button is-success">
                  <span class="icon"><i class="fas fa-chart-line"></i></span>
                  <span>Статистика</span>
                </router-link>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted, computed } from 'vue';
import { useStore } from 'vuex';
import { isBuyer, isSeller } from '@/services/auth';
import { sellerRequestService } from '@/services/seller-request.service';

// Store
const store = useStore();

// State
const user = computed(() => store.getters['auth/user'] || {});
const activeTab = ref('profile');
const loading = ref(false);
const submitting = ref(false);
const orders = ref([]);
const wishlist = ref([]);
const sellerRequests = ref([]);
const userAvatar = ref('https://via.placeholder.com/128?text=User');

// Form state
const sellerRequestForm = reactive({
  storeName: '',
  storeDescription: '',
  businessType: '',
  categories: '',
  additionalInfo: ''
});

// Computed properties
const isBuyerUser = computed(() => isBuyer());
const isSellerUser = computed(() => isSeller());

// Methods
const formatDate = (dateString) => {
  if (!dateString) return 'Не вказано';
  
  return new Intl.DateTimeFormat('uk-UA', {
    year: 'numeric',
    month: 'long',
    day: 'numeric'
  }).format(new Date(dateString));
};

const formatRole = (role) => {
  if (typeof role === 'string') {
    const roleMap = {
      'admin': 'Адміністратор',
      'moderator': 'Модератор',
      'seller': 'Продавець',
      'sellerowner': 'Власник магазину',
      'buyer': 'Покупець'
    };
    return roleMap[role.toLowerCase()] || 'Покупець';
  } else if (typeof role === 'number') {
    const roleMap = {
      0: 'Покупець',
      1: 'Продавець',
      2: 'Власник магазину',
      3: 'Модератор',
      4: 'Адміністратор'
    };
    return roleMap[role] || 'Покупець';
  }
  return 'Покупець';
};

const formatStatus = (status) => {
  const statusMap = {
    'pending': 'На розгляді',
    'approved': 'Схвалено',
    'rejected': 'Відхилено'
  };
  return statusMap[status] || 'Невідомо';
};

const handleAvatarError = (event) => {
  event.target.src = 'https://via.placeholder.com/128?text=User';
};

const fetchSellerRequests = async () => {
  loading.value = true;
  try {
    const response = await sellerRequestService.getUserSellerRequests();
    sellerRequests.value = response.requests || [];
  } catch (error) {
    console.error('Error fetching seller requests:', error);
  } finally {
    loading.value = false;
  }
};

const submitSellerRequest = async () => {
  submitting.value = true;
  try {
    // Перетворюємо рядок категорій у масив
    const categoriesArray = sellerRequestForm.categories
      .split(',')
      .map(category => category.trim())
      .filter(category => category);
    
    // Створюємо об'єкт для відправки на сервер
    const requestData = {
      storeName: sellerRequestForm.storeName,
      storeDescription: sellerRequestForm.storeDescription,
      businessType: sellerRequestForm.businessType,
      categories: categoriesArray,
      additionalInfo: sellerRequestForm.additionalInfo
    };
    
    // Відправляємо заявку
    await sellerRequestService.createSellerRequest(requestData);
    
    // Очищаємо форму
    Object.keys(sellerRequestForm).forEach(key => {
      sellerRequestForm[key] = '';
    });
    
    // Оновлюємо список заявок
    await fetchSellerRequests();
    
    // Показуємо повідомлення про успіх
    alert('Заявка успішно подана! Ми розглянемо її найближчим часом.');
  } catch (error) {
    console.error('Error submitting seller request:', error);
    alert('Помилка при поданні заявки. Будь ласка, спробуйте ще раз.');
  } finally {
    submitting.value = false;
  }
};

// Lifecycle hooks
onMounted(async () => {
  // Завантажуємо заявки на отримання статусу продавця
  if (isBuyerUser.value) {
    await fetchSellerRequests();
  }
});
</script>

<style scoped>
.user-profile {
  padding: 2rem 0;
}

.menu-list a {
  display: flex;
  align-items: center;
}

.menu-list a .icon {
  margin-right: 0.5rem;
}

.menu-list a.is-active {
  background-color: #ff7700;
}

.card {
  margin-bottom: 1.5rem;
  box-shadow: 0 2px 3px rgba(0, 0, 0, 0.1);
}

.card-header {
  box-shadow: 0 1px 2px rgba(0, 0, 0, 0.1);
}

.card-header-title {
  display: flex;
  align-items: center;
}

.py-6 {
  padding-top: 3rem;
  padding-bottom: 3rem;
}

.mt-2 {
  margin-top: 0.5rem;
}

.mt-4 {
  margin-top: 1.5rem;
}

.mt-5 {
  margin-top: 2rem;
}

.mr-2 {
  margin-right: 0.5rem;
}

.mb-3 {
  margin-bottom: 1rem;
}

.mb-4 {
  margin-bottom: 1.5rem;
}

.mx-auto {
  margin-left: auto;
  margin-right: auto;
}

.button.is-primary {
  background-color: #ff7700;
}

.button.is-primary:hover {
  background-color: #e66a00;
}

.image.is-128x128 {
  width: 128px;
  height: 128px;
}

.image.is-128x128 img {
  object-fit: cover;
}
</style>
