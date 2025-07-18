<template>
  <div class="user-profile">
    <div class="container">
      <!-- Breadcrumb navigation -->
      <div class="breadcrumbs">
        <span class="fas fa-house"></span> 
        <span class="separator">/</span> Профіль
      </div>

      <div class="profile-layout">
        <!-- Sidebar -->
        <aside class="sidebar">
          <div class="avatar-section">
            <div class="avatar-container">
              <img  :src="user.avatarUrl || user.avatar"
                    alt="Аватар користувача"
                    class="avatar"
                    @error="handleAvatarError"/>
                    <input
                      type="file"
                      ref="avatarInput"
                      @change="handleAvatarUpload"
                      accept="image/*"
                      style="display: none"
                    />
                    <button
                      type="button"
                      @click="$refs.avatarInput.click()"
                      class="avatar-edit"
                    >
                      <i class="fas fa-camera"></i>
                      Змінити фото
                    </button>
            </div>
            <div class="user-info">
              <div class="user-name">
                {{ user.firstName && user.lastName ? `${user.firstName} ${user.lastName}` : user.username || user.email }}
              </div>
              <div class="user-email">{{ user.email }}</div>
            </div>
          </div>
          <nav class="sidebar-menu">
            <ul>
              <li :class="{active: activeTab === 'account'}" @click="activeTab = 'account'">
                <span class="icon"><i class="fa-regular fa-user"></i></span> Акаунт
              </li>
              <li :class="{active: activeTab === 'orders'}" @click="activeTab = 'orders'">
                <span class="icon"><i class="fa-regular fa-file-lines"></i></span> Замовлення
              </li>
              <li :class="{active: activeTab === 'wishlist'}" @click="activeTab = 'wishlist'">
                <span class="icon"><i class="fa-regular fa-heart"></i></span> Списки бажань
              </li>
              <li :class="{active: activeTab === 'reviews'}" @click="activeTab = 'reviews'">
                <span class="icon"><i class="fa-regular fa-pen-to-square"></i></span> Відгуки
              </li>
              <li :class="{active: activeTab === 'seller'}" @click="activeTab = 'seller'">
                <span class="icon"><i class="fa-solid fa-globe"></i></span> Кабінет продавця
              </li>
              <li :class="{active: activeTab === 'logout'}" @click="logout">
                <span class="icon logout"><i class="fa-solid fa-arrow-right-from-bracket"></i></span><span class="logout">Вихід</span>
              </li>
            </ul>
          </nav>
        </aside>
        <!-- Main Content -->
        <main class="main-content">
          <section v-if="activeTab === 'account'" class="account-section">
            <h2 class="section-title">Акаунт</h2>
            <div v-if="isLoading" class="loading-indicator">
              <div class="spinner"></div>
              <span>Завантаження профілю...</span>
            </div>
            <form v-else class="account-form">
              <h3 class="form-section-title">Основна інформація</h3>

              <div class="form-row">
                <div class="form-group">
                  <label>Логін (емейл)</label>
                  <input type="text" v-model="user.email" />
                </div>
                <div class="form-group">
                  <label>Імʼя</label>
                  <input type="text" v-model="user.firstName" />
                </div>
                <div class="form-group">
                  <label>Прізвище</label>
                  <input type="text" v-model="user.lastName" />
                </div>
              </div>

              <h3 class="form-section-title">Особисті дані</h3>
              <div class="form-row">
                <div class="form-group">
                  <label>Дата народження</label>
                  <input type="text" v-model="user.birthDate" />
                </div>
                <div class="form-group">
                  <label>Стать</label>
                  <select v-model="user.gender" class="form-select">
                    <option value="0">Не вказано</option>
                    <option value="1">Чоловіча</option>
                    <option value="2">Жіноча</option>
                  </select>
                </div>
                <div class="form-group">
                  <label>Мова спілкування</label>
                  <select v-model="user.language" class="form-select">
                    <option value="0">Не вказано</option>
                    <option value="1">Українська</option>
                    <option value="2">Англійська</option>
                    <option value="3">Російська</option>
                  </select>
                </div>
              </div>

              <h3 class="form-section-title">Контакти</h3>
              <div class="form-row">
                <div class="form-group">
                  <label>Телефон</label>
                  <input
                    type="text"
                    v-model="user.phone"
                    placeholder="+380XXXXXXXXX"
                    @input="formatPhone"
                    maxlength="13"
                  />
                </div>
                <div class="form-group">
                </div>
                <div class="form-group">
                </div>
              </div>

              <h3 class="form-section-title">Адреса доставки</h3>
              <div class="form-row">
                <div class="form-group">
                  <label>Регіон/Область</label>
                  <input type="text" v-model="user.region" placeholder="Наприклад: Київська область" />
                </div>
                <div class="form-group">
                  <label>Місто</label>
                  <input type="text" v-model="user.city" placeholder="Наприклад: Київ" />
                </div>
              </div>
              <div class="form-row">
                <div class="form-group">
                  <label>Вулиця та номер будинку</label>
                  <input type="text" v-model="user.street" placeholder="Наприклад: вул. Хрещатик, 1" />
                </div>
                <div class="form-group">
                  <label>Поштовий індекс</label>
                  <input type="text" v-model="user.postalCode" placeholder="Наприклад: 01001" />
                </div>
              </div>
              <div class="form-actions">
                <button type="button" class="save-btn" @click="saveUserProfile" :disabled="isSaving">
                  {{ isSaving ? 'Збереження...' : 'Зберегти зміни' }}
                </button>
              </div>
            </form>
          </section>
          <section v-else-if="activeTab === 'orders'" class="orders-section">
            <h2 class="section-title">Замовлення</h2>
            <div v-if="orders.data && orders.data.length > 0" class="orders-list">
              <div
                v-for="order in orders.data"
                :key="order.id"
                class="order-card card-hover"
                tabindex="0"
                @click="toggleOrder(order.id)"
              >
                <div class="order-card-main">
                  <div class="order-info">
                    <div class="order-number">
                      № {{ order.id.substring(0, 8) }}...
                      <span class="order-date">від {{ formatDate(order.createdAt) }}</span>
                    </div>
                    <div class="order-status" :class="getStatusClass(order.status)">
                      <i :class="getStatusIcon(order.status)"></i>
                      {{ getStatusText(order.status) || order.statusText}}
                    </div>
                    <div class="order-payment" v-if="order.paymentStatusText">
                      <span class="payment-label">Оплата:</span>
                      <span class="payment-status" :class="getPaymentStatusClass(order.paymentStatus)">
                        {{ getPaymentStatusText(order.paymentStatus) || order.paymentStatusText }}
                      </span>
                    </div>
                  </div>
                  <div class="order-summary">
                    <div class="order-amount">{{ Math.round(order.totalPriceAmount) }} {{ order.totalPriceCurrency || 'UAH' }}</div>
                    <div class="order-items-count">{{ order.itemsCount }} товар(ів)</div>
                  </div>
                  <button class="order-expand-btn">
                    <i :class="expandedOrder === order.id ? 'fa-solid fa-chevron-up' : 'fa-solid fa-chevron-down'"></i>
                  </button>
                </div>
                <div v-if="expandedOrder === order.id" class="order-details">
                  <div class="order-detail-row">
                    <b>Кількість товарів:</b> {{ order.itemsCount }}
                  </div>
                  <div class="order-detail-row">
                    <b>Загальна сума:</b> {{ Math.round(order.totalPriceAmount) }} {{ order.totalPriceCurrency || 'UAH' }}
                  </div>
                  <div class="order-detail-row" v-if="order.shippingAddressLine || order.shippingCity">
                    <b>Адреса доставки:</b>
                    {{ [order.shippingAddressLine, order.shippingCity, order.postalCode].filter(Boolean).join(', ') }}
                  </div>
                  <div class="order-detail-row" v-if="order.shippingMethodName">
                    <b>Спосіб доставки:</b> {{ order.shippingMethodName }}
                  </div>
                  <div class="order-detail-row" v-if="order.paymentMethodText">
                    <b>Спосіб оплати:</b> {{ order.paymentMethodText }}
                  </div>
                  <div class="order-detail-row" v-if="order.notes">
                    <b>Примітки:</b> {{ order.notes }}
                  </div>
                </div>
              </div>
            </div>
            <div v-else class="empty-section">У вас ще немає замовлень</div>
          </section>
          <section v-else-if="activeTab === 'wishlist'" class="wishlist-section">
            <h2 class="section-title">Списки бажань</h2>
            <div class="wishlist-header">
              <div>
                <div class="wishlist-title"><b>Список</b> (основний)</div>
                <div class="wishlist-count">Кількість товарів: {{ wishlist.items?.length || 0 }}</div>
                <button class="wishlist-buy-btn" v-on:click="addAllToCart">Купити все</button>
              </div>
              <div class="wishlist-header-actions">
                <button class="wishlist-share-btn" title="Поділитися списком">
                  <i class="fa-solid fa-share-nodes"></i>
                </button>
                <button class="wishlist-more-btn" title="Додаткові дії">
                  <i class="fa-solid fa-ellipsis-v"></i>
                </button>
              </div>
            </div>
            <div v-if="wishlist.items && wishlist.items.length > 0">
              <ProductGrid
                :products="wishlist.items"
                :grid-columns="4"
                :show-actions="true"
                :auto-fetch="false"
                :wishlist-mode="true"
                @product-removed-from-wishlist="catchWishlistChange"
              />
            </div>
            <div v-else class="empty-section">Ваш список бажань порожній</div>
          </section>
          <section v-else-if="activeTab === 'reviews'" class="reviews-section">
            <h2 class="section-title">Відгуки</h2>
            <ReviewGrid
              api-endpoint="/api/users/me/ratings"
              :auto-fetch="true"
              :show-pagination="true"
              :page-size="10"
              empty-message="У вас ще немає відгуків"
              @review-clicked="openProductByReview"
            />
          </section>
          <section v-else-if="activeTab === 'seller'" class="seller-section">
            <h2 class="section-title">Кабінет продавця</h2>

            <!-- Для користувачів з роллю Buyer - заявка на продавця -->
            <!-- Для Moderator/Admin - заявка + можливість перейти в режим продавця -->
            <!-- 0 - Buyer, 2 - Moderator, 4 - Admin -->
            <div v-if="((authUser?.role === 0 || authUser?.role === 2 || authUser?.role === 4) || (authUser?.role === 'Buyer' || authUser?.role === 'Moderator' || authUser?.role === 'Admin')) && !showSellerInterface" class="seller-application-notice">
              <div class="application-content">
                <div class="application-icon">
                  <i class="fas fa-store"></i>
                </div>
                <div class="application-text">
                  <h3>Станьте продавцем!</h3>
                  <p>
                    Ви можете подати заявку на отримання статусу продавця та почати продавати свої товари на нашій платформі.
                    Заповніть форму заявки, і наші адміністратори розглянуть її найближчим часом.
                  </p>
                </div>
              </div>

              <div class="application-actions">
                <router-link to="/seller/application" class="btn btn-primary btn-large">
                  <i class="fas fa-paper-plane"></i>
                  Подати заявку на продавця
                </router-link>
              </div>

              <!-- Додаткова кнопка для Moderator та Admin -->
              <!-- 2 - Moderator, 4 - Admin або 'Moderator', 'Admin' -->
              <div v-if="((authUser?.role === 2 || authUser?.role === 4) || (authUser?.role === 'Moderator' || authUser?.role === 'Admin')) && !showSellerInterface" class="moderator-admin-section">
                <h4>Додаткові можливості</h4>
                <div class="moderator-admin-actions">
                  <button @click="switchToSellerMode" class="btn btn-secondary btn-large">
                    <i class="fas fa-user-tie"></i>
                    Перейти в режим продавця
                  </button>
                </div>
              </div>

              <!-- Показати існуючі заявки якщо є -->
              <div v-if="sellerRequests && sellerRequests.length > 0" class="existing-requests">
                <h4>Ваші заявки:</h4>
                <div class="requests-list">
                  <div
                    v-for="request in sellerRequests"
                    :key="request?.id || request"
                    class="request-item"
                  >
                    <div class="request-info">
                      <div class="request-company">{{ request?.companyRequestData?.companyName || 'Без назви' }}</div>
                      <div class="request-date">Подано: {{ request?.createdAt ? formatDate(request.createdAt) : 'Невідомо' }}</div>
                    </div>
                    <div class="request-status">
                      <span :class="getRequestStatusClass(request?.status)">
                        {{ getRequestStatusText(request?.status) }}
                      </span>
                    </div>
                  </div>
                </div>
              </div>
            </div>

            <!-- Для продавців - звичайний кабінет -->
            <!-- Також для Moderator/Admin в режимі продавця -->
            <!-- 1 - Seller, 3 - SellerOwner, 2 - Moderator, 4 - Admin -->
            <div v-else-if="authUser?.role === 1 || authUser?.role === 3 || authUser?.role === 'Seller' || authUser?.role === 'SellerOwner' || (((authUser?.role === 2 || authUser?.role === 4) || (authUser?.role === 'Moderator' || authUser?.role === 'Admin')) && showSellerInterface)" class="seller-dashboard">
              <div class="seller-title">Мої товари</div>
              <div class="seller-count">Кількість товарів: {{ sellerProductsCount }}</div>

              <!-- ProductGrid для товарів продавця -->
              <ProductGrid
                :products="sellerProducts"
                :loading="sellerProductsLoading"
                :error="sellerProductsError"
                :current-page="sellerProductsPagination.page"
                :total-items="sellerProductsPagination.total"
                :page-size="sellerProductsPagination.limit"
                :show-pagination="true"
                :show-actions="false"
                :seller-mode="true"
                :show-add-card="true"
                :grid-columns="4"
                :auto-fetch="false"
                :empty-message="'У вас поки немає товарів. Додайте свій перший товар, щоб почати продавати.'"
                :on-product-click="openProduct"
                @page-changed="onPageChanged"
                @add-product="addNewProduct"
                @edit-product="editProduct"
              />



              <!-- Кнопка повернення для Moderator/Admin -->
              <div v-if="(authUser?.role === 2 || authUser?.role === 4) && showSellerInterface" class="return-to-application">
                <button @click="returnToApplication" class="btn btn-outline btn-large">
                  <i class="fas fa-arrow-left"></i>
                  Повернутися до заявки
                </button>
              </div>
            </div>

            <!-- Для інших ролей - повідомлення про відсутність доступу -->
            <div v-else class="seller-access-denied">
              <div class="access-denied-content">
                <i class="fas fa-lock"></i>
                <h3>Доступ заборонено</h3>
                <p>У вас немає прав для доступу до кабінету продавця.</p>
              </div>
            </div>
          </section>
          <section v-else-if="activeTab === 'addProduct'" class="add-product-section">
            <div class="section-header">
              <h2 class="section-title">
                Кабінет продавця /
                <b>{{ isEditMode ? 'редагування товару' : 'оголошення' }}</b>
              </h2>
              <button v-if="isEditMode" class="back-btn" @click="cancelProductForm">
                <i class="fas fa-arrow-left"></i>
                Назад до списку
              </button>
            </div>
            <form class="add-product-form" @submit.prevent="isEditMode ? updateProduct() : saveProduct()">
              <div class="form-group">
                <label>Вкажіть назву*</label>
                <input
                  type="text"
                  v-model="newProduct.name"
                  maxlength="70"
                  placeholder="Наприклад, iPhone з гарантією"
                  :class="{ 'error': formErrors.name }"
                  @input="validateField('name')"
                  required
                />
                <div class="form-helper" :class="{ 'error': formErrors.name }">
                  {{ formErrors.name || 'Введіть щонайменше 10 символів' }}
                </div>
              </div>
              <div class="form-group">
                <label>Категорія*</label>
                <select
                  v-model="newProduct.categoryId"
                  required
                  @change="hasSubCategories"
                  :class="{ 'error': formErrors.categoryId }"
                  @blur="validateField('categoryId')"
                >
                  <option value="">Оберіть категорію</option>
                  <option v-for="category in categories" :key="category?.id || category" :value="category?.id">
                    {{ category?.name || category }}
                  </option>
                </select>
                <div v-if="formErrors.categoryId" class="form-helper error">
                  {{ formErrors.categoryId }}
                </div>
                <label v-if="showSubCategories">Підкатегорія</label>
                <select v-if="showSubCategories && subCategories && subCategories.length > 0" v-model="newProduct.subCategoryId" @change="hasSubSubCategories">
                  <option value="">Оберіть підкатегорію</option>
                  <option v-for="subCategory in subCategories" :key="subCategory?.id || subCategory" :value="subCategory?.id">
                    {{ subCategory?.name || subCategory }}
                  </option>
                </select>
                <label v-if="showSubSubCategories">Підпідкатегорія</label>
                <select v-if="showSubSubCategories && subSubCategories.length > 0" v-model="newProduct.subSubCategoryId">
                  <option value="">Оберіть підпідкатегорію</option>
                  <option v-for="subSubCategory in subSubCategories" :key="subSubCategory?.id || subSubCategory" :value="subSubCategory?.id">
                    {{ subSubCategory?.name || subSubCategory }}
                  </option>
                </select>
                <div class="form-helper">Якщо не вибрати підкатегорію можуть бути проблеми з відобреження товару в пошуку</div>
              </div>

              <div class="form-group">
                <label>Ціна*</label>
                <div class="price-input-group">
                  <input
                    type="number"
                    v-model="newProduct.price"
                    min="0"
                    step="0.01"
                    placeholder="0.00"
                    required
                    :class="{ 'error': formErrors.price }"
                    @input="validateField('price')"
                  />
                  <select v-model="newProduct.currency">
                    <option value="UAH">₴ UAH</option>
                    <option value="USD">$ USD</option>
                    <option value="EUR">€ EUR</option>
                  </select>
                </div>
                <div v-if="formErrors.price" class="form-helper error">
                  {{ formErrors.price }}
                </div>
              </div>

              <div class="form-group">
                <label>Кількість на складі*</label>
                <input
                  type="number"
                  v-model="newProduct.stock"
                  min="1"
                  placeholder="1"
                  required
                  :class="{ 'error': formErrors.stock }"
                  @input="validateField('stock')"
                />
                <div v-if="formErrors.stock" class="form-helper error">
                  {{ formErrors.stock }}
                </div>
              </div>
              <div class="form-group">
                <label>Фото</label>
                <div class="add-product-photos">
                  <div
                    v-for="(img, idx) in newProduct.images"
                    :key="idx"
                    class="add-product-photo"
                  >
                    <button
                      v-if="idx === 0"
                      class="add-photo-btn-main"
                      type="button"
                      @click.prevent="addPhoto(idx)"
                      :style="{ background: '#ff9800', color: '#fff' }"
                    >
                      Додати фото
                    </button>
                    <div v-else class="add-photo-placeholder" @click.prevent="addPhoto(idx)">
                      <i class="fa-solid fa-camera"></i>
                    </div>
                  </div>
                </div>
                <div class="form-helper">Перше фото буде на обкладинці. Перетягніть, щоб змінити порядок фото</div>
              </div>
              <div class="form-group">
                <label>Опис*</label>
                <textarea
                  v-model="newProduct.desc"
                  rows="4"
                  placeholder="Подумайте, що би ви хотіли дізнатися з оголошення і додайте це в опис"
                  :class="{ 'error': formErrors.desc }"
                  @input="validateField('desc')"
                  required
                ></textarea>
                <div class="form-helper" :class="{ 'error': formErrors.desc }">
                  {{ formErrors.desc || `Введіть щонайменше 40 символів (${newProduct.desc?.length || 0}/40)` }}
                </div>
              </div>
              <div class="form-group">
                <label>Автопродовження</label>
                <input type="checkbox" v-model="newProduct.autoRenew" />
                <span>Оголошення буде деактивовано через 30 днів</span>
              </div>
              <div class="form-group">
                <label>Місцезнаходження*</label>
                <input
                  type="text"
                  v-model="newProduct.city"
                  placeholder="Чернівці"
                  :class="{ 'error': formErrors.city }"
                  @input="validateField('city')"
                  required
                />
                <div v-if="formErrors.city" class="form-helper error">
                  {{ formErrors.city }}
                </div>
              </div>
              <div class="form-group">
                <label>Контактна особа*</label>
                <input
                  type="text"
                  v-model="newProduct.contact"
                  placeholder="Валентин"
                  :class="{ 'error': formErrors.contact }"
                  @input="validateField('contact')"
                  required
                />
                <div v-if="formErrors.contact" class="form-helper error">
                  {{ formErrors.contact }}
                </div>
              </div>
              <!-- Показуємо загальні помилки форми -->
              <div v-if="formErrors.general" class="form-error-message">
                <i class="fas fa-exclamation-triangle"></i>
                {{ formErrors.general }}
              </div>

              <div class="form-actions">
                <button
                  class="save-btn"
                  type="submit"
                  :disabled="productSaving || !isFormValid"
                  :class="{ 'disabled': !isFormValid }"
                >
                  <i v-if="productSaving" class="fas fa-spinner fa-spin"></i>
                  <i v-else class="fas fa-save"></i>
                  {{ productSaving ? 'Збереження...' : (isEditMode ? 'Оновити товар' : 'Додати товар') }}
                </button>
                <button class="cancel-btn" type="button" @click="cancelProductForm" :disabled="productSaving">
                  <i class="fas fa-times"></i>
                  Скасувати
                </button>
              </div>
            </form>
          </section>
          <section v-else class="empty-section">
            <div>Тут буде контент вкладки "{{ tabName(activeTab) }}"</div>
          </section>
        </main>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted, onUnmounted, computed } from 'vue';
