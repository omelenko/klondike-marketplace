# 📋 ПОВНИЙ ОГЛЯД ПРОЕКТУ KLONDIKE MARKETPLACE

## 🎯 ЗАГАЛЬНА ІНФОРМАЦІЯ

**Назва проекту**: Klondike Marketplace  
**Тип**: Повнофункціональна платформа електронної комерції  
**Архітектура**: Clean Architecture + CQRS + DDD  
**Версія .NET**: 9.0  
**База даних**: PostgreSQL  

## 🛠️ ТЕХНОЛОГІЇ

### Backend
- **ASP.NET Core 9.0** - веб-фреймворк
- **Entity Framework Core 9.0** - ORM
- **PostgreSQL** - реляційна база даних
- **MediatR** - CQRS патерн
- **AutoMapper** - маппінг об'єктів
- **FluentValidation** - валідація
- **JWT Bearer** - автентифікація
- **Swagger** - документація API
- **Bogus** - генерація тестових даних

### Frontend
- **Vue.js 3.5.13** - прогресивний JavaScript фреймворк
- **Vite 6.3.3** - збірник та dev-сервер
- **Vue Router 4** - маршрутизація
- **Vuex 4** - управління станом
- **Axios** - HTTP клієнт
- **Chart.js** - графіки та діаграми
- **VeeValidate + Yup** - валідація форм

### Інтеграції
- **Google OAuth** - автентифікація через Google
- **LiqPay** - платіжна система
- **Нова Пошта API** - служба доставки
- **MailKit** - відправка email

## 🏗️ АРХІТЕКТУРА

### Clean Architecture (4 шари)

```
┌─────────────────────────────────────┐
│         Presentation Layer          │ ← Controllers, API, Middleware
├─────────────────────────────────────┤
│         Application Layer           │ ← CQRS, Services, DTOs
├─────────────────────────────────────┤
│           Domain Layer              │ ← Entities, Value Objects, Rules
├─────────────────────────────────────┤
│        Infrastructure Layer         │ ← Database, External Services
└─────────────────────────────────────┘
```

#### 1. **Presentation Layer** (Marketplace.Presentation)
- 45+ контролерів
- 120+ API ендпоінтів
- JWT автентифікація
- Swagger документація
- Middleware для обробки помилок

#### 2. **Application Layer** (Marketplace.Application)
- CQRS Commands (80+) та Queries (60+)
- MediatR для медіації
- AutoMapper для маппінгу
- FluentValidation для валідації
- Application Services

#### 3. **Domain Layer** (Marketplace.Domain)
- 25+ доменних сутностей
- 10+ Value Objects
- Доменні правила та винятки
- Інтерфейси репозиторіїв

#### 4. **Infrastructure Layer** (Marketplace.Infrastructure)
- Entity Framework Core
- 25+ репозиторіїв
- Database Seeder
- Зовнішні сервіси

## 📊 СХЕМА БАЗИ ДАНИХ

### Основні таблиці (25+)

| Таблиця | Призначення | Зв'язки |
|---------|-------------|---------|
| **Users** | Користувачі системи | 1:N → Orders, Reviews, Chats |
| **Companies** | Компанії продавців | 1:N → Products, 1:1 → CompanyFinance |
| **Products** | Товари в каталозі | N:1 → Categories, 1:N → ProductImages |
| **Categories** | Категорії товарів | Self-referencing (Parent/Children) |
| **Orders** | Замовлення | N:1 → Users, 1:N → OrderItems |
| **OrderItems** | Елементи замовлень | N:1 → Orders, N:1 → Products |
| **Payments** | Платежі | 1:1 → Orders |
| **Carts** | Корзини покупок | 1:1 → Users, 1:N → CartItems |
| **Reviews** | Відгуки про товари | N:1 → Users, N:1 → Products |
| **Wishlists** | Списки бажань | 1:1 → Users, 1:N → WishlistItems |
| **Chats** | Чати між користувачами | N:1 → Users (Buyer/Seller) |
| **Messages** | Повідомлення в чатах | N:1 → Chats, N:1 → Users |

### Ключові зв'язки

```mermaid
erDiagram
    Users ||--o{ Orders : "має"
    Users ||--o{ Reviews : "пише"
    Users ||--|| Carts : "має"
    Users ||--|| Wishlists : "має"
    
    Companies ||--o{ Products : "продає"
    Companies ||--|| CompanyFinance : "має"
    
    Categories ||--o{ Products : "містить"
    Categories ||--o{ Categories : "підкатегорії"
    
    Orders ||--o{ OrderItems : "містить"
    Orders ||--|| Payments : "має"
    
    Products ||--o{ ProductImages : "має"
    Products ||--o{ Reviews : "отримує"
    Products ||--o{ CartItems : "в корзині"
    Products ||--o{ WishlistItems : "в бажаннях"
```

## 🎭 ПАТЕРНИ ПРОЕКТУВАННЯ

### 1. **CQRS (Command Query Responsibility Segregation)**
```csharp
// Commands - для зміни стану
public class CreateProductCommand : IRequest<Guid>
public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Guid>

// Queries - для читання даних  
public class GetProductQuery : IRequest<ProductResponse>
public class GetProductQueryHandler : IRequestHandler<GetProductQuery, ProductResponse>
```

### 2. **Repository Pattern**
```csharp
public interface IProductRepository : IRepository<Product>
{
    Task<Product?> GetBySlugAsync(string slug);
    Task<IEnumerable<Product>> GetByCategoryAsync(Guid categoryId);
}
```

### 3. **Domain-Driven Design (DDD)**
- **Entities**: User, Product, Order, Company
- **Value Objects**: Email, Phone, Money, Slug, Meta
- **Aggregates**: Order + OrderItems
- **Domain Services**: для складної бізнес-логіки

