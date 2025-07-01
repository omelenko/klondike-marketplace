import { createApp } from 'vue';
import App from './App.vue';
import router from './router';
import store from './store';
// Global styles
import './assets/css/style.css';

// Admin styles - consolidated
import './assets/css/admin/admin.css';

// Add Font Awesome CSS
const link = document.createElement('link');
link.rel = 'stylesheet';
link.href = 'https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css';
document.head.appendChild(link);

const app = createApp(App);

app.use(router);
app.use(store);

app.mount('#app');

