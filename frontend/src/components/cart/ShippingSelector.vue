<template>
  <div class="shipping-selector">
    <h3 class="shipping-title">
      <i class="fas fa-truck"></i>
      Спосіб доставки
    </h3>

    <div v-if="loading" class="shipping-loading">
      <i class="fas fa-spinner fa-spin"></i>
      Завантаження способів доставки...
    </div>

    <div v-else-if="error" class="shipping-error">
      <i class="fas fa-exclamation-triangle"></i>
      {{ error }}
    </div>

    <div v-else class="shipping-methods">
      <div 
        v-for="method in shippingMethods" 
        :key="method.id"
        class="shipping-method"
        :class="{ 'selected': selectedMethod?.id === method.id }"
        @click="selectMethod(method)"
      >
        <div class="method-radio">
          <input 
            type="radio" 
            :id="`shipping-${method.id}`"
            :value="method.id"
            v-model="selectedMethodId"
            @change="selectMethod(method)"
          />
          <label :for="`shipping-${method.id}`" class="radio-label"></label>
        </div>

        <div class="method-info">
          <div class="method-header">
            <i :class="getMethodIcon(method.name)"></i>
            <span class="method-name">{{ getMethodName(method.name) }}</span>
            <span class="method-price">
              {{ formatPrice(method.priceAmount) }}
            </span>
          </div>
          <div class="method-details">
            <span class="delivery-time">
              <i class="fas fa-clock"></i>
              {{ formatDeliveryTime(method.estimatedDays) }}
            </span>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import shippingService from '@/services/shipping.service';
import { useToast } from '@/composables/useToast';

export default {
  name: 'ShippingSelector',
  
  props: {
    selectedShippingMethod: {
      type: Object,
      default: null
    }
  },

  emits: ['shipping-method-selected'],

  data() {
    const { showToast } = useToast();
    
    return {
      shippingMethods: [],
      selectedMethod: this.selectedShippingMethod,
      selectedMethodId: this.selectedShippingMethod?.id || null,
      loading: false,
      error: null,
      showToast
    };
  },

  async mounted() {
    await this.fetchShippingMethods();
  },

  watch: {
    selectedShippingMethod(newMethod) {
      this.selectedMethod = newMethod;
      this.selectedMethodId = newMethod?.id || null;
    }
  },

  methods: {
    async fetchShippingMethods() {
      this.loading = true;
      this.error = null;

      try {
        console.log('ShippingSelector - Fetching shipping methods...');
        const response = await shippingService.getShippingMethods();
        console.log('ShippingSelector - Response:', response);

        if (response.success && response.data?.data) {
          this.shippingMethods = response.data.data;
          console.log('ShippingSelector - Shipping methods loaded:', this.shippingMethods);

          // Якщо немає вибраного методу, вибираємо перший за замовчуванням
          if (!this.selectedMethod && this.shippingMethods.length > 0) {
            this.selectMethod(this.shippingMethods[0]);
          }
        } else {
          console.error('ShippingSelector - Invalid response structure:', response);
          this.error = 'Не вдалося завантажити способи доставки';
        }
      } catch (error) {
        console.error('ShippingSelector - Error fetching shipping methods:', error);
        console.error('ShippingSelector - Error details:', error.response?.data);
        this.error = 'Помилка при завантаженні способів доставки';
        this.showToast('Помилка при завантаженні способів доставки', 'error');
      } finally {
        this.loading = false;
      }
    },

    selectMethod(method) {
      this.selectedMethod = method;
      this.selectedMethodId = method.id;
      
      const shippingCost = shippingService.calculateShippingCost(method, 0);
      
      this.$emit('shipping-method-selected', {
        method,
        cost: shippingCost
      });
    },

    getMethodName(nameEnum) {
      return shippingService.getShippingMethodName(nameEnum);
    },

    getMethodIcon(nameEnum) {
      return shippingService.getShippingMethodIcon(nameEnum);
    },

    formatDeliveryTime(estimatedDays) {
      return shippingService.formatDeliveryTime(estimatedDays);
    },

    formatPrice(priceAmount) {
      const price = parseFloat(priceAmount) || 0;
      return price === 0 ? 'Безкоштовно' : `${Math.round(price)} ₴`;
    }
  }
};
</script>

<style scoped>
.shipping-selector {
  margin-bottom: 20px;
}

.shipping-title {
  font-size: 18px;
  font-weight: 600;
  color: #333;
  margin: 0 0 16px 0;
  display: flex;
  align-items: center;
  gap: 8px;
}

.shipping-title i {
  color: #007bff;
}

.shipping-loading,
.shipping-error {
  padding: 16px;
  text-align: center;
  border-radius: 8px;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
}

.shipping-loading {
  background: #f8f9fa;
  color: #6c757d;
}

.shipping-error {
  background: #f8d7da;
  color: #721c24;
  border: 1px solid #f5c6cb;
}

.shipping-methods {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.shipping-method {
  display: flex;
  align-items: center;
  padding: 16px;
  border: 2px solid #e9ecef;
  border-radius: 8px;
  cursor: pointer;
  transition: all 0.3s ease;
  background: white;
}

.shipping-method:hover {
  border-color: #007bff;
  box-shadow: 0 2px 8px rgba(0, 123, 255, 0.1);
}

.shipping-method.selected {
  border-color: #007bff;
  background: #f8f9ff;
  box-shadow: 0 2px 8px rgba(0, 123, 255, 0.15);
}

.method-radio {
  margin-right: 12px;
  position: relative;
}

.method-radio input[type="radio"] {
  opacity: 0;
  position: absolute;
}

.radio-label {
  display: block;
  width: 20px;
  height: 20px;
  border: 2px solid #dee2e6;
  border-radius: 50%;
  background: white;
  cursor: pointer;
  position: relative;
  transition: all 0.3s ease;
}

.method-radio input[type="radio"]:checked + .radio-label {
  border-color: #007bff;
  background: #007bff;
}

.method-radio input[type="radio"]:checked + .radio-label::after {
  content: '';
  position: absolute;
  top: 50%;
  left: 50%;
  transform: translate(-50%, -50%);
  width: 8px;
  height: 8px;
  border-radius: 50%;
  background: white;
}

.method-info {
  flex: 1;
}

.method-header {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-bottom: 4px;
}

.method-header i {
  color: #007bff;
  font-size: 18px;
  width: 20px;
  text-align: center;
}

.method-name {
  font-weight: 600;
  color: #333;
  flex: 1;
}

.method-price {
  font-weight: 600;
  color: #28a745;
  font-size: 16px;
}

.method-details {
  display: flex;
  align-items: center;
  gap: 16px;
  font-size: 14px;
  color: #6c757d;
}

.delivery-time {
  display: flex;
  align-items: center;
  gap: 4px;
}

.delivery-time i {
  font-size: 12px;
}

@media (max-width: 768px) {
  .method-header {
    flex-wrap: wrap;
    gap: 8px;
  }
  
  .method-price {
    order: 3;
    width: 100%;
    text-align: right;
  }
}
</style>