import { useStore } from 'vuex';
import { useRoute } from 'vue-router';
import categoryService from '../../services/category.service';
import sellerProductService from '../../services/seller-product.service';
import sellerRequestService from '../../services/seller-request.service';
import ProductGrid from '../../components/common/ProductGrid.vue';
import ReviewGrid from '../../components/common/RatingGrid.vue';
import cartService from '../../services/cart.service';
import router from '../../router';
import { loggingService, LOG_CATEGORIES, ACTION_TYPES } from '@/services/logging.service';

const store = useStore();
const route = useRoute();
const authUser = computed(() => store.getters['auth/user']);
const isLoggedIn = computed(() => store.getters['auth/isLoggedIn']);
const activeTab = ref('account');
const subCategories = ref([]);
const showSubCategories = ref(false);
const subCategoriesLoading = ref(false);
const subSubCategories = ref([]);
const showSubSubCategories = ref(false);
const subSubCategoriesLoading = ref(false);
const expandedOrder = ref(null);
const isLoading = ref(false);
const isSaving = ref(false);
const orders = ref({ data: [], total: 0, page: 1, pageSize: 15 });
const sellerRequests = ref([]);
const showSellerInterface = ref(false);
const user = reactive({
  avatar: 'https://randomuser.me/api/portraits/men/32.jpg',
  firstName: '',
  lastName: '',
  email: '',
  username: '',
  birthDate: '',
  gender: '',
  language: '',
  phone: '',
  avatarUrl: '',
  region: '',
  city: '',
  street: '',
  postalCode: ''
});
const wishlist = ref({
  items: [
    {
      id: 1,
      name: 'Консоль Sony PlayStation 5 Chassis Digital Edition 1TB (0711719577478)',
      image: 'https://content.rozetka.com.ua/goods/images/big/364049379.jpg',
      price: 19506,
      oldPrice: 20999,
      discount: 7,
      stock: 8
    },
    {
      id: 2,
      name: 'Гриль TEFAL OptiGrill+ Initial GC706D34',
      image: 'https://content2.rozetka.com.ua/goods/images/big/22196413.jpg',
      price: 5799,
      oldPrice: 10499,
      discount: 50,
      stock: 5
    },
    {
      id: 3,
      name: 'Ноутбук ASUS Vivobook 16X K3605ZF-RP766 (90NB11E2-M01140) Cool Silver',
      image: 'https://content1.rozetka.com.ua/goods/images/big/364049380.jpg',
      price: 29999,
      oldPrice: 37999,
      discount: 21,
      stock: 2
    }
  ]
});
const sellerProducts = ref([]);
const sellerProductsCount = ref(0);
const sellerProductsLoading = ref(false);
const sellerProductsError = ref(null);
const sellerProductsPagination = ref({
  total: 0,
  page: 1,
  limit: 7,
  totalPages: 1
});
const newProduct = ref({
  name: '',
  categoryId: '',
  subCategoryId: '',
  subSubCategoryId: '',
  price: 0,
  currency: 'UAH',
  stock: 1,
  images: Array(6).fill(null),
  desc: '',
  autoRenew: true,
  city: '',
  contact: ''
});

// Стан для редагування товару
const editingProduct = ref(null);
const isEditMode = ref(false);

const categories = ref([]);
const categoriesLoading = ref(false);
const productSaving = ref(false);

// Валідація форми
const formErrors = reactive({
  name: '',
  categoryId: '',
  price: '',
  stock: '',
  desc: '',
  city: '',
  contact: '',
  general: ''
});

// Обчислювана властивість для перевірки валідності форми
const isFormValid = computed(() => {
  return newProduct.value.name?.length >= 10 &&
         newProduct.value.categoryId &&
         newProduct.value.price > 0 &&
         newProduct.value.stock >= 1 &&
         newProduct.value.desc?.length >= 40 &&
         newProduct.value.city?.trim() &&
         newProduct.value.contact?.trim() &&
         !Object.values(formErrors).some(error => error);
});

const showAddProduct = ref(false);

// Computed для видимих сторінок пагінації
const visiblePages = computed(() => {
  const current = sellerProductsPagination.value.page;
  const total = sellerProductsPagination.value.totalPages;
  const pages = [];

  if (total <= 7) {
    // Показуємо всі сторінки якщо їх мало
    for (let i = 1; i <= total; i++) {
      pages.push(i);
    }
  } else {
    // Показуємо сторінки навколо поточної
    if (current <= 4) {
      for (let i = 1; i <= 5; i++) pages.push(i);
      pages.push('...');
      pages.push(total);
    } else if (current >= total - 3) {
      pages.push(1);
      pages.push('...');
      for (let i = total - 4; i <= total; i++) pages.push(i);
    } else {
      pages.push(1);
      pages.push('...');
      for (let i = current - 1; i <= current + 1; i++) pages.push(i);
      pages.push('...');
      pages.push(total);
    }
  }

  return pages;
});

