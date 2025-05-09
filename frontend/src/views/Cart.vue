<template>
  <div class="cart-page">
    <div class="cart-header">
      <router-link to="/" class="back-link">
        <i class="fas fa-arrow-left"></i>
      </router-link>
      <h1 class="cart-title">Кошик <span class="cart-count">2 товари (−10%)</span></h1>
      <button class="clear-cart-btn">
        <i class="fas fa-trash"></i> Видалити все
      </button>
    </div>

    <div class="cart-content">
      <div class="cart-items">
        <div class="cart-item">
          <div class="item-availability">
            <i class="fas fa-check-circle"></i> В наявності
          </div>
          <div class="item-details">
            <div class="item-image">
              <img src="@/assets/images/lamp.jpg" alt="Лампа настільна висока" />
            </div>
            <div class="item-info">
              <h3 class="item-name">Лампа настільна висока "Антрацит" E27, LOGA</h3>
              <p class="item-code">Код товару: 45012001</p>
              <div class="item-actions">
                <button class="add-to-favorites">
                  <i class="far fa-heart"></i> В обрані
                </button>
              </div>
            </div>
            <div class="item-price-controls">
              <div class="price-container">
                <div class="price-current">249 ₴</div>
                <div class="price-original">299 ₴</div>
              </div>
              <div class="quantity-controls">
                <button class="quantity-btn minus">
                  <i class="fas fa-minus"></i>
                </button>
                <input type="number" class="quantity-input" value="1" min="1" />
                <button class="quantity-btn plus">
                  <i class="fas fa-plus"></i>
                </button>
              </div>
            </div>
            <button class="remove-item">
              <i class="fas fa-times"></i>
            </button>
          </div>
        </div>

        <div class="cart-item">
          <div class="item-availability">
            <i class="fas fa-check-circle"></i> В наявності
          </div>
          <div class="item-details">
            <div class="item-image">
              <img src="@/assets/images/mouse.jpg" alt="Ігрова миша бездротова" />
            </div>
            <div class="item-info">
              <h3 class="item-name">Ігрова миша бездротова LOGITECH G Pro X Superlight 2 Lightspeed</h3>
              <p class="item-code">Код товару: 45012002</p>
              <div class="item-actions">
                <button class="add-to-favorites">
                  <i class="far fa-heart"></i> В обрані
                </button>
              </div>
            </div>
            <div class="item-price-controls">
              <div class="price-container">
                <div class="price-current">5 499 ₴</div>
                <div class="price-original">6 299 ₴</div>
              </div>
              <div class="quantity-controls">
                <button class="quantity-btn minus">
                  <i class="fas fa-minus"></i>
                </button>
                <input type="number" class="quantity-input" value="1" min="1" />
                <button class="quantity-btn plus">
                  <i class="fas fa-plus"></i>
                </button>
              </div>
            </div>
            <button class="remove-item">
              <i class="fas fa-times"></i>
            </button>
          </div>
        </div>
      </div>

      <div class="cart-summary">
        <h2 class="summary-title">Разом</h2>
        <div class="summary-row">
          <span>2 товари на суму</span>
          <span class="summary-value">5 747 ₴</span>
        </div>
        <div class="summary-row">
          <span>Знижка</span>
          <span class="summary-value discount">6 584 ₴</span>
        </div>
        <div class="summary-row">
          <span>Вартість доставки</span>
          <span class="summary-value free">Безкоштовно</span>
        </div>
        <div class="summary-divider"></div>
        <div class="summary-row total">
          <span>До оплати</span>
          <span class="summary-value">5 747 ₴</span>
        </div>
        <button class="checkout-btn">Перейти до оформлення</button>
        <div class="promo-code">
          <span>Промокод</span>
          <div class="promo-input-container">
            <input type="text" class="promo-input" placeholder="Введіть промокод" />
            <button class="apply-promo-btn">Додати</button>
          </div>
        </div>
      </div>
    </div>

    <div class="recommended-products">
      <h2 class="section-title">Рекомендовані товари</h2>
      <div class="product-carousel">
        <div class="product-card">
          <div class="product-image">
            <img src="@/assets/images/speaker.jpg" alt="Акустична система JBL" />
            <button class="product-options-btn">
              <i class="fas fa-ellipsis-v"></i>
            </button>
            <button class="add-to-favorites-btn">
              <i class="far fa-heart"></i>
            </button>
          </div>
          <div class="product-info">
            <h3 class="product-name">Акустична система JBL Xtreme 4 Blue (JBLXTREME4BLUEP)</h3>
            <div class="product-availability">
              <i class="fas fa-check-circle"></i> В наявності
            </div>
            <div class="product-price">13 699 ₴</div>
            <div class="product-actions">
              <button class="add-to-cart-btn">
                <i class="fas fa-shopping-cart"></i>
              </button>
            </div>
          </div>
        </div>

        <div class="product-card">
          <div class="product-image">
            <img src="@/assets/images/nightlight.jpg" alt="Світильник нічник" />
            <button class="product-options-btn">
              <i class="fas fa-ellipsis-v"></i>
            </button>
            <button class="add-to-favorites-btn">
              <i class="far fa-heart"></i>
            </button>
            <div class="product-discount">-30%</div>
          </div>
          <div class="product-info">
            <h3 class="product-name">Світильник нічник сенсорний з пультом(00-00125Z)</h3>
            <div class="product-availability">
              <i class="fas fa-check-circle"></i> В наявності
            </div>
            <div class="product-price">
              <span class="current-price">375 ₴</span>
              <span class="original-price">545 ₴</span>
            </div>
            <div class="product-actions">
              <button class="add-to-cart-btn">
                <i class="fas fa-shopping-cart"></i>
              </button>
            </div>
          </div>
        </div>

        <div class="product-card">
          <div class="product-image">
            <img src="@/assets/images/coffee.jpg" alt="Кавомашина DELONGHI" />
            <button class="product-options-btn">
              <i class="fas fa-ellipsis-v"></i>
            </button>
            <button class="add-to-favorites-btn">
              <i class="far fa-heart"></i>
            </button>
            <div class="product-discount">-20%</div>
          </div>
          <div class="product-info">
            <h3 class="product-name">Кавомашина DELONGHI Magnifica Evo Next</h3>
            <div class="product-availability">
              <i class="fas fa-check-circle"></i> В наявності
            </div>
            <div class="product-price">
              <span class="current-price">24 925 ₴</span>
              <span class="original-price">29 999 ₴</span>
            </div>
            <div class="product-actions">
              <button class="add-to-cart-btn">
                <i class="fas fa-shopping-cart"></i>
              </button>
            </div>
          </div>
        </div>

        <div class="product-card">
          <div class="product-image">
            <img src="@/assets/images/keyboard.jpg" alt="Бездротова ігрова механічна клавіатура" />
            <button class="product-options-btn">
              <i class="fas fa-ellipsis-v"></i>
            </button>
            <button class="add-to-favorites-btn">
              <i class="far fa-heart"></i>
            </button>
            <div class="product-discount">-15%</div>
          </div>
          <div class="product-info">
            <h3 class="product-name">Бездротова ігрова механічна клавіатура Aula F75 2.4G Bluetooth 3 RGB Hot swap</h3>
            <div class="product-availability">
              <i class="fas fa-check-circle"></i> В наявності
            </div>
            <div class="product-price">
              <span class="current-price">3 700 ₴</span>
              <span class="original-price">4 350 ₴</span>
            </div>
            <div class="product-actions">
              <button class="add-to-cart-btn">
                <i class="fas fa-shopping-cart"></i>
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: 'Cart',
  data() {
    return {
      cartItems: [
        {
          id: 1,
          name: 'Лампа настільна висока "Антрацит" E27, LOGA',
          code: '45012001',
          price: 249,
          originalPrice: 299,
          quantity: 1,
          available: true,
          image: '@/assets/images/lamp.jpg'
        },
        {
          id: 2,
          name: 'Ігрова миша бездротова LOGITECH G Pro X Superlight 2 Lightspeed',
          code: '45012002',
          price: 5499,
          originalPrice: 6299,
          quantity: 1,
          available: true,
          image: '@/assets/images/mouse.jpg'
        }
      ],
      recommendedProducts: [
        {
          id: 3,
          name: 'Акустична система JBL Xtreme 4 Blue (JBLXTREME4BLUEP)',
          price: 13699,
          available: true,
          image: '@/assets/images/speaker.jpg'
        },
        {
          id: 4,
          name: 'Світильник нічник сенсорний з пультом(00-00125Z)',
          price: 375,
          originalPrice: 545,
          discount: 30,
          available: true,
          image: '@/assets/images/nightlight.jpg'
        },
        {
          id: 5,
          name: 'Кавомашина DELONGHI Magnifica Evo Next',
          price: 24925,
          originalPrice: 29999,
          discount: 20,
          available: true,
          image: '@/assets/images/coffee.jpg'
        },
        {
          id: 6,
          name: 'Бездротова ігрова механічна клавіатура Aula F75 2.4G Bluetooth 3 RGB Hot swap',
          price: 3700,
          originalPrice: 4350,
          discount: 15,
          available: true,
          image: '@/assets/images/keyboard.jpg'
        }
      ]
    };
  },
  computed: {
    totalItems() {
      return this.cartItems.reduce((total, item) => total + item.quantity, 0);
    },
    subtotal() {
      return this.cartItems.reduce((total, item) => total + (item.price * item.quantity), 0);
    },
    originalTotal() {
      return this.cartItems.reduce((total, item) => total + (item.originalPrice * item.quantity), 0);
    },
    discount() {
      return this.originalTotal - this.subtotal;
    }
  },
  methods: {
    increaseQuantity(item) {
      item.quantity++;
    },
    decreaseQuantity(item) {
      if (item.quantity > 1) {
        item.quantity--;
      }
    },
    removeItem(itemId) {
      this.cartItems = this.cartItems.filter(item => item.id !== itemId);
    },
    clearCart() {
      this.cartItems = [];
    },
    addToFavorites(itemId) {
      // Implementation for adding to favorites
      console.log(`Added item ${itemId} to favorites`);
    },
    applyPromoCode(code) {
      // Implementation for applying promo code
      console.log(`Applied promo code: ${code}`);
    },
    proceedToCheckout() {
      // Implementation for checkout process
      console.log('Proceeding to checkout');
    }
  }
};
</script>

