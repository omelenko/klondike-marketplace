<template>
  <div class="order-page">
    <h2 class="page-title">
      Оформлення замовлення
    </h2>

    <!-- Error Message -->
    <div v-if="orderError" class="error-message">
      <i class="fas fa-exclamation-triangle"></i>
      {{ orderError }}
    </div>

    <div class="page-container">
      <div class="left-section">
        <div class="order-form">
          <!-- Recipient Section -->
          <div class="form-section">
            <div class="section-header">
              <h3 class="section-title">Одержувач</h3>
              <button
                @click="handleFillRecipient"
                class="btn-fill-profile"
                type="button"
                title="Заповнити з профілю"
                :disabled="!currentUser"
              >
                <i class="fas fa-user"></i>
                Заповнити з профілю
              </button>
            </div>
            <div class="form-row">
              <div class="form-group">
                <label class="form-label">
                  Прізвище <span class="required">*</span>
                </label>
                <input
                  type="text"
                  v-model="recipient.firstName"
                  class="form-input"
                  :class="{ 'error': !recipient.firstName }"
                  placeholder="Введіть прізвище"
                />
              </div>
              <div class="form-group">
                <label class="form-label">
                  Ім'я <span class="required">*</span>
                </label>
                <input
                  type="text"
                  v-model="recipient.lastName"
                  class="form-input"
                  :class="{ 'error': !recipient.lastName }"
                  placeholder="Введіть ім'я"
                />
              </div>
            </div>
            <div class="form-row">
              <div class="form-group">
                <label class="form-label">
                  Телефон <span class="required">*</span>
                </label>
                <input
                  type="tel"
                  v-model="recipient.phone"
                  class="form-input"
                  :class="{ 'error': !recipient.phone }"
                  placeholder="+380XXXXXXXXX"
                />
              </div>
              <div class="form-group">
                <label class="form-label">
                  Електронна пошта <span class="required">*</span>
                </label>
                <input
                  type="email"
                  v-model="recipient.email"
                  class="form-input"
                  :class="{ 'error': !recipient.email }"
                  placeholder="example@email.com"
                />
              </div>
            </div>
          </div>

          <!-- Delivery Address Section -->
          <div class="form-section">
            <h3 class="section-title">Адреса доставки</h3>
            <div v-if="userAddress" class="address-display">
              <div class="address-info">
                <div class="address-line">
                  <strong>{{ userAddress.region }}, {{ userAddress.city }}</strong>
                </div>
                <div class="address-line">
                  {{ userAddress.street }}
                </div>
                <div class="address-line" v-if="userAddress.postalCode">
                  Поштовий індекс: {{ userAddress.postalCode }}
                </div>
              </div>
              <div class="address-actions">
                <a href="/user/profile" class="edit-address-link">
                  <i class="fas fa-edit"></i>
                  Змінити адресу
                </a>
              </div>
            </div>
            <div v-else class="no-address">
              <i class="fas fa-exclamation-triangle"></i>
              <span>Адреса не вказана</span>
              <a href="/user/profile" class="add-address-link">Додати адресу в профілі</a>
            </div>
          </div>

          <!-- Delivery Section -->
          <div class="form-section">
            <h3 class="section-title">Доставка</h3>

            <!-- Debug: Create shipping methods button -->
            <div v-if="currentUser && currentUser.role === 'Admin'" class="debug-section">
              <button @click="createTestShippingMethods" class="btn-debug">
                Створити тестові методи доставки
              </button>
            </div>
            
            <div class="delivery-option">
              <label class="radio-label">
                <input 
                  type="radio" 
                  v-model="delivery.method" 
                  value="SelfPickup"
                  class="radio-input"
                />
                <span class="radio-custom"></span>
                <div class="option-content">
                  <div class="option-title">Самовивіз з магазину</div>
                  <div class="option-subtitle">Сьогодні</div>
                </div>
                <div class="option-price">Безкоштовно</div>
              </label>
            </div>

            <div class="delivery-option">
              <label class="radio-label">
                <input
                  type="radio"
                  v-model="delivery.method"
                  value="nova-poshta-branch"
                  class="radio-input"
                />
                <span class="radio-custom"></span>
                <div class="option-content">
                  <div class="option-title">До відділення Нової Пошти</div>
                  <div class="option-subtitle">1-2 дні</div>
                </div>
                <div class="option-price">від 50 ₴</div>
              </label>
            </div>

            <div class="delivery-option">
              <label class="radio-label">
                <input
                  type="radio"
                  v-model="delivery.method"
                  value="ukrposhta"
                  class="radio-input"
                />
                <span class="radio-custom"></span>
                <div class="option-content">
                  <div class="option-title">До відділення Укрпошти</div>
                  <div class="option-subtitle">2-3 дні</div>
                </div>
                <div class="option-price">від 30 ₴</div>
              </label>
            </div>

            <div class="delivery-option">
              <label class="radio-label">
                <input
                  type="radio"
                  v-model="delivery.method"
                  value="nova-poshta-courier"
                  class="radio-input"
                />
                <span class="radio-custom"></span>
                <div class="option-content">
                  <div class="option-title">Кур'єр Нової Пошти</div>
                  <div class="option-subtitle">1-2 дні</div>
                </div>
                <div class="option-price">від 80 ₴</div>
              </label>
            </div>

            <!-- Courier Address for Nova Poshta Courier -->
            <div v-if="delivery.method === 'nova-poshta-courier'" class="courier-address-section">
              <h4 class="office-title">Адреса для кур'єрської доставки</h4>

              <div class="courier-form">
                <div class="form-row">
                  <div class="form-group">
                    <label class="form-label">Місто</label>
                    <input
                      type="text"
                      v-model="courierAddress.city"
                      @input="searchCitiesForCourier"
                      placeholder="Введіть назву міста"
                      class="form-input"
                    />
                    <div v-if="citySuggestions.length > 0" class="city-suggestions">
                      <div
                        v-for="city in citySuggestions"
                        :key="city.ref"
                        class="city-suggestion"
                        @click="selectCity(city)"
                      >
                        {{ city.description }}, {{ city.area }}
                      </div>
                    </div>
                  </div>
                </div>

                <div class="form-row">
                  <div class="form-group">
                    <label class="form-label">Вулиця та номер будинку</label>
                    <input
                      type="text"
                      v-model="courierAddress.street"
                      placeholder="вул. Хрещатик, 1"
                      class="form-input"
                    />
                  </div>
                  <div class="form-group">
                    <label class="form-label">Квартира/офіс</label>
                    <input
                      type="text"
                      v-model="courierAddress.apartment"
                      placeholder="кв. 10"
                      class="form-input"
                    />
                  </div>
                </div>

                <div v-if="courierDeliveryCost" class="delivery-cost-info">
                  <div class="cost-item">
                    <span>Вартість доставки:</span>
                    <strong>{{ courierDeliveryCost.cost }} ₴</strong>
                  </div>
                  <div class="cost-item" v-if="courierDeliveryCost.deliveryDate">
                    <span>Термін доставки:</span>
                    <strong>{{ courierDeliveryCost.deliveryDate }}</strong>
                  </div>
                </div>
              </div>
            </div>

            <!-- Office Selection for Nova Poshta and UkrPoshta -->
            <div v-if="delivery.method === 'nova-poshta-branch' || delivery.method === 'ukrposhta'" class="office-selection">
              <h4 class="office-title">Оберіть відділення</h4>

              <div class="search-container">
                <input
                  type="text"
                  v-model="officeSearchQuery"
                  @input="searchOffices"
                  placeholder="Введіть назву міста або адресу"
                  class="office-search-input"
                />
                <i class="fas fa-search search-icon"></i>
              </div>

              <div v-if="loadingOffices" class="loading-offices">
                <i class="fas fa-spinner fa-spin"></i>
                Завантаження відділень...
              </div>

              <div v-else-if="offices.length > 0" class="offices-list">
                <div
                  v-for="office in offices"
                  :key="office.id"
                  class="office-item"
                  :class="{ 'selected': selectedDeliveryOffice && selectedDeliveryOffice.id === office.id }"
                  @click="selectOffice(office)"
                >
                  <div class="office-info">
                    <div class="office-name">{{ office.name }}</div>
                    <div class="office-address">{{ office.address }}</div>
                    <div class="office-schedule" v-if="office.schedule">{{ office.schedule }}</div>
                  </div>
                  <div class="office-select-icon">
                    <i class="fas fa-check" v-if="selectedDeliveryOffice && selectedDeliveryOffice.id === office.id"></i>
                  </div>
                </div>
              </div>

              <div v-else-if="officeSearchQuery && !loadingOffices" class="no-offices">
                Відділення не знайдено. Спробуйте змінити запит.
              </div>
            </div>
          </div>

          <!-- Payment Section -->
          <div class="form-section">
            <h3 class="section-title">Оплата</h3>
            
            <div class="payment-option">
              <label class="radio-label">
                <input 
                  type="radio" 
                  v-model="payment.method" 
                  value="on-delivery"
                  class="radio-input"
                />
                <span class="radio-custom"></span>
                <div class="option-content">
                  <div class="option-title">Оплата під час отримання товару</div>
                </div>
              </label>
            </div>

            <div class="payment-option">
              <label class="radio-label">
                <input 
                  type="radio" 
                  v-model="payment.method" 
                  value="prepaid"
                  class="radio-input"
                />
                <span class="radio-custom"></span>
                <div class="option-content">
                  <div class="option-title">Оплата зараз</div>
                </div>
              </label>
            </div>
          </div>



          <!-- Submit Button -->
          <button
            class="submit-btn"
            @click="proceedToPayment"
            :disabled="processingOrder || !userAddress"
          >
            <i v-if="processingOrder" class="fas fa-spinner fa-spin"></i>
            {{ processingOrder ? 'Обробка замовлення...' : 'Перейти до оплати' }}
          </button>
        </div>
      </div>

      <div class="right-section">
        <div class="cart-info">
          <div class="cart-header">
            <h2 class="summary-title">Кошик <span class="cart-count">{{ totalItems }} товар (-и) </span></h2>
            <button class="cart-edit-btn" @click="editCart">
              Редагувати
            </button>
          </div>
          <div class="cart-summary">
            <!-- Cart Items List -->
            <div v-if="loading" class="loading-state">
              <i class="fas fa-spinner fa-spin"></i>
              Завантаження...
            </div>

            <div v-else-if="error" class="error-state">
              <i class="fas fa-exclamation-triangle"></i>
              {{ error }}
            </div>

            <div v-else-if="cartItems.length === 0" class="empty-cart">
              <i class="fas fa-shopping-cart"></i>
              Корзина порожня
            </div>

            <div v-else class="cart-items-list">
              <div v-for="item in cartItems" :key="item.id" class="cart-item-mini">
                <div class="item-image">
                  <img
                    :src="getProductImageUrlSafe(item)"
                    :alt="item.productName"
                    :data-product-id="getProductId(item)"
                    @error="handleImageError"
                    loading="lazy"
                  />
                </div>
                <div class="item-details">
                  <div class="item-name">{{ item.productName }}</div>
                  <div class="item-attributes" v-if="item.attributes">
                    <span v-for="(value, key) in parseAttributes(item.attributes)" :key="key" class="attribute">
                      {{ key }}: {{ value }}
                    </span>
                  </div>
                  <div class="item-quantity-price">
                    <span class="quantity">{{ item.quantity }} шт.</span>
                    <span class="price">{{ (item.price * item.quantity).toFixed(2) }} ₴</span>
                  </div>
                </div>
              </div>
            </div>

            <div class="summary-divider"></div>

            <div class="summary-row">
              <span>{{ totalItems }} товари на суму</span>
              <span class="summary-value">{{ originalTotal }} ₴</span>
            </div>
            <div class="summary-row">
              <span>Знижка</span>
              <span class="summary-value discount">{{ discount }} ₴</span>
            </div>

            <!-- Знижка від купона -->
            <CouponSummary :coupon-discount="couponDiscount" />

            <!-- Сепаратор перед вартістю доставки, якщо є знижка від купона -->
            <div v-if="couponDiscount && couponDiscount.discountAmount > 0" class="summary-divider"></div>

            <div class="summary-row">
              <span>Вартість доставки</span>
              <span class="summary-delivery" :class="{ 'free': !shippingCost || shippingCost.cost === 0 }">
                {{ shippingCost ? (shippingCost.cost === 0 ? 'Безкоштовно' : `${Math.round(shippingCost.cost)} ₴`) : 'Не вибрано' }}
              </span>
            </div>

            <!-- Інформація про вибране відділення -->
            <div v-if="selectedDeliveryOffice" class="summary-row delivery-office-info">
              <span>Відділення</span>
              <span class="delivery-office-details">
                {{ formatDeliveryOfficeInfo() }}
              </span>
            </div>
            <div class="summary-divider"></div>
            <div class="summary-row total">
              <span>До оплати</span>
              <span class="summary-value">{{ finalTotal }} ₴</span>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, computed, nextTick, watch } from 'vue';
