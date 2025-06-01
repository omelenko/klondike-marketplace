// Тест для перевірки логіки фронтенду
const axios = require('axios');

const BASE_URL = 'http://localhost:5296';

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

// Симуляція логіки фронтенду
function processFrontendResponse(response, dataType) {
    console.log(`\n=== Processing ${dataType} Response ===`);
    console.log('Raw response keys:', Object.keys(response || {}));
    
    // Спрощена обробка - перевіряємо всі можливі варіанти структури
    let itemsData = [];
    let paginationData = {};

    if (response) {
        // Варіант 1: { success: true, data: { data: [...], total: ..., etc } } - ПРАВИЛЬНИЙ!
        if (response.success && response.data && response.data.data) {
            itemsData = response.data.data;
            paginationData = response.data;
            console.log('✅ Found data in response.data.data (lowercase)');
        }
        // Варіант 2: { success: true, data: { Data: [...], Total: ..., etc } }
        else if (response.success && response.data && response.data.Data) {
            itemsData = response.data.Data;
            paginationData = response.data;
            console.log('✅ Found data in response.data.Data (uppercase)');
        }
        // Варіант 3: { Data: [...], Total: ..., etc } (пряма відповідь)
        else if (response.Data) {
            itemsData = response.Data;
            paginationData = response;
            console.log('✅ Found data in response.Data');
        }
        // Варіант 4: [...] (масив даних)
        else if (Array.isArray(response)) {
            itemsData = response;
            console.log('✅ Found data as array');
        }
        // Варіант 5: { data: [...] }
        else if (response.data && Array.isArray(response.data)) {
            itemsData = response.data;
            console.log('✅ Found data in response.data as array');
        }
        else {
            console.log('❌ No data found in any expected location');
            console.log('Available keys in response.data:', Object.keys(response.data || {}));
        }
    }

    console.log(`📊 Items found: ${itemsData.length}`);
    console.log(`📊 Pagination data:`, {
        total: paginationData.total || paginationData.Total || 'N/A',
        currentPage: paginationData.currentPage || paginationData.CurrentPage || 'N/A',
        lastPage: paginationData.lastPage || paginationData.LastPage || 'N/A'
    });

    if (itemsData.length > 0) {
        console.log(`📋 First item keys:`, Object.keys(itemsData[0]));
    }

    return {
        items: itemsData,
        pagination: {
            currentPage: paginationData.currentPage || paginationData.CurrentPage || 1,
            totalPages: paginationData.lastPage || paginationData.LastPage || 1,
            totalItems: paginationData.total || paginationData.Total || itemsData.length,
            pageSize: paginationData.perPage || paginationData.PerPage || 15
        }
    };
}

// Тести
async function runFrontendTests() {
    console.log('🚀 Starting Frontend Logic tests...\n');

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

    // Тест 1: Seller Requests
    try {
        const response = await axios.get(`${BASE_URL}/api/admin/seller-requests`, { headers });
        const result = processFrontendResponse(response.data, 'Seller Requests');
        console.log(`✅ Seller Requests processed: ${result.items.length} items`);
    } catch (error) {
        console.log('❌ Seller Requests failed:', error.message);
    }

    // Тест 2: Companies
    try {
        const response = await axios.get(`${BASE_URL}/api/admin/companies`, { headers });
        const result = processFrontendResponse(response.data, 'Companies');
        console.log(`✅ Companies processed: ${result.items.length} items`);
    } catch (error) {
        console.log('❌ Companies failed:', error.message);
    }

    // Тест 3: Pending Companies
    try {
        const response = await axios.get(`${BASE_URL}/api/admin/companies/pending`, { headers });
        const result = processFrontendResponse(response.data, 'Pending Companies');
        console.log(`✅ Pending Companies processed: ${result.items.length} items`);
    } catch (error) {
        console.log('❌ Pending Companies failed:', error.message);
    }

    console.log('\n🏁 Frontend Logic tests completed!');
}

// Запускаємо тести
runFrontendTests().catch(console.error);