<style scoped>
.cart-page {
  max-width: 1200px;
  margin: 0 auto;
  padding: 20px;
  font-family: Arial, sans-serif;
}

.cart-header {
  display: flex;
  align-items: center;
  margin-bottom: 20px;
}

.back-link {
  font-size: 18px;
  color: #333;
  margin-right: 15px;
  text-decoration: none;
}

.cart-title {
  font-size: 24px;
  font-weight: 600;
  margin: 0;
  flex-grow: 1;
}

.cart-count {
  font-size: 16px;
  font-weight: normal;
  color: #666;
}

.clear-cart-btn {
  background: none;
  border: none;
  color: #666;
  cursor: pointer;
  font-size: 14px;
  display: flex;
  align-items: center;
}

.clear-cart-btn i {
  margin-right: 5px;
}

.cart-content {
  display: flex;
  gap: 20px;
}

.cart-items {
  flex: 1;
}

.cart-item {
  background-color: #fff;
  border-radius: 8px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  margin-bottom: 15px;
  padding: 15px;
}

.item-availability {
  color: #4caf50;
  font-size: 14px;
  margin-bottom: 10px;
}

.item-availability i {
  margin-right: 5px;
}

.item-details {
  display: flex;
  position: relative;
}

.item-image {
  width: 100px;
  height: 100px;
  margin-right: 15px;
}