import CartService from '@/services/cart.service';
import OrderService from '@/services/order.service';
import UserService from '@/services/user.service';
import NovaPoshtaService from '@/services/novaposhta.service';
import AddressService from '@/services/address.service';
import ShippingService from '@/services/shipping.service';
import CouponSummary from '@/components/cart/CouponSummary.vue';
import { useToast } from '@/composables/useToast';

// Toast composable
const { showToast } = useToast();

// User data
const currentUser = ref(null);
const userAddress = ref(null);

const recipient = ref({
  firstName: '',
  lastName: '',
  phone: '',
  email: ''
});

const delivery = ref({
  method: 'pickup'
});

const payment = ref({
  method: 'on-delivery'
});

// Cart data
const cartItems = ref([]);
const loading = ref(false);
const error = ref(null);

// Order data
const orderData = ref(null);
const appliedCoupon = ref(null);
const createdOrder = ref(null);
const processingOrder = ref(false);
const orderError = ref(null);

// Shipping data
const selectedDeliveryOffice = ref(null);
const shippingCost = ref(null);
const offices = ref([]);
const loadingOffices = ref(false);

// Courier delivery data
const courierAddress = ref({
  city: '',
  cityRef: '',
  street: '',
  apartment: ''
});
const citySuggestions = ref([]);
const courierDeliveryCost = ref(null);
const loadingCourierCost = ref(false);
const officeSearchQuery = ref('');

// Image loading
const imageCache = ref(new Map());
const loadingImages = ref(new Set());
const placeholderImage = '/placeholder-product.svg';

// Computed properties for cart calculations
const totalItems = computed(() => {
  return cartItems.value.reduce((total, item) => total + item.quantity, 0);
});

const originalTotal = computed(() => {
  // Використовуємо дані з orderData, якщо доступні
  if (orderData.value && orderData.value.cartSummary) {
    return orderData.value.cartSummary.originalTotal;
  }
  // Fallback на розрахунок з cartItems
  return cartItems.value.reduce((total, item) => total + (item.price * item.quantity), 0).toFixed(2);
});

const discount = computed(() => {
  // Використовуємо дані з orderData, якщо доступні
  if (orderData.value && orderData.value.cartSummary) {
    return orderData.value.cartSummary.discount || 0;
  }
  return 0;
});

const couponDiscount = computed(() => {
  // Отримуємо інформацію про купон з orderData
  if (orderData.value && orderData.value.couponDiscount) {
    return orderData.value.couponDiscount;
  }
  return null;
});

