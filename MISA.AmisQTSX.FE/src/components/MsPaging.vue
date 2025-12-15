<template>
  <div class="ms-pagination">
    <div class="total-count">
      <span class="total-label">Tổng số:</span>
      <span class="total">{{ totalRecords }}</span>
    </div>

    <div class="pagination-controls">
      <span class="text">Số dòng/trang</span>

      <Dropdown
        v-model="internalPageSize"
        :options="pageSizeOptions"
        class="page-size-dropdown"
        @change="onPageSizeChange"
      >
      </Dropdown>

      <span class="page-info">{{ firstRecord }} - {{ lastRecord }}</span>

      <div class="pagination-buttons">
        <Button
          icon="mi2 icon16 step-backward"
          text
          :disabled="currentPage === 1"
          @click="goToFirstPage"
          class="p-button-sm"
        ></Button>
        <Button
          icon="mi2 icon16 angle-left"
          text
          :disabled="currentPage === 1"
          @click="goToPreviousPage"
          class="p-button-sm"
        ></Button>
        <Button
          icon="mi2 icon16 angle-right"
          text
          :disabled="currentPage === totalPages"
          @click="goToNextPage"
          class="p-button-sm"
        ></Button>
        <Button
          icon="mi2 icon16 step-forward"
          text
          :disabled="currentPage === totalPages"
          @click="goToLastPage"
          class="p-button-sm"
        ></Button>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, watch } from 'vue'
import Dropdown from 'primevue/dropdown'
import Button from 'primevue/button'

// Props
const props = defineProps({
  // Total records count (from backend)
  totalRecords: {
    type: Number,
    default: 0,
  },
  // Current page (1-indexed)
  page: {
    type: Number,
    default: 1,
  },
  // Page size
  pageSize: {
    type: Number,
    default: 10,
  },
  // Available page size options
  pageSizeOptions: {
    type: Array,
    default: () => [10, 20, 50, 100],
  },
})

// Emit events
const emit = defineEmits(['update:page', 'update:pageSize', 'pageChange'])

const internalPageSize = ref(props.pageSize)
const currentPage = ref(props.page)
/**
 * Theo dõi thay đổi page
 */
watch(
  () => props.page,
  (newVal) => {
    currentPage.value = newVal
  },
)
/**
 * Theo dõi thay đổi pageSize
 */
watch(
  () => props.pageSize,
  (newVal) => {
    internalPageSize.value = newVal
  },
)

/**
 * Tính tổng số trang
 */
const totalPages = computed(() =>
  Math.max(1, Math.ceil(props.totalRecords / internalPageSize.value)),
)

/**
 * Tính số bản ghi đầu tiên trên trang hiện tại
 */
const firstRecord = computed(() => {
  if (props.totalRecords === 0) return 0
  return (currentPage.value - 1) * internalPageSize.value + 1
})

const lastRecord = computed(() => {
  if (props.totalRecords === 0) return 0
  const last = currentPage.value * internalPageSize.value
  return last > props.totalRecords ? props.totalRecords : last
})

// Methods
/**
 * Hàm xử lý khi thay đổi số dòng trên mỗi trang
 */
const onPageSizeChange = () => {
  currentPage.value = 1
  emit('update:pageSize', internalPageSize.value)
  emit('update:page', 1)
  emitPageChange()
}

/**
 * Hàm chuyển đến trang đầu tiên
 */
const goToFirstPage = () => {
  if (currentPage.value !== 1) {
    currentPage.value = 1
    emit('update:page', 1)
    emitPageChange()
  }
}

/**
 * Hàm chuyển đến trang trước đó
 */
const goToPreviousPage = () => {
  if (currentPage.value > 1) {
    currentPage.value--
    emit('update:page', currentPage.value)
    emitPageChange()
  }
}

/**
 * Hàm chuyển đến trang tiếp theo
 */
const goToNextPage = () => {
  if (currentPage.value < totalPages.value) {
    currentPage.value++
    emit('update:page', currentPage.value)
    emitPageChange()
  }
}

/**
 * Hàm chuyển đến trang cuối cùng
 */
const goToLastPage = () => {
  if (currentPage.value !== totalPages.value) {
    currentPage.value = totalPages.value
    emit('update:page', currentPage.value)
    emitPageChange()
  }
}

/**
 * Hàm emit sự kiện pageChange với thông tin phân trang
 */
const emitPageChange = () => {
  emit('pageChange', {
    page: currentPage.value,
    pageSize: internalPageSize.value,
    first: (currentPage.value - 1) * internalPageSize.value,
  })
}

// Cho phép component cha truy cập các phương thức và dữ liệu
defineExpose({
  currentPage,
  pageSize: internalPageSize,
  totalPages,
  goToFirstPage,
  goToPreviousPage,
  goToNextPage,
  goToLastPage,
})
</script>

<style>
/* Pagination Container */
.ms-pagination {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 6px 16px;
  background-color: #f3f4f6;
  border-top: 1px solid #e5e7eb;
  height: 48px;
}

/* Total Count Section */
.ms-pagination .total-count {
  display: flex;
  align-items: center;
  gap: 4px;
  font-size: 13px;
}

.ms-pagination .total-label {
  color: #111827;
  font-weight: 400;
}

.ms-pagination .total {
  color: #111827;
  font-weight: 700;
}

/* Pagination Controls Section */
.ms-pagination .pagination-controls {
  display: flex;
  align-items: center;
  gap: 16px;
}

.ms-pagination .page-size-label {
  color: #6b7280;
  font-size: 13px;
  font-weight: 500;
}

/* Dropdown Styling */
.ms-pagination .page-size-dropdown {
  width: 70px;
  height: 28px;
  display: flex;
  align-items: center;
}

.ms-pagination .page-size-dropdown .p-dropdown {
  height: 28px;
  font-size: 13px;
}

/* Page Info */
.ms-pagination .page-info {
  color: #111827;
  font-size: 13px;
  font-weight: 600;
  min-width: 50px;
  text-align: center;
}

/* Pagination Buttons */
.ms-pagination .pagination-buttons {
  display: flex;
  gap: 4px;
}

.ms-pagination .pagination-buttons .p-button {
  width: 24px;
  height: 24px;
  padding: 0;
  color: #6b7280;
}

.ms-pagination .pagination-buttons .p-button:not(:disabled):hover {
  background-color: #e5e7eb;
  color: #111827;
}

.ms-pagination .pagination-buttons .p-button:disabled {
  opacity: 0.4;
  cursor: not-allowed;
}

.text {
  font-weight: 400 !important;
  color: black;
  font-family: Inter;
}

.page-size-dropdown .p-select-label {
  overflow: visible;
}
</style>
