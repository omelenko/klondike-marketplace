# Рандомні товари - Інструкція по використанню

## Огляд
Система підтримує отримання рандомних товарів з певної категорії через ProductGrid компонент та спеціальний RandomProducts компонент.

## Backend API

### Endpoints
1. **По slug категорії**: `GET /api/categories/{slug}/products/random`
2. **По ID категорії**: `GET /api/products/random/category/{categoryId}`

### Параметри
- `count` - кількість товарів (опціонально)
- `status` - статус товарів (опціонально, за замовчуванням 1)

### Приклади запитів
```
GET /api/categories/category-af40cfeb/products/random?count=6&status=1
GET /api/products/random/category/12345678-1234-1234-1234-123456789012?count=4
```

## Frontend використання

### 1. ProductGrid з рандомним режимом

```vue
<ProductGrid
  :fetch-params="{ 
    categorySlug: 'category-af40cfeb', 
    status: 1, 
    count: 6, 
    random: true 
  }"
  :grid-columns="3"
  empty-message="Рандомні товари недоступні"
/>
```

### 2. RandomProducts компонент

```vue
<RandomProducts
  title="Випадкові товари з побутової техніки"
  category-slug="category-af40cfeb"
  :count="6"
  :grid-columns="3"
/>
```

### 3. Параметри fetchParams для рандомних товарів

```javascript
{
  categorySlug: 'category-slug',  // обов'язково
  random: true,                   // обов'язково для рандомного режиму
  count: 6,                       // кількість товарів
  status: 1                       // статус товарів
}
```

## Особливості

### Кнопка оновлення
ProductGrid автоматично показує кнопку "🎲 Оновити випадкові товари" в рандомному режимі.

### Відсутність пагінації
Рандомні товари повертаються без пагінації - просто масив товарів.

### Рекурсивний пошук
API шукає товари не тільки в зазначеній категорії, але й у всіх її підкатегоріях.

## Приклади використання

### HomePage
```vue
<RandomProducts
  title="Випадкові товари з побутової техніки"
  category-slug="category-af40cfeb"
  :count="6"
  :grid-columns="3"
/>
```

### ProductPage
```vue
<ProductGrid
  :fetch-params="{ 
    categorySlug: product.category.slug, 
    status: 1, 
    count: 4, 
    random: true 
  }"
  :grid-columns="4"
  empty-message="Рандомні товари недоступні"
/>
```

### CatalogPage з перемиканням режимів
```vue
<button @click="toggleRandomMode" class="random-mode-btn" :class="{ active: randomMode }">
  🎲 {{ randomMode ? 'Звичайний режим' : 'Випадкові товари' }}
</button>

<ProductGrid
  v-if="randomMode"
  :fetch-params="{ categorySlug: categorySlug, status: 1, count: 12, random: true }"
  :grid-columns="4"
  empty-message="Рандомні товари недоступні"
/>
```