const finalTotal = computed(() => {
  // Базова сума з урахуванням купонів
  let baseTotal;
  if (orderData.value && orderData.value.cartSummary) {
    baseTotal = couponDiscount.value ? couponDiscount.value.finalAmount : orderData.value.cartSummary.subtotal;
  } else {
    const couponDiscountAmount = couponDiscount.value ? couponDiscount.value.discountAmount : 0;
    baseTotal = parseFloat(originalTotal.value) - discount.value - couponDiscountAmount;
  }

  // Додаємо вартість доставки
  const deliveryCost = shippingCost.value ? shippingCost.value.cost : 0;
  return (baseTotal + deliveryCost).toFixed(2);
});

// Prepare shipping address for order creation
function prepareShippingAddress() {
  let shippingAddress;

  if (delivery.value.method === 'nova-poshta-courier') {
    // Для кур'єрської доставки використовуємо введену адресу
    const street = courierAddress.value.apartment
      ? `${courierAddress.value.street}, ${courierAddress.value.apartment}`
      : courierAddress.value.street;

    shippingAddress = {
      region: userAddress.value.region,
      city: courierAddress.value.city,
      street: street,
      postalCode: userAddress.value.postalCode || '01001' // fallback postal code
    };
  } else if (delivery.value.method === 'nova-poshta-branch' || delivery.value.method === 'ukrposhta') {
    // Для відділень використовуємо адресу відділення
    shippingAddress = {
      region: userAddress.value.region,
      city: userAddress.value.city,
      street: selectedDeliveryOffice.value ? selectedDeliveryOffice.value.address : userAddress.value.street,
      postalCode: userAddress.value.postalCode || '01001'
    };
  } else {
    // Для інших методів використовуємо адресу користувача
    shippingAddress = {
      region: userAddress.value.region,
      city: userAddress.value.city,
      street: userAddress.value.street,
      postalCode: userAddress.value.postalCode || '01001'
    };
  }

  // Валідація обов'язкових полів
  if (!shippingAddress.region || !shippingAddress.city || !shippingAddress.street || !shippingAddress.postalCode) {
    throw new Error('Не всі обов\'язкові поля адреси заповнені');
  }

  console.log('Prepared shipping address:', shippingAddress);
  return shippingAddress;
}

// Prepare shipping method for order creation
function prepareShippingMethod() {
  const methodNames = {
    'nova-poshta-courier': 'Нова Пошта (кур\'єр)',
    'nova-poshta-branch': 'Нова Пошта (відділення)',
    'ukrposhta': 'Укрпошта',
    'pickup': 'Самовивіз'
  };

  let deliveryCost = 0;

  // Отримуємо вартість доставки
  if (delivery.value.method === 'nova-poshta-courier' && courierDeliveryCost.value) {
    deliveryCost = courierDeliveryCost.value.cost;
  } else {
    deliveryCost = shippingCost.value ? shippingCost.value.cost : 0;
  }

  const shippingMethod = {
    name: methodNames[delivery.value.method] || delivery.value.method,
    cost: deliveryCost,
    method: delivery.value.method
  };

  if (selectedDeliveryOffice.value) {
    shippingMethod.officeInfo = {
      id: selectedDeliveryOffice.value.id,
      name: selectedDeliveryOffice.value.name,
      address: selectedDeliveryOffice.value.address
    };
  }

  console.log('Prepared shipping method:', shippingMethod);
  return shippingMethod;
}

// Debug method to create test shipping methods
async function createTestShippingMethods() {
  try {
    console.log('Creating test shipping methods...');
    const response = await ShippingService.createTestShippingMethods();
    console.log('Test shipping methods created:', response);
    showToast('Тестові методи доставки створено успішно!', 'success');
  } catch (error) {
    console.error('Error creating test shipping methods:', error);
    showToast('Помилка створення тестових методів доставки: ' + error.message, 'error');
  }
}