### 4. **Dependency Injection**
```csharp
builder.Services.AddApplication();
builder.Services.AddInfrastructure(connectionString);
```

### 5. **Specification Pattern**
```csharp
public class ProductSpecification : Specification<Product>
{
    public ProductSpecification(string? category, decimal? minPrice, decimal? maxPrice)
    {
        // Логіка фільтрації
    }
}
```

## 🏛️ ДОМЕННІ МОДЕЛІ

### Основні сутності

#### **User** (Користувач)
```csharp
public class User : IEntity
{
    public Guid Id { get; set; }
    public string Username { get; set; }
    public Email Email { get; set; }
    public Password Password { get; set; }
    public Role Role { get; set; } // Buyer, Seller, Admin, Moderator
    public Phone? Phone { get; set; }
    public Gender? Gender { get; set; }
    public Language? Language { get; set; }
    public Dictionary<Guid, int> CategoryVisits { get; set; } // Для рекомендацій
}
```

#### **Product** (Товар)
```csharp
public class Product : IEntity
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string Name { get; set; }
    public Slug Slug { get; set; }
    public string Description { get; set; }
    public Money Price { get; set; }
    public uint Stock { get; set; }
    public uint Sales { get; set; }
    public ProductStatus Status { get; set; }
    public Guid CategoryId { get; set; }
    public Dictionary<string, string>? Attributes { get; set; }
    public Meta Meta { get; set; }
    public ICollection<ProductImage> Images { get; set; }
}
```

#### **Order** (Замовлення)
```csharp
public class Order : IEntity
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public OrderStatus Status { get; set; }
    public Money TotalAmount { get; set; }
    public Guid ShippingAddressId { get; set; }
    public Guid ShippingMethodId { get; set; }
    public string? Notes { get; set; }
    public ICollection<OrderItem> Items { get; set; }
    public Payment Payment { get; set; }
}
```

### Value Objects

#### **Money** (Грошова сума)
```csharp
public class Money
{
    public decimal Amount { get; }
    public Currency Currency { get; } // UAH, USD, EUR
    
    public Money(decimal amount, Currency currency)
    {
        if (amount < 0) throw new ArgumentException("Сума не може бути від'ємною");
        Amount = amount;
        Currency = currency;
    }
}
```

#### **Email** (Електронна пошта)
```csharp
public record Email
{
    public string Value { get; init; }
    
    public Email(string value)
    {
        if (!IsValidEmail(value)) 
            throw new DomainException("Неправильний формат email");
        Value = value.ToLowerInvariant();
    }
}
```

### Енуми

```csharp
public enum Role { Buyer, Seller, SellerOwner, Moderator, Admin }
public enum OrderStatus { Processing, Pending, Shipped, Delivered, Cancelled }
public enum PaymentStatus { Pending, Completed, Refunded, Failed }
public enum PaymentMethod { Card, PayPal, BankTransfer }
public enum ProductStatus { Pending, Approved, Rejected, Draft }
public enum Currency { UAH, USD, EUR }
public enum Gender { None, Male, Female }
public enum Language { None, Ukrainian, English, Russian }
```

## 🔗 ЗВ'ЯЗКИ МІЖ МОДЕЛЯМИ

### 1. **One-to-One (1:1)**
- User ↔ Cart
- User ↔ Wishlist  
- Order ↔ Payment
- Company ↔ CompanyFinance

### 2. **One-to-Many (1:N)**
- User → Orders
- User → Reviews
- Company → Products
- Category → Products
- Order → OrderItems
- Product → ProductImages

### 3. **Many-to-Many (N:N)**
- Products ↔ Categories (через ProductCategory)
- Users ↔ Products (через Favorites)
- Orders ↔ Coupons (через OrderCoupons)

### 4. **Self-Referencing**
- Category → Category (Parent/Children)

## 📈 СТАТИСТИКА ПРОЕКТУ

| Метрика | Backend | Frontend | Загалом |
|---------|---------|----------|---------|
| **Файли коду** | 200+ | 150+ | 350+ |
| **Рядки коду** | 15,000+ | 12,000+ | 27,000+ |
| **Контролери** | 45+ | - | 45+ |
| **API ендпоінти** | 120+ | - | 120+ |
| **Компоненти Vue** | - | 80+ | 80+ |
| **Сторінки** | - | 25+ | 25+ |
| **Сервіси** | 25+ | 15+ | 40+ |
| **Моделі/Entities** | 25+ | - | 25+ |
| **DTO об'єкти** | 60+ | - | 60+ |

## 🎯 ФУНКЦІОНАЛЬНІСТЬ

### Для покупців
- Перегляд каталогу з фільтрами
- Детальні сторінки товарів
- Корзина та списки бажань
- Оформлення замовлень
- Система відгуків та рейтингів
- Особистий кабінет

### Для продавців
- Управління товарами
- Обробка замовлень
- Аналітика продажів
- Чати з покупцями
- Фінансова звітність

### Для адміністраторів
- Управління користувачами
- Модерація контенту
- Аналітика платформи
- Налаштування системи
- Фінансові звіти

## 🚀 ОСОБЛИВОСТІ

- **Система рекомендацій** на основі поведінки користувачів
- **Багаторівнева система ролей** з гнучкими правами доступу
- **Інтеграція з платіжними системами** (LiqPay)
- **Інтеграція з службами доставки** (Нова Пошта)
- **Автоматичне SEO** з мета-тегами та structured data
- **Адаптивний дизайн** для всіх пристроїв
- **Система логування** та моніторингу
- **Автоматичне тестування** з Bogus
