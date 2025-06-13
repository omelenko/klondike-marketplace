<template>
  <div class="filters-sidebar">
    <!-- Бренд -->
    <div class="filter-group">
      <div class="filter-header" @click="toggleFilter('brand')">
        <h3 class="filter-title">Бренд</h3>
        <svg class="filter-arrow" :class="{ 'rotated': openFilters.brand }" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
          <path d="M6 9l6 6 6-6"></path>
        </svg>
      </div>
      <div class="filter-content" v-show="openFilters.brand">
        <div class="filter-search">
          <input type="text" placeholder="Пошук">
        </div>
        <div class="filter-options">
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Apple</span>
            <span class="option-count">943</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Asus</span>
            <span class="option-count">6232</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">HMD</span>
            <span class="option-count">208</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Infinix</span>
            <span class="option-count">2305</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Poco</span>
            <span class="option-count">107</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">realme</span>
            <span class="option-count">3470</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Samsung</span>
            <span class="option-count">10620</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Xiaomi</span>
            <span class="option-count">8923</span>
          </label>
        </div>
      </div>
    </div>

    <!-- Ціна -->
    <div class="filter-group">
      <div class="filter-header" @click="toggleFilter('price')">
        <h3 class="filter-title">Ціна</h3>
        <svg class="filter-arrow" :class="{ 'rotated': openFilters.price }" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
          <path d="M6 9l6 6 6-6"></path>
        </svg>
      </div>
      <div class="filter-content" v-show="openFilters.price">
        <div class="price-inputs">
          <input type="text" placeholder="1">
          <span>—</span>
          <input type="text" placeholder="564599">
          <button class="ok-btn">OK</button>
        </div>
        <div class="price-slider">
          <input type="range" min="0" max="100" value="0">
          <input type="range" min="0" max="100" value="100">
        </div>
        <div class="price-range">
          <span>0 — 6 тис ₴</span>
        </div>
      </div>
    </div>

    <!-- Новий - б/в -->
    <div class="filter-group">
      <div class="filter-header" @click="toggleFilter('condition')">
        <h3 class="filter-title">Новий - б/в</h3>
        <svg class="filter-arrow" :class="{ 'rotated': openFilters.condition }" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
          <path d="M6 9l6 6 6-6"></path>
        </svg>
      </div>
      <div class="filter-content" v-show="openFilters.condition">
        <div class="filter-options">
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Новий</span>
            <span class="option-count">73457</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Відновлений</span>
            <span class="option-count">4003</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Б/в</span>
            <span class="option-count">16826</span>
          </label>
        </div>
      </div>
    </div>

    <!-- Операційна система -->
    <div class="filter-group">
      <div class="filter-header" @click="toggleFilter('os')">
        <h3 class="filter-title">Операційна система</h3>
        <svg class="filter-arrow" :class="{ 'rotated': openFilters.os }" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
          <path d="M6 9l6 6 6-6"></path>
        </svg>
      </div>
      <div class="filter-content" v-show="openFilters.os">
        <div class="filter-options">
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Android</span>
            <span class="option-count">5793</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">iOS</span>
            <span class="option-count">962</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Інша</span>
            <span class="option-count">228</span>
          </label>
        </div>
      </div>
    </div>

    <!-- Вбудована пам'ять -->
    <div class="filter-group">
      <div class="filter-header" @click="toggleFilter('memory')">
        <h3 class="filter-title">Вбудована пам'ять</h3>
        <svg class="filter-arrow" :class="{ 'rotated': openFilters.memory }" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
          <path d="M6 9l6 6 6-6"></path>
        </svg>
      </div>
      <div class="filter-content" v-show="openFilters.memory">
        <div class="filter-options">
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">16 ГБ і менше</span>
            <span class="option-count">86</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">32 ГБ</span>
            <span class="option-count">95</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">64 ГБ</span>
            <span class="option-count">1236</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">128 ГБ</span>
            <span class="option-count">2386</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">256 ГБ</span>
            <span class="option-count">1491</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">512 ГБ</span>
            <span class="option-count">534</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">1 ТБ</span>
            <span class="option-count">86</span>
          </label>
        </div>
      </div>
    </div>

    <!-- Матеріал корпусу -->
    <div class="filter-group">
      <div class="filter-header" @click="toggleFilter('material')">
        <h3 class="filter-title">Матеріал корпусу</h3>
        <svg class="filter-arrow" :class="{ 'rotated': openFilters.material }" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
          <path d="M6 9l6 6 6-6"></path>
        </svg>
      </div>
      <div class="filter-content" v-show="openFilters.material">
        <div class="filter-options">
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Метал</span>
            <span class="option-count">557</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Скло</span>
            <span class="option-count">1236</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Інший</span>
            <span class="option-count">125</span>
          </label>
        </div>
      </div>
    </div>

    <!-- Колір -->
    <div class="filter-group">
      <div class="filter-header" @click="toggleFilter('color')">
        <h3 class="filter-title">Колір</h3>
        <svg class="filter-arrow" :class="{ 'rotated': openFilters.color }" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
          <path d="M6 9l6 6 6-6"></path>
        </svg>
      </div>
      <div class="filter-content" v-show="openFilters.color">
        <div class="filter-options">
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Чорний</span>
            <span class="option-count">28082</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Золотий</span>
            <span class="option-count">2569</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Білий</span>
            <span class="option-count">11351</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Зелений</span>
            <span class="option-count">5551</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Синій</span>
            <span class="option-count">11341</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Сріблястий</span>
            <span class="option-count">2229</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Сірий</span>
            <span class="option-count">8341</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Інші</span>
            <span class="option-count">6229</span>
          </label>
        </div>
      </div>
    </div>

    <!-- Країна-виробник товару -->
    <div class="filter-group">
      <div class="filter-header" @click="toggleFilter('country')">
        <h3 class="filter-title">Країна-виробник товару</h3>
        <svg class="filter-arrow" :class="{ 'rotated': openFilters.country }" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
          <path d="M6 9l6 6 6-6"></path>
        </svg>
      </div>
      <div class="filter-content" v-show="openFilters.country">
        <div class="filter-options">
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Індія</span>
            <span class="option-count">1123</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">В'єтнам</span>
            <span class="option-count">578</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Китай</span>
            <span class="option-count">4731</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Німеччина</span>
            <span class="option-count">82</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Фінляндія</span>
            <span class="option-count">23</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">США</span>
            <span class="option-count">1123</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Тайвань</span>
            <span class="option-count">324</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Інші</span>
            <span class="option-count">362</span>
          </label>
        </div>
      </div>
    </div>

    <!-- Доставка -->
    <div class="filter-group">
      <div class="filter-header" @click="toggleFilter('delivery')">
        <h3 class="filter-title">Доставка</h3>
        <svg class="filter-arrow" :class="{ 'rotated': openFilters.delivery }" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
          <path d="M6 9l6 6 6-6"></path>
        </svg>
      </div>
      <div class="filter-content" v-show="openFilters.delivery">
        <div class="filter-options">
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Безкоштовна</span>
            <span class="option-count">1123</span>
          </label>
          <label class="filter-option">
            <input type="checkbox"> 
            <span class="option-name">Зі знижкою</span>
            <span class="option-count">578</span>
          </label>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: 'FiltersSidebar',
  props: {
    categorySlug: {
      type: Array,
      default: () => [],
    }
  },
  data() 
  {
    return {
      filterElements: [],
      error: null,
    };
  },
  methods: {
    toggleFilter(filter) {
      this.openFilters[filter] = !this.openFilters[filter];
    },
    setupFilter() {
        this.listToScan.forEach(element => {
          var attributes = ref([]); 
          attributes = element.attributes;
          attributes.forEach(attribute => {
            if(this.filterElements.find(attribute[0]) == undefined)
            {
              this.filterElements.push(attribute[0])
              
            }
          })
        })
    }
  }
}
</script>

