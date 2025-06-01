// Тест для перевірки API endpoints
const axios = require('axios');

const BASE_URL = 'http://localhost:5296';

// Функція для логування результатів
function logResult(testName, success, data, error = null) {
    console.log(`\n=== ${testName} ===`);
    console.log(`Status: ${success ? '✅ SUCCESS' : '❌ FAILED'}`);
    if (success) {
        console.log('Response structure:', typeof data);
        console.log('Response keys:', Object.keys(data || {}));
        if (data && data.data) {
            console.log('Data structure:', typeof data.data);
            console.log('Data keys:', Object.keys(data.data || {}));

            // Перевіряємо різні варіанти структури
            if (data.data.Data) {
                console.log('Items in Data (capital):', data.data.Data.length);
                console.log('First item keys:', Object.keys(data.data.Data[0] || {}));
            } else if (data.data.data) {
                console.log('Items in data (lowercase):', data.data.data.length);
                console.log('First item keys:', Object.keys(data.data.data[0] || {}));
            } else {
                console.log('No Data/data array found');
                console.log('Full data object:', JSON.stringify(data.data, null, 2));
            }
        }
    } else {
        console.log('Error:', error?.message);
        console.log('Status:', error?.response?.status);
        console.log('Response:', error?.response?.data);
    }
}

// Функція для отримання токену адміна
async function getAdminToken() {
    try {
        const response = await axios.post(`${BASE_URL}/api/auth/login`, {
            email: 'admin@marketplace.com',
            password: 'Admin123!'
        });
        return response.data.data.token;
    } catch (error) {
        console.log('❌ Failed to get admin token:', error.response?.data);
        return null;
    }
}

// Тести API
async function runTests() {
    console.log('🚀 Starting API tests...\n');

    // Отримуємо токен адміна
    console.log('🔐 Getting admin token...');
    const token = await getAdminToken();
    if (!token) {
        console.log('❌ Cannot proceed without admin token');
        return;
    }
    console.log('✅ Admin token obtained');

    const headers = {
        'Authorization': `Bearer ${token}`,
        'Content-Type': 'application/json'
    };

    // Тест 1: Перевірка seller requests
    try {
        const response = await axios.get(`${BASE_URL}/api/admin/seller-requests`, { headers });
        logResult('Seller Requests API', true, response.data);
    } catch (error) {
        logResult('Seller Requests API', false, null, error);
    }

    // Тест 2: Перевірка companies
    try {
        const response = await axios.get(`${BASE_URL}/api/admin/companies`, { headers });
        logResult('Companies API', true, response.data);
    } catch (error) {
        logResult('Companies API', false, null, error);
    }

    // Тест 3: Перевірка pending companies
    try {
        const response = await axios.get(`${BASE_URL}/api/admin/companies/pending`, { headers });
        logResult('Pending Companies API', true, response.data);
    } catch (error) {
        logResult('Pending Companies API', false, null, error);
    }

    // Тест 4: Перевірка з параметрами
    try {
        const response = await axios.get(`${BASE_URL}/api/admin/seller-requests?page=1&pageSize=5`, { headers });
        logResult('Seller Requests with Params', true, response.data);
    } catch (error) {
        logResult('Seller Requests with Params', false, null, error);
    }

    // Тест 5: Перевірка companies з параметрами
    try {
        const response = await axios.get(`${BASE_URL}/api/admin/companies?page=1&pageSize=5`, { headers });
        logResult('Companies with Params', true, response.data);
    } catch (error) {
        logResult('Companies with Params', false, null, error);
    }

    console.log('\n🏁 Tests completed!');
}

// Запускаємо тести
runTests().catch(console.error);