.item-image img {
  width: 100%;
  height: 100%;
  object-fit: cover;
  border-radius: 4px;
}

.item-info {
  flex: 1;
}

.item-name {
  font-size: 16px;
  font-weight: 500;
  margin: 0 0 5px 0;
}

.item-code {
  color: #999;
  font-size: 12px;
  margin: 0 0 10px 0;
}

.item-actions {
  display: flex;
}

.add-to-favorites {
  background: none;
  border: none;
  color: #666;
  cursor: pointer;
  font-size: 14px;
  padding: 0;
  display: flex;
  align-items: center;
}

.add-to-favorites i {
  margin-right: 5px;
}

.item-price-controls {
  display: flex;
  flex-direction: column;
  align-items: flex-end;
  margin-left: 20px;
  min-width: 120px;
}

.price-container {
  text-align: right;
  margin-bottom: 10px;
}

.price-current {
  font-size: 18px;
  font-weight: 600;
  color: #333;
}

.price-original {
  font-size: 14px;
  color: #999;
  text-decoration: line-through;
}

.quantity-controls {
  display: flex;
  align-items: center;
  border: 1px solid #ddd;
  border-radius: 4px;
}

.quantity-btn {
  background: none;
  border: none;
  color: #333;
  cursor: pointer;
  font-size: 12px;
  padding: 5px 10px;
}