// Функція валідації полів
function validateField(fieldName) {
  formErrors[fieldName] = '';

  switch (fieldName) {
    case 'name':
      if (!newProduct.value.name?.trim()) {
        formErrors.name = 'Назва товару обов\'язкова';
      } else if (newProduct.value.name.length < 10) {
        formErrors.name = 'Назва повинна містити щонайменше 10 символів';
      } else if (newProduct.value.name.length > 70) {
        formErrors.name = 'Назва не може перевищувати 70 символів';
      }
      break;

    case 'categoryId':
      if (!newProduct.value.categoryId) {
        formErrors.categoryId = 'Оберіть категорію товару';
      }
      break;

    case 'price':
      if (!newProduct.value.price || newProduct.value.price <= 0) {
        formErrors.price = 'Ціна повинна бути більше 0';
      } else if (newProduct.value.price > 1000000) {
        formErrors.price = 'Ціна занадто висока';
      }
      break;

    case 'stock':
      if (!newProduct.value.stock || newProduct.value.stock < 1) {
        formErrors.stock = 'Кількість повинна бути щонайменше 1';
      } else if (newProduct.value.stock > 10000) {
        formErrors.stock = 'Кількість занадто велика';
      }
      break;

    case 'desc':
      if (!newProduct.value.desc?.trim()) {
        formErrors.desc = 'Опис товару обов\'язковий';
      } else if (newProduct.value.desc.length < 40) {
        formErrors.desc = 'Опис повинен містити щонайменше 40 символів';
      } else if (newProduct.value.desc.length > 1000) {
        formErrors.desc = 'Опис не може перевищувати 1000 символів';
      }
      break;

    case 'city':
      if (!newProduct.value.city?.trim()) {
        formErrors.city = 'Місцезнаходження обов\'язкове';
      } else if (newProduct.value.city.length < 2) {
        formErrors.city = 'Місцезнаходження занадто коротке';
      }
      break;

    case 'contact':
      if (!newProduct.value.contact?.trim()) {
        formErrors.contact = 'Контактна особа обов\'язкова';
      } else if (newProduct.value.contact.length < 2) {
        formErrors.contact = 'Ім\'я контактної особи занадто коротке';
      }
      break;
  }
}

// Функція валідації всієї форми
function validateForm() {
  validateField('name');
  validateField('categoryId');
  validateField('price');
  validateField('stock');
  validateField('desc');
  validateField('city');
  validateField('contact');

  return isFormValid.value;
}

// Функції для пагінації
async function changePage(page) {
  if (page < 1 || page > sellerProductsPagination.value.totalPages || page === sellerProductsPagination.value.page) {
    return;
  }

  sellerProductsPagination.value.page = page;
  await loadSellerProducts();
}

async function changePageSize() {
  sellerProductsPagination.value.page = 1; // Скидаємо на першу сторінку
  await loadSellerProducts();
}

// Обробка зміни сторінки від ProductGrid
async function onPageChanged(page) {
  console.log('Page changed to:', page);
  console.log('Current pagination before:', sellerProductsPagination.value);
  sellerProductsPagination.value.page = page;
  await loadSellerProducts();
  console.log('Current pagination after:', sellerProductsPagination.value);
}

// Обробка зміни розміру сторінки
async function onPageSizeChanged(newPageSize) {
  sellerProductsPagination.value.limit = newPageSize;
  sellerProductsPagination.value.page = 1; // Скидаємо на першу сторінку
  await loadSellerProducts();
}

// Завантажуємо дані при монтуванні компонента
onMounted(async () => {
  // Логуємо перегляд сторінки профілю
  await loggingService.logPageView('User Profile', {
    activeTab: activeTab.value,
    userId: authUser.value?.id,
    timestamp: new Date().toISOString()
  });

  // Змінюємо фон body на білий для цієї сторінки
  document.body.style.backgroundColor = '#fff';

  // Перевіряємо query параметр tab для переходу на потрібну вкладку
  if (route.query.tab) {
    const validTabs = ['account', 'orders', 'wishlist', 'reviews', 'seller'];
    if (validTabs.includes(route.query.tab)) {
      activeTab.value = route.query.tab;
    }
  }

  // Якщо користувач вже авторизований, використовуємо дані з store
  if (isLoggedIn.value && authUser.value) {
    // Заповнюємо базові дані з store
    Object.assign(user, {
      email: authUser.value.email || '',
      username: authUser.value.username || '',
      // Інші поля завантажимо з API
    });
  }

  // Завантажуємо заявки продавця для Buyer користувачів
  loadSellerRequests();

  // Завантажуємо товари продавця
  loadSellerProducts();

  // Завантажуємо категорії для форми додавання товару
  loadCategories();

  loadUserProfile();
});

// Відновлюємо оригінальний фон при виході зі сторінки
onUnmounted(() => {
  document.body.style.backgroundColor = '#f8f9fa';
});
// Функція для завантаження даних користувача
const loadUserProfile = async () => {
  try {
    isLoading.value = true;
    const token = localStorage.getItem('token');

    if (!token) {
      console.error('No token found');
      return;
    }

    const response = await fetch('/api/users/me', {
      headers: {
        'Authorization': `Bearer ${token}`,
        'Content-Type': 'application/json'
      }
    });

    if (response.ok) {
      const responseData = await response.json();

      // Обробляємо різні формати відповіді
      let userData;
      if (responseData.success && responseData.data) {
        // ApiResponse<T> format
        userData = responseData.data;
      } else {
        // Direct format
        userData = responseData;
      }

      // Оновлюємо дані користувача
      Object.assign(user, {
        firstName: userData.firstName || '',
        lastName: userData.lastName || '',
        email: userData.email || '',
        username: userData.username || '',
        birthDate: userData.birthday ? new Date(userData.birthday).toLocaleDateString('uk-UA') : '',
        gender: userData.gender !== null && userData.gender !== undefined ? userData.gender.toString() : '',
        language: userData.language !== null && userData.language !== undefined ? userData.language.toString() : '',
        phone: userData.phone || '',
        avatarUrl: userData.avatarUrl || '',
        // Ініціалізуємо поля адреси
        region: '',
        city: '',
        street: '',
        postalCode: ''
      });

      // Обробляємо адреси користувача
      if (userData.addresses && Array.isArray(userData.addresses) && userData.addresses.length > 0) {
        //console.log('Знайдено адреси користувача:', userData.addresses);

        // Використовуємо першу адресу (можна додати логіку вибору основної)
        const primaryAddress = userData.addresses[0];

        if (primaryAddress) {
          user.region = primaryAddress.region || '';
          user.city = primaryAddress.city || '';
          user.street = primaryAddress.street || '';
          user.postalCode = primaryAddress.postalCode || '';

          // console.log('Встановлено адресу:', {
          //   region: user.region,
          //   city: user.city,
          //   street: user.street,
          //   postalCode: user.postalCode,
          //   originalAddress: primaryAddress
          // });
        }
      } else {
        console.log('Адреси користувача не знайдено або порожні');
      }

      // Дістаємо список бажаного
      const wishlistResponse = await fetch('/api/users/me/wishlist', {
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json'
        }
      });

      if (wishlistResponse.ok) {
        const wishlistData = await wishlistResponse.json();
        wishlist.value = wishlistData.success ? wishlistData.data : wishlistData;
        //console.log('Завантажено список бажаного:', wishlist.value);
      } else {
        const errorData = await wishlistResponse.json().catch(() => ({}));
        console.error('Помилка завантаження списку бажаного:', errorData);
      }

      const ordersResponse = await fetch('/api/users/me/orders', {
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json'
        }
      });
      
      if (ordersResponse.ok) {
        const ordersData = await ordersResponse.json();
        orders.value = ordersData.success ? ordersData.data : ordersData;
        //console.log('Завантажено замовлення:', orders.value);
      } else {
        const errorData = await ordersResponse.json().catch(() => ({}));
        console.error('Помилка завантаження замовлень:', errorData);
      }

      //console.log('Завантажено профіль користувача:', userData);
      //console.log('Адреси користувача:', userData.addresses);
    } else {
      const errorData = await response.json().catch(() => ({}));
      console.error('Помилка завантаження профілю:', errorData);
    }
  } catch (error) {
    console.error('Помилка завантаження профілю:', error);
  } finally {
    isLoading.value = false;
  }
};

// Функція для валідації даних
const validateUserData = () => {
  const errors = [];

  if (user.firstName && user.firstName.length > 50) {
    errors.push('Ім\'я не має перевищувати 50 символів');
  }

  if (user.lastName && user.lastName.length > 50) {
    errors.push('Прізвище не має перевищувати 50 символів');
  }

  if (user.phone && !user.phone.match(/^\+380\d{9}$/)) {
    errors.push('Телефон має бути у форматі +380XXXXXXXXX');
  }

  // Валідація адреси (якщо хоча б одне поле заповнено, то всі мають бути заповнені)
  const hasAnyAddressField = user.region || user.city || user.street || user.postalCode;
  if (hasAnyAddressField) {
    if (!user.region || user.region.length > 100) {
      errors.push('Регіон обов\'язковий і не має перевищувати 100 символів');
    }
    if (!user.city || user.city.length > 100) {
      errors.push('Місто обов\'язкове і не має перевищувати 100 символів');
    }
    if (!user.street || user.street.length > 200) {
      errors.push('Вулиця обов\'язкова і не має перевищувати 200 символів');
    }
    if (!user.postalCode || user.postalCode.length < 5 || user.postalCode.length > 20 || !/^[a-zA-Z0-9]+$/.test(user.postalCode)) {
      errors.push('Поштовий індекс має містити від 5 до 20 символів і складатися тільки з букв та цифр');
    }
  }

  return errors;
};

const addAllToCart = async () => {
  try {
    for (const item of wishlist.value.items) {
      await cartService.addToCart(item.productId);
      router.push('/cart');
    }
    alert('Усі товари додано до кошика!');
  } catch (error) {
    console.error('Помилка при додаванні до кошика:', error);
    alert('Помилка при додаванні до кошика');
  }
};

// Функція для збереження адреси користувача
const saveUserAddress = async () => {
  try {
    const token = localStorage.getItem('token');
    if (!token) {
      console.error('No token found');
      return false;
    }

    // Перевіряємо, чи є дані адреси для збереження
    if (!user.region && !user.city && !user.street && !user.postalCode) {
      console.log('Немає даних адреси для збереження');
      return true; // Не помилка, просто немає даних
    }

    // Валідація обов'язкових полів
    if (!user.region || !user.city || !user.street || !user.postalCode) {
      console.error('Не всі обов\'язкові поля адреси заповнені');
      alert('Будь ласка, заповніть всі поля адреси: регіон, місто, вулицю та поштовий індекс');
      return false;
    }

    // Спочатку отримуємо існуючі адреси
    const addressesResponse = await fetch('/api/users/me/addresses', {
      headers: {
        'Authorization': `Bearer ${token}`,
        'Content-Type': 'application/json'
      }
    });

    let existingAddresses = [];
    if (addressesResponse.ok) {
      const addressesData = await addressesResponse.json();
      existingAddresses = addressesData.success ? addressesData.data : addressesData;
    }

    // Підготовляємо дані адреси згідно з нашою ентіті
    const addressData = {
      region: user.region.trim(),
      city: user.city.trim(),
      street: user.street.trim(),
      postalCode: user.postalCode.trim()
    };

    // Якщо є адреси, оновлюємо першу, інакше створюємо нову
    const firstAddress = existingAddresses.length > 0 ? existingAddresses[0] : null;

    if (firstAddress) {
      // Оновлюємо існуючу адресу
      const updateResponse = await fetch(`/api/users/me/addresses/${firstAddress.id}`, {
        method: 'PUT',
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json'
        },
        body: JSON.stringify(addressData)
      });

      if (!updateResponse.ok) {
        console.error('Помилка оновлення адреси');
        return false;
      }
    } else {
      // Створюємо нову адресу
      const createResponse = await fetch('/api/users/me/addresses', {
        method: 'POST',
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json'
        },
        body: JSON.stringify(addressData)
      });

      if (!createResponse.ok) {
        console.error('Помилка створення адреси');
        return false;
      }
    }

    console.log('Адресу успішно збережено');
    return true;
  } catch (error) {
    console.error('Помилка збереження адреси:', error);
    return false;
  }
};

// Функція для збереження змін профілю
const saveUserProfile = async () => {
  try {
    // Валідація даних
    const validationErrors = validateUserData();
    if (validationErrors.length > 0) {
      alert('Помилки валідації:\n' + validationErrors.join('\n'));
      return;
    }

    isSaving.value = true;

    const updateData = {
      firstName: user.firstName || null,
      lastName: user.lastName || null,
      phone: user.phone || null,
      gender: user.gender ? Number(user.gender) : null,
      language: user.language ? Number(user.language) : null,
      avatarUrl: user.avatarUrl || null,
      birthday: user.birthDate ? (() => {
        // Парсимо дату в форматі dd.mm.yyyy
        const [day, month, year] = user.birthDate.split('.');
        return new Date(year, month - 1, day).toISOString();
      })() : null
    };

    const token = localStorage.getItem('token');

    if (!token) {
      alert('Помилка автентифікації. Будь ласка, увійдіть знову.');
      return;
    }

    const response = await fetch('/api/users/me', {
      method: 'PUT',
      headers: {
        'Authorization': `Bearer ${token}`,
        'Content-Type': 'application/json'
      },
      body: JSON.stringify({
        ...updateData,
        id: user.id,
        username: user.username || null,
        birthday: updateData.birthday ? new Date(updateData.birthday).toISOString() : null
      })
    });

    if (response.ok) {
      // Зберігаємо адресу користувача
      const addressSaved = await saveUserAddress();

      if (addressSaved) {
        alert('Профіль та адресу успішно оновлено!');
      } else {
        alert('Профіль оновлено, але виникла помилка при збереженні адреси');
      }

      // Оновлюємо дані в store, якщо потрібно
      await loadUserProfile();
    } else {
      const errorData = await response.json().catch(() => ({}));
      const errorMessage = errorData.message || errorData.error || 'Невідома помилка';
      alert('Помилка при збереженні: ' + errorMessage);
    }
  } catch (error) {
    console.error('Помилка збереження профілю:', error);
    alert('Помилка при збереженні профілю');
  } finally {
    isSaving.value = false;
  }
};