async function proceedToPayment() {
  // Перевірка заповненості полів одержувача
  if (!recipient.value.firstName || !recipient.value.lastName || !recipient.value.phone || !recipient.value.email) {
    orderError.value = 'Будь ласка, заповніть всі поля одержувача (ім\'я, прізвище, телефон, email)';
    showToast(orderError.value, 'error');
    return;
  }

  // Валідація email
  const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
  if (!emailRegex.test(recipient.value.email)) {
    orderError.value = 'Будь ласка, введіть коректну електронну адресу';
    showToast(orderError.value, 'error');
    return;
  }

  // Валідація телефону (базова)
  const phoneRegex = /^[\+]?[0-9\s\-\(\)]{10,}$/;
  if (!phoneRegex.test(recipient.value.phone)) {
    orderError.value = 'Будь ласка, введіть коректний номер телефону';
    showToast(orderError.value, 'error');
    return;
  }

  // Перевірка наявності адреси користувача
  if (!userAddress.value || !userAddress.value.region || !userAddress.value.city || !userAddress.value.street) {
    orderError.value = 'Для оформлення замовлення необхідно додати повну адресу доставки в профілі (регіон, місто, вулиця)';
    showToast(orderError.value, 'error');
    return;
  }

  // Валідація вибору відділення для методів доставки, які цього потребують
  if ((delivery.value.method === 'nova-poshta-branch' || delivery.value.method === 'ukrposhta') && !selectedDeliveryOffice.value) {
    showToast('Будь ласка, оберіть відділення для доставки', 'error');
    return;
  }

  // Валідація адреси для кур'єрської доставки
  if (delivery.value.method === 'nova-poshta-courier') {
    if (!courierAddress.value.city || !courierAddress.value.street) {
      showToast('Будь ласка, заповніть адресу для кур\'єрської доставки (місто та вулицю)', 'error');
      return;
    }
    if (!courierAddress.value.city) {
      showToast('Будь ласка, оберіть місто зі списку пропозицій', 'error');
      return;
    }
  }

  try {
    processingOrder.value = true;
    orderError.value = null;

    // 1. Створюємо адресу доставки
    console.log('Creating shipping address...');
    const shippingAddressData = prepareShippingAddress();
    console.log('Address data to create:', shippingAddressData);

    const addressResponse = await AddressService.createAddress(shippingAddressData);
    console.log('Full address response:', addressResponse);

    // Отримуємо ID адреси з відповіді
    let shippingAddressId;
    if (addressResponse.data && addressResponse.data.addressId) {
      shippingAddressId = addressResponse.data.addressId;
    } else if (addressResponse.data && addressResponse.data.id) {
      shippingAddressId = addressResponse.data.id;
    } else if (addressResponse.addressId) {
      shippingAddressId = addressResponse.addressId;
    } else {
      throw new Error('Не вдалося отримати ID створеної адреси');
    }

    console.log('Shipping address ID:', shippingAddressId);

    // 2. Отримуємо реальний ID методу доставки з API
    const shippingMethodData = prepareShippingMethod();
    console.log('Shipping method data:', shippingMethodData);

    // Знаходимо метод доставки за назвою
    let shippingMethod = await ShippingService.findShippingMethodByName(delivery.value.method);

    if (!shippingMethod) {
      console.warn(`Метод доставки "${delivery.value.method}" не знайдено, спробуємо створити тестові методи`);

      try {
        // Спробуємо створити тестові методи доставки
        await ShippingService.createTestShippingMethods();
        console.log('Тестові методи доставки створено');

        // Спробуємо знайти метод ще раз
        shippingMethod = await ShippingService.findShippingMethodByName(delivery.value.method);
      } catch (createError) {
        console.error('Не вдалося створити тестові методи доставки:', createError);
      }

      if (!shippingMethod) {
        throw new Error(`Метод доставки "${delivery.value.method}" не знайдено в системі. Зверніться до адміністратора.`);
      }
    }

    const shippingMethodId = shippingMethod.id;
    console.log('Found shipping method:', shippingMethod);
    console.log('Using shipping method ID:', shippingMethodId);

    // 3. Валідуємо обов'язкові GUID параметри
    if (!currentUser.value?.id) {
      throw new Error('ID користувача не знайдено. Спробуйте увійти в систему знову.');
    }

    if (!shippingAddressId) {
      throw new Error('ID адреси доставки не знайдено. Перевірте адресу в профілі.');
    }

    if (!shippingMethodId) {
      throw new Error('ID методу доставки не знайдено. Оберіть метод доставки.');
    }

    // 4. Підготовуємо дані для checkout
    // Mapping frontend payment method to backend PaymentMethod enum
    const paymentMethodMapping = {
      'card': 0,           // PaymentMethod.Card
      'paypal': 1,         // PaymentMethod.PayPal
      'bank': 2,           // PaymentMethod.BankTransfer
      'cash': 2,           // PaymentMethod.BankTransfer for cash
      'on-delivery': 2,    // PaymentMethod.BankTransfer for cash on delivery
      'prepaid': 0         // PaymentMethod.Card for prepaid
    };

    const backendPaymentMethod = paymentMethodMapping[payment.value.method] !== undefined
      ? paymentMethodMapping[payment.value.method]
      : 0; // Default to Card

    const checkoutData = {
      userId: currentUser.value.id,
      shippingAddressId: shippingAddressId,
      shippingMethodId: shippingMethodId,
      paymentMethod: backendPaymentMethod
    };

    console.log('Creating order with checkout data:', checkoutData);
    console.log('Final total:', finalTotal.value);
    console.log('Shipping cost:', delivery.value.method === 'nova-poshta-courier' ? courierDeliveryCost.value?.cost : shippingCost.value?.cost);
    console.log('Delivery method:', delivery.value.method);
    console.log('User address:', userAddress.value);
    console.log('Courier address:', courierAddress.value);

    // 4. Перевіряємо, чи є товари в корзині
    console.log('Checking cart before checkout...');
    try {
      const cartResponse = await CartService.getCart();
      const cartItems = cartResponse.data.data?.items || [];
      console.log('Cart items:', cartItems);

      if (!cartItems || cartItems.length === 0) {
        throw new Error('Корзина порожня. Додайте товари до корзини перед оформленням замовлення.');
      }
    } catch (cartError) {
      console.error('Error checking cart:', cartError);
      throw new Error('Не вдалося перевірити корзину. Спробуйте оновити сторінку.');
    }

    // 5. Створюємо замовлення через checkout
    console.log('Creating order with checkout data:', checkoutData);
    const checkoutResponse = await OrderService.checkout(checkoutData);

    console.log('Checkout response:', checkoutResponse);

    if (!checkoutResponse || !checkoutResponse.data) {
      throw new Error('Не вдалося створити замовлення. Спробуйте ще раз.');
    }

    createdOrder.value = checkoutResponse.data;
    console.log('Order created:', createdOrder.value);
    console.log('Current user roles:', currentUser.value?.roles);

    // 2. Застосовуємо купон, якщо є
    if (appliedCoupon.value && appliedCoupon.value.code) {
      console.log('Applying coupon:', appliedCoupon.value.code);
      try {
        await OrderService.applyCoupon(createdOrder.value.id, appliedCoupon.value.code);
        console.log('Coupon applied successfully');
      } catch (couponError) {
        console.warn('Failed to apply coupon:', couponError);
        // Продовжуємо без купона
      }
    }

    // 3. Отримуємо інформацію про автоматично створений платіж
    console.log('Getting payment information for order:', createdOrder.value.id);
    try {
      const paymentResponse = await OrderService.getPaymentByOrderId(createdOrder.value.id);
      console.log('Payment information:', paymentResponse.data);

      if (paymentResponse.data && paymentResponse.data.data) {
        console.log('Payment created successfully:', {
          paymentId: paymentResponse.data.data.id,
          status: paymentResponse.data.data.status,
          method: paymentResponse.data.data.paymentMethod,
          amount: paymentResponse.data.data.amount
        });
      }
    } catch (paymentError) {
      console.warn('Could not retrieve payment information:', paymentError);
      // Продовжуємо без інформації про платіж
    }

    // 4. Очищуємо sessionStorage після успішного оформлення
    sessionStorage.removeItem('orderData');

    // 5. Тимчасово перенаправляємо на головну сторінку замість сторінки оплати
    console.log('Order created successfully! Order ID:', createdOrder.value.id);
    showToast('Замовлення успішно створено!', 'success');

    // Перенаправляємо на сторінку замовлень користувача
    setTimeout(() => {
      window.location.href = '/user/profile';
    }, 2000);

  } catch (error) {
    console.error('Error processing order:', error);

    // Детальна обробка помилок
    let errorMessage = 'Помилка при оформленні замовлення';

    if (error.response?.data?.errors) {
      // Якщо є специфічні помилки валідації
      const errors = error.response.data.errors;
      if (errors.ShippingAddressId) {
        errorMessage = 'Помилка з адресою доставки: ' + errors.ShippingAddressId.join(', ');
      } else if (errors.ShippingMethodId) {
        errorMessage = 'Помилка з методом доставки: ' + errors.ShippingMethodId.join(', ');
      } else {
        errorMessage = Object.values(errors).flat().join(', ');
      }
    } else if (error.response?.data?.message) {
      errorMessage = error.response.data.message;
    } else if (error.message) {
      errorMessage = error.message;
    }

    orderError.value = errorMessage;
    showToast(orderError.value, 'error');
  } finally {
    processingOrder.value = false;
  }
}

// User profile methods
async function loadUserProfile() {
  try {
    // Завантажуємо основний профіль користувача
    const response = await UserService.getCurrentUser();
    currentUser.value = response.data.data;

    // Заповнюємо поля одержувача з профілю користувача
    fillRecipientFromUserProfile(currentUser.value);

    // Завантажуємо адреси користувача з окремого endpoint
    await loadUserAddress();

  } catch (error) {
    console.error('Error loading user profile:', error);
    orderError.value = 'Помилка завантаження профілю користувача';
  }
}

// Handler for fill recipient button
function handleFillRecipient() {
  if (!currentUser.value) {
    showToast('Дані користувача ще не завантажені. Спробуйте пізніше.', 'error');
    return;
  }

  fillRecipientFromUserProfile(currentUser.value);
}

// Fill recipient fields from user profile
function fillRecipientFromUserProfile(user) {
  if (!user) {
    showToast('Немає даних користувача для заповнення', 'error');
    return;
  }

  recipient.value = {
    firstName: user.firstName || user.username || '',
    lastName: user.lastName || '',
    phone: user.phone || '',
    email: user.email || ''
  };

  showToast('Поля одержувача заповнено з профілю користувача', 'success');
}

async function loadUserAddress() {
  try {
    const token = localStorage.getItem('token');
    if (!token) {
      orderError.value = 'Необхідно увійти в систему';
      return;
    }

    const response = await fetch('/api/users/me/addresses', {
      headers: {
        'Authorization': `Bearer ${token}`,
        'Content-Type': 'application/json'
      }
    });

    if (response.ok) {
      const addressesData = await response.json();
      const addresses = addressesData.success ? addressesData.data : addressesData;

      console.log('User addresses loaded:', addresses);

      if (addresses && Array.isArray(addresses) && addresses.length > 0) {
        // Використовуємо першу адресу як основну
        const primaryAddress = addresses[0];
        userAddress.value = primaryAddress;
        console.log('Primary address set:', userAddress.value);

        // Автоматично заповнюємо поля кур'єрської доставки з адреси користувача
        fillCourierAddressFromUserProfile(primaryAddress);

        // Очищуємо помилку, якщо адреса знайдена
        if (orderError.value && orderError.value.includes('адресу доставки')) {
          orderError.value = null;
        }
      } else {
        orderError.value = 'Для оформлення замовлення необхідно додати адресу доставки в профілі';
        console.warn('User has no addresses');
      }
    } else {
      console.error('Failed to load user addresses');
      orderError.value = 'Помилка завантаження адреси користувача';
    }
  } catch (error) {
    console.error('Error loading user address:', error);
    orderError.value = 'Помилка завантаження адреси користувача';
  }
}

