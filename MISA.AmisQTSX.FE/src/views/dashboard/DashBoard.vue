<template>
  <div class="main-right flex-1 d-flex flex-col">
    <div class="main-view d-flex align-items-center justify-content-center">
      <div class="notification-container">
        <div class="notification-icon">
          <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
            <circle cx="12" cy="12" r="10"></circle>
            <line x1="12" y1="16" x2="12" y2="12"></line>
            <line x1="12" y1="8" x2="12.01" y2="8"></line>
          </svg>
        </div>
        <h1 class="notification-title">Đang Phát Triển</h1>
        <p class="notification-message">Dashboard đang trong quá trình phát triển</p>
        <p class="notification-subtitle">
          Chúng tôi đang làm việc để mang đến trải nghiệm tốt nhất cho bạn
        </p>
        <div class="spinner"></div>
      </div>
    </div>
  </div>
</template>
<script setup></script>
<style scoped>
.main-right {
  background-color: #fff;
  width: calc(100% - 234px);
  height: 100%;
}

.main-view {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  height: 100%;
  padding: 20px;
}

.notification-container {
  background-color: white;
  border-radius: 16px;
  padding: 60px 40px;
  text-align: center;
  box-shadow: 0 20px 60px rgba(0, 0, 0, 0.15);
  max-width: 500px;
  animation: slideIn 0.5s ease-out;
}

@keyframes slideIn {
  from {
    opacity: 0;
    transform: translateY(20px);
  }
  to {
    opacity: 1;
    transform: translateY(0);
  }
}

.notification-icon {
  width: 80px;
  height: 80px;
  margin: 0 auto 30px;
  color: #667eea;
  animation: pulse 2s infinite;
}

.notification-icon svg {
  width: 100%;
  height: 100%;
}

@keyframes pulse {
  0%,
  100% {
    opacity: 1;
  }
  50% {
    opacity: 0.6;
  }
}

.notification-title {
  font-size: 28px;
  font-weight: 700;
  color: #1f2937;
  margin: 0 0 12px 0;
  letter-spacing: -0.5px;
}

.notification-message {
  font-size: 18px;
  color: #4b5563;
  margin: 0 0 8px 0;
  font-weight: 500;
}

.notification-subtitle {
  font-size: 14px;
  color: #9ca3af;
  margin: 0 0 30px 0;
  line-height: 1.5;
}

.spinner {
  width: 40px;
  height: 40px;
  border: 4px solid #e5e7eb;
  border-top-color: #667eea;
  border-radius: 50%;
  margin: 0 auto;
  animation: spin 1s linear infinite;
}

@keyframes spin {
  to {
    transform: rotate(360deg);
  }
}
</style>
