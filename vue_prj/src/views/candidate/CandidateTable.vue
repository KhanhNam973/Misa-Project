<script setup>
    import { ref, onMounted, onUnmounted, computed } from 'vue';
    import { candidateService } from '@/services/candidate_process';
    import CandidateAvatar from './CandidateAvatar.vue';
    import CandidatePopUp from './CandidatePopUp.vue';

    const candidates = ref([]);
    const searchQuery = ref('');
    const pageSize = ref(25); 
    const candidateSelected=ref(null)

    const isFormPopupVisible = ref(false);
    const typeOfForm = ref('add');
    const idEditingCandidate = ref(null);

    // Key dùng để lưu trữ vào LocalStorage cho độ rộng cột
    const STORAGE_KEY = 'table_column_widths';

    // Hàm mở form
    const openCandidateForm = () => {
        typeOfForm.value = 'add';
        candidateSelected.value = null; // Reset form trắng
        idEditingCandidate.value = null;
        isFormPopupVisible.value = true;
    };

    // Hàm xử lý bấm nút Edit ứng viên
    const OpenEditForm = (item) => {
        typeOfForm.value = 'edit';
        idEditingCandidate.value = item.id;
        candidateSelected.value = { ...item }; // Copy dữ liệu để tránh tham chiếu trực tiếp
        isFormPopupVisible.value = true;
    };

    // Định dạng trình độ đào tạo
    const formatEducation = (eduArray) => {
        if (!eduArray || eduArray.length === 0) return '--';
        const firstEdu = eduArray[0];
        const parts = [];
        if (firstEdu.level.trim()) parts.push(firstEdu.level.trim());
        if (firstEdu.school.trim()) parts.push(firstEdu.school.trim());
        return parts.length > 0 ? parts.join(' - ') : '--';
    };

    // Lọc danh sách ứng viên
    const filteredCandidates = computed(() => {
        const query = searchQuery.value.trim();
        if (!query) return candidates.value;
        return candidates.value.filter(item => {
            return (item.fullName || '').includes(query) || 
                   (item.email || '').includes(query) || 
                   (item.phone || '').includes(query);
        });
    });

    const totalRecords = computed(() => filteredCandidates.value.length);
    const rangeInfo = computed(() => {
        if (totalRecords.value === 0) return '0 - 0';
        const end = Math.min(pageSize.value, totalRecords.value);
        return `1 - ${end}`;
    });

    const handleSaveCandidate = () => {
        // Gọi lại hàm lấy dữ liệu từ service để làm mới (refresh) mảng candidates
        candidates.value = candidateService.getAll() || [];
    };

    onMounted(() => {
        candidates.value = candidateService.getAll() || [];
        applySavedWidths();
    });

    // Resize Column Logic
    const applySavedWidths = () => {
        const savedWidths = JSON.parse(localStorage.getItem(STORAGE_KEY) || '{}');
        const tableHeaders = document.querySelectorAll('.main-table thead th');
        tableHeaders.forEach(th => {
            const colId = th.getAttribute('data-col');
            if (colId && savedWidths[colId]) {
                th.style.width = savedWidths[colId];
                th.style.minWidth = savedWidths[colId];
            }
        });
    };

    const initResize = (e) => {
        const th = e.target.parentElement;
        const colId = th.getAttribute('data-col');
        const startX = e.pageX;
        const startWidth = th.offsetWidth;

        document.body.style.userSelect = 'none';
        document.body.style.cursor = 'col-resize';

        const onMouseMove = (moveEvent) => {
            const newWidth = startWidth + (moveEvent.pageX - startX);
            if (newWidth > 60) { 
                th.style.width = newWidth + 'px';
                th.style.minWidth = newWidth + 'px';
            }
        };

        const onMouseUp = () => {
            if (colId) {
                const savedWidths = JSON.parse(localStorage.getItem(STORAGE_KEY) || '{}');
                savedWidths[colId] = th.style.width;
                localStorage.setItem(STORAGE_KEY, JSON.stringify(savedWidths));
            }
            document.body.style.userSelect = 'auto';
            document.body.style.cursor = 'default';
            document.removeEventListener('mousemove', onMouseMove);
            document.removeEventListener('mouseup', onMouseUp);
        };

        document.addEventListener('mousemove', onMouseMove);
        document.addEventListener('mouseup', onMouseUp);
    };