.quantity-input {
  width: 40px;
  border: none;
  text-align: center;
  font-size: 14px;
}

.remove-item {
  position: absolute;
  top: 0;
  right: 0;
  background: none;
  border: none;
  color: #999;
  cursor: pointer;
  font-size: 16px;
}

.cart-summary {
  width: 300px;
  background-color: #fff;
  border-radius: 8px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  padding: 20px;
  align-self: flex-start;
}

.summary-title {
  font-size: 18px;
  font-weight: 600;
  margin: 0 0 15px 0;
}

.summary-row {
  display: flex;
  justify-content: space-between;
  margin-bottom: 10px;
  font-size: 14px;
  color: #666;
}

.summary-value {
  font-weight: 500;
  color: #333;
}

.summary-value.discount {
  color: #999;
}

.summary-value.free {
  color: #4caf50;
}

.summary-divider {
  height: 1px;
  background-color: #eee;
  margin: 15px 0;
}

.summary-row.total {
  font-size: 16px;
  font-weight: 600;
  color: #333;
}

.checkout-btn {
  width: 100%;
  background-color: #2196f3;
  color: white;
  border: none;
  border-radius: 4px;
  padding: 12px;
  font-size: 16px;
  font-weight: 500;
  cursor: pointer;
  margin: 15px 0;
}

.promo-code {
  margin-top: 20px;
}

.promo-input-container {
  display: flex;
  margin-top: 5px;
}

.promo-input {
  flex: 1;
  border: 1px solid #ddd;
  border-radius: 4px 0 0 4px;
  padding: 8px 12px;
  font-size: 14px;
}

.apply-promo-btn {
  background-color: #f5f5f5;
  border: 1px solid #ddd;
  border-left: none;
  border-radius: 0 4px 4px 0;
  padding: 8px 12px;
  font-size: 14px;
  cursor: pointer;
}

.recommended-products {
  margin-top: 40px;
}

.section-title {
  font-size: 20px;
  font-weight: 600;
  margin-bottom: 20px;
}

.product-carousel {
  display: flex;
  gap: 20px;
  overflow-x: auto;
  padding-bottom: 20px;
}

.product-card {
  width: 250px;
  background-color: #fff;
  border-radius: 8px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  overflow: hidden;
  flex-shrink: 0;
}

.product-image {
  height: 200px;
  position: relative;
}

.product-image img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.product-options-btn,
.add-to-favorites-btn {
  position: absolute;
  background-color: rgba(255, 255, 255, 0.8);
  border: none;
  border-radius: 50%;
  width: 30px;
  height: 30px;
  display: flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
}

.product-options-btn {
  top: 10px;
  right: 10px;
}

.add-to-favorites-btn {
  top: 10px;
  right: 50px;
}

.product-discount {
  position: absolute;
  bottom: 10px;
  left: 10px;
  background-color: #ff5722;
  color: white;
  padding: 4px 8px;
  border-radius: 4px;
  font-size: 12px;
  font-weight: 600;
}

.product-info {
  padding: 15px;
}

.product-name {
  font-size: 14px;
  font-weight: 500;
  margin: 0 0 10px 0;
  height: 40px;
  overflow: hidden;
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
}

.product-availability {
  color: #4caf50;
  font-size: 12px;
  margin-bottom: 10px;
}

.product-availability i {
  margin-right: 5px;
}

.product-price {
  display: flex;
  align-items: center;
  margin-bottom: 10px;
}

.current-price {
  font-size: 16px;
  font-weight: 600;
  color: #333;
  margin-right: 8px;
}

.original-price {
  font-size: 14px;
  color: #999;
  text-decoration: line-through;
}

.product-actions {
  display: flex;
  justify-content: flex-end;
}

.add-to-cart-btn {
  background-color: #2196f3;
  color: white;
  border: none;
  border-radius: 50%;
  width: 36px;
  height: 36px;
  display: flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
}

@media (max-width: 768px) {
  .cart-content {
    flex-direction: column;
  }
  
  .cart-summary {
    width: 100%;
  }
  
  .item-details {
    flex-wrap: wrap;
  }
  
  .item-price-controls {
    width: 100%;
    flex-direction: row;
    justify-content: space-between;
    align-items: center;
    margin-left: 0;
    margin-top: 15px;
  }
}
</style>
