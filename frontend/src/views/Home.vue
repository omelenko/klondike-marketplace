<template>
  <div class="home">
    <div class="jumbotron py-5 mb-4">
      <div class="container">
        <h1 class="display-4">Ласкаво просимо до Klondike</h1>
        <p class="lead">Ваш універсальний магазин для всіх потреб.</p>
        <hr class="my-4">
        <p>Перегляньте наші товари або зареєструйтеся, щоб почати продавати власні товари.</p>
        <router-link to="/register" class="btn btn-primary btn-lg">Розпочати</router-link>
      </div>
    </div>

    <div class="container">
      <div class="row">
        <div class="col-md-4 mb-4">
          <div class="card">
            <div class="card-body">
              <h5 class="card-title">Купуйте товари</h5>
              <p class="card-text">Перегляньте наш широкий вибір товарів від перевірених продавців.</p>
              <a href="#" class="btn btn-outline-primary">Купити зараз</a>
            </div>
          </div>
        </div>
        <div class="col-md-4 mb-4">
          <div class="card">
            <div class="card-body">
              <h5 class="card-title">Продавайте свої товари</h5>
              <p class="card-text">Зареєструйтеся та почніть продавати свої товари мільйонам клієнтів.</p>
              <router-link to="/register" class="btn btn-outline-primary">Почати продавати</router-link>
            </div>
          </div>
        </div>
        <div class="col-md-4 mb-4">
          <div class="card">
            <div class="card-body">
              <h5 class="card-title">Підтримка 24/7</h5>
              <p class="card-text">Наша команда підтримки клієнтів завжди готова вам допомогти.</p>
              <a href="#" class="btn btn-outline-primary">Зв'язатися з нами</a>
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