// Fill courier address from user profile
function fillCourierAddressFromUserProfile(address) {
  if (!address) return;

  // Заповнюємо всі поля крім квартири
  courierAddress.value.city = address.city || '';
  courierAddress.value.street = address.street || '';
  // Квартира залишається порожньою для ручного введення
  courierAddress.value.apartment = '';

  // Якщо є місто, шукаємо його ref через API
  if (address.city) {
    searchCityRefForUserCity(address.city);
  }

  console.log('Courier address filled from user profile:', courierAddress.value);
}

async function searchCityRefForUserCity(cityName) {
  try {
    const cities = await NovaPoshtaService.getCities(cityName);
    const matchedCity = cities.find(city =>
      city.description.toLowerCase() === cityName.toLowerCase()
    );

    if (matchedCity) {
      courierAddress.value.cityRef = matchedCity.ref;
      console.log('Found city ref for user city:', matchedCity);

      // Розраховуємо вартість доставки
      calculateCourierDeliveryCost();
    }
  } catch (error) {
    console.error('Error finding city ref for user city:', error);
  }
}

// Order data methods
function loadOrderData() {
  try {
    const savedOrderData = sessionStorage.getItem('orderData');
    if (savedOrderData) {
      orderData.value = JSON.parse(savedOrderData);
      appliedCoupon.value = orderData.value.appliedCoupon;
      console.log('Loaded order data:', orderData.value);
    }
  } catch (error) {
    console.error('Error loading order data:', error);
    orderData.value = null;
    appliedCoupon.value = null;
  }
}

// Cart methods
async function fetchCart() {
  try {
    loading.value = true;
    const response = await CartService.getCart();
    cartItems.value = response.data.data.items;
    error.value = null;

    // Завантажуємо зображення для товарів в корзині
    nextTick(() => {
      preloadImages();
    });
  } catch(err) {
    console.error('Error fetching cart:', err);
    error.value = 'Failed to load cart. Please try again.';
  } finally {
    loading.value = false;
  }
}

// Image methods (copied from CartPage)
function getProductId(product) {
  const id = product.productId || product.id;
  return id;
}

function getProductImageUrlSafe(product) {
  const productId = getProductId(product);

  // Якщо є пряме посилання на зображення, використовуємо його
  if (product.image || product.mainImage || product.imageUrl || product.productImage) {
    const directUrl = product.image || product.mainImage || product.imageUrl || product.productImage;
    return directUrl;
  }

  // Спробуємо створити URL на основі productId та стандартних шляхів
  if (productId) {
    // Перевіряємо кеш
    if (imageCache.value.has(productId)) {
      return imageCache.value.get(productId);
    }

  }

  // Fallback на placeholder
  return placeholderImage;
}

async function loadProductImage(productId) {
  if (loadingImages.value.has(productId) || imageCache.value.has(productId)) {
    return;
  }

  loadingImages.value.add(productId);

  try {
    const apiUrl = import.meta.env.VUE_APP_API_URL || 'http://localhost:5296';
    const imageEndpoint = `${apiUrl}/api/universal/images/product/${productId}/all`;

    const response = await fetch(imageEndpoint);

    if (!response || !response.ok) {
      imageCache.value.set(productId, placeholderImage);
      return;
    }

    if (response.ok) {
      const data = await response.json();
      let imageUrl = null;

      // Перевіряємо різні формати відповіді API
      if (data.success && data.data) {
        data.data.forEach(element => {
          if (element.isMain == true) {
            imageUrl = element.url;
          }
        });

        // Якщо головне зображення не знайдено, беремо перше доступне
        if (!imageUrl && data.data.length > 0) {
          imageUrl = data.data[0].url;
        }
      }

      if (imageUrl) {
        imageCache.value.set(productId, imageUrl);

        // Оновлюємо зображення в DOM
        const imgElements = document.querySelectorAll(`img[data-product-id="${productId}"]`);
        imgElements.forEach(img => {
          img.src = imageUrl;
        });
      } else {
        imageCache.value.set(productId, placeholderImage);
      }
    }
  } catch (error) {
    console.error('Error loading product image:', error);
    imageCache.value.set(productId, placeholderImage);
  } finally {
    loadingImages.value.delete(productId);
  }
}

function handleImageError(event) {
  event.target.src = placeholderImage;
}

function preloadImages() {
  if (cartItems.value && cartItems.value.length > 0) {
    cartItems.value.forEach(cartItem => {
      const productId = getProductId(cartItem);

      if (productId && !cartItem.image && !cartItem.mainImage && !cartItem.imageUrl && !cartItem.productImage) {
        // Завантажуємо зображення тільки якщо немає прямого URL
        setTimeout(() => {
          loadProductImage(productId);
        }, 0);
      }
    });
  }
}

function parseAttributes(attributes) {
  if (typeof attributes === 'string') {
    try {
      return JSON.parse(attributes);
    } catch (e) {
      return {};
    }
  }
  return attributes || {};
}

// Shipping methods
function calculateShippingCost(deliveryMethod) {
  if (!deliveryMethod) {
    shippingCost.value = null;
    return;
  }

  // Розрахунок вартості доставки на основі вибраного методу
  switch (deliveryMethod) {
    case 'pickup':
      shippingCost.value = { cost: 0, currency: 'UAH' };
      break;
    case 'nova-poshta-branch':
      shippingCost.value = { cost: 50, currency: 'UAH' };
      break;
    case 'ukrposhta':
      shippingCost.value = { cost: 30, currency: 'UAH' };
      break;
    case 'nova-poshta-courier':
      shippingCost.value = { cost: 80, currency: 'UAH' };
      break;
    default:
      shippingCost.value = { cost: 0, currency: 'UAH' };
  }

  console.log('Calculated shipping cost for', deliveryMethod, ':', shippingCost.value);
}

// Courier delivery methods
async function searchCitiesForCourier() {
  if (!courierAddress.value.city || courierAddress.value.city.length < 2) {
    citySuggestions.value = [];
    return;
  }

  try {
    const cities = await NovaPoshtaService.getCities(courierAddress.value.city);
    citySuggestions.value = cities.slice(0, 10); // Обмежуємо до 10 результатів
  } catch (error) {
    console.error('Error searching cities:', error);
    citySuggestions.value = [];
  }
}

function selectCity(city) {
  courierAddress.value.city = city.description;
  courierAddress.value.cityRef = city.ref;
  citySuggestions.value = [];

  // Розраховуємо вартість доставки після вибору міста
  calculateCourierDeliveryCost();
}

async function calculateCourierDeliveryCost() {
  if (!courierAddress.value.cityRef || !userAddress.value) {
    return;
  }

  try {
    loadingCourierCost.value = true;

    // Використовуємо Київ як місто відправлення (можна змінити на реальне місто продавця)
    const kievCityRef = 'e71abb60-4b33-11e4-ab6d-005056801329';

    const costData = await NovaPoshtaService.calculateDeliveryCost({
      citySender: kievCityRef,
      cityRecipient: courierAddress.value.cityRef,
      weight: 1, // Можна розрахувати на основі товарів у кошику
      serviceType: 'WarehouseDoors', // Кур'єрська доставка
      cost: finalTotal.value || 100
    });

    const dateData = await NovaPoshtaService.calculateDeliveryDate({
      citySender: kievCityRef,
      cityRecipient: courierAddress.value.cityRef,
      serviceType: 'WarehouseDoors'
    });

    courierDeliveryCost.value = {
      cost: costData[0]?.Cost || 0,
      deliveryDate: dateData[0]?.DeliveryDate || 'Не визначено'
    };

  } catch (error) {
    console.error('Error calculating courier delivery cost:', error);
    courierDeliveryCost.value = {
      cost: 80, // Fallback вартість
      deliveryDate: '1-2 дні'
    };
  } finally {
    loadingCourierCost.value = false;
  }
}