// Функції для роботи з аватаркою
const handleAvatarError = (event) => {
  event.target.src = '/default-avatar.png';
};

const handleAvatarUpload = async (event) => {
  const file = event.target.files[0];
  if (!file) return;

  // Логуємо спробу зміни аватара
  await loggingService.info(LOG_CATEGORIES.USER_PROFILE, 'Avatar upload started', ACTION_TYPES.UPDATE, authUser.value?.id, 'User', {
    action: 'avatar_upload_attempt',
    userId: authUser.value?.id,
    fileName: file.name,
    fileSize: file.size,
    fileType: file.type,
    timestamp: new Date().toISOString()
  });

  // Перевірка типу файлу
  if (!file.type.startsWith('image/')) {
    alert('Будь ласка, оберіть файл зображення');

    // Логуємо помилку валідації
    await loggingService.warning(LOG_CATEGORIES.USER_PROFILE, 'Avatar upload validation failed', 'VALIDATION_ERROR', authUser.value?.id, 'User', {
      action: 'avatar_upload_validation_failed',
      error: 'Invalid file type',
      fileType: file.type
    });

    return;
  }

  // Перевірка розміру файлу (максимум 5MB)
  if (file.size > 5 * 1024 * 1024) {
    alert('Розмір файлу не повинен перевищувати 5MB');

    // Логуємо помилку валідації
    await loggingService.warning(LOG_CATEGORIES.USER_PROFILE, 'Avatar upload validation failed', 'VALIDATION_ERROR', authUser.value?.id, 'User', {
      action: 'avatar_upload_validation_failed',
      error: 'File too large',
      fileSize: file.size
    });

    return;
  }

  try {
    const token = localStorage.getItem('token');
    if (!token) {
      alert('Помилка автентифікації. Будь ласка, увійдіть знову.');
      return;
    }

    // Створюємо FormData для завантаження файлу
    const formData = new FormData();
    formData.append('file', file);

    // Завантажуємо файл на сервер через оновлений endpoint
    const uploadResponse = await fetch('/api/users/me/avatar', {
      method: 'POST',
      headers: {
        'Authorization': `Bearer ${token}`
      },
      body: formData
    });

    if (uploadResponse.ok) {
      const uploadData = await uploadResponse.json();
      const avatarUrl = uploadData.data?.url;

      if (avatarUrl) {
        // Оновлюємо URL аватарки в локальному стані
        user.avatarUrl = avatarUrl;

        // Логуємо успішну зміну аватара
        await loggingService.info(LOG_CATEGORIES.USER_PROFILE, 'Avatar uploaded successfully', ACTION_TYPES.UPDATE, authUser.value?.id, 'User', {
          action: 'avatar_upload_success',
          userId: authUser.value?.id,
          newAvatarUrl: avatarUrl,
          timestamp: new Date().toISOString()
        });

        alert('Аватарку успішно оновлено!');
      } else {
        alert('Помилка при отриманні URL завантаженого файлу');

        // Логуємо помилку отримання URL
        await loggingService.error(LOG_CATEGORIES.USER_PROFILE, new Error('No avatar URL in response'), {
          action: 'avatar_upload_no_url',
          userId: authUser.value?.id
        });
      }
    } else {
      const errorData = await uploadResponse.json().catch(() => ({}));
      alert('Помилка завантаження файлу: ' + (errorData.message || 'Невідома помилка'));

      // Логуємо помилку завантаження
      await loggingService.error(LOG_CATEGORIES.USER_PROFILE, new Error(errorData.message || 'Upload failed'), {
        action: 'avatar_upload_failed',
        userId: authUser.value?.id,
        statusCode: uploadResponse.status
      });
    }
  } catch (error) {
    console.error('Помилка завантаження аватарки:', error);
    alert('Помилка завантаження аватарки');

    // Логуємо критичну помилку
    await loggingService.logError(LOG_CATEGORIES.USER_PROFILE, error, {
      action: 'avatar_upload_critical_error',
      userId: authUser.value?.id
    });
  }
};

const catchWishlistChange = () => {
  loadUserProfile();
}



// Функція для форматування телефону
const formatPhone = (event) => {
  let value = event.target.value.replace(/\D/g, ''); // Видаляємо всі нецифрові символи

  if (value.length > 0 && !value.startsWith('380')) {
    if (value.startsWith('0')) {
      value = '380' + value.substring(1);
    } else if (!value.startsWith('38')) {
      value = '380' + value;
    }
  }

  if (value.length > 12) {
    value = value.substring(0, 12);
  }

  if (value.length > 0) {
    value = '+' + value;
  }

  user.phone = value;
};

function tabName(tab) {
  switch (tab) {
    case 'account': return 'Акаунт';
    case 'orders': return 'Замовлення';
    case 'wishlist': return 'Списки бажань';
    case 'reviews': return 'Відгуки';
    case 'seller': return 'Кабінет продавця';
    case 'logout': return 'Вихід';
    default: return '';
  }
}

function toggleOrder(id) {
  expandedOrder.value = expandedOrder.value === id ? null : id;
}

// Функція для форматування дати
function formatDate(dateString) {
  if (!dateString) return '';
  const date = new Date(dateString);
  return date.toLocaleDateString('uk-UA', {
    year: 'numeric',
    month: 'long',
    day: 'numeric'
  });
}

// Функція для отримання тексту статусу
function getStatusText(status) {
  const statusMap = {
    0: 'Очікує підтвердження', // Pending
    1: 'Підтверджено',        // Confirmed
    2: 'Обробляється',        // Processing
    3: 'Відправлено',         // Shipped
    4: 'Доставлено',          // Delivered
    5: 'Скасовано',           // Cancelled
    6: 'Повернено'            // Returned
  };
  return statusMap[status] || 'Невідомий статус';
}

// Функція для отримання CSS класу статусу
function getStatusClass(status) {
  const classMap = {
    0: 'status-pending',      // Pending
    1: 'status-confirmed',    // Confirmed
    2: 'status-processing',   // Processing
    3: 'status-shipped',      // Shipped
    4: 'status-delivered',    // Delivered
    5: 'status-cancelled',    // Cancelled
    6: 'status-returned'      // Returned
  };
  return classMap[status] || 'status-unknown';
}

// Функція для отримання іконки статусу замовлення
function getStatusIcon(status) {
  const iconMap = {
    0: 'fas fa-clock',        // Pending - годинник
    1: 'fas fa-check-circle', // Confirmed - галочка
    2: 'fas fa-cog fa-spin',  // Processing - шестерня що крутиться
    3: 'fas fa-truck',        // Shipped - вантажівка
    4: 'fas fa-check-double', // Delivered - подвійна галочка
    5: 'fas fa-times-circle', // Cancelled - хрестик
    6: 'fas fa-undo'          // Returned - стрілка назад
  };
  return iconMap[status] || 'fas fa-question-circle';
}

// Функція для отримання CSS класу статусу оплати
function getPaymentStatusClass(status) {
  const classMap = {
    0: 'payment-pending',     // Очікує оплати
    1: 'payment-paid',        // Оплачено
    2: 'payment-failed',      // Помилка оплати
    3: 'payment-refunded',    // Повернено
    4: 'payment-cancelled'    // Скасовано
  };
  return classMap[status] || 'payment-unknown';
}

function getPaymentStatusText(status) {
  const classMap = {
    0: 'Очікує оплати',     // Очікує оплати
    1: 'Оплачено',        // Оплачено
    2: 'Помилка оплати',  // Помилка оплати
    3: 'Повернено',       // Повернено
    4: 'Скасовано'        // Скасовано
  };
  return classMap[status] || 'Невідомий статус';
}

async function logout() {
  try {
    // Логуємо вихід користувача
    await loggingService.info(LOG_CATEGORIES.AUTHENTICATION, 'User logout', ACTION_TYPES.LOGOUT, authUser.value?.id, 'User', {
      action: 'user_logout',
      userId: authUser.value?.id,
      username: authUser.value?.username,
      timestamp: new Date().toISOString()
    });

    await store.dispatch('auth/logout');
    router.push('/login');
  } catch(error) {
    console.error('Помилка під час спроби виходу: ', error);

    // Логуємо помилку виходу
    await loggingService.logError(LOG_CATEGORIES.AUTHENTICATION, error, {
      action: 'logout_failed',
      userId: authUser.value?.id
    });
  }
}
function openProduct(product) {
  if(product.status != "Approved") return;
  router.push(`/product/${product.slug}`);
}
function openProductByReview(review) {
  // Ваша логіка переходу/відкриття товару з відгуку
}
function editProduct(product) {
  console.log('Editing product:', product);

  // Зберігаємо оригінальний товар для редагування
  editingProduct.value = { ...product };
  isEditMode.value = true;

  // Заповнюємо форму даними товару
  newProduct.value = {
    name: product.name || '',
    categoryId: product.categoryId || '',
    subCategoryId: '',
    subSubCategoryId: '',
    price: product.priceAmount || 0,
    currency: product.priceCurrency || 'UAH',
    stock: product.stock || 1,
    images: Array(6).fill(null), // TODO: завантажити існуючі зображення
    desc: product.description || '',
    autoRenew: true,
    city: product.attributes?.city || '',
    contact: product.attributes?.contact || ''
  };

  // Переключаємося на вкладку додавання товару (яка тепер буде редагуванням)
  activeTab.value = 'addProduct';
}

// Функція для додавання нового товару
function addNewProduct() {
  // Скидаємо режим редагування та форму
  resetProductForm();
  isEditMode.value = false;
  editingProduct.value = null;

  // Переключаємося на вкладку додавання товару
  activeTab.value = 'addProduct';
}

// Seller request methods
function getRequestStatusClass(status) {
  const statusClasses = {
    0: 'status-pending',
    1: 'status-approved',
    2: 'status-rejected'
  };
  return statusClasses[status] || 'status-pending';
}
function getRequestStatusText(status) {
  const statusTexts = {
    0: 'На розгляді',
    1: 'Схвалено',
    2: 'Відхилено'
  };
  return statusTexts[status] || status;
}
function getProductStatusText(status) {
  const statusTexts = {
    'Pending': 'На розгляді',
    'Approved': 'Схвалено',
    'Rejected': 'Відхилено',
    'Draft': 'Чернетка'
  };
  return statusTexts[status] || status || 'На розгляді';
}

// Load seller requests for Buyer users
async function loadSellerRequests() {
  if (authUser.value?.role !== 0) return;

  try {
    console.log('Loading seller requests...');
    const response = await sellerRequestService.getUserSellerRequests();
    console.log('Seller requests response:', response);
    console.log('Requests array:', response.requests);
    sellerRequests.value = (response.requests || []).filter(request => request && request.id);
    console.log('Filtered requests:', sellerRequests.value);
  } catch (error) {
    console.error('Error loading seller requests:', error);
  }
}

// Switch to seller mode for Moderator/Admin users
function switchToSellerMode() {
  // Показуємо інтерфейс продавця замість заявки
  showSellerInterface.value = true;
  // Завантажуємо товари продавця після переключення
  loadSellerProducts();
}

// Return to application view for Moderator/Admin users
function returnToApplication() {
  // Повертаємося до інтерфейсу заявки
  showSellerInterface.value = false;
}

// Load seller products from database
async function loadSellerProducts() {
  // Перевіряємо, чи користувач має права на перегляд товарів продавця
  const userRole = authUser.value?.role;
  const canViewProducts = userRole === 1 || userRole === 3 || userRole === 'Seller' || userRole === 'SellerOwner' ||
                         ((userRole === 2 || userRole === 4 || userRole === 'Moderator' || userRole === 'Admin') && showSellerInterface.value);

  if (!canViewProducts) {
    sellerProducts.value = [];
    return;
  }

  sellerProductsLoading.value = true;
  sellerProductsError.value = null;

  try {
    console.log('Loading seller products with params:', {
      page: sellerProductsPagination.value.page,
      pageSize: sellerProductsPagination.value.limit
    });

    const response = await sellerProductService.getSellerProducts({
      page: sellerProductsPagination.value.page,
      pageSize: sellerProductsPagination.value.limit
    });
    console.log('Seller products response:', response);
    sellerProducts.value = (response.products || []).filter(product => product && product.id);
    sellerProductsCount.value = response.pagination.total;
    console.log('Filtered seller products:', sellerProducts.value);
    // Оновлюємо пагінацію, але зберігаємо наш limit
    const currentLimit = sellerProductsPagination.value.limit;
    const total = response.pagination?.total || 0;
    const calculatedTotalPages = Math.ceil(total / currentLimit);

    sellerProductsPagination.value = {
      total: total,
      page: response.pagination?.page || 1,
      limit: currentLimit, // Зберігаємо наш limit
      totalPages: calculatedTotalPages
    };

    console.log('API pagination response:', response.pagination);
    console.log('Our pagination data:', sellerProductsPagination.value);
    console.log('Calculated totalPages:', calculatedTotalPages, 'from total:', total, 'and limit:', currentLimit);
  } catch (error) {
    console.error('Error loading seller products:', error);
    sellerProducts.value = [];

    // Встановлюємо повідомлення про помилку
    if (error.response?.status === 403) {
      sellerProductsError.value = 'У вас немає прав для перегляду товарів продавця';
    } else {
      sellerProductsError.value = 'Помилка завантаження товарів. Спробуйте ще раз.';
    }
  } finally {
    sellerProductsLoading.value = false;
  }
}

