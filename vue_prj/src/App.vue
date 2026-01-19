<script setup>
import TheHeader from "@/conpoments/Header.vue"
import TheSideBar from "@/conpoments/Sidebar.vue"
import ShiftIndex from "@/views/shift/Index.vue"
</script>

<template>
  <div id="app-layout">
    <TheHeader class="app-header"></TheHeader>

    <div class="main-container">
      <TheSideBar></TheSideBar>
      <main class="content-area">
        <ShiftIndex></ShiftIndex>
      </main>
    </div>
  </div>
</template>

<style>
/* Reset margin/padding mặc định của trình duyệt */
body,
html {
  margin: 0;
  padding: 0;
  height: 100%;
}

#app-layout {
  height: 100vh;
  /* Full chiều cao màn hình */
  display: flex;
  flex-direction: column;
  /* Header trên, Main dưới */
  overflow: hidden;
  /* Không cho cả trang bị scroll */
}

.app-header {
  flex-shrink: 0;
  /* Header không được co lại */
}

.main-container {
  display: flex;
  flex: 1;
  /* Chiếm toàn bộ phần còn lại sau khi trừ Header */
  min-height: 0;
  /* Quan trọng để flex child có thể scroll */
  overflow: hidden;
}

.content-area {
  flex: 1;
  overflow-y: auto;
  /* Chỉ phần nội dung bên phải được scroll */
  background-color: #f4f5f8;
  /* Màu nền nhẹ cho vùng nội dung */
}
</style>