// Office selection methods
async function searchOffices() {
  if (!officeSearchQuery.value || officeSearchQuery.value.length < 3) {
    offices.value = [];
    return;
  }

  loadingOffices.value = true;

  try {
    if (delivery.value.method === 'nova-poshta-branch') {
      await searchNovaPoshtaOffices();
    } else if (delivery.value.method === 'ukrposhta') {
      await searchUkrPoshtaOffices();
    } else {
      offices.value = [];
    }

  } catch (error) {
    console.error('Error searching offices:', error);
    offices.value = [];
  } finally {
    loadingOffices.value = false;
  }
}

async function searchNovaPoshtaOffices() {
  try {
    // Спочатку шукаємо міста
    const cities = await NovaPoshtaService.getCities(officeSearchQuery.value);

    if (cities && cities.length > 0) {
      // Беремо перше знайдене місто
      const city = cities[0];

      // Отримуємо відділення в цьому місті
      const warehouses = await NovaPoshtaService.getWarehouses(city.ref);

      // Форматуємо дані для відображення
      offices.value = warehouses.map(warehouse => ({
        id: warehouse.ref || warehouse.Ref,
        name: warehouse.description || warehouse.Description,
        address: NovaPoshtaService.formatWarehouseAddress(warehouse),
        schedule: warehouse.schedule || 'Пн-Пт: 8:00-20:00',
        cityRef: city.ref,
        cityName: city.description
      }));
    } else {
      // Якщо міста не знайдено, пробуємо пошук відділень за назвою
      const warehouses = await NovaPoshtaService.searchWarehouses(officeSearchQuery.value);

      offices.value = warehouses.map(warehouse => ({
        id: warehouse.ref || warehouse.Ref,
        name: warehouse.description || warehouse.Description,
        address: NovaPoshtaService.formatWarehouseAddress(warehouse),
        schedule: warehouse.schedule || 'Пн-Пт: 8:00-20:00'
      }));
    }
  } catch (error) {
    console.error('Error searching Nova Poshta offices:', error);

    // Fallback до мок даних
    offices.value = generateMockOffices('nova-poshta-branch', officeSearchQuery.value);
  }
}

async function searchUkrPoshtaOffices() {
  try {
    // Симулюємо затримку API
    await new Promise(resolve => setTimeout(resolve, 500));

    // Базові відділення Укрпошти
    const baseOffices = [
      { id: 11, name: 'Поштове відділення №01001', address: 'вул. Хрещатик, 22, Київ', schedule: 'Пн-Пт: 8:00-18:00, Сб: 9:00-15:00' },
      { id: 12, name: 'Поштове відділення №01004', address: 'вул. Саксаганського, 10, Київ', schedule: 'Пн-Пт: 8:00-17:00, Сб: 9:00-14:00' },
      { id: 13, name: 'Поштове відділення №01010', address: 'вул. Антоновича, 5, Київ', schedule: 'Пн-Сб: 8:00-18:00' },
      { id: 14, name: 'Поштове відділення №01015', address: 'просп. Перемоги, 30, Київ', schedule: 'Пн-Пт: 8:00-19:00' },
      { id: 15, name: 'Поштове відділення №01020', address: 'вул. Володимирська, 45, Київ', schedule: 'Пн-Пт: 8:00-18:00' },
      { id: 16, name: 'Поштове відділення №01025', address: 'вул. Лесі Українки, 12, Київ', schedule: 'Пн-Сб: 8:00-17:00' },
      { id: 17, name: 'Поштове відділення №01030', address: 'вул. Грушевського, 8, Київ', schedule: 'Пн-Пт: 8:00-18:00' },
      { id: 18, name: 'Поштове відділення №01035', address: 'вул. Шевченка, 25, Київ', schedule: 'Пн-Пт: 8:00-17:00' },
      { id: 19, name: 'Поштове відділення №02000', address: 'вул. Оболонська, 15, Київ', schedule: 'Пн-Сб: 8:00-18:00' },
      { id: 20, name: 'Поштове відділення №03000', address: 'вул. Академіка Палладіна, 20, Київ', schedule: 'Пн-Пт: 8:00-17:00' }
    ];

    // Фільтруємо за пошуковим запитом
    const searchTerm = officeSearchQuery.value.toLowerCase();
    const filteredOffices = baseOffices.filter(office =>
      office.name.toLowerCase().includes(searchTerm) ||
      office.address.toLowerCase().includes(searchTerm) ||
      searchTerm.includes('київ') ||
      searchTerm.includes('пошт')
    );

    offices.value = filteredOffices;

  } catch (error) {
    console.error('Error searching UkrPoshta offices:', error);
    offices.value = [];
  }
}

function generateMockOffices(method, query) {
  const baseOffices = method === 'nova-poshta-branch' ? [
    { id: 1, name: 'Відділення №1', address: 'вул. Хрещатик, 1, Київ', schedule: 'Пн-Пт: 8:00-20:00, Сб: 9:00-18:00' },
    { id: 2, name: 'Відділення №5', address: 'вул. Велика Васильківська, 15, Київ', schedule: 'Пн-Пт: 8:00-20:00' },
    { id: 3, name: 'Відділення №12', address: 'просп. Перемоги, 25, Київ', schedule: 'Пн-Нд: 8:00-22:00' },
    { id: 4, name: 'Відділення №20', address: 'вул. Володимирська, 40, Київ', schedule: 'Пн-Пт: 8:00-20:00' },
    { id: 5, name: 'Відділення №35', address: 'вул. Лесі Українки, 18, Київ', schedule: 'Пн-Сб: 8:00-19:00' }
  ] : [
    { id: 11, name: 'Поштове відділення №01001', address: 'вул. Хрещатик, 22, Київ', schedule: 'Пн-Пт: 8:00-18:00' },
    { id: 12, name: 'Поштове відділення №01004', address: 'вул. Саксаганського, 10, Київ', schedule: 'Пн-Пт: 8:00-17:00' },
    { id: 13, name: 'Поштове відділення №01010', address: 'вул. Антоновича, 5, Київ', schedule: 'Пн-Сб: 8:00-18:00' }
  ];

  if (!query || query.length < 3) {
    return baseOffices;
  }

  const searchTerm = query.toLowerCase();
  return baseOffices.filter(office =>
    office.address.toLowerCase().includes(searchTerm) ||
    office.name.toLowerCase().includes(searchTerm) ||
    searchTerm.includes('київ') ||
    (method === 'ukrposhta' && searchTerm.includes('пошт'))
  );
}

function selectOffice(office) {
  selectedDeliveryOffice.value = office;
  console.log('Selected office:', office);
}

// Watcher для автоматичного розрахунку вартості доставки
watch(() => delivery.value.method, (newMethod, oldMethod) => {
  calculateShippingCost(newMethod);

  // Очищуємо вибране відділення при зміні методу доставки
  if (oldMethod && newMethod !== oldMethod) {
    selectedDeliveryOffice.value = null;
    offices.value = [];
    officeSearchQuery.value = '';

    // Очищуємо кур'єрську адресу тільки якщо змінюємо з кур'єрської доставки
    if (oldMethod === 'nova-poshta-courier') {
      courierAddress.value = {
        city: '',
        cityRef: '',
        street: '',
        apartment: ''
      };
      citySuggestions.value = [];
      courierDeliveryCost.value = null;
    } else if (newMethod === 'nova-poshta-courier' && userAddress.value) {
      // Заповнюємо кур'єрську адресу при переключенні на кур'єрську доставку
      fillCourierAddressFromUserProfile(userAddress.value);
    }
  }
}, { immediate: true });

// Utility methods
function formatDeliveryOfficeInfo() {
  if (!selectedDeliveryOffice.value) return '';
  return `${selectedDeliveryOffice.value.address}`;
}

