<template>
  <div class="admin-settings">
    <h1 class="title">Settings</h1>
    
    <div class="tabs">
      <ul>
        <li :class="{ 'is-active': activeTab === 'general' }">
          <a @click="activeTab = 'general'">General</a>
        </li>
        <li :class="{ 'is-active': activeTab === 'payment' }">
          <a @click="activeTab = 'payment'">Payment</a>
        </li>
        <li :class="{ 'is-active': activeTab === 'shipping' }">
          <a @click="activeTab = 'shipping'">Shipping</a>
        </li>
        <li :class="{ 'is-active': activeTab === 'email' }">
          <a @click="activeTab = 'email'">Email</a>
        </li>
        <li :class="{ 'is-active': activeTab === 'api' }">
          <a @click="activeTab = 'api'">API</a>
        </li>
      </ul>
    </div>
    
    <!-- General Settings -->
    <div v-if="activeTab === 'general'" class="settings-content">
      <div class="box">
        <h2 class="subtitle">General Settings</h2>
        
        <div class="field">
          <label class="label">Site Name</label>
          <div class="control">
            <input class="input" type="text" v-model="settings.general.siteName">
          </div>
        </div>
        
        <div class="field">
          <label class="label">Site Description</label>
          <div class="control">
            <textarea class="textarea" v-model="settings.general.siteDescription"></textarea>
          </div>
        </div>
        
        <div class="field">
          <label class="label">Currency</label>
          <div class="control">
            <div class="select is-fullwidth">
              <select v-model="settings.general.currency">
                <option value="USD">US Dollar (USD)</option>
                <option value="EUR">Euro (EUR)</option>
                <option value="GBP">British Pound (GBP)</option>
                <option value="JPY">Japanese Yen (JPY)</option>
                <option value="CAD">Canadian Dollar (CAD)</option>
              </select>
            </div>
          </div>
        </div>
        
        <div class="field">
          <label class="label">Default Language</label>
          <div class="control">
            <div class="select is-fullwidth">
              <select v-model="settings.general.language">
                <option value="en">English</option>
                <option value="es">Spanish</option>
                <option value="fr">French</option>
                <option value="de">German</option>
                <option value="ja">Japanese</option>
              </select>
            </div>
          </div>
        </div>
        
        <div class="field">
          <div class="control">
            <label class="checkbox">
              <input type="checkbox" v-model="settings.general.maintenanceMode">
              Enable Maintenance Mode
            </label>
          </div>
        </div>
      </div>
    </div>
    
    <!-- Payment Settings -->
    <div v-if="activeTab === 'payment'" class="settings-content">
      <div class="box">
        <h2 class="subtitle">Payment Settings</h2>
        
        <div class="field">
          <label class="label">Payment Methods</label>
          <div class="control">
            <label class="checkbox">
              <input type="checkbox" v-model="settings.payment.methods.creditCard">
              Credit Card
            </label>
          </div>
          <div class="control">
            <label class="checkbox">
              <input type="checkbox" v-model="settings.payment.methods.paypal">
              PayPal
            </label>
          </div>
          <div class="control">
            <label class="checkbox">
              <input type="checkbox" v-model="settings.payment.methods.bankTransfer">
              Bank Transfer
            </label>
          </div>
        </div>
        
        <div class="field">
          <label class="label">Stripe API Key</label>
          <div class="control">
            <input class="input" type="text" v-model="settings.payment.stripeApiKey">
          </div>
        </div>
        
        <div class="field">
          <label class="label">PayPal Client ID</label>
          <div class="control">
            <input class="input" type="text" v-model="settings.payment.paypalClientId">
          </div>
        </div>
        
        <div class="field">
          <label class="label">Commission Rate (%)</label>
          <div class="control">
            <input class="input" type="number" v-model="settings.payment.commissionRate">
          </div>
        </div>
      </div>
    </div>
    
    <!-- Shipping Settings -->
    <div v-if="activeTab === 'shipping'" class="settings-content">
      <div class="box">
        <h2 class="subtitle">Shipping Settings</h2>
        
        <div class="field">
          <label class="label">Shipping Methods</label>
          <div class="control">
            <label class="checkbox">
              <input type="checkbox" v-model="settings.shipping.methods.standard">
              Standard Shipping
            </label>
          </div>
          <div class="control">
            <label class="checkbox">
              <input type="checkbox" v-model="settings.shipping.methods.express">
              Express Shipping
            </label>
          </div>
          <div class="control">
            <label class="checkbox">
              <input type="checkbox" v-model="settings.shipping.methods.freeShipping">
              Free Shipping
            </label>
          </div>
        </div>
        
        <div class="field">
          <label class="label">Free Shipping Minimum Order Amount</label>
          <div class="control">
            <input class="input" type="number" v-model="settings.shipping.freeShippingMinimum">
          </div>
        </div>
        
        <div class="field">
          <label class="label">Standard Shipping Rate</label>
          <div class="control">
            <input class="input" type="number" v-model="settings.shipping.standardRate">
          </div>
        </div>
        
        <div class="field">
          <label class="label">Express Shipping Rate</label>
          <div class="control">
            <input class="input" type="number" v-model="settings.shipping.expressRate">
          </div>
        </div>
      </div>
    </div>
    
    <!-- Email Settings -->
    <div v-if="activeTab === 'email'" class="settings-content">
      <div class="box">
        <h2 class="subtitle">Email Settings</h2>
        
        <div class="field">
          <label class="label">SMTP Server</label>
          <div class="control">
            <input class="input" type="text" v-model="settings.email.smtpServer">
          </div>
        </div>
        
        <div class="field">
          <label class="label">SMTP Port</label>
          <div class="control">
            <input class="input" type="number" v-model="settings.email.smtpPort">
          </div>
        </div>
        
        <div class="field">
          <label class="label">SMTP Username</label>
          <div class="control">
            <input class="input" type="text" v-model="settings.email.smtpUsername">
          </div>
        </div>
        
        <div class="field">
          <label class="label">SMTP Password</label>
          <div class="control">
            <input class="input" type="password" v-model="settings.email.smtpPassword">
          </div>
        </div>
        
        <div class="field">
          <label class="label">From Email</label>
          <div class="control">
            <input class="input" type="email" v-model="settings.email.fromEmail">
          </div>
        </div>
        
        <div class="field">
          <label class="label">From Name</label>
          <div class="control">
            <input class="input" type="text" v-model="settings.email.fromName">
          </div>
        </div>
      </div>
    </div>
    
    <!-- API Settings -->
    <div v-if="activeTab === 'api'" class="settings-content">
      <div class="box">
        <h2 class="subtitle">API Settings</h2>
        
        <div class="field">
          <label class="label">API Key</label>
          <div class="control">
            <input class="input" type="text" v-model="settings.api.apiKey" readonly>
          </div>
          <p class="help">This is your API key. Keep it secure.</p>
        </div>
        
        <div class="field">
          <div class="control">
            <button class="button is-info" @click="regenerateApiKey">
              Regenerate API Key
            </button>
          </div>
        </div>
        
        <div class="field">
          <label class="label">API Rate Limit (requests per minute)</label>
          <div class="control">
            <input class="input" type="number" v-model="settings.api.rateLimit">
          </div>
        </div>
        
        <div class="field">
          <div class="control">
            <label class="checkbox">
              <input type="checkbox" v-model="settings.api.enableWebhooks">
              Enable Webhooks
            </label>
          </div>
        </div>
        
        <div class="field" v-if="settings.api.enableWebhooks">
          <label class="label">Webhook URL</label>
          <div class="control">
            <input class="input" type="text" v-model="settings.api.webhookUrl">
          </div>
        </div>
      </div>
    </div>
    
    <!-- Save Button -->
    <div class="field is-grouped is-grouped-right mt-4">
      <div class="control">
        <button class="button is-primary" @click="saveSettings">
          Save Settings
        </button>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue';