// Load categories for product form
async function loadCategories() {
  categoriesLoading.value = true;

  try {
    const response = await categoryService.getAllRootCategories();
    console.log("categories",response);
    const categoriesData = response.data.data || response.data || [];
    categories.value = (Array.isArray(categoriesData) ? categoriesData : []).filter(category => category && category.id);
  } catch (error) {
    console.error('Error loading categories:', error);
    categories.value = [];
  } finally {
    categoriesLoading.value = false;
  }
}

function addPhoto(idx) {
  // Реалізуйте завантаження фото
  // newProduct.value.images[idx] = 'url';
}

// Функція для скасування форми (додавання/редагування)
function cancelProductForm() {
  resetProductForm();
  // Очищаємо помилки валідації
  Object.keys(formErrors).forEach(key => {
    formErrors[key] = '';
  });
  isEditMode.value = false;
  editingProduct.value = null;
  activeTab.value = 'seller';
}

// Функція для оновлення товару
async function updateProduct() {
  console.log('Updating product:', editingProduct.value.id);
  console.log('Product CompanyId:', editingProduct.value.companyId);
  console.log('Full product data:', editingProduct.value);

  // Перевіряємо аутентифікацію та ролі
  const token = localStorage.getItem('token');
  const user = JSON.parse(localStorage.getItem('user') || '{}');

  console.log('Current user:', user);
  console.log('Auth token exists:', !!token);

  if (!token) {
    alert('Ви не авторизовані. Будь ласка, увійдіть в систему.');
    return;
  }

  if (!user.role || (!user.role == 1 && !user.role == 2)) {
    alert('У вас немає прав продавця для редагування товарів.');
    return;
  }

  // Перевіряємо, чи користувач має компанію
  try {
    const companyData = await sellerProductService.getSellerCompany();
    console.log('Current user company:', companyData);
    console.log('User company ID:', companyData.id);

    if (!companyData || !companyData.id) {
      alert('У вас немає компанії. Спочатку створіть компанію в налаштуваннях продавця.');
      return;
    }
  } catch (companyError) {
    console.error('Error getting company data:', companyError);
    alert('Помилка при отриманні даних компанії. Можливо, у вас немає компанії.');
    return;
  }

  // Використовуємо ту ж валідацію, що й для створення
  if (!newProduct.value.name || newProduct.value.name.length < 10) {
    console.log('Validation failed: name', newProduct.value.name);
    alert('Назва товару повинна містити щонайменше 10 символів');
    return;
  }

  if (!newProduct.value.desc || newProduct.value.desc.length < 20) {
    console.log('Validation failed: description', newProduct.value.desc);
    alert('Опис товару повинен містити щонайменше 20 символів');
    return;
  }

  if (!newProduct.value.categoryId) {
    console.log('Validation failed: categoryId', newProduct.value.categoryId);
    alert('Оберіть категорію товару');
    return;
  }

  if (!newProduct.value.price || newProduct.value.price <= 0) {
    console.log('Validation failed: price', newProduct.value.price);
    alert('Вкажіть коректну ціну товару');
    return;
  }

  if (!newProduct.value.stock || newProduct.value.stock <= 0) {
    console.log('Validation failed: stock', newProduct.value.stock);
    alert('Вкажіть коректну кількість товару на складі');
    return;
  }

  // if (!newProduct.value.city || newProduct.value.city.trim() === '') {
  //   console.log('Validation failed: city', newProduct.value.city);
  //   alert('Вкажіть місто');
  //   return;
  // }

  // if (!newProduct.value.contact || newProduct.value.contact.trim() === '') {
  //   console.log('Validation failed: contact', newProduct.value.contact);
  //   alert('Вкажіть контактну особу');
  //   return;
  // }

  console.log('All validations passed for update');

  productSaving.value = true;

  try {
    // Генеруємо slug з назви товару (з підтримкою кирилиці)
    const slug = newProduct.value.name
      .toLowerCase()
      .replace(/[^a-z0-9а-яё\s-]/g, '') // Додаємо підтримку кирилиці
      .replace(/\s+/g, '-')
      .replace(/-+/g, '-')
      .trim();

    console.log('Generated slug for update:', slug);

    // Підготовка даних для API (UpdateSellerProductCommand format)
    const productData = {
      name: newProduct.value.name,
      slug: slug,
      description: newProduct.value.desc,
      priceCurrency: newProduct.value.currency, // string для UpdateSellerProductCommand
      priceAmount: parseFloat(newProduct.value.price),
      stock: parseInt(newProduct.value.stock),
      sales: editingProduct.value.sales || 0, // Зберігаємо існуючі продажі
      categoryId: newProduct.value.categoryId,
      // status НЕ підтримується в UpdateSellerProductCommand
      attributes: {
        city: newProduct.value.city || 'Не вказано',
        contact: newProduct.value.contact || 'Не вказано'
      },
      metaTitle: newProduct.value.name,
      metaDescription: newProduct.value.desc.substring(0, 160),
      metaImage: null // null замість порожнього рядка
      // companyId і SellerId встановлюються backend'ом
    };

    // Логування даних перед відправкою
    console.log('Product data to update:', productData);

    // Викликаємо API для оновлення товару
    const result = await sellerProductService.updateProduct(editingProduct.value.id, productData);
    console.log('Update result:', result);

    if (result) {
      alert('Товар успішно оновлено!');

      // Скидаємо форму та режим редагування
      resetProductForm();
      isEditMode.value = false;
      editingProduct.value = null;

      // Повертаємося до списку товарів та оновлюємо його
      activeTab.value = 'seller';
      await loadSellerProducts();
    } else {
      alert('Помилка при оновленні товару');
    }
  } catch (error) {
    console.error('Error updating product:', error);
    alert('Помилка при оновленні товару: ' + (error.message || 'Невідома помилка'));
  } finally {
    productSaving.value = false;
  }
}
async function saveProduct() {
  console.log('Current newProduct data:', newProduct.value);

  // Очищаємо попередні помилки
  formErrors.general = '';

  // Валідація форми
  if (!validateForm()) {
    console.log('Validation failed');
    formErrors.general = 'Будь ласка, виправте помилки у формі';
    return;
  }

  // if (!newProduct.value.city || newProduct.value.city.trim() === '') {
  //   console.log('Validation failed: city', newProduct.value.city);
  //   alert('Вкажіть місто');
  //   return;
  // }

  // if (!newProduct.value.contact || newProduct.value.contact.trim() === '') {
  //   console.log('Validation failed: contact', newProduct.value.contact);
  //   alert('Вкажіть контактну особу');
  //   return;
  // }

  console.log('All validations passed');
  console.log('Current authUser:', authUser.value);
  console.log('Seller ID will be:', authUser.value?.id || authUser.value?.userId || null);

  productSaving.value = true;

  try {
    // Генеруємо slug з назви товару (з підтримкою кирилиці)
    const slug = newProduct.value.name
      .toLowerCase()
      .replace(/[^a-z0-9а-яё\s-]/g, '') // Додаємо підтримку кирилиці
      .replace(/\s+/g, '-')
      .replace(/-+/g, '-')
      .trim();

    console.log('Generated slug:', slug);

    console.log('Current authUser:', authUser.value);

    // Підготовка даних для API
    const productData = {
      // companyId видалено - backend сам визначить його через sellerId
      name: newProduct.value.name,
      slug: slug,
      description: newProduct.value.desc,
      priceCurrency: newProduct.value.currency,
      priceAmount: parseFloat(newProduct.value.price),
      stock: parseInt(newProduct.value.stock),
      sales: 0,
      categoryId: newProduct.value.categoryId,
      status: 0, // Статус "На розгляді"
      attributes: {
        // city: newProduct.value.city || 'Не вказано',
        // contact: newProduct.value.contact || 'Не вказано'//,
        //autoRenew: newProduct.value.autoRenew.toString()
      },
      metaTitle: newProduct.value.name,
      metaDescription: newProduct.value.desc.substring(0, 160),
      metaImage: '',
      sellerId: authUser.value?.id || authUser.value?.userId || null
    };

    // Логування даних перед відправкою
    console.log('Product data to send:', productData);

    // Відправляємо запит на створення товару
    const result = await sellerProductService.createProduct(productData);
    console.log('Product creation result:', result);

    // Показуємо повідомлення про успіх
    alert('Товар успішно створено! Він буде доступний після модерації.');

    // Очищаємо форму
    resetProductForm();

    // Повертаємося до списку товарів
    activeTab.value = 'seller';

    // Перезавантажуємо список товарів
    await loadSellerProducts();

  } catch (error) {
    console.error('Error creating product:', error);
    console.error('Error response:', error.response);
    console.error('Error response data:', error.response?.data);
    console.error('Error response status:', error.response?.status);

    let errorMessage = 'Помилка при створенні товару. Спробуйте ще раз.';

    if (error.response?.data?.message) {
      errorMessage = error.response.data.message;
    } else if (error.response?.data?.errors) {
      // Якщо є детальні помилки валідації
      const errors = error.response.data.errors;
      const errorList = Object.keys(errors).map(key => `${key}: ${errors[key].join(', ')}`);
      errorMessage = `Помилки валідації:\n${errorList.join('\n')}`;
    } else if (error.response?.status === 403) {
      errorMessage = 'У вас немає прав для створення товарів. Переконайтеся, що ви маєте роль продавця.';
    } else if (error.response?.status === 400) {
      errorMessage = 'Некоректні дані товару. Перевірте заповнення форми.';
    } else if (error.response?.status === 422) {
      errorMessage = 'Помилка валідації даних. Перевірте правильність заповнення всіх полів.';
    }

    alert(errorMessage);
  } finally {
    productSaving.value = false;
  }
}
function resetProductForm() {
  newProduct.value = {
    name: '',
    categoryId: '',
    subCategoryId: '',
    subSubCategoryId: '',
    price: 0,
    currency: 'UAH',
    stock: 1,
    images: Array(6).fill(null),
    desc: '',
    autoRenew: true,
    city: '',
    contact: ''
  };

  // Очищаємо помилки валідації
  Object.keys(formErrors).forEach(key => {
    formErrors[key] = '';
  });

  // Скидаємо стан підкатегорій
  showSubCategories.value = false;
  showSubSubCategories.value = false;
  subCategories.value = [];
  subSubCategories.value = [];

  // Скидаємо режим редагування
  isEditMode.value = false;
  editingProduct.value = null;
}

function hasSubCategories(event) {
  if(event.target.value === "") {
    showSubCategories.value = false;
  }
  else {
    loadSubCategories(event.target.value);
  }
}

function hasSubSubCategories(event) {
  if(event.target.value === "") {
    showSubSubCategories.value = false;
  }
  else {
    loadSubSubCategories(event.target.value);
  }
}

async function loadSubCategories(categoryId) {
  if (!categoryId) {
    showSubCategories.value = false;
    subCategories.value = [];
    return;
  }

  showSubCategories.value = true;
  subCategoriesLoading.value = true;

  try {
    // Знаходимо категорію в існуючому списку
    const selectedCategory = categories.value.find(cat => cat.id === categoryId);
    if (!selectedCategory || !selectedCategory.slug) {
      console.warn('Category not found or missing slug:', categoryId);
      subCategories.value = [];
      showSubCategories.value = false;
      return;
    }

    const response = await categoryService.getSubCategories(selectedCategory.slug);
    console.log("subcategories response:", response);
    const categoriesData = response.data?.data || response.data || [];
    subCategories.value = (Array.isArray(categoriesData) ? categoriesData : []).filter(category => category && category.id);
  } catch (error) {
    console.error('Error loading subcategories:', error);
    categories.value = [];
    showSubCategories.value = false;
  } finally {
    subCategoriesLoading.value = false;
  }
}

async function loadSubSubCategories(categoryId) {
  if (!categoryId) {
    showSubSubCategories.value = false;
    subSubCategories.value = [];
    return;
  }

  showSubSubCategories.value = true;
  subSubCategoriesLoading.value = true;

  try {
    // Знаходимо підкатегорію в існуючому списку
    const selectedSubCategory = subCategories.value.find(subCat => subCat.id === categoryId);
    if (!selectedSubCategory || !selectedSubCategory.slug) {
      console.warn('Subcategory not found or missing slug:', categoryId);
      subSubCategories.value = [];
      showSubSubCategories.value = false;
      return;
    }

    const response = await categoryService.getSubCategories(selectedSubCategory.slug);
    console.log("sub-subcategories response:", response);
    const categoriesData = response.data?.data || response.data || [];
    subSubCategories.value = (Array.isArray(categoriesData) ? categoriesData : []).filter(category => category && category.id);
  } catch (error) {
    console.error('Error loading sub-subcategories:', error);
    categories.value = [];
    showSubSubCategories.value = false;
  } finally {
    subSubCategoriesLoading.value = false;
  }
}
</script>

<style scoped>
/* Глобальне перевизначення фону для цієї сторінки */
:global(body) {
  background-color: #fff !important;
}

:global(html) {
  background-color: #fff !important;
}

:global(#app) {
  background-color: #fff !important;
}
.user-profile,
.container,
.profile-layout,
.main-content,
.sidebar,
.orders-section,
.orders-list,
.order-card,
.order-card-main,
.order-details,
.order-number,
.order-date,
.order-status-done,
.order-img,
.order-status,
.order-expand-btn,
.empty-section,
.form-group label,
.form-group input,
.user-name,
.user-email,
.sidebar-menu li,
.section-title {
  color: #222 !important;
}

.separator {
  margin: 0 8px;
  color: #ccc;
}

.order-date {
  color: #555 !important;
}

