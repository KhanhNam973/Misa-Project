<script setup>
import { ref } from 'vue'

const isCollapsed = ref(false)
const activeItemId = ref('Danh mục khác')
const openMenus = ref([])

const toggleSidebar = () => {
  isCollapsed.value = !isCollapsed.value
}

const handleMenuClick = (item) => {
  activeItemId.value = item.title

  if (item.hasChild) {
    if (openMenus.value.includes(item.title)) {
      openMenus.value = []
    } else {
      openMenus.value = [item.title]
    }
  }
}

const menuItems = [
  { title: 'Tổng quan', icon: 'icon-sidebar icon-dashboard' },
  { title: 'Đơn đặt hàng', icon: 'icon-sidebar icon-order' },
  {
    title: 'Kế hoạch sản xuất',
    icon: 'icon-sidebar icon-plan',
    hasChild: true,
    children: ['Kế hoạch tổng thể',
      'Kế hoạch chi tiết',
      'Kế hoạch nguyên vật liệu',
      'Yêu cầu mua NVL'
    ]
  },
  {
    title: 'Điều phối và thực thi',
    icon: 'icon-sidebar icon-execute',
    hasChild: true,
    children: [
      'Lệnh sản xuất',
      'Lịch sản xuất',
      'Yêu cầu xuất vật tư',
      'Thống kế sản xuất',
      'Yêu cầu nhập thành phẩm,nguyên liệu thừa',
      'Bàn giao bán sản phẩm',
      'Tình hình giao bán sản phẩm'
    ]
  },
  {
    title: 'Kiểm tra chất lượng',
    icon: 'icon-sidebar icon-quality',
    hasChild: true,
    children: ['Yêu cầu kiểm tra', 'Phiếu kiểm tra', 'Tiêu chuẩn']
  },
  {
    title: 'Kho vật tư',
    icon: 'icon-sidebar icon-warehouse',
    hasChild: true,
    children: ['Đề nghị kho cấp vật tư', 'Nhập kho', 'Xuất kho', 'Điều chuyển', 'Tồn kho đầu kỳ']
  },
  {
    title: 'Giao việc',
    icon: 'icon-sidebar icon-task',
    hasChild: true,
    children: ['Phiếu giao việc công đoạn', 'Tình hình giao việc']
  },

  { title: 'Truy xuất nguồn gốc', icon: 'icon-sidebar icon-trace' },
  { type: 'divider' },
  { title: 'Báo cáo', icon: 'icon-sidebar icon-report' },
  { type: 'divider' },
  {
    title: 'Sản phẩm, NVL',
    icon: 'icon-sidebar icon-product',
    hasChild: true,
    children: ['Vật tư hàng hóa',
      'Nhóm vật tư hàng hóa',
      'Định mức nguyên vật liệu',
      'Nguyên vật liệu thay thế'
    ]
  },
  {
    title: 'Quy trình sản xuất',
    icon: 'icon-sidebar icon-process',
    hasChild: true,
    children: ['Công đoạn', 'Trình tự sản xuất']
  },
  {
    title: 'Năng lực sản xuất',
    icon: 'icon-sidebar icon-capacity',
    hasChild: true,
    children: ['Tổ sản xuất', 'Máy móc', 'Nhóm năng lực']
  },

  { title: 'Danh mục khác', icon: 'icon-sidebar icon-category', isArrowRight: true },
  { title: 'Thiết lập', icon: 'icon-sidebar icon-setting', isArrowRight: true },
]
</script>

<template>
  <aside class="sidebar" :class="{ 'collapsed': isCollapsed }">
    <nav class="sidebar-body">
      <ul class="menu-list">
        <template v-for="(item, index) in menuItems">

          <li v-if="item.type === 'divider'" :key="'divider-' + index" class="divider" role="separator"></li>

          <li v-else :key="'item-' + index" class="menu-item">
            <div class="item-content"
              :class="{ 'active-bg': activeItemId === item.title || (item.children && item.children.includes(activeItemId)) }"
              @click="handleMenuClick(item)">
              <div class="icon-box"><i :class="item.icon"></i></div>
              <span v-show="!isCollapsed" class="menu-text">{{ item.title }}</span>

              <div v-if="!isCollapsed && (item.hasChild || item.isArrowRight)" class="arrow-wrap">
                <i class="arrow-draw"
                  :class="[item.isArrowRight ? 'right' : (openMenus.includes(item.title) ? 'up' : 'down')]"></i>
              </div>
            </div>

            <ul v-if="!isCollapsed && item.children && openMenus.includes(item.title)" class="sub-menu">
              <li v-for="child in item.children" :key="child" class="sub-item"
                :class="{ 'active-child-bg': activeItemId === child }" @click.stop="activeItemId = child">
                <span class="sub-text">{{ child }}</span>
              </li>
            </ul>
          </li>
        </template>
      </ul>

      <footer class="sidebar-footer" @click="toggleSidebar">
        <div class="footer-inner">
          <div class="toggle-rect">
            <i :class="['icon-shift', isCollapsed ? 'icon-open' : 'icon-shink']"></i>
          </div>
          <span v-show="!isCollapsed" class="footer-text">Thu gọn</span>
        </div>
      </footer>
    </nav>
  </aside>