// Active tab
const activeTab = ref('general');

// Settings data
const settings = ref({
  general: {
    siteName: 'Marketplace',
    siteDescription: 'Your one-stop shop for everything you need',
    currency: 'USD',
    language: 'en',
    maintenanceMode: false
  },
  payment: {
    methods: {
      creditCard: true,
      paypal: true,
      bankTransfer: false
    },
    stripeApiKey: 'pk_test_51HZL5mJKLjSzjOQV...',
    paypalClientId: 'AeJIxZ7K9KSj4XpP...',
    commissionRate: 5
  },
  shipping: {
    methods: {
      standard: true,
      express: true,
      freeShipping: true
    },
    freeShippingMinimum: 50,
    standardRate: 5.99,
    expressRate: 15.99
  },
  email: {
    smtpServer: 'smtp.example.com',
    smtpPort: 587,
    smtpUsername: 'noreply@example.com',
    smtpPassword: '********',
    fromEmail: 'noreply@example.com',
    fromName: 'Marketplace'
  },
  api: {
    apiKey: 'api_key_12345abcdef',
    rateLimit: 60,
    enableWebhooks: false,
    webhookUrl: ''
  }
});

// Methods
const saveSettings = () => {
  // Here you would call your API to save the settings
  console.log('Saving settings:', settings.value);
  alert('Settings saved successfully!');
};

const regenerateApiKey = () => {
  // Here you would call your API to regenerate the API key
  const newApiKey = 'api_key_' + Math.random().toString(36).substring(2, 15);
  settings.value.api.apiKey = newApiKey;
  alert('API key regenerated successfully!');
};
</script>

<style scoped>
.admin-settings {
  padding: 1rem;
}

.tabs a {
  color: #9ca3af;
}

.tabs li.is-active a {
  color: #f3f4f6;
  border-bottom-color: #3B82F6;
}

.settings-content {
  margin-top: 1.5rem;
}

.mt-4 {
  margin-top: 1.5rem;
}
</style>