.order-status-done {
  color: #007aff !important;
}

.empty-section {
  color: #888 !important;
}

.user-profile {
  background: #fff !important;
  min-height: 100vh;
  font-family: 'Inter', Arial, sans-serif;
}

/* Перевизначаємо глобальний сірий фон body для цієї сторінки */
body:has(.user-profile) {
  background-color: #fff !important;
}
.container {
  max-width: 1100px;
  margin: 0 auto;
  padding: 40px 0;
  background: #fff;
}
.breadcrumbs {
  display: flex;
  align-items: center;
  gap: 4px;
  margin-bottom: 24px;
  font-size: 14px;
  color: #666;
}
.profile-layout {
  display: flex;
  gap: 40px;
  align-items: flex-start;
  background: #fff;
}
.sidebar {
  width: 270px;
  background: #fff;
  border-radius: 20px;
  padding: 32px 24px 24px 24px;
  display: flex;
  flex-direction: column;
  align-items: center;
  position: sticky;
  top: 50px;
  z-index: 10;
}
.avatar-section {
  display: flex;
  align-items: center;
  margin-bottom: 32px;
  position: relative;
  padding: 20px 24px;
  background: #fff;
  border-radius: 16px;
  height: 120px;
  overflow: visible;
}
.avatar-container {
  position: relative;
  margin-right: 20px;
  z-index: 2;
  flex-shrink: 0;
  display: flex;
  flex-direction: column;
  align-items: center;
}
.avatar-container::before {
  content: '';
  position: absolute;
  top: 43%;
  left: 63%;
  transform: translate(-50%, -50%);
  width: 90px;
  height: 90px;
  background: linear-gradient(135deg, #ff9800 0%, #ff5722 100%);
  border-radius: 50%;
  filter: blur(4px);
  opacity: 0.8;
  z-index: -1;
}
.avatar {
  width: 90px;
  height: 90px;
  border-radius: 50%;
  object-fit: cover;
  display: block;
  border: 3px solid #ff5722;
  position: relative;
  z-index: 2;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
}
.avatar-edit {
  color: #000000;
  font-size: 13px;
  cursor: pointer;
  margin-top: 12px;
  z-index: 2;
  position: relative;
  text-align: center;
  font-weight: 500;
}
.avatar-edit:hover {
  text-decoration: underline;
}
.user-info {
  flex: 1;
  z-index: 2;
  position: relative;
  display: flex;
  flex-direction: column;
  justify-content: center;
  margin-left: 10px;
}
.user-name {
  font-weight: 750;
  font-size: 18px;
  line-height: 1.2;
  margin-bottom: 4px;
  color: #222;
}
.user-email {
  font-size: 14px;
  color: #000000;
}
.sidebar-menu ul {
  list-style: none;
  padding: 0;
  margin: 0;
  width: 190px;
}
.sidebar-menu li {
  display: flex;
  align-items: center;
  gap: 12px;
  font-size: 17px;
  padding: 12px 0 12px 0;
  cursor: pointer;
  color: #222;
  border-radius: 8px;
  transition: font-weight 0.15s;
}
.sidebar-menu li.active {
  font-weight: 600;
}
.sidebar-menu li:hover {
  font-weight: 600;
}
.sidebar-menu .icon {
  width: 22px;
  text-align: center;
  font-size: 18px;
}
.logout {
  color: red;
}
.main-content {
  flex: 1;
  background: #fff;
  border-radius: 20px;
  padding: 0 40px 0px 120px;
  min-width: 0;
}
.section-title {
  font-size: 28px;
  font-weight: 700;
  margin-bottom: 32px;
  color: #1f2937;
  position: relative;
  padding-bottom: 12px;
}

.section-title::after {
  content: '';
  position: absolute;
  bottom: 0;
  left: 0;
  width: 60px;
  height: 3px;
  background: linear-gradient(135deg, #3b82f6 0%, #1d4ed8 100%);
  border-radius: 2px;
}
.account-form {
  display: flex;
  flex-direction: column;
}
.form-section-title {
  font-size: 20px;
  font-weight: 750;
  color: #222;
  margin: 27px 0 10px 0;
}
.form-row {
  display: flex;
  gap: 24px;
}
.form-group {
  flex: 1;
  display: flex;
  flex-direction: column;
  gap: 8px;
}
.form-group label {
  font-size: 15px;
  font-weight: 500;
  color: #222;
}
.form-group input,
.form-group .form-select {
  background: #f5f5f5;
  border: none;
  border-radius: 10px;
  padding: 12px 16px;
  font-size: 16px;
  color: #222;
  outline: none;
  width: 100%;
}

.form-group .form-select {
  cursor: pointer;
  appearance: none;
  background-image: url("data:image/svg+xml;charset=UTF-8,%3csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round'%3e%3cpolyline points='6,9 12,15 18,9'%3e%3c/polyline%3e%3c/svg%3e");
  background-repeat: no-repeat;
  background-position: right 12px center;
  background-size: 16px;
  padding-right: 40px;
}
.form-group input:disabled {
  color: #888;
}
.form-actions {
  display: flex;
  justify-content: flex-start;
  margin-top: 16px;
}
.save-btn {
  background: #007aff;
  color: #fff;
  border: none;
  border-radius: 10px;
  padding: 12px 24px;
  font-size: 16px;
  font-weight: 600;
  cursor: pointer;
  margin-top: 20px;
  transition: all 0.3s ease;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
  min-width: 140px;
  width: auto;
}
.save-btn:hover:not(:disabled) {
  background: #005fcc;
  transform: translateY(-1px);
  box-shadow: 0 4px 12px rgba(0, 122, 255, 0.3);
}

.save-btn:disabled,
.save-btn.disabled {
  background: #ccc;
  cursor: not-allowed;
  opacity: 0.6;
  transform: none;
  box-shadow: none;
}

.loading-indicator {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 12px;
  padding: 40px;
  color: #666;
  font-size: 16px;
}

.spinner {
  width: 24px;
  height: 24px;
  border: 3px solid #f3f3f3;
  border-top: 3px solid #007aff;
  border-radius: 50%;
  animation: spin 1s linear infinite;
}

@keyframes spin {
  0% { transform: rotate(0deg); }
  100% { transform: rotate(360deg); }
}
.empty-section {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  height: 300px;
  color: #6b7280;
  font-size: 18px;
  background: linear-gradient(135deg, #f9fafb 0%, #f3f4f6 100%);
  border-radius: 16px;
  border: 2px dashed #d1d5db;
  text-align: center;
  padding: 40px;
}

.empty-section::before {
  content: "📦";
  font-size: 48px;
  margin-bottom: 16px;
  opacity: 0.5;
}
.orders-section {
  width: 100%;
}
.orders-list {
  display: flex;
  flex-direction: column;
  gap: 20px;
}
.order-card {
  background: #fff;
  border-radius: 16px;
  border: 1px solid #e5e7eb;
  padding: 0;
  overflow: hidden;
  transition: all 0.3s ease;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
}
.order-card:hover {
  border-color: #3b82f6;
  box-shadow: 0 4px 12px rgba(59, 130, 246, 0.15);
  transform: translateY(-2px);
}
.order-card-main {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 24px 28px;
  cursor: pointer;
  gap: 20px;
  color: #1f2937;
  background: linear-gradient(135deg, #ffffff 0%, #f9fafb 100%);
}

.order-info {
  flex: 1;
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.order-summary {
  display: flex;
  flex-direction: column;
  align-items: flex-end;
  gap: 8px;
}
.order-number {
  font-size: 18px;
  font-weight: 600;
  margin-bottom: 4px;
  color: #1f2937;
  font-family: 'Inter', -apple-system, BlinkMacSystemFont, sans-serif;
}
.order-date {
  font-size: 14px;
  color: #6b7280;
  font-weight: 400;
  margin-left: 8px;
}
.order-status {
  margin-bottom: 0;
  display: inline-flex;
  align-items: center;
  justify-content: flex-start;
  width: fit-content;
}
.order-status-done {
  color: #3b82f6;
}

/* Нові стилі для статусів замовлень у вигляді бейджів */
/* Загальні стилі для всіх статусів */
.order-status [class*="status-"] {
  background: #6b7280 !important;
  color: #ffffff !important;
  border: 1px solid #4b5563 !important;
  padding: 4px 10px !important;
  border-radius: 8px !important;
  font-size: 11px !important;
  font-weight: 600 !important;
  text-transform: uppercase !important;
  letter-spacing: 0.3px !important;
  display: inline-flex !important;
  align-items: center !important;
  gap: 4px !important;
  white-space: nowrap !important;
  box-shadow: 0 2px 4px rgba(107, 114, 128, 0.3) !important;
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.1) !important;
}

.status-pending {
  background: #f97316 !important;
  color: #ffffff !important;
  border: 1px solid #ea580c !important;
  padding: 4px 10px !important;
  border-radius: 8px !important;
  font-size: 11px !important;
  font-weight: 600 !important;
  text-transform: uppercase !important;
  letter-spacing: 0.3px !important;
  display: inline-flex !important;
  align-items: center !important;
  gap: 4px !important;
  white-space: nowrap !important;
  box-shadow: 0 2px 4px rgba(249, 115, 22, 0.3) !important;
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.1) !important;
}

.status-confirmed {
  background: #3b82f6 !important;
  color: #ffffff !important;
  border: 1px solid #1d4ed8 !important;
  padding: 4px 10px !important;
  border-radius: 8px !important;
  font-size: 11px !important;
  font-weight: 600 !important;
  text-transform: uppercase !important;
  letter-spacing: 0.3px !important;
  display: inline-flex !important;
  align-items: center !important;
  gap: 4px !important;
  white-space: nowrap !important;
  box-shadow: 0 2px 4px rgba(59, 130, 246, 0.3) !important;
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.1) !important;
}

.status-processing {
  background: #0ea5e9 !important;
  color: #ffffff !important;
  border: 1px solid #0284c7 !important;
  padding: 4px 10px !important;
  border-radius: 8px !important;
  font-size: 11px !important;
  font-weight: 600 !important;
  text-transform: uppercase !important;
  letter-spacing: 0.3px !important;
  display: inline-flex !important;
  align-items: center !important;
  gap: 4px !important;
  white-space: nowrap !important;
  box-shadow: 0 2px 4px rgba(14, 165, 233, 0.3) !important;
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.1) !important;
}

.status-shipped {
  background: #22c55e !important;
  color: #ffffff !important;
  border: 1px solid #16a34a !important;
  padding: 4px 10px !important;
  border-radius: 8px !important;
  font-size: 11px !important;
  font-weight: 600 !important;
  text-transform: uppercase !important;
  letter-spacing: 0.3px !important;
  display: inline-flex !important;
  align-items: center !important;
  gap: 4px !important;
  white-space: nowrap !important;
  box-shadow: 0 2px 4px rgba(34, 197, 94, 0.3) !important;
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.1) !important;
}

.status-delivered {
  background: #16a34a !important;
  color: #ffffff !important;
  border: 1px solid #15803d !important;
  padding: 4px 10px !important;
  border-radius: 8px !important;
  font-size: 11px !important;
  font-weight: 600 !important;
  text-transform: uppercase !important;
  letter-spacing: 0.3px !important;
  display: inline-flex !important;
  align-items: center !important;
  gap: 4px !important;
  white-space: nowrap !important;
  box-shadow: 0 2px 4px rgba(22, 163, 74, 0.3) !important;
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.1) !important;
}

.status-cancelled {
  background: #ef4444 !important;
  color: #ffffff !important;
  border: 1px solid #dc2626 !important;
  padding: 4px 10px !important;
  border-radius: 8px !important;
  font-size: 11px !important;
  font-weight: 600 !important;
  text-transform: uppercase !important;
  letter-spacing: 0.3px !important;
  display: inline-flex !important;
  align-items: center !important;
  gap: 4px !important;
  white-space: nowrap !important;
  box-shadow: 0 2px 4px rgba(239, 68, 68, 0.3) !important;
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.1) !important;
}

.status-returned {
  background: #f59e0b !important;
  color: #ffffff !important;
  border: 1px solid #d97706 !important;
  padding: 4px 10px !important;
  border-radius: 8px !important;
  font-size: 11px !important;
  font-weight: 600 !important;
  text-transform: uppercase !important;
  letter-spacing: 0.3px !important;
  display: inline-flex !important;
  align-items: center !important;
  gap: 4px !important;
  white-space: nowrap !important;
  box-shadow: 0 2px 4px rgba(245, 158, 11, 0.3) !important;
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.1) !important;
}

/* Додаткові статуси замовлень */
.status-created {
  background: #64748b !important;
  color: #ffffff !important;
  border: 1px solid #475569 !important;
  padding: 4px 10px !important;
  border-radius: 8px !important;
  font-size: 11px !important;
  font-weight: 600 !important;
  text-transform: uppercase !important;
  letter-spacing: 0.3px !important;
  display: inline-flex !important;
  align-items: center !important;
  gap: 4px !important;
  white-space: nowrap !important;
  box-shadow: 0 2px 4px rgba(100, 116, 139, 0.3) !important;
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.1) !important;
}

.status-paid {
  background: #10b981 !important;
  color: #ffffff !important;
  border: 1px solid #059669 !important;
  padding: 4px 10px !important;
  border-radius: 8px !important;
  font-size: 11px !important;
  font-weight: 600 !important;
  text-transform: uppercase !important;
  letter-spacing: 0.3px !important;
  display: inline-flex !important;
  align-items: center !important;
  gap: 4px !important;
  white-space: nowrap !important;
  box-shadow: 0 2px 4px rgba(16, 185, 129, 0.3) !important;
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.1) !important;
}

