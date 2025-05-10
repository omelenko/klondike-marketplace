# API Routes for Marketplace Business Logic

## Address
- GET /api/addresses - Get all addresses with pagination
- GET /api/addresses/{id} - Get address by ID
- POST /api/addresses - Create new address
- PUT /api/addresses/{id} - Update address
- DELETE /api/addresses/{id} - Delete address

## Category
- GET /api/categories - Get all categories with pagination
- GET /api/categories/{id} - Get category by ID
- POST /api/categories - Create new category
- PUT /api/categories/{id} - Update category
- DELETE /api/categories/{id} - Delete category
- GET /api/categories/{slug} - Get category by slug
- GET /api/categories/{id}/products - Get products by category

## Chat
- GET /api/chats - Get all chats with pagination
- GET /api/chats/{id} - Get chat by ID
- POST /api/chats - Create new chat
- PUT /api/chats/{id} - Update chat
- DELETE /api/chats/{id} - Delete chat
- GET /api/chats/{id}/messages - Get messages for a specific chat
- POST /api/chats/{id}/messages - Add message to chat

## Company
- GET /api/companies - Get all companies with pagination
- GET /api/companies/{id} - Get company by ID
- POST /api/companies - Create new company
- PUT /api/companies/{id} - Update company
- DELETE /api/companies/{id} - Delete company
- GET /api/companies/{id}/products - Get products by company
- GET /api/companies/{id}/schedule - Get company schedule
- GET /api/companies/{id}/ratings - Get company ratings

## CompanySchedule
- GET /api/companyschedules - Get all company schedules with pagination
- GET /api/companyschedules/{id} - Get company schedule by ID
- POST /api/companyschedules - Create new company schedule
- PUT /api/companyschedules/{id} - Update company schedule
- DELETE /api/companyschedules/{id} - Delete company schedule

## CompanyUser
- GET /api/companyusers - Get all company users with pagination
- GET /api/companyusers/{id} - Get company user by ID
- POST /api/companyusers - Create new company user
- PUT /api/companyusers/{id} - Update company user
- DELETE /api/companyusers/{id} - Delete company user
- GET /api/companies/{companyId}/users - Get users for a specific company
- GET /api/users/{userId}/companies - Get companies for a specific user

## Coupon
- GET /api/coupons - Get all coupons with pagination
- GET /api/coupons/{id} - Get coupon by ID
- POST /api/coupons - Create new coupon
- PUT /api/coupons/{id} - Update coupon
- DELETE /api/coupons/{id} - Delete coupon
- GET /api/coupons/validate/{code} - Validate coupon code
- POST /api/coupons/apply - Apply coupon to order

## Favorite
- GET /api/favorites - Get all favorites with pagination
- GET /api/favorites/{id} - Get favorite by ID
- POST /api/favorites - Create new favorite
- DELETE /api/favorites/{id} - Delete favorite
- GET /api/users/{userId}/favorites - Get favorites for a specific user

## Message
- GET /api/messages - Get all messages with pagination
- GET /api/messages/{id} - Get message by ID
- POST /api/messages - Create new message
- PUT /api/messages/{id} - Update message
- DELETE /api/messages/{id} - Delete message
- GET /api/chats/{chatId}/messages - Get messages for a specific chat

## Notification
- GET /api/notifications - Get all notifications with pagination
- GET /api/notifications/{id} - Get notification by ID
- POST /api/notifications - Create new notification
- PUT /api/notifications/{id} - Update notification
- DELETE /api/notifications/{id} - Delete notification
- GET /api/users/{userId}/notifications - Get notifications for a specific user
- PUT /api/notifications/{id}/read - Mark notification as read

## Order
- GET /api/orders - Get all orders with pagination
- GET /api/orders/{id} - Get order by ID
- POST /api/orders - Create new order
- PUT /api/orders/{id} - Update order
- DELETE /api/orders/{id} - Delete order
- GET /api/users/{userId}/orders - Get orders for a specific user
- GET /api/orders/{id}/items - Get order items
- PUT /api/orders/{id}/status - Update order status
- POST /api/orders/{id}/pay - Process payment for order

