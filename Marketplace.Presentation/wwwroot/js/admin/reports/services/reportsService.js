// Import unified reports service
import UnifiedReportsService from './unifiedReportsService.js'

// Legacy wrapper for backward compatibility
// This maintains the existing API while using the new unified service
class ReportsService {
  constructor() {
    this.unifiedService = UnifiedReportsService
    // Maintain backward compatibility
    this.baseURL = '/api/admin/reports'
    this.defaultHeaders = {
      'Content-Type': 'application/json',
      'Accept': 'application/json'
    }
  }

  // Delegate to unified service for backward compatibility
  async makeRequest(url, options = {}) {
    return await this.unifiedService.makeRequest(url, options)
  }

  buildQueryString(filters) {
    return this.unifiedService.buildQueryString(filters)
  }

  async getReport(reportType, filters = {}) {
    return await this.unifiedService.getReport(reportType, filters)
  }

  async exportReport(reportType, format, filters = {}) {
    return await this.unifiedService.exportReport(reportType, format, filters)
  }

  getAcceptHeader(format) {
    return this.unifiedService.getAcceptHeader(format)
  }

  // Get financial report
  async getFinancialReport(filters = {}) {
    return await this.getReport('financial', filters)
  }

  // Get sales report
  async getSalesReport(filters = {}) {
    return await this.getReport('sales', filters)
  }

  // Get products report
  async getProductsReport(filters = {}) {
    return await this.getReport('products', filters)
  }

  // Get users report
  async getUsersReport(filters = {}) {
    return await this.getReport('users', filters)
  }

  // Get orders report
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
    const promises = [
      this.getFinancialReport(filters),
      this.getSalesReport(filters),
      this.getProductsReport(filters),
      this.getUsersReport(filters),
      this.getOrdersReport(filters)
    ]

    try {
      const [financial, sales, products, users, orders] = await Promise.allSettled(promises)
      
      return {
        financial: financial.status === 'fulfilled' ? financial.value : null,
        sales: sales.status === 'fulfilled' ? sales.value : null,
        products: products.status === 'fulfilled' ? products.value : null,
        users: users.status === 'fulfilled' ? users.value : null,
        orders: orders.status === 'fulfilled' ? orders.value : null,
        errors: [
          financial.status === 'rejected' ? financial.reason : null,
          sales.status === 'rejected' ? sales.reason : null,
          products.status === 'rejected' ? products.reason : null,
          users.status === 'rejected' ? users.reason : null,
          orders.status === 'rejected' ? orders.reason : null
        ].filter(Boolean)
      }
    } catch (error) {
      console.error('Failed to fetch dashboard summary:', error)
      throw error
    }
  }

  // Validate date range
  validateDateRange(startDate, endDate) {
    const start = new Date(startDate)
    const end = new Date(endDate)
    const now = new Date()

    if (start > end) {
      throw new Error('Start date cannot be after end date')
    }

    if (start > now) {
      throw new Error('Start date cannot be in the future')
    }

    if (end > now) {
      throw new Error('End date cannot be in the future')
    }

    // Check if date range is too large (more than 2 years)
    const diffTime = Math.abs(end - start)
    const diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24))
    
    if (diffDays > 730) {
      throw new Error('Date range cannot exceed 2 years')
    }

    return true
  }

  // Format date for API
  formatDate(date) {
    if (typeof date === 'string') {
      return date
    }
    return date.toISOString().split('T')[0]
  }

  // Parse API response and handle errors
  parseResponse(response) {
    if (response.error) {
      throw new Error(response.error)
    }
    return response
  }

  // Download file helper - delegate to unified service
  downloadFile(blob, filename, format) {
    return this.unifiedService.downloadFile(blob, filename, format)
  }
}

// Create and export singleton instance
export const reportsService = new ReportsService()