<style scoped>
.filters-sidebar {
  width: 250px;
  flex-shrink: 0;
  font-family: Arial, sans-serif;
}

.filter-group {
  margin-bottom: 10px;
  border-bottom: 1px solid #eee;
  padding-bottom: 10px;
}

.filter-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  cursor: pointer;
  padding: 5px 0;
}

.filter-title {
  font-size: 14px;
  font-weight: bold;
  margin: 0;
}

.filter-arrow {
  width: 16px;
  height: 16px;
  transition: transform 0.3s;
}

.filter-arrow.rotated {
  transform: rotate(180deg);
}

.filter-content {
  padding-top: 10px;
}

.filter-search {
  margin-bottom: 10px;
}

.filter-search input {
  width: 100%;
  padding: 8px;
  border: 1px solid #ddd;
  border-radius: 4px;
  font-size: 13px;
}

.filter-options {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.filter-option {
  display: flex;
  align-items: center;
  font-size: 13px;
  cursor: pointer;
}

.filter-option input[type="checkbox"] {
  margin-right: 8px;
}

.option-name {
  flex-grow: 1;
}

.option-count {
  color: #999;
  font-size: 12px;
}

.price-inputs {
  display: flex;
  align-items: center;
  gap: 8px;
  margin-bottom: 10px;
}

.price-inputs input {
  width: 70px;
  padding: 6px;
  border: 1px solid #ddd;
  border-radius: 4px;
  font-size: 13px;
}

.ok-btn {
  padding: 6px 10px;
  background: #f5f5f5;
  border: 1px solid #ddd;
  border-radius: 4px;
  cursor: pointer;
  font-size: 13px;
}

.price-slider {
  position: relative;
  height: 20px;
  margin-bottom: 10px;
}

.price-slider input[type="range"] {
  position: absolute;
  width: 100%;
  height: 5px;
  background: #ddd;
  border-radius: 5px;
  outline: none;
  pointer-events: none;
}

.price-slider input[type="range"]::-webkit-slider-thumb {
  pointer-events: auto;
  -webkit-appearance: none;
  width: 15px;
  height: 15px;
  border-radius: 50%;
  background: #fff;
  border: 1px solid #ddd;
  cursor: pointer;
}

.price-range {
  font-size: 13px;
  color: #666;
}
</style>