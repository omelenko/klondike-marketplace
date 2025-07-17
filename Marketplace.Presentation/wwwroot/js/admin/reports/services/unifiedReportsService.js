// Unified Reports Service for Admin Panel
// Combines functionality from all existing reports services
class UnifiedReportsService {
  constructor() {
    this.baseURL = '/api/admin/reports'
    this.cache = new Map()
    this.cacheTimeout = 5 * 60 * 1000 // 5 minutes
    this.defaultHeaders = {
      'Content-Type': 'application/json',
      'Accept': 'application/json'
    }
  }

  // Generic method to make API requests with error handling and caching
  async makeRequest(url, options = {}) {
    try {
      // Check cache first for GET requests
      if (!options.method || options.method === 'GET') {
        const cached = this.getFromCache(url)
        if (cached) {
          return cached
        }
      }

      const config = {
        method: 'GET',
        headers: {
          ...this.defaultHeaders,
          'Authorization': `Bearer ${this.getAuthToken()}`,
          ...options.headers
        },
        ...options
      }

      const response = await fetch(url, config)

      if (!response.ok) {
        const errorData = await response.json().catch(() => ({}))
        throw new Error(errorData.message || `HTTP error! status: ${response.status}`)
      }

      // Handle different response types
      const contentType = response.headers.get('content-type')
      let data
      if (contentType && contentType.includes('application/json')) {
        data = await response.json()
      } else {
        data = await response.blob()
      }

      // Cache successful GET responses
      if (!options.method || options.method === 'GET') {
        this.setCache(url, data)
      }

      return data
    } catch (error) {
      console.error('API request failed:', error)
      throw new Error(error.message || 'Failed to fetch data')
    }
  }

  // Cache management
  getFromCache(key) {
    const cached = this.cache.get(key)
    if (cached && Date.now() - cached.timestamp < this.cacheTimeout) {
      return cached.data
    }
    this.cache.delete(key)
    return null
  }

  setCache(key, data) {
    this.cache.set(key, {
      data,
      timestamp: Date.now()
    })
  }

  clearCache() {
    this.cache.clear()
  }

  // Get authentication token
  getAuthToken() {
    return localStorage.getItem('auth_token') || 
           sessionStorage.getItem('auth_token') || 
           document.querySelector('meta[name="csrf-token"]')?.getAttribute('content') || 
           ''
  }

  // Build query string from filters object with array support
  buildQueryString(filters) {
    const params = new URLSearchParams()
    
    Object.entries(filters).forEach(([key, value]) => {
      if (value !== null && value !== undefined && value !== '') {
        if (Array.isArray(value)) {
          value.forEach(item => params.append(key, item))
        } else {
          params.append(key, value)
        }
      }
    })
    
    return params.toString()
  }

  // Get report data with enhanced error handling
  async getReport(reportType, filters = {}) {
    try {
      const queryString = this.buildQueryString(filters)
      const url = `${this.baseURL}/${reportType}?${queryString}`
      
      const data = await this.makeRequest(url)
      
      // Validate response structure
      if (!data || typeof data !== 'object') {
        throw new Error('Invalid response format')
      }

      return data
    } catch (error) {
      console.error(`Error fetching ${reportType} report:`, error)
      

      
      throw error
    }
  }

  // Export report with progress tracking
  async exportReport(reportType, format, filters = {}) {
    const queryString = this.buildQueryString(filters)
    const url = `${this.baseURL}/${reportType}/export/${format}?${queryString}`

    const headers = {
      'Accept': this.getAcceptHeader(format)
    }

    return await this.makeRequest(url, { headers })
  }

  // Get appropriate Accept header for export format
  getAcceptHeader(format) {
    switch (format.toLowerCase()) {
      case 'excel':
      case 'xlsx':
        return 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'
      case 'pdf':
        return 'application/pdf'
      case 'csv':
        return 'text/csv'
      default:
        return 'application/octet-stream'
    }
  }

  // Specific report methods
  async getFinancialReport(filters = {}) {
    return await this.getReport('financial', filters)
  }