.status-refunded {
  background: #fbbf24 !important;
  color: #ffffff !important;
  border: 1px solid #f59e0b !important;
  padding: 4px 10px !important;
  border-radius: 8px !important;
  font-size: 11px !important;
  font-weight: 600 !important;
  text-transform: uppercase !important;
  letter-spacing: 0.3px !important;
  display: inline-flex !important;
  align-items: center !important;
  gap: 4px !important;
  white-space: nowrap !important;
  box-shadow: 0 2px 4px rgba(251, 191, 36, 0.3) !important;
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.1) !important;
}

.status-unknown {
  background: #6b7280 !important;
  color: #ffffff !important;
  border: 1px solid #4b5563 !important;
  padding: 4px 10px !important;
  border-radius: 8px !important;
  font-size: 11px !important;
  font-weight: 600 !important;
  text-transform: uppercase !important;
  letter-spacing: 0.3px !important;
  display: inline-flex !important;
  align-items: center !important;
  gap: 4px !important;
  white-space: nowrap !important;
  box-shadow: 0 2px 4px rgba(107, 114, 128, 0.3) !important;
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.1) !important;
}

/* Анімації та переходи */
@keyframes fadeInUp {
  from {
    opacity: 0;
    transform: translateY(20px);
  }
  to {
    opacity: 1;
    transform: translateY(0);
  }
}

@keyframes slideDown {
  from {
    opacity: 0;
    max-height: 0;
    transform: translateY(-10px);
  }
  to {
    opacity: 1;
    max-height: 500px;
    transform: translateY(0);
  }
}

.order-card {
  animation: fadeInUp 0.5s ease-out;
}

.order-details {
  animation: slideDown 0.3s ease-out;
}

/* Hover ефекти для статусів замовлень */
.status-pending:hover,
.status-confirmed:hover,
.status-processing:hover,
.status-shipped:hover,
.status-delivered:hover,
.status-cancelled:hover,
.status-returned:hover,
.status-created:hover,
.status-paid:hover {
  transform: translateY(-1px) scale(1.02);
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.2);
  filter: brightness(1.1) saturate(1.1);
}



/* Загальні стилі для всіх статусів */
.order-status [class*="status-"] {
  transition: all 0.2s ease;
  cursor: default;
}

/* Стилі для іконок у статусах */
.order-status i {
  margin-right: 4px;
  font-size: 10px;
  opacity: 0.8;
}

/* Кольорові акценти для іконок - тепер білі для кращого контрасту */
.status-pending i,
.status-confirmed i,
.status-processing i,
.status-shipped i,
.status-delivered i,
.status-cancelled i,
.status-returned i,
.status-created i,
.status-paid i {
  color: #ffffff;
  opacity: 0.9;
}

/* Спеціальні стилі для анімованих іконок */
.status-processing i.fa-spin {
  animation: spin 2s linear infinite;
}

@keyframes spin {
  from { transform: rotate(0deg); }
  to { transform: rotate(360deg); }
}

.order-payment {
  font-size: 12px;
  display: flex;
  align-items: center;
  gap: 8px;
  margin-top: 4px;
}

.payment-label {
  color: #666;
  font-weight: 500;
}

/* Стилі для статусів оплати */
.payment-pending {
  background: rgba(255, 193, 7, 0.1);
  color: #ffc107;
  border: 1px solid rgba(255, 193, 7, 0.3);
  padding: 3px 10px;
  border-radius: 12px;
  font-size: 11px;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.3px;
  display: inline-block;
  white-space: nowrap;
}

.payment-paid {
  background: rgba(40, 167, 69, 0.1);
  color: #28a745;
  border: 1px solid rgba(40, 167, 69, 0.3);
  padding: 3px 10px;
  border-radius: 12px;
  font-size: 11px;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.3px;
  display: inline-block;
  white-space: nowrap;
}

.payment-failed {
  background: rgba(220, 53, 69, 0.1);
  color: #dc3545;
  border: 1px solid rgba(220, 53, 69, 0.3);
  padding: 3px 10px;
  border-radius: 12px;
  font-size: 11px;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.3px;
  display: inline-block;
  white-space: nowrap;
}

.payment-refunded {
  background: rgba(255, 193, 7, 0.1);
  color: #ffc107;
  border: 1px solid rgba(255, 193, 7, 0.3);
  padding: 3px 10px;
  border-radius: 12px;
  font-size: 11px;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.3px;
  display: inline-block;
  white-space: nowrap;
}

.payment-cancelled {
  background: rgba(108, 117, 125, 0.1);
  color: #6c757d;
  border: 1px solid rgba(108, 117, 125, 0.3);
  padding: 3px 10px;
  border-radius: 12px;
  font-size: 11px;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.3px;
  display: inline-block;
  white-space: nowrap;
}

.payment-unknown {
  background: rgba(108, 117, 125, 0.1);
  color: #6c757d;
  border: 1px solid rgba(108, 117, 125, 0.3);
  padding: 3px 10px;
  border-radius: 12px;
  font-size: 11px;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.3px;
  display: inline-block;
  white-space: nowrap;
}

.order-amount {
  font-size: 18px;
  font-weight: bold;
  color: #2c5aa0;
}

.order-items-count {
  font-size: 12px;
  color: #888;
}

.order-detail-row {
  padding: 8px 0;
  border-bottom: 1px solid #f0f0f0;
}

