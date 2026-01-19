<script setup>
import { ref, defineExpose } from 'vue';

const isVisible = ref(false);
const message = ref('');
const severity = ref('info'); // success | error | warn | info

const show = (msg, sev = 'success', duration = 3000) => {
  message.value = msg;
  severity.value = sev;
  isVisible.value = true;

  setTimeout(() => {
    isVisible.value = false;
  }, duration);
};

defineExpose({ show });
</script>

<template>
  <Transition name="toast-fade">
    <div v-if="isVisible" :class="['toast-wrapper', severity]">
      <div class="toast-content">
        <span class="toast-icon">
          <i v-if="severity === 'success'">Thành công</i>
          <i v-else-if="severity === 'error'">Lỗi</i>
          <i v-else-if="severity === 'warn'">Cảnh báo</i>
          <i v-else>Thông tin</i>
        </span>
        <div class="toast-text">
          <!-- <div class="toast-title">{{ severity.toUpperCase() }}</div> -->
          <div class="toast-message">{{ message }}</div>
        </div>
      </div>
      <div class="progress" :style="{ animationDuration: '3s' }"></div>
    </div>
  </Transition>
</template>

<style scoped>
    .toast-wrapper {
    position: fixed;
    top: 24px;
    right: 24px;
    width: 320px;
    background: white;
    border-radius: 6px;
    padding: 12px 16px;
    box-shadow: 0 4px 12px rgba(0,0,0,0.15);
    z-index: 10000;
    overflow: hidden;
    }
    
    .toast-icon i {
    font-style: normal; /* Khử in nghiêng */
    display: inline-block; /* Giúp icon dễ căn chỉnh hơn */
    }

    /* Định nghĩa màu sắc theo severity */
    .success { border-left: 4px solid #10b981; }
    .error   { border-left: 4px solid #ef4444; }
    .warn    { border-left: 4px solid #f59e0b; }
    .info    { border-left: 4px solid #3b82f6; }

    .toast-content { display: flex; align-items: flex-start; }

    .toast-icon { margin-right: 12px; font-weight: bold; }
    .success .toast-icon { color: #10b981; }
    .error .toast-icon   { color: #ef4444; }

    /* .toast-title { font-weight: bold; font-size: 13px; margin-bottom: 2px; } */
    .toast-message { font-size: 14px; color: #4b5563; font-weight: 500; }

    .progress {
    position: absolute;
    bottom: 0;
    left: 0;
    height: 3px;
    width: 100%;
    animation: shrink linear forwards;
    }
    /* .success .progress { background: #10b981; }
    .error .progress   { background: #ef4444; } */

    @keyframes shrink { from { width: 100%; } to { width: 0%; } }

    .toast-fade-enter-active { animation: fadeIn 0.3s ease; }
    .toast-fade-leave-active { animation: fadeOut 0.3s ease forwards; }

    @keyframes fadeIn { from { opacity: 0; transform: translateY(-20px); } to { opacity: 1; transform: translateY(0); } }
    @keyframes fadeOut { from { opacity: 1; } to { opacity: 0; } }

</style>