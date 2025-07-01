import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { reportsService } from '../services/reportsService.js'

export const useReportsStore = defineStore('reports', () => {
  // State
  const isLoading = ref(false)
  const currentReport = ref(null)
  const reportData = ref({})
  const filters = ref({
    startDate: new Date(new Date().getFullYear(), 0, 1).toISOString().split('T')[0],
    endDate: new Date().toISOString().split('T')[0],
    reportType: 'sales'
  })
  const error = ref(null)
  const exportProgress = ref(0)
  const isExporting = ref(false)

  // Getters
  const hasData = computed(() => currentReport.value && Object.keys(reportData.value).length > 0)
  const reportMetrics = computed(() => currentReport.value?.metrics?.items || [])
  const reportCharts = computed(() => currentReport.value?.charts || {})
  const reportTable = computed(() => currentReport.value?.table || {})
  const reportInsights = computed(() => currentReport.value?.insights || [])
  const reportSummary = computed(() => currentReport.value?.summary || {})

  // Actions
  const setLoading = (loading) => {
    isLoading.value = loading
  }

  const setError = (errorMessage) => {
    error.value = errorMessage
  }

  const clearError = () => {
    error.value = null
  }

  const updateFilters = (newFilters) => {
    filters.value = { ...filters.value, ...newFilters }
  }

  const fetchReport = async (reportType, customFilters = {}) => {
    try {
      setLoading(true)
      clearError()
      
      const reportFilters = { ...filters.value, ...customFilters }
      const data = await reportsService.getReport(reportType, reportFilters)
      
      currentReport.value = data
      reportData.value[reportType] = data
      filters.value.reportType = reportType
      
      return data
    } catch (err) {
      setError(err.message || 'Failed to fetch report data')
      throw err
    } finally {
      setLoading(false)
    }
  }

  const exportReport = async (reportType, format, customFilters = {}) => {
    try {
      isExporting.value = true
      exportProgress.value = 0
      clearError()
      
      const reportFilters = { ...filters.value, ...customFilters }
      
      // Simulate progress for better UX
      const progressInterval = setInterval(() => {
        if (exportProgress.value < 90) {
          exportProgress.value += 10
        }
      }, 200)
      
      const blob = await reportsService.exportReport(reportType, format, reportFilters)
      
      clearInterval(progressInterval)
      exportProgress.value = 100
      
      // Create download link
      const url = window.URL.createObjectURL(blob)
      const link = document.createElement('a')
      link.href = url
      link.download = `${reportType}_report_${new Date().toISOString().split('T')[0]}.${format}`
      document.body.appendChild(link)
      link.click()
      document.body.removeChild(link)
      window.URL.revokeObjectURL(url)
      
      setTimeout(() => {
        isExporting.value = false
        exportProgress.value = 0
      }, 1000)
      
    } catch (err) {
      setError(err.message || 'Failed to export report')
      isExporting.value = false
      exportProgress.value = 0
      throw err
    }
  }

  const refreshCurrentReport = async () => {
    if (filters.value.reportType) {
      await fetchReport(filters.value.reportType)
    }
  }

  const getCachedReport = (reportType) => {
    return reportData.value[reportType] || null
  }

  const clearCache = () => {
    reportData.value = {}
    currentReport.value = null
  }

  // Date range presets
  const setDateRange = (preset) => {
    const now = new Date()
    let startDate, endDate = now

    switch (preset) {
      case 'today':
        startDate = new Date(now.getFullYear(), now.getMonth(), now.getDate())
        break
      case 'yesterday':
        startDate = new Date(now.getFullYear(), now.getMonth(), now.getDate() - 1)
        endDate = new Date(now.getFullYear(), now.getMonth(), now.getDate() - 1)
        break
      case 'last7days':
        startDate = new Date(now.getFullYear(), now.getMonth(), now.getDate() - 7)
        break
      case 'last30days':
        startDate = new Date(now.getFullYear(), now.getMonth(), now.getDate() - 30)
        break
      case 'thisMonth':
        startDate = new Date(now.getFullYear(), now.getMonth(), 1)
        break
      case 'lastMonth':
        startDate = new Date(now.getFullYear(), now.getMonth() - 1, 1)
        endDate = new Date(now.getFullYear(), now.getMonth(), 0)
        break
      case 'thisYear':
        startDate = new Date(now.getFullYear(), 0, 1)
        break
      case 'lastYear':
        startDate = new Date(now.getFullYear() - 1, 0, 1)
        endDate = new Date(now.getFullYear() - 1, 11, 31)
        break
      default:
        return
    }

    updateFilters({
      startDate: startDate.toISOString().split('T')[0],
      endDate: endDate.toISOString().split('T')[0]
    })
  }

  return {
    // State
    isLoading,
    currentReport,
    reportData,
    filters,
    error,
    exportProgress,
    isExporting,
    
    // Getters
    hasData,
    reportMetrics,
    reportCharts,
    reportTable,
    reportInsights,
    reportSummary,
    
    // Actions
    setLoading,
    setError,
    clearError,
    updateFilters,
    fetchReport,
    exportReport,
    refreshCurrentReport,
    getCachedReport,
    clearCache,
    setDateRange
  }
})