## OrderCoupon
- GET /api/ordercoupons - Get all order coupons with pagination
- GET /api/ordercoupons/{id} - Get order coupon by ID
- POST /api/ordercoupons - Create new order coupon
- DELETE /api/ordercoupons/{id} - Delete order coupon
- GET /api/orders/{orderId}/coupons - Get coupons for a specific order

## OrderItem
- GET /api/orderitems - Get all order items with pagination
- GET /api/orderitems/{id} - Get order item by ID
- POST /api/orderitems - Create new order item
- PUT /api/orderitems/{id} - Update order item
- DELETE /api/orderitems/{id} - Delete order item
- GET /api/orders/{orderId}/items - Get items for a specific order

## Payment
- GET /api/payments - Get all payments with pagination
- GET /api/payments/{id} - Get payment by ID
- POST /api/payments - Create new payment
- PUT /api/payments/{id} - Update payment
- DELETE /api/payments/{id} - Delete payment
- GET /api/orders/{orderId}/payments - Get payments for a specific order
- POST /api/payments/process - Process a payment

## Product
- GET /api/products - Get all products with pagination
- GET /api/products/{id} - Get product by ID
- POST /api/products - Create new product
- PUT /api/products/{id} - Update product
- DELETE /api/products/{id} - Delete product
- GET /api/products/{slug} - Get product by slug
- GET /api/products/{id}/images - Get product images
- GET /api/products/{id}/reviews - Get product reviews
- GET /api/categories/{categoryId}/products - Get products by category
- GET /api/companies/{companyId}/products - Get products by company
- GET /api/products/featured - Get featured products
- GET /api/products/search - Search products

## ProductImage
- GET /api/productimages - Get all product images with pagination
- GET /api/productimages/{id} - Get product image by ID
- POST /api/productimages - Create new product image
- PUT /api/productimages/{id} - Update product image
- DELETE /api/productimages/{id} - Delete product image
- GET /api/products/{productId}/images - Get images for a specific product

## Rating
- GET /api/ratings - Get all ratings with pagination
- GET /api/ratings/{id} - Get rating by ID
- POST /api/ratings - Create new rating
- PUT /api/ratings/{id} - Update rating
- DELETE /api/ratings/{id} - Delete rating
- GET /api/companies/{companyId}/ratings - Get ratings for a specific company
- GET /api/users/{userId}/ratings - Get ratings by a specific user

## Review
- GET /api/reviews - Get all reviews with pagination
- GET /api/reviews/{id} - Get review by ID
- POST /api/reviews - Create new review
- PUT /api/reviews/{id} - Update review
- DELETE /api/reviews/{id} - Delete review
- GET /api/products/{productId}/reviews - Get reviews for a specific product
- GET /api/users/{userId}/reviews - Get reviews by a specific user

## ShippingMethod
- GET /api/shippingmethods - Get all shipping methods with pagination
- GET /api/shippingmethods/{id} - Get shipping method by ID
- POST /api/shippingmethods - Create new shipping method
- PUT /api/shippingmethods/{id} - Update shipping method
- DELETE /api/shippingmethods/{id} - Delete shipping method

## User
- GET /api/users - Get all users with pagination
- GET /api/users/{id} - Get user by ID
- POST /api/users - Create new user
- PUT /api/users/{id} - Update user
- DELETE /api/users/{id} - Delete user
- GET /api/users/me - Get current user profile
- PUT /api/users/me - Update current user profile
- GET /api/users/{id}/orders - Get user orders
- GET /api/users/{id}/reviews - Get user reviews
- GET /api/users/{id}/favorites - Get user favorites
- GET /api/users/{id}/notifications - Get user notifications
- GET /api/users/{id}/companies - Get companies associated with user

## Wishlist
- GET /api/wishlists - Get all wishlists with pagination
- GET /api/wishlists/{id} - Get wishlist by ID
- POST /api/wishlists - Create new wishlist
- PUT /api/wishlists/{id} - Update wishlist
- DELETE /api/wishlists/{id} - Delete wishlist
- GET /api/users/{userId}/wishlists - Get wishlists for a specific user
- POST /api/wishlists/{id}/products - Add product to wishlist
- DELETE /api/wishlists/{id}/products/{productId} - Remove product from wishlist