</script>

<template>
    <div class="candidate-app">
        <div class="candidate-header-wrapper">
            <div class="display-flex justify-content-between align-items-center mb-16">
                <h2 class="text-bold m-0">Ứng viên</h2>
                <div class="btn-group">
                    <button class="btn btn-primary btn-add-main" @click="openCandidateForm"> 
                        <i class="icon icon-add mr-8 fz-18"></i>Thêm ứng viên
                    </button>
                    <button class="btn btn-primary btn-add-arrow"><i class="icon icon-add-more-candidate"></i></button>
                </div>
            </div>

            <CandidatePopUp
                :show="isFormPopupVisible" 
                :type="typeOfForm"
                :initialData="candidateSelected" 
                @close="isFormPopupVisible = false"
                @save="handleSaveCandidate"
            />

            <div class="card mb-16 display-flex justify-content-between align-items-center p-12 shadow-sm">
                <div class="search-input-wrapper">
                    <button type="button" class="btn-ai-search">
                        <i class="icon icon-AI"></i>
                    </button>
                    <input v-model="searchQuery" class="input-find-candidate" placeholder="Tìm kiếm hoặc nhờ AI trợ giúp">
                </div>
                <div class="display-flex align-items-center">
                    <button class="btn btn-outline mr-8"><i class="icon icon-filter"></i></button>
                    <button class="btn btn-outline mr-8"><i class="icon icon-deport"></i></button>
                    <button class="btn btn-outline mr-8"><i class="icon icon-activity"></i></button>
                    <button class="btn btn-outline"><i class="icon icon-change-filter"></i></button>
                </div>
            </div>
        </div>

        <div class="table-container">
            <div class="table-wrapper">
                <table class="main-table">
                    <thead>
                        <tr>
                            <th width="45" class="col-check" data-col="check"><input type="checkbox"></th>
                            <th style="width: 150px" data-col="phone">Số điện thoại <div class="resizer" @mousedown="initResize"></div></th>
                            <th style="width: 180px" data-col="source">Nguồn ứng viên <div class="resizer" @mousedown="initResize"></div></th>
                            <th style="width: 250px" data-col="name">Họ và tên <div class="resizer" @mousedown="initResize"></div></th>
                            <th style="width: 220px" data-col="email">Email <div class="resizer" @mousedown="initResize"></div></th>
                            <th style="width: 200px" data-col="campaign">Chiến dịch tuyển dụng <div class="resizer" @mousedown="initResize"></div></th>
                            <th style="width: 180px" data-col="position">Vị trí tuyển dụng <div class="resizer" @mousedown="initResize"></div></th>
                            <th style="width: 180px" data-col="jobpost">Tin tuyển dụng <div class="resizer" @mousedown="initResize"></div></th>
                            <th style="width: 150px" data-col="round">Vòng tuyển dụng <div class="resizer" @mousedown="initResize"></div></th>
                            <th style="width: 120px" data-col="rating">Đánh giá <div class="resizer" @mousedown="initResize"></div></th>
                            <th style="width: 150px" data-col="date">Ngày ứng tuyển <div class="resizer" @mousedown="initResize"></div></th>
                            <th style="width: 180px" data-col="edu">Trình độ đào tạo <div class="resizer" @mousedown="initResize"></div></th>
                            <th style="width: 150px" data-col="pool">Thuộc kho tiềm năng<div class="resizer" @mousedown="initResize"></div></th>
                            <th style="width: 180px" data-col="area">Khu vực <div class="resizer" @mousedown="initResize"></div></th>
                            <th style="width: 180px" data-col="recruiter">Nhân sự khai thác <div class="resizer" @mousedown="initResize"></div></th>
                            <th style="width: 180px" data-col="profilefit">Phù hợp chân dung <div class="resizer" @mousedown="initResize"></div></th>
                            <th style="width: 180px" data-col="usingunit">Đơn vị sử dụng <div class="resizer" @mousedown="initResize"></div></th>
                            <th style="width: 180px" data-col="introducer">Người giới thiệu <div class="resizer" @mousedown="initResize"></div></th>
                            <th style="width: 180px" data-col="lastcompany">Nơi làm việc gần đây <div class="resizer" @mousedown="initResize"></div></th>
                            <th class="sticky-action-column header-blank"></th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr v-for="item in filteredCandidates" :key="item.id" class="candidate-row">
                            <td class="col-check"><input type="checkbox"></td>
                            <td>{{ item.phone || '--' }}</td>
                            <td>{{ item.source || '--' }}</td>
                            <td><CandidateAvatar :fullName="item.fullName" :id="item.id" /></td>
                            <td>{{ item.email || '--' }}</td>
                            <td>{{ item.campaign || '--' }}</td>
                            <td>{{ item.position || '--' }}</td>
                            <td>{{ item.jobPost || '--' }}</td>
                            <td>{{ item.round || '--' }}</td>
                            <td>
                                <div class="rating-svg">
                                    <svg v-for="i in 5" :key="i" viewBox="0 0 24 24" class="star" :class="{ active: i <= (Number(item.rating) || 0) }">
                                        <path d="M12 17.27L18.18 21l-1.64-7.03L22 9.24l-7.19-.61L12 2 9.19 8.63 2 9.24l5.46 4.73L5.82 21z"/>
                                    </svg>
                                </div>
                            </td>
                            <td>{{ item.applyDate || '--' }}</td>
                            <td>{{ formatEducation(item.education) }}</td>
                            <td >
                                <span v-if="item.talentPool" class="text-success">CÓ</span>
                                <span v-else>--</span>
                            </td>
                            <td>{{ item.area || '--' }}</td>
                            <td>{{ item.recruiter || '--' }}</td>
                            <td>{{ item.profileFit || '--' }}</td>
                            <td>{{ item.usingUnit || '--' }}</td>
                            <td>{{ item.introducer || '--' }}</td>
                            <td>{{ item.lastCompany || '--' }}</td>
                            <td class="sticky-action-column">
                                <div class="action-overlay">
                                    <button class="btn-edit-float" @click.stop="OpenEditForm(item)">
                                        <i class="icon-edit-candidate"></i>
                                    </button>
                                </div>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </div>
        </div>

        <div class="footer">
            <div class="footer-left">Tổng: <strong class="text-bold">{{ totalRecords }}</strong> bản ghi</div>
            <div class="footer-right">
                <div class="pagination-group">
                    <span class="label">Số bản ghi/trang:</span>
                    <select v-model="pageSize" class="select-page-size">
                        <option :value="25">25</option>
                        <option :value="50">50</option>
                    </select>
                </div>
                <span class="range-info">{{ rangeInfo }} bản ghi</span>
            </div>
        </div>
    </div>