  async getSalesReport(filters = {}) {
    return await this.getReport('sales', filters)
  }

  async getProductsReport(filters = {}) {
    return await this.getReport('products', filters)
  }

  async getUsersReport(filters = {}) {
    return await this.getReport('users', filters)
  }

  async getOrdersReport(filters = {}) {
    return await this.getReport('orders', filters)
  }

  // Export methods for each report type
  async exportFinancialReport(format, filters = {}) {
    return await this.exportReport('financial', format, filters)
  }

  async exportSalesReport(format, filters = {}) {
    return await this.exportReport('sales', format, filters)
  }

  async exportProductsReport(format, filters = {}) {
    return await this.exportReport('products', format, filters)
  }

  async exportUsersReport(format, filters = {}) {
    return await this.exportReport('users', format, filters)
  }

  async exportOrdersReport(format, filters = {}) {
    return await this.exportReport('orders', format, filters)
  }

  // Get dashboard summary data
  async getDashboardSummary(filters = {}) {
    try {
      const promises = [
        this.getFinancialReport(filters),
        this.getSalesReport(filters),
        this.getProductsReport(filters),
        this.getUsersReport(filters),
        this.getOrdersReport(filters)
      ]

      const [financial, sales, products, users, orders] = await Promise.allSettled(promises)

      return {
        financial: financial.status === 'fulfilled' ? financial.value : null,
        sales: sales.status === 'fulfilled' ? sales.value : null,
        products: products.status === 'fulfilled' ? products.value : null,
        users: users.status === 'fulfilled' ? users.value : null,
        orders: orders.status === 'fulfilled' ? orders.value : null
      }
    } catch (error) {
      console.error('Error fetching dashboard summary:', error)
      throw error
    }
  }

  // Email report functionality
  async emailReport(reportType, format, email, filters = {}) {
    const url = `${this.baseURL}/${reportType}/email`
    const data = {
      format,
      email,
      filters
    }

    return await this.makeRequest(url, {
      method: 'POST',
      body: JSON.stringify(data)
    })
  }












  // Health check method
  async healthCheck() {
    try {
      const response = await this.makeRequest(`${this.baseURL}/health`)
      return response
    } catch (error) {
      console.error('Health check failed:', error)
      return { status: 'error', message: error.message }
    }
  }

  // Get available report types
  getAvailableReportTypes() {
    return ['financial', 'sales', 'products', 'users', 'orders']
  }

  // Validate filters
  validateFilters(filters) {
    const validFilters = {}
    const allowedKeys = ['startDate', 'endDate', 'category', 'status', 'limit', 'offset', 'sortBy', 'sortOrder']

    Object.entries(filters).forEach(([key, value]) => {
      if (allowedKeys.includes(key) && value !== null && value !== undefined && value !== '') {
        validFilters[key] = value
      }
    })

    return validFilters
  }

  // Download file helper
  downloadFile(blob, filename, format) {
    const extension = this.getFileExtension(format)

    // FORCE correct filename - remove ALL extensions and add only the correct one
    const baseFilename = filename.split('.')[0] // Take only the part before first dot
    const finalFilename = `${baseFilename}.${extension}`

    // Create blob with generic type to prevent browser interference
    const genericBlob = new Blob([blob], { type: 'application/octet-stream' })

    const url = window.URL.createObjectURL(genericBlob)
    const link = document.createElement('a')
    link.href = url
    link.download = finalFilename

    // Force download by setting additional attributes
    link.style.display = 'none'
    link.setAttribute('download', finalFilename)

    document.body.appendChild(link)
    link.click()
    document.body.removeChild(link)
    window.URL.revokeObjectURL(url)
  }

  // Get file extension for format
  getFileExtension(format) {
    switch (format.toLowerCase()) {
      case 'excel':
      case 'xlsx':
        return 'xlsx'
      case 'csv':
        return 'csv'
      case 'pdf':
        return 'pdf'
      default:
        return format.toLowerCase() // Return the format as-is if not recognized
    }
  }
}

// Export singleton instance
export default new UnifiedReportsService()
