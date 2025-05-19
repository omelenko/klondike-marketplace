import { createApp } from 'vue';
import App from './App.vue';
import router from './router';
import store from './store';
import './assets/css/style.css';
import './assets/css/admin-utilities.css';
import './assets/css/admin.css';
import './assets/css/admin-components.css';
import './assets/css/toast.css';
import './assets/css/admin-form-fixes.css';
import './assets/css/toast-fixes.css';
import './assets/css/toast-notification-fixes.css';

// Add Font Awesome CSS
const link = document.createElement('link');
link.rel = 'stylesheet';
link.href = 'https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css';
document.head.appendChild(link);

const app = createApp(App);

app.use(router);
app.use(store);

app.mount('#app');