</template>

<style scoped>
    /* ================= ROOT ================= */
    .candidate-app {
        display: flex;
        flex-direction: column;
        padding: 16px;
        background-color: #f3f4f6;
    }

    /* ================= SEARCH & FILTERS ================= */
    .search-input-wrapper {
        background: #fff;
        border: 1px solid #d1d5db;
        border-radius: 6px;
        padding: 6px 12px;
        display: flex;
        align-items: center;
        width: 300px;
        height: 32px;
    }

    .input-find-candidate {
        border: none;
        outline: none;
        margin-left: 12px;
        width: 100%;
        font-size: 14px;
        padding-left: 24px;
    }

    .btn-ai-search {
        background: linear-gradient(135deg, #2B59FF 0%, #5AC8FA 100%);
        border-radius: 50%;
        border: none;
        width: 24px;
        height: 24px;
        display: flex;
        align-items: center;
        justify-content: center;
        cursor: pointer;
    }

    /* ================= TABLE CORE ================= */
    .table-container {
        background: #fff;
        border: 1px solid #e5e7eb;
        border-radius: 4px;
        overflow: hidden;
    }

    .table-wrapper {
        height: 500px;
        overflow: auto;
        position: relative;
    }

    .main-table {
        width: 100%;
        border-collapse: separate;
        border-spacing: 0;
        table-layout: fixed;
    }

    .main-table thead th {
        position: sticky;
        top: 0;
        background: #f9fafb;
        z-index: 10;
        padding: 14px 12px;
        font-size: 14px;
        font-weight: 600;
        color: #111827;
        border-bottom: 1px solid #e5e7eb;
        white-space: nowrap;
        text-align: left;
    }

    .main-table tbody td {
        padding: 12px;
        border-bottom: 1px solid #f3f4f6;
        font-size: 14px;
        color: #374151;
        white-space: nowrap;
        overflow: hidden;
        text-overflow: ellipsis;
        background-color: #fff;
    }

    /* ================= STICKY ACTION COLUMN ================= */
    .sticky-action-column {
        position: sticky;
        right: 0;
        width: 50px;
        min-width: 50px;
        z-index: 15;
        background-color: #fff;
        border-left: 1px solid #f3f4f6;
        padding: 0 !important;
    }

    /* Header trống phía trên cột hành động */
    .header-blank {
        z-index: 20;
        background: #f9fafb !important;
    }

    /* ================= HOVER EFFECTS ================= */
    .candidate-row:hover td {
        background-color: #f0f7ff !important;
    }
    
    .candidate-row:hover .sticky-action-column {
        background-color: #f0f7ff !important;
    }

    .candidate-row:hover .btn-edit-float {
        opacity: 1;
        visibility: visible;
    }

    /* ================= ACTION BUTTON & ICON ================= */
    .action-overlay {
        display: flex;
        align-items: center;
        justify-content: center;
        height: 100%;
    }

    .btn-edit-float {
        width: 32px;
        height: 32px;
        background: transparent; 
        border: none;             
        border-radius: 4px;
        cursor: pointer;
        display: flex;
        align-items: center;
        justify-content: center;
        opacity: 0;
        visibility: hidden;
        transition: all 0.2s;
        box-shadow: none;
    }

    .icon-edit-candidate {
        width: 16px;
        height: 16px;
        background-color: #6b7280;
        mask: url('/src/assets/icons/ICON.svg') no-repeat;
        mask-position: -182px -658px;
    }

    /* Hiệu ứng khi di chuột trực tiếp vào nút */
    .btn-edit-float:hover .icon-edit-candidate {
        background-color: #2563eb;
    }

    /* ================= UTILS ================= */
    .resizer {
        position: absolute;
        right: 0;
        top: 0;
        width: 4px;
        height: 100%;
        cursor: col-resize;
        z-index: 11;
    }

    .resizer:hover {
        background-color: #2563eb;
    }

    .rating-svg {
        display: flex;
    }

    .star {
        width: 18px;
        fill: #e5e7eb;
    }

    .star.active {
        fill: #f6b024;
    }

    .footer {
        background: #fff;
        padding: 0 24px;
        border: 1px solid #e5e7eb;
        height: 52px;
        display: flex;
        justify-content: space-between;
        align-items: center;
        font-size: 14px;
        white-space: nowrap;
}

    .footer-left {
        display: flex;
        align-items: center;
    }

    .footer-right {
        display: flex;
        align-items: center;
    }

    /* Đưa cụm chọn số bản ghi về 1 dòng */
    .pagination-group {
        display: flex;
        align-items: center;
    }

    .select-page-size {
        width: 60px;
        margin: 0 8px;
        padding: 4px;
        border: 1px solid #d1d5db;
        border-radius: 4px;
        outline: none;
        cursor: pointer;
    }

    /* Thông tin dải bản ghi*/
    .range-info {
        color: #6b7280;
        margin-left: 8px;
    }

    .text-bold {
        font-weight: 600;
        margin: 0 4px;
    }
</style>