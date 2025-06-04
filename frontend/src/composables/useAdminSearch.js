import { ref, reactive, computed, watch } from 'vue';

/**
 * Універсальний composable для пошуку та фільтрації в адмінці
 * @param {Object} options - Опції конфігурації
 * @param {Function} options.fetchFunction - Функція для отримання даних з API
 * @param {Object} options.defaultFilters - Дефолтні фільтри
 * @param {number} options.debounceTime - Час затримки для дебаунсу (мс)
 * @param {number} options.defaultPageSize - Розмір сторінки за замовчуванням
 * @param {boolean} options.clientSideSearch - Чи виконувати пошук на клієнті
 */
export function useAdminSearch(options = {}) {
  const {
    fetchFunction,
    defaultFilters = {},
    debounceTime = 300,
    defaultPageSize = 15,
    clientSideSearch = false
  } = options;

  // Стан даних
  const items = ref([]);
  const loading = ref(false);
  const error = ref(null);
  const isFirstLoad = ref(true);

  // Пагінація
  const currentPage = ref(1);
  const totalPages = ref(1);
  const totalItems = ref(0);
  const pageSize = ref(defaultPageSize);

  // Фільтри
  const filters = reactive({
    search: '',
    ...defaultFilters
  });

  // Сортування
  const sortBy = ref('createdAt');
  const sortOrder = ref('desc');

  // Computed properties
  const hasFilters = computed(() => {
    return Object.values(filters).some(value => 
      value !== '' && value !== null && value !== undefined
    );
  });

  const activeFilters = computed(() => {
    return Object.entries(filters)
      .filter(([_, value]) => value !== '' && value !== null && value !== undefined)
      .reduce((acc, [key, value]) => {
        acc[key] = value;
        return acc;
      }, {});
  });

  // Функція для отримання даних
  const fetchData = async (page = 1) => {
    if (isFirstLoad.value || currentPage.value !== page) {
      loading.value = true;
    }

    currentPage.value = page;
    error.value = null;

    try {
      // Підготовка параметрів для API
      const apiParams = {
        page: currentPage.value,
        pageSize: pageSize.value,
        orderBy: sortBy.value,
        descending: sortOrder.value === 'desc'
      };

      // Додаємо фільтри
      if (!clientSideSearch) {
        // Серверний пошук - додаємо всі фільтри до API запиту
        Object.entries(activeFilters.value).forEach(([key, value]) => {
          if (key === 'sortBy') {
            apiParams.orderBy = value;
          } else if (key === 'sortOrder') {
            apiParams.descending = value === 'desc';
          } else {
            apiParams[key] = value;
          }
        });
      } else {
        // Клієнтський пошук - додаємо тільки не-пошукові фільтри
        Object.entries(activeFilters.value).forEach(([key, value]) => {
          if (key !== 'search') {
            if (key === 'sortBy') {
              apiParams.orderBy = value;
            } else if (key === 'sortOrder') {
              apiParams.descending = value === 'desc';
            } else {
              apiParams[key] = value;
            }
          }
        });
      }

      console.log('Fetching data with params:', apiParams);

      const response = await fetchFunction(apiParams);
      
      // Обробка відповіді
      let processedItems = [];
      let paginationData = {};

      if (response) {
        // Варіант 1: ApiResponse format
        if (response.success && response.data) {
          if (response.data.items) {
            processedItems = response.data.items;
            paginationData = response.data;
          } else if (response.data.data) {
            processedItems = response.data.data;
            paginationData = response.data;
          }
        }
        // Варіант 2: Direct response with data property
        else if (response.data) {
          if (Array.isArray(response.data)) {
            processedItems = response.data;
          } else if (response.data.data) {
            processedItems = response.data.data;
            paginationData = response.data;
          } else if (response.data.Data) {
            processedItems = response.data.Data;
            paginationData = response.data;
          }
        }
        // Варіант 3: Direct array
        else if (Array.isArray(response)) {
          processedItems = response;
        }
        // Варіант 4: Users service format
        else if (response.users) {
          processedItems = response.users;
          paginationData = response.pagination || {};
        }
      }

      // Клієнтський пошук
      if (clientSideSearch && filters.search) {
        const searchQuery = filters.search.toLowerCase();
        processedItems = processedItems.filter(item => {
          return searchInItem(item, searchQuery);
        });
      }

      items.value = processedItems;

      // Оновлення пагінації
      if (clientSideSearch && filters.search) {
        totalItems.value = processedItems.length;
        totalPages.value = Math.ceil(totalItems.value / pageSize.value) || 1;
      } else {
        totalItems.value = paginationData.total || paginationData.totalItems || paginationData.Total || processedItems.length;
        totalPages.value = paginationData.totalPages || paginationData.lastPage || paginationData.LastPage || 1;
        currentPage.value = paginationData.page || paginationData.currentPage || paginationData.CurrentPage || 1;
      }

      console.log('Data fetched successfully:', {
        itemsCount: items.value.length,
        totalItems: totalItems.value,
        totalPages: totalPages.value,
        currentPage: currentPage.value
      });

    } catch (err) {
      console.error('Error fetching data:', err);
      error.value = err.message || 'Failed to load data';
      items.value = [];
      totalPages.value = 1;
      totalItems.value = 0;
    } finally {
      loading.value = false;
      if (isFirstLoad.value) {
        isFirstLoad.value = false;
      }
    }
  };

  // Функція пошуку в елементі (для клієнтського пошуку)
  const searchInItem = (item, searchQuery) => {
    const searchableFields = [
      'name', 'username', 'email', 'title', 'description',
      'contactEmail', 'contactPhone', 'slug'
    ];

    return searchableFields.some(field => {
      const value = getNestedValue(item, field);
      return value && value.toString().toLowerCase().includes(searchQuery);
    });
  };

  // Допоміжна функція для отримання вкладених значень
  const getNestedValue = (obj, path) => {
    return path.split('.').reduce((current, key) => {
      return current && current[key] !== undefined ? current[key] : null;
    }, obj);
  };

  // Скидання фільтрів
  const resetFilters = () => {
    Object.keys(filters).forEach(key => {
      if (key === 'search') {
        filters[key] = '';
      } else {
        filters[key] = defaultFilters[key] || '';
      }
    });
    currentPage.value = 1;
    fetchData(1);
  };

  // Зміна сторінки
  const handlePageChange = (page) => {
    fetchData(page);
  };

  // Пошук з дебаунсом
  let searchTimeout = null;
  const debouncedSearch = () => {
    if (searchTimeout) {
      clearTimeout(searchTimeout);
    }
    searchTimeout = setTimeout(() => {
      currentPage.value = 1;
      fetchData(1);
    }, debounceTime);
  };

  // Watchers
  watch(() => filters.search, () => {
    console.log('Search changed:', filters.search);
    debouncedSearch();
  });

  // Watcher для інших фільтрів (без дебаунсу)
  Object.keys(defaultFilters).forEach(filterKey => {
    if (filterKey !== 'search') {
      watch(() => filters[filterKey], (newValue, oldValue) => {
        if (newValue !== oldValue) {
          console.log(`Filter ${filterKey} changed:`, filters[filterKey]);
          currentPage.value = 1;
          fetchData(1);
        }
      });
    }
  });

  return {
    // Стан
    items,
    loading,
    error,
    isFirstLoad,
    
    // Пагінація
    currentPage,
    totalPages,
    totalItems,
    pageSize,
    
    // Фільтри
    filters,
    hasFilters,
    activeFilters,
    
    // Сортування
    sortBy,
    sortOrder,
    
    // Методи
    fetchData,
    resetFilters,
    handlePageChange,
    debouncedSearch
  };
}