</template>

<style scoped>
.sidebar {
  width: 230px;
  height: 100%;
  background-color: #111827;
  color: #9ca3af;
  display: flex;
  flex-direction: column;
  transition: width 0.2s ease;
  overflow: hidden;
}

.sidebar.collapsed {
  width: 64px;
}

.sidebar-body {
  flex: 1;
  overflow-y: auto;
  overflow-x: hidden;
  display: flex;
  flex-direction: column;
}

/* Scrollbar mỏng */
.sidebar-body::-webkit-scrollbar {
  width: 4px;
}

.sidebar-body::-webkit-scrollbar-thumb {
  background: #3f444d;
  border-radius: 2px;
}

.menu-list {
  list-style: none;
  padding: 0;
  margin: 0;
}

.active-bg {
  background-color: #009b71 !important;
  color: #fff !important;
}

.active-child-bg {
  background-color: #4B5563 !important;
  color: #fff !important;
}

.item-content {
  height: 44px;
  display: flex;
  align-items: center;
  padding: 0 16px;
  cursor: pointer;
  flex-shrink: 0;
}

.item-content:hover:not(.active-bg) {
  background-color: #383f4d;
  color: #fff;
}

.arrow-wrap {
  margin-left: auto;
  display: flex;
  align-items: center;
}

.arrow-draw {
  width: 6px;
  height: 6px;
  border-right: 2px solid currentColor;
  border-bottom: 2px solid currentColor;
  opacity: 0.8;
  transition: transform 0.2s;
}

.arrow-draw.down {
  transform: rotate(45deg);
  margin-bottom: 2px;
}

.arrow-draw.up {
  transform: rotate(-135deg);
  margin-top: 4px;
}

.arrow-draw.right {
  transform: rotate(-45deg);
}

.arrow-draw.left {
  transform: rotate(135deg);
}

.arrow-draw.small {
  width: 5px;
  height: 5px;
  border-width: 1.5px;
  margin-left: auto;
}

.sidebar-footer {
  height: 48px;
  border-top: 1px solid #3f444d;
  background-color: #111827;
  cursor: pointer;
  margin-top: auto;
  flex-shrink: 0;
}

/* NÚT THU GỌN CĂN GIỮA */
.footer-inner {
  display: flex;
  align-items: center;
  justify-content: center;
  /* Căn giữa */
  height: 100%;
  width: 100%;
}

.footer-inner:hover {
  background-color: #383f4d;
  color: #fff;
}

.toggle-rect {
  width: 18px;
  height: 14px;
  border: 1.5px solid currentColor;
  border-radius: 2px;
  margin-right: 8px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.collapsed .toggle-rect {
  margin-right: 0;
}

.icon-box {
  width: 24px;
  margin-right: 12px;
  flex-shrink: 0;
  text-align: center;
}

.collapsed .icon-box {
  margin-right: 0;
}

.menu-text {
  font-size: 14px;
  white-space: nowrap;
  flex: 1;
}

.divider {
  height: 1px;
  background-color: #3f444d;
  margin: 10px 16px;
  flex-shrink: 0;
}

.sub-menu {
  background-color: #2a313d;
  list-style: none;
  padding: 0;
}

.sub-item {
  height: 40px;
  display: flex;
  align-items: center;
  padding: 0 16px 0 52px;
  font-size: 13px;
  color: #abb4c4;
  cursor: pointer;
  flex-shrink: 0;
}

.sub-item:hover:not(.active-bg) {
  background-color: #383f4d;
  color: #fff;
}

.toggle-rect {
  border: none !important;
  /* Bỏ viền 1.5px cũ */
  width: 20px;
  height: 20px;
  margin-right: 8px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.collapsed .toggle-rect {
  margin-right: 0;
}
</style>