<template>
  <div class="home">
    <div class="jumbotron py-5 mb-4">
      <div class="container">
        <h1 class="display-4">Welcome to Marketplace</h1>
        <p class="lead">Your one-stop shop for all your needs.</p>
        <hr class="my-4">
        <p>Browse our products or sign up to start selling your own items.</p>
        <router-link to="/register" class="btn btn-primary btn-lg">Get Started</router-link>
      </div>
    </div>
    
    <div class="container">
      <div class="row">
        <div class="col-md-4 mb-4">
          <div class="card">
            <div class="card-body">
              <h5 class="card-title">Shop Products</h5>
              <p class="card-text">Browse our wide selection of products from trusted sellers.</p>
              <a href="#" class="btn btn-outline-primary">Shop Now</a>
            </div>
          </div>
        </div>
        <div class="col-md-4 mb-4">
          <div class="card">
            <div class="card-body">
              <h5 class="card-title">Sell Your Items</h5>
              <p class="card-text">Register and start selling your products to millions of customers.</p>
              <router-link to="/register" class="btn btn-outline-primary">Start Selling</router-link>
            </div>
          </div>
        </div>
        <div class="col-md-4 mb-4">
          <div class="card">
            <div class="card-body">
              <h5 class="card-title">24/7 Support</h5>
              <p class="card-text">Our customer support team is always ready to help you.</p>
              <a href="#" class="btn btn-outline-primary">Contact Us</a>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: 'Home'
}
</script>

<style scoped>
.jumbotron {
  background-color: #f8f9fa;
  border-radius: 0.3rem;
}
</style>