function editCart() {
  // Перенаправляємо користувача до сторінки корзини для редагування
  window.location.href = '/cart';
}

// Mount
onMounted(async () => {
  // Завантажуємо профіль користувача та перевіряємо адресу
  await loadUserProfile();

  // Завантажуємо дані замовлення з sessionStorage
  loadOrderData();

  await fetchCart();

  // Якщо корзина порожня, перенаправляємо назад на сторінку корзини
  if (!cartItems.value || cartItems.value.length === 0) {
    window.location.href = '/cart';
  }
});
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Rubik:wght@300;400;500;600;700&display=swap');

.order-page {
  background-color: #ffffff;
  min-height: 100vh;
  font-family: 'Rubik', sans-serif;
}

.page-container {
  max-width: 1200px;
  margin: 0 auto;
  padding: 20px 20px;
  display: flex;
  gap: 40px;
}

.left-section {
  flex: 1;
  max-width: 600px;
}

.right-section {
  flex: 1;
  max-width: 400px;
}

.page-title {
  font-size: 30px;
  font-weight: 600;
  margin-bottom: 10px;
  margin-left: 26%;
  padding-top: 20px;
  color: #1a1a1a;
  font-family: 'Rubik', sans-serif;
}

.error-message {
  background-color: #fff3cd;
  border: 1px solid #ffeaa7;
  border-radius: 8px;
  padding: 15px;
  margin: 0 26% 20px 26%;
  color: #856404;
  display: flex;
  align-items: center;
  gap: 10px;
  font-size: 14px;
  font-family: 'Rubik', sans-serif;
}

.error-message i {
  color: #F27318E3;
  font-size: 16px;
}

/* Address Display Styles */
.address-display {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  background: #f8f9fa;
  border: 1px solid #e9ecef;
  border-radius: 8px;
  padding: 16px;
}

.address-info {
  flex: 1;
}

.address-line {
  margin-bottom: 4px;
  font-size: 14px;
  color: #333;
  font-family: 'Rubik', sans-serif;
}

.address-line:last-child {
  margin-bottom: 0;
}

.address-actions {
  margin-left: 16px;
}

.edit-address-link {
  display: flex;
  align-items: center;
  gap: 6px;
  color: #4285f4;
  text-decoration: none;
  font-size: 14px;
  font-weight: 500;
  font-family: 'Rubik', sans-serif;
  transition: color 0.2s ease;
}

.edit-address-link:hover {
  color: #3367d6;
  text-decoration: underline;
}

.no-address {
  display: flex;
  align-items: center;
  gap: 10px;
  background: #fff3cd;
  border: 1px solid #ffeaa7;
  border-radius: 8px;
  padding: 16px;
  color: #856404;
  font-size: 14px;
  font-family: 'Rubik', sans-serif;
}

.no-address i {
  color: #F27318E3;
  font-size: 16px;
}

.add-address-link {
  color: #4285f4;
  text-decoration: none;
  font-weight: 500;
  margin-left: auto;
}

.add-address-link:hover {
  text-decoration: underline;
}

/* Courier Delivery Styles */
.courier-address-section {
  margin-top: 20px;
  padding: 16px;
  background: #f8f9fa;
  border: 1px solid #e9ecef;
  border-radius: 8px;
}

.courier-form .form-row {
  display: flex;
  gap: 16px;
  margin-bottom: 16px;
}

.courier-form .form-group {
  flex: 1;
  position: relative;
}

.city-suggestions {
  position: absolute;
  top: 100%;
  left: 0;
  right: 0;
  background: white;
  border: 1px solid #ddd;
  border-top: none;
  border-radius: 0 0 8px 8px;
  max-height: 200px;
  overflow-y: auto;
  z-index: 1000;
  box-shadow: 0 2px 8px rgba(0,0,0,0.1);
}

.city-suggestion {
  padding: 12px 16px;
  cursor: pointer;
  border-bottom: 1px solid #f0f0f0;
  font-size: 14px;
  color: #333;
  font-family: 'Rubik', sans-serif;
  transition: background-color 0.2s ease;
}

.city-suggestion:hover {
  background-color: #f8f9fa;
}

.city-suggestion:last-child {
  border-bottom: none;
}

.delivery-cost-info {
  margin-top: 16px;
  padding: 12px;
  background: white;
  border: 1px solid #e9ecef;
  border-radius: 6px;
}

.cost-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 8px;
  font-size: 14px;
  color: #333;
  font-family: 'Rubik', sans-serif;
}

.cost-item:last-child {
  margin-bottom: 0;
}

.cost-item strong {
  color: #4285f4;
  font-weight: 600;
}

.back-arrow {
  font-size: 22px;
  color: #505050;
  cursor: pointer;
  margin-right: 7px;
}

.back-arrow:hover {
  color: #000000;
}

.order-form {
  background: white;
  padding: 20px;
}

.form-section {
  margin-bottom: 17px;
}

.form-section:last-of-type {
  margin-bottom: 24px;
}

.section-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 10px;
}

.section-title {
  font-size: 18px;
  font-weight: 500;
  margin: 0;
  color: #1a1a1a;
  font-family: 'Rubik', sans-serif;
}

.btn-fill-profile {
  display: flex;
  align-items: center;
  gap: 6px;
  background-color: #4285f4;
  color: white;
  border: none;
  padding: 8px 12px;
  border-radius: 4px;
  cursor: pointer;
  font-size: 12px;
  font-family: 'Rubik', sans-serif;
  transition: background-color 0.2s ease;
}

.btn-fill-profile:hover:not(:disabled) {
  background-color: #3367d6;
}

.btn-fill-profile:disabled {
  background-color: #ccc;
  cursor: not-allowed;
  opacity: 0.6;
}

.btn-fill-profile i {
  font-size: 11px;
}

.form-row {
  display: flex;
  gap: 8px;
  margin-bottom: 8px;
}

.form-group {
  flex: 1;
}

.form-input {
  width: 100%;
  padding: 6px 10px;
  border: 1px solid #868686;
  border-radius: 20px;
  font-size: 14px;
  font-family: 'Rubik', sans-serif;
  transition: border-color 0.2s ease;
  background: white;
}

.form-input:focus {
  outline: none;
  border-color: #4285f4;
}

.form-input.error {
  border-color: #dc3545;
  box-shadow: 0 0 0 2px rgba(220, 53, 69, 0.1);
}

.form-input.error:focus {
  border-color: #dc3545;
  box-shadow: 0 0 0 2px rgba(220, 53, 69, 0.2);
}

.required {
  color: #dc3545;
  font-weight: 500;
}

.form-input::placeholder {
  color: #9e9e9e;
  font-family: 'Rubik', sans-serif;
}

.delivery-option,
.payment-option {
  margin-bottom: 10px;
}

.radio-label {
  display: flex;
  align-items: center;
  padding: 8px;
  border: 1px solid #868686;
  border-radius: 15px;
  cursor: pointer;
  transition: all 0.2s ease;
  background: white;
  font-family: 'Rubik', sans-serif;
}

.radio-label:hover {
  border-color: #dadce0;
}

.radio-input:checked + .radio-custom + .option-content,
.radio-input:checked + .radio-custom + .option-content .option-title {
  color: #1a1a1a;
}

.radio-input {
  display: none;
}

.radio-custom {
  width: 16px;
  height: 16px;
  border: 2px solid #dadce0;
  border-radius: 50%;
  margin-right: 12px;
  position: relative;
  transition: all 0.2s ease;
  flex-shrink: 0;
}

.radio-input:checked + .radio-custom {
  border-color: #4285f4;
}

.radio-input:checked + .radio-custom::after {
  content: '';
  position: absolute;
  top: 50%;
  left: 50%;
  transform: translate(-50%, -50%);
  width: 6px;
  height: 6px;
  background-color: #4285f4;
  border-radius: 50%;
}