.order-detail-row:last-child {
  border-bottom: none;
}
.order-img {
  width: 70px;
  height: 70px;
  object-fit: contain;
  border-radius: 12px;
  background: linear-gradient(135deg, #f8fafc 0%, #f1f5f9 100%);
  border: 1px solid #e2e8f0;
  padding: 4px;
  transition: all 0.3s ease;
}
.order-img:hover {
  transform: scale(1.05);
  box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
}
.order-expand-btn {
  background: linear-gradient(135deg, #f3f4f6 0%, #e5e7eb 100%);
  border: 1px solid #d1d5db;
  color: #6b7280;
  font-size: 18px;
  cursor: pointer;
  margin-left: 12px;
  transition: all 0.3s ease;
  border-radius: 8px;
  padding: 8px 12px;
  display: flex;
  align-items: center;
  justify-content: center;
  min-width: 40px;
  height: 40px;
}
.order-expand-btn:hover {
  color: #3b82f6;
  background: linear-gradient(135deg, #dbeafe 0%, #bfdbfe 100%);
  border-color: #3b82f6;
  transform: translateY(-1px);
  box-shadow: 0 4px 8px rgba(59, 130, 246, 0.2);
}
.order-details {
  background: linear-gradient(135deg, #f8fafc 0%, #f1f5f9 100%);
  padding: 28px 32px;
  font-size: 14px;
  color: #1f2937;
  border-top: 1px solid #e2e8f0;
  display: flex;
  flex-direction: column;
  gap: 20px;
  border-radius: 0 0 16px 16px;
}

.order-detail-row {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 12px 0;
  border-bottom: 1px solid #e2e8f0;
  font-size: 14px;
}

.order-detail-row:last-child {
  border-bottom: none;
  font-weight: 600;
  color: #1f2937;
}

.order-detail-row b {
  color: #374151;
  font-weight: 600;
}
.wishlist-section {
  width: 100%;
}
.wishlist-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 24px;
  position: relative;
}
.wishlist-header-actions {
  display: flex;
  align-items: center;
  gap: 18px;
  position: absolute;
  right: 32px;
  top: 0;
  height: 100%;
}
.wishlist-share-btn,
.wishlist-more-btn {
  background: #f5f5f5;
  border: none;
  border-radius: 50%;
  width: 48px;
  height: 48px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 26px;
  color: #222;
  margin-right: 18px;
  margin-bottom: 40px;
  cursor: pointer;
  transition: background 0.18s, color 0.18s;
  box-shadow: 0 2px 8px rgba(0,0,0,0.07);
}
.wishlist-share-btn:hover,
.wishlist-more-btn:hover {
  background: #b6b6b6;
}
.wishlist-more-btn {
  margin-right: 0;
}

/* Вертикальні три точки (можна використати FontAwesome fa-ellipsis-v або SVG) */
.wishlist-more-btn .fa-ellipsis-v {
  font-size: 28px;
  transform: rotate(0deg);
}
.wishlist-title {
  font-size: 20px;
  font-weight: 500;
}
.wishlist-count {
  font-size: 20px;
  color: #000000;
  margin-top: 8px;
  font-weight: 500;
}
.wishlist-buy-btn {
  background: #007aff;
  color: #fff;
  border: none;
  border-radius: 30px;
  width: 180px;
  padding: 10px 36px;
  font-size: 17px;
  font-weight: 600;
  cursor: pointer;
  margin-top: 20px;
  transition: background 0.15s;
}
.wishlist-buy-btn:hover {
  background: #005fcc;
}
.wishlist-list {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 16px;
}
.wishlist-card {
  position: relative;
  background: white;
  border: solid #ABAAAA 2px;
  border-radius: 8px;
  cursor: pointer;
  transition: all 0.2s ease;
  padding: 16px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
  display: flex;
  flex-direction: column;
  transition: transform 0.2s, box-shadow 0.2s;
  height: 100%;
}
.wishlist-card-image {
  height: 160px;
  display: flex;
  align-items: center;
  justify-content: center;
  margin-bottom: 16px;
}
.wishlist-card-image img {
  max-width: 100%;
  max-height: 100%;
  object-fit: contain;
}
.wishlist-card-info {
  flex-grow: 1;
  display: flex;
  flex-direction: column;
}
.wishlist-card-name {
  font-size: 14px;
  font-weight: 500;
  line-height: 1.3;
  margin-bottom: 8px;
  color: #333;
  display: -webkit-box;
  line-clamp: 3;
  -webkit-line-clamp: 3;
  -webkit-box-orient: vertical;
  overflow: hidden;
  height: 54px;
}
.wishlist-card-stock {
  font-size: 13px;
  margin-bottom: 2px;
}
.wishlist-card-stock.in-stock {
  color: #00a046;
}
.wishlist-card-stock.out-stock {
  color: #e53935;
}
.wishlist-card-prices {
  display: flex;
  align-items: center;
  margin-bottom: 4px;
}
.wishlist-card-old-price {
  font-size: 12px;
  color: #888;
  text-decoration: line-through;
  margin-right: 8px;
}
.wishlist-card-discount {
  font-size: 12px;
  color: white;
  background: #ff5252;
  padding: 2px 4px;
  border-radius: 4px;
}
.wishlist-card-price {
  font-size: 18px;
  font-weight: 700;
  color: #000;
  margin-bottom: 12px;
}
.wishlist-card-actions {
  display: flex;
  justify-content: space-between;
  margin-top: auto;
}
.wishlist-cart-btn,
.wishlist-remove-btn {
  background: none;
  border: 1px solid #ddd;
  border-radius: 50%;
  width: 36px;
  height: 36px;
  display: flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  transition: all 0.2s;
}
.wishlist-cart-btn:disabled {
  background: #0066cc;
  color: white;
  border: none;
}
.wishlist-cart-btn:hover:not(:disabled) {
  background: #0066cc;
  color: white;
  border: none;
}
.wishlist-remove-btn {
  background: none;
  border: 1px solid #ddd;
  color: #ff5252;
  border-color: #ff5252;
  border-radius: 50%;
  width: 36px;
  height: 36px;
  display: flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  transition: all 0.2s;
}
.wishlist-remove-btn:hover {
  color: #000000;
  border-color: #000000;
}
.reviews-section {
  width: 100%;
}
/* Review styles are now in ReviewGrid component */
.seller-section {
  width: 100%;
}

/* Seller Application Notice for Buyers */
.seller-application-notice {
  background: #f8f9fa;
  border: 2px solid #e3f2fd;
  border-radius: 12px;
  padding: 32px;
  text-align: center;
  margin-bottom: 24px;
}

.application-content {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 20px;
  margin-bottom: 24px;
}

.application-icon {
  font-size: 3rem;
  color: #007bff;
}

.application-text {
  text-align: left;
  max-width: 500px;
}

.application-text-center {
  text-align: center;
  max-width: 500px;
}

.application-text h3 {
  color: #333;
  margin-bottom: 12px;
  font-size: 1.5rem;
}

.application-text p {
  color: #666;
  line-height: 1.6;
  margin: 0;
}

.application-actions {
  margin-bottom: 24px;
}

.btn {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  padding: 12px 24px;
  border: none;
  border-radius: 8px;
  font-size: 1rem;
  font-weight: 600;
  text-decoration: none;
  cursor: pointer;
  transition: all 0.3s ease;
}

.btn-primary {
  background: #007bff;
  color: white;
}

.btn-primary:hover {
  background: #0056b3;
  transform: translateY(-2px);
  box-shadow: 0 4px 12px rgba(0, 123, 255, 0.3);
}

.btn-large {
  padding: 16px 32px;
  font-size: 1.1rem;
}

.btn-secondary {
  background: #6c757d;
  color: white;
}

.btn-secondary:hover {
  background: #545b62;
  transform: translateY(-2px);
  box-shadow: 0 4px 12px rgba(108, 117, 125, 0.3);
}

.btn-outline {
  background: transparent;
  color: #007bff;
  border: 2px solid #007bff;
}

.btn-outline:hover {
  background: #007bff;
  color: white;
}

/* Moderator/Admin Section */
.moderator-admin-section {
  border-top: 2px solid #e9ecef;
  padding-top: 24px;
  margin-top: 24px;
}

.moderator-admin-section h4 {
  color: #333;
  margin-bottom: 16px;
  font-size: 1.2rem;
}

.moderator-admin-actions {
  text-align: center;
}

.return-to-application {
  text-align: center;
  margin-top: 24px;
  padding-top: 20px;
  border-top: 2px solid #e9ecef;
}

/* Seller Products Loading */
.seller-loading {
  text-align: center;
  padding: 40px 20px;
  color: #666;
  font-size: 1.1rem;
}

.seller-loading i {
  margin-right: 8px;
  color: #007bff;
}

/* No Products Message */
.no-products-message {
  text-align: center;
  padding: 60px 20px;
  color: #666;
  grid-column: 1 / -1;
}

.no-products-message i {
  font-size: 4rem;
  color: #ddd;
  margin-bottom: 20px;
}

.no-products-message h3 {
  color: #333;
  margin-bottom: 12px;
  font-size: 1.5rem;
}

.no-products-message p {
  margin: 0;
  font-size: 1.1rem;
}

/* Product Status - Badge style like ProductGrid */
.seller-product-status {
  display: inline-block;
  font-size: 12px;
  font-weight: 600;
  padding: 4px 8px;
  border-radius: 12px;
  text-transform: uppercase;
  letter-spacing: 0.5px;
  margin-top: 8px;
}

/* Стилі для статусів seller requests - окремі класи */
.request-status-pending {
  color: #ff9800;
  border: 1px solid rgba(255, 152, 0, 0.3);
  padding: 4px 12px;
  border-radius: 16px;
  font-size: 12px;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.5px;
  display: inline-block;
}

.status-approved {
  background: rgba(76, 175, 80, 0.1);
  color: #4caf50;
  border: 1px solid rgba(76, 175, 80, 0.3);
  padding: 4px 12px;
  border-radius: 16px;
  font-size: 12px;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.5px;
  display: inline-block;
}

.status-rejected {
  background: rgba(244, 67, 54, 0.1);
  color: #f44336;
  border: 1px solid rgba(244, 67, 54, 0.3);
  padding: 4px 12px;
  border-radius: 16px;
  font-size: 12px;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.5px;
  display: inline-block;
}

.status-draft {
  background: rgba(158, 158, 158, 0.1);
  color: #9e9e9e;
  border: 1px solid rgba(158, 158, 158, 0.3);
  padding: 4px 12px;
  border-radius: 16px;
  font-size: 12px;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.5px;
  display: inline-block;
}

/* Product Form Styles */
.price-input-group {
  display: flex;
  gap: 8px;
}

.price-input-group input {
  flex: 1;
}

.price-input-group select {
  width: 100px;
  padding: 8px;
  border: 1px solid #ddd;
  border-radius: 4px;
  background: white;
}

.form-group select {
  width: 50%;
  padding: 8px 12px;
  border: 1px solid #ddd;
  border-radius: 4px;
  background: white;
  font-size: 1rem;
}

.form-group select:focus {
  outline: none;
  border-color: #007bff;
  box-shadow: 0 0 0 2px rgba(0, 123, 255, 0.25);
}

.save-btn:disabled,
.cancel-btn:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.save-btn i {
  margin-right: 8px;
}

/* Responsive Styles for Seller Products - 4 columns layout */
@media (max-width: 1200px) {
  .seller-products-list {
    grid-template-columns: repeat(3, 1fr);
    gap: 16px;
  }
}

@media (max-width: 768px) {
  .seller-products-list {
    grid-template-columns: repeat(2, 1fr);
    gap: 15px;
  }

  .seller-product-img-wrap {
    height: 120px;
  }

  .seller-product-name {
    font-size: 14px;
    height: 36px;
  }

  .seller-product-price {
    font-size: 16px;
  }
}

@media (max-width: 480px) {
  .seller-products-list {
    grid-template-columns: 1fr;
  }

  .seller-product-card {
    padding: 12px;
  }
}

/* Pagination now handled by ProductGrid component */

/* Existing Requests */
.existing-requests {
  border-top: 2px solid #e9ecef;
  padding-top: 20px;
  text-align: left;
}

.existing-requests h4 {
  color: #333;
  margin-bottom: 16px;
  font-size: 1.2rem;
}

.requests-list {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.request-item {
  background: #fff;
  border: 2px solid #e9ecef;
  border-radius: 12px;
  padding: 20px;
  display: flex;
  justify-content: space-between;
  align-items: center;
  transition: all 0.3s ease;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.05);
}

.request-item:hover {
  border-color: #007bff;
  box-shadow: 0 4px 16px rgba(0, 123, 255, 0.1);
  transform: translateY(-2px);
}

.request-info {
  flex: 1;
}

.request-company {
  font-weight: 600;
  color: #333;
  margin-bottom: 6px;
  font-size: 1.1rem;
}

.request-date {
  color: #666;
  font-size: 0.9rem;
  display: flex;
  align-items: center;
  gap: 6px;
}

.request-date::before {
  content: "📅";
  font-size: 0.8rem;
}

.request-status {
  display: flex;
  align-items: center;
  justify-content: flex-end;
}



/* Access Denied */
.seller-access-denied {
  background: #f8f9fa;
  border: 2px solid #ffebee;
  border-radius: 12px;
  padding: 60px 32px;
  text-align: center;
}

.access-denied-content i {
  font-size: 3rem;
  color: #f44336;
  margin-bottom: 20px;
}

.access-denied-content h3 {
  color: #333;
  margin-bottom: 12px;
  font-size: 1.5rem;
}

.access-denied-content p {
  color: #666;
  margin: 0;
}

/* Responsive styles for seller application */
@media (max-width: 768px) {
  .application-content {
    flex-direction: column;
    text-align: center;
  }

  .application-text {
    text-align: center;
  }

  .request-item {
    flex-direction: column;
    align-items: flex-start;
    gap: 12px;
  }

  .btn-large {
    padding: 14px 24px;
    font-size: 1rem;
  }
}
.seller-subtitle {
  display: flex;
  align-items: center;
  gap: 32px;
  margin-bottom: 18px;
}
.seller-title {
  font-size: 20px;
  font-weight: 600;
}
.seller-count {
  font-size: 20px;
  color: #000000;
  margin-top: 8px;
  font-weight: 500;
  margin-bottom: 20px;
}
/* Seller products now use ProductGrid - keeping only essential overrides */
/* Add Product Card - Enhanced styling */
.seller-add-card {
  align-items: center;
  justify-content: center;
  margin: 0;
  border: 2px dashed #bbb;
  transition: all 0.2s ease;
  background: #fafafa;
}

.seller-add-card:hover {
  border-color: #007bff;
  background: #f0f8ff;
  transform: translateY(-2px);
}

.seller-add-plus {
  font-size: 48px;
  color: #666;
  margin-bottom: 8px;
  transition: color 0.2s;
}

.seller-add-card:hover .seller-add-plus {
  color: #007bff;
}

.seller-add-text {
  font-size: 16px;
  color: #666;
  font-weight: 500;
  transition: color 0.2s;
}

.seller-add-card:hover .seller-add-text {
  color: #007bff;
}
.seller-edit-btn {
  margin: 16px auto 0 auto;
  background: #007aff;
  color: #fff;
  border: none;
  border-radius: 10px;
  padding: 10px 22px;
  font-size: 16px;
  font-weight: 600;
  cursor: pointer;
  display: flex;
  align-items: center;
  gap: 8px;
  transition: background 0.15s;
}
.seller-edit-btn:hover,
.seller-edit-btn:focus {
  background: #005fcc;
  outline: none;
}
/* Seller Product Image - Same as ProductGrid */
.seller-product-img-wrap {
  width: 100%;
  height: 160px;
  display: flex;
  align-items: center;
  justify-content: center;
  margin-bottom: 16px;
  background: #f8f9fa;
  border-radius: 4px;
  overflow: hidden;
}

.seller-product-img {
  max-width: 100%;
  max-height: 100%;
  object-fit: contain;
}
/* Seller Product Info - Same as ProductGrid */
.seller-product-info {
  flex: 1;
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.seller-product-name {
  font-size: 16px;
  font-weight: 500;
  color: #333;
  line-height: 1.4;
  height: 44px;
  overflow: hidden;
  display: -webkit-box;
  -webkit-line-clamp: 2;
  line-clamp: 2;
  -webkit-box-orient: vertical;
  margin-bottom: 8px;
}

.seller-product-price {
  font-size: 18px;
  font-weight: 700;
  color: #333;
  margin-top: auto;
}
.add-product-section {
  margin: 0 auto;
}

.section-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

.back-btn {
  display: flex;
  align-items: center;
  gap: 8px;
  background: #6c757d;
  color: white;
  border: none;
  border-radius: 8px;
  padding: 10px 16px;
  font-size: 14px;
  cursor: pointer;
  transition: background-color 0.2s;
}

.back-btn:hover {
  background: #5a6268;
}

.back-btn i {
  font-size: 12px;
}
.add-product-form .form-group {
  margin-bottom: 18px;
}
.add-product-form label {
  font-size: 15px;
  font-weight: 500;
  margin-bottom: 4px;
  display: block;
}
.add-product-form input[type="text"],
.add-product-form input[type="number"],
.add-product-form select,
.add-product-form textarea {
  width: 100%;
  background: #e8e8e8;
  border: 1px solid transparent;
  border-radius: 10px;
  padding: 12px 16px;
  font-size: 16px;
  color: #222;
  outline: none;
  margin-bottom: 4px;
  transition: all 0.3s ease;
}

.add-product-form input:focus,
.add-product-form select:focus,
.add-product-form textarea:focus {
  background: #fff;
  border-color: #007bff;
  box-shadow: 0 0 0 3px rgba(0, 123, 255, 0.1);
}

/* Стилі для помилок валідації */
.add-product-form input.error,
.add-product-form select.error,
.add-product-form textarea.error {
  border-color: #dc3545;
  background-color: #fff5f5;
  box-shadow: 0 0 0 3px rgba(220, 53, 69, 0.1);
}
.add-product-form textarea {
  resize: vertical;
}
.add-product-photos {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 12px;
  margin-bottom: 6px;
}
.add-product-photo {
  width: 100%;
  aspect-ratio: 1/1;
  background: #bdbdbd;
  border-radius: 8px;
  display: flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}
.add-photo-btn-main {
  width: 100%;
  height: 100%;
  border: none;
  border-radius: 8px;
  font-size: 16px;
  font-weight: 600;
  cursor: pointer;
  background: #ff9800;
  color: #fff;
}
.add-photo-placeholder {
  color: #444;
  font-size: 28px;
  width: 100%;
  height: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
}
.form-helper {
  font-size: 12px;
  color: #888;
  margin-top: 2px;
}

.form-helper.error {
  color: #dc3545;
  font-weight: 500;
}

.form-error-message {
  background: #f8d7da;
  color: #721c24;
  padding: 12px 16px;
  border-radius: 10px;
  border: 1px solid #f5c6cb;
  margin-bottom: 20px;
  display: flex;
  align-items: center;
  gap: 8px;
  font-size: 14px;
}

.form-error-message i {
  color: #dc3545;
  font-size: 16px;
}
.add-product-form .form-actions {
  display: flex;
  gap: 16px;
  justify-content: flex-start;
  margin-top: 18px;
}
.cancel-btn {
  background: #eee;
  color: #222;
  border: none;
  border-radius: 10px;
  padding: 12px 24px;
  font-size: 16px;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.3s ease;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
  min-width: 120px;
}
.cancel-btn:hover:not(:disabled) {
  background: #ddd;
  transform: translateY(-1px);
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
}
.card-hover {
  transition: border-color 0.18s, transform 0.18s;
  cursor: pointer;
}

.card-hover:hover {
  transform: translateY(-4px);
  box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
}
</style>

<!-- Глобальні стилі без scoped для перевизначення фону -->
<style>
body {
  background-color: #fff !important;
}

html {
  background-color: #fff !important;
}

#app {
  background-color: #fff !important;
}

.user-profile * {
  background-color: inherit;
}

/* Responsive design for orders */
@media (max-width: 768px) {
  .order-card-main {
    flex-direction: column;
    align-items: flex-start;
    gap: 16px;
    padding: 20px;
  }

  .order-summary {
    align-items: flex-start;
    width: 100%;
  }

  .order-details {
    padding: 20px;
    gap: 16px;
  }

  .order-detail-row {
    flex-direction: column;
    align-items: flex-start;
    gap: 8px;
    padding: 16px 0;
  }

  .order-expand-btn {
    margin-left: 0;
    margin-top: 12px;
  }

  .empty-section {
    height: 200px;
    padding: 20px;
    font-size: 16px;
  }

  .empty-section::before {
    font-size: 36px;
    margin-bottom: 12px;
  }

  .order-number {
    font-size: 16px;
  }

  .order-date {
    font-size: 13px;
  }

  .order-total {
    font-size: 16px;
    padding: 6px 12px;
  }
}

@media (max-width: 480px) {
  .orders-list {
    gap: 16px;
  }

  .order-card {
    border-radius: 12px;
  }

  .order-card-main {
    padding: 16px;
  }

  .order-details {
    padding: 16px;
  }

  .order-img {
    width: 50px;
    height: 50px;
  }

  /* Статуси на мобільних */
  .status-pending,
  .status-confirmed,
  .status-processing,
  .status-shipped,
  .status-delivered,
  .status-cancelled,
  .status-returned,
  .status-created,
  .status-paid {
    padding: 3px 8px;
    font-size: 10px;
    border-radius: 6px;
    gap: 3px;
  }

  /* Іконки на мобільних */
  .order-status i {
    font-size: 9px;
    margin-right: 3px;
  }
}
</style>