.option-content {
  flex: 1;
}

.option-title {
  font-size: 17px;
  font-weight: 400;
  color: #3c4043;
  margin-bottom: 2px;
  font-family: 'Rubik', sans-serif;
}

.option-subtitle {
  font-size: 12px;
  color: #5f6368;
  font-family: 'Rubik', sans-serif;
}

.option-price {
  font-size: 14px;
  color: #3c4043;
  font-weight: 400;
  font-family: 'Rubik', sans-serif;
  margin-left: 8px;
}

.submit-btn {
  width: 100%;
  background-color: #4285f4;
  color: white;
  border: none;
  padding: 10px;
  border-radius: 50px;
  font-size: 22px;
  font-weight: 400;
  cursor: pointer;
  transition: background-color 0.2s ease;
  font-family: 'Rubik', sans-serif;
}

.submit-btn:hover:not(:disabled) {
  background-color: #3367d6;
}

.submit-btn:disabled {
  background-color: #ccc;
  cursor: not-allowed;
  opacity: 0.6;
}

.submit-btn:disabled:hover {
  background-color: #ccc;
}

.form-label {
  display: block;
  margin-bottom: 6px;
  font-size: 14px;
  font-weight: 400;
  color: #505050;
  font-family: 'Rubik', sans-serif;
}

@media (max-width: 768px) {
  .page-container {
    flex-direction: column;
    gap: 20px;
    padding: 20px 15px;
  }
  
  .form-row {
    flex-direction: column;
    gap: 8px;
  }
  
  .order-form {
    padding: 24px;
  }
  
  .page-title {
    font-size: 24px;
    margin-bottom: 20px;
  }

  .cart-info {
    max-width: 100%;
  }
}

.cart-info {
  width: 100%;
  max-width: 400px;
  background-color: #fff;
  border: 1px solid #ABAAAA;
  border-radius: 10px;
  align-self: flex-start;
}

.cart-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 20px 20px 0 20px;
  margin-bottom: 20px;
}

.cart-summary {
  padding: 0 20px 20px 20px;
}

/* Cart items list styles */
.loading-state, .error-state, .empty-cart {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
  padding: 20px;
  color: #666;
  font-size: 14px;
}

.error-state {
  color: #F27318E3;
}

.cart-items-list {
  max-height: 300px;
  overflow-y: auto;
  margin-bottom: 10px;
}

.cart-item-mini {
  display: flex;
  gap: 12px;
  padding: 12px 0;
  border-bottom: 1px solid #f0f0f0;
}

.cart-item-mini:last-child {
  border-bottom: none;
}

.item-image {
  width: 60px;
  height: 60px;
  flex-shrink: 0;
}

.item-image img {
  width: 100%;
  height: 100%;
  object-fit: cover;
  border-radius: 6px;
  border: 1px solid #eee;
}

.item-details {
  flex: 1;
  min-width: 0;
}

.item-name {
  font-size: 14px;
  font-weight: 500;
  color: #333;
  margin-bottom: 4px;
  line-height: 1.3;
  display: -webkit-box;
  -webkit-line-clamp: 2;
  line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

.item-attributes {
  font-size: 12px;
  color: #666;
  margin-bottom: 6px;
}

.attribute {
  display: inline-block;
  margin-right: 8px;
  background: #f5f5f5;
  padding: 2px 6px;
  border-radius: 3px;
}

.item-quantity-price {
  display: flex;
  justify-content: space-between;
  align-items: center;
  font-size: 13px;
}

.quantity {
  color: #666;
}

.price {
  font-weight: 600;
  color: #333;
}

.summary-title {
  font-size: 20px;
  font-weight: 600;
  margin: 0;
}

.summary-row {
  display: flex;
  justify-content: space-between;
  margin-bottom: 12px;
  font-size: 15px;
  color: #666;
}

.summary-value {
  font-weight: 600;
  font-size: 18px;
  color: #333;
}

.summary-value.discount {
  color: #999;
}

.summary-value.free {
  color: #4caf50;
}

.summary-delivery {
  font-size: 14px;
  color: #666;
}

.summary-delivery.free {
  color: #4caf50;
}

.delivery-office-info {
  font-size: 14px;
  color: #666;
}

.delivery-office-details {
  font-size: 13px;
  color: #555;
  text-align: right;
  max-width: 200px;
  word-wrap: break-word;
}

.summary-divider {
  height: 1px;
  background-color: #eee;
  margin: 20px 0;
}

.summary-row.total {
  font-size: 16px;
  font-weight: 600;
  color: #333;
}

.cart-count {
  font-size: 16px;
  font-weight: normal;
  color: #666;
}

.cart-edit-btn {
  display: flex;
  align-items: center;
  gap: 8px;
  background: transparent;
  padding: 8px 16px;
  font-size: 20px;
  font-weight: 400;
  cursor: pointer;
  transition: all 0.2s ease;
  font-family: 'Rubik', sans-serif;
}

.cart-edit-btn:hover {
  text-decoration: underline;
}

.cart-edit-btn i {
  font-size: 12px;
}

/* Office Selection Styles */
.office-selection {
  margin-top: 20px;
  padding: 20px;
  background: #f8f9fa;
  border-radius: 8px;
  border: 1px solid #e9ecef;
}

.office-title {
  font-size: 16px;
  font-weight: 600;
  margin-bottom: 15px;
  color: #333;
  font-family: 'Rubik', sans-serif;
}

.search-container {
  position: relative;
  margin-bottom: 15px;
}

.office-search-input {
  width: 100%;
  padding: 12px 40px 12px 16px;
  border: 1px solid #ddd;
  border-radius: 6px;
  font-size: 14px;
  font-family: 'Rubik', sans-serif;
  transition: border-color 0.2s ease;
}

.office-search-input:focus {
  outline: none;
  border-color: #4285f4;
  box-shadow: 0 0 0 2px rgba(66, 133, 244, 0.1);
}

.search-icon {
  position: absolute;
  right: 12px;
  top: 50%;
  transform: translateY(-50%);
  color: #666;
  font-size: 14px;
}

.loading-offices {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 20px;
  text-align: center;
  color: #666;
  font-size: 14px;
}

.debug-section {
  margin-bottom: 15px;
  padding: 10px;
  background-color: #fff3cd;
  border: 1px solid #ffeaa7;
  border-radius: 6px;
}

.btn-debug {
  background-color: #f39c12;
  color: white;
  border: none;
  padding: 8px 16px;
  border-radius: 4px;
  cursor: pointer;
  font-size: 12px;
  font-family: 'Rubik', sans-serif;
}

.btn-debug:hover {
  background-color: #e67e22;
}

.offices-list {
  max-height: 300px;
  overflow-y: auto;
  border: 1px solid #e9ecef;
  border-radius: 6px;
  background: white;
}

.office-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 15px;
  border-bottom: 1px solid #f0f0f0;
  cursor: pointer;
  transition: background-color 0.2s ease;
}

.office-item:last-child {
  border-bottom: none;
}

.office-item:hover {
  background-color: #f8f9fa;
}

.office-item.selected {
  background-color: #e3f2fd;
  border-left: 4px solid #4285f4;
}

.office-info {
  flex: 1;
}

.office-name {
  font-weight: 600;
  font-size: 14px;
  color: #333;
  margin-bottom: 4px;
  font-family: 'Rubik', sans-serif;
}

.office-address {
  font-size: 13px;
  color: #666;
  margin-bottom: 2px;
}

.office-schedule {
  font-size: 12px;
  color: #888;
}

.office-select-icon {
  width: 20px;
  height: 20px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.office-select-icon .fa-check {
  color: #4285f4;
  font-size: 14px;
}

.no-offices {
  padding: 20px;
  text-align: center;
  color: #666;
  font-size: 14px;
  font-style: italic;
}
</style>