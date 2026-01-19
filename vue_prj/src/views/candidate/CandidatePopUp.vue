<script setup>
    import { ref, reactive, watch } from 'vue';
    import { candidateService } from '@/services/candidate_process';
    import Toast from '@/conpoments/Toast.vue';

    // 1. Khai báo Props
    const props = defineProps({
        show: {
            type: Boolean,
            default: false
        },
        type: {
            type: String,
            default: 'add' // 'add' hoặc 'edit'
        },
        initialData: {
            type: Object,
            default: null
        }
    });

    // 2. Khai báo Emits và Refs
    const emit = defineEmits(['close', 'save']);
    const toastRef = ref(null);
    const fileInput = ref(null);

    // 3. Hàm tạo cấu trúc dữ liệu mặc định (Tránh lỗi undefined cho các mảng)
    const getEmptyFormData = () => ({
        fullName: '',
        birthDate: '',
        gender: '',
        area: '',
        phone: '',
        email: '',
        address: '',
        education: [{ level: '', school: '', major: '' }],
        applyDate: new Date().toLocaleDateString('vi-VN'), // Mặc định ngày hiện tại
        source: '',
        recruiter: 'Đinh Nga QTHT',
        collaborator: '',
        talentPool: false,
        referrers: [], 
        lastCompany: '', 
        experiences: [{ company: '', startDate: '', endDate: '', position: '', description: '' }]
    });

    // Khởi tạo formData (Sử dụng reactive để giữ tham chiếu đồng bộ với template)
    const formData = reactive(getEmptyFormData());

    // 4. Load dữ liệu khi chỉnh sửa
    // Khi props.initialData thay đổi (từ cha truyền vào), cập nhật formData
    watch(() => props.initialData, (newVal) => {
        if (newVal && props.type === 'edit') {
            // Sao chép sâu dữ liệu để tránh chỉnh sửa trực tiếp vào danh sách gốc khi chưa lưu
            const clone = JSON.parse(JSON.stringify(newVal));
            Object.assign(formData, clone);
        } else {
            // Nếu là 'add', reset về trắng
            Object.assign(formData, getEmptyFormData());
        }
    }, { immediate: true, deep: true });

    // 5. Các hàm xử lý giao diện
    const closePopup = () => {
        emit('close');
    };

    const triggerFileUpload = () => fileInput.value.click();

    const addEducation = () => formData.education.push({ level: '', school: '', major: '' });
    const addExperience = () => formData.experiences.push({ company: '', startDate: '', endDate: '', position: '', description: '' });
    const addReferrer = () => formData.referrers.push({ name: '' });

    // 6. Hàm Lưu dữ liệu (Xử lý cả Add và Edit)
    const saveCandidate = () => {
        // Validate dữ liệu
        let check = candidateService.validateData(formData);
        if (check.valid === false) {
            toastRef.value.show(check.message, 'error');
            return;
        }

        // Tạo object để lưu (Giữ nguyên ID nếu là Edit, tạo mới nếu là Add)
        const candidateToSave = {
            ...JSON.parse(JSON.stringify(formData)),
            id: props.type === 'edit' ? formData.id : Date.now(),
            updatedAt: new Date().toISOString()
        };

        try {
            const storageKey = 'candidate_data';
            let existingCandidates = JSON.parse(localStorage.getItem(storageKey)) || [];

            if (props.type === 'edit') {
                // Cập nhật trong danh sách cũ
                const index = existingCandidates.findIndex(c => c.id === candidateToSave.id);
                if (index !== -1) {
                    existingCandidates[index] = candidateToSave;
                }
            } else {
                // Thêm mới vào đầu
                existingCandidates.unshift(candidateToSave);
            }

            // Lưu vào Storage
            localStorage.setItem(storageKey, JSON.stringify(existingCandidates));
            
            // Gửi thông báo cho Component Cha
            emit('save', candidateToSave);
            toastRef.value.show(props.type === 'edit' ? "Cập nhật thành công!" : "Lưu ứng viên thành công!", "success");

            setTimeout(() => {
                closePopup();
            }, 800);

        } catch (error) {
            console.error("Lỗi Storage:", error);
            toastRef.value.show("Đã có lỗi xảy ra khi lưu!", "error");
        }
    };
</script>

<template>
  <div v-if="show" id="candidatePopup" class="popup-overlay">
    <div class="popup">
        <Toast ref="toastRef" />
        <div class="popup-header">

            <!-- v-if cho type để hiển thị tiêu đề phù hợp -->
                <h3 v-if="type === 'add'" class="text-bold fz-20">Thêm ứng viên</h3>
                <h3 v-else-if="type === 'edit'" class="text-bold fz-20">Cập nhật ứng viên</h3>

            <span class="popup-close cursor-pointer" @click="closePopup">✕</span>
        </div>

        <form id="candidateForm" class="popup-body" @submit.prevent>
            <div class="cv-upload-container mb-24">
            <div class="cv-upload-area display-flex flex-direction-column align-items-center justify-content-center" @click="triggerFileUpload">
                <p class="cv-upload-text text-blue">Kéo thả hoặc bấm vào đây để tải CV lên</p>
                <p class="cv-upload-subtext">Chấp nhận file .doc, .docx, .pdf, .jpg, .jpeg, .png (Dung lượng &lt; hơn 15 Mb)</p>
                <input type="file" ref="fileInput" hidden>
            </div>
            </div>

            <div class="header-info-wrapper display-flex">
            <div class="left-header-popup">
                <div class="avatar-circle">
                <span class="fz-14 text-gray">Ảnh</span>
                </div>
            </div>

            <div class="right-header-popup flex-1">
                <div class="form-group mb-12">
                <label>Họ và tên <span class="text-red">*</span></label>
                <input v-model="formData.fullName" class="input" placeholder="Nhập họ và tên">
                </div>

                <div class="form-row mb-12">
                <div class="col-6">
                    <label>Ngày sinh <span class="text-gray fz-12">(Ngày tháng năm)</span> <i class="icon-down"></i></label>
                    <div class="input-with-icon">
                    <input v-model="formData.birthDate" class="input" placeholder="dd/MM/yyyy">
                    <i class="icon-calendar"></i>
                    </div>
                </div>
                <div class="col-6">
                    <label>Giới tính</label>
                    <select v-model="formData.gender" class="input">
                    <option value="">Chọn giới tính</option>
                    <option>Nam</option>
                    <option>Nữ</option>
                    </select>
                </div>
                </div>

                <div class="form-group mb-12">
                <label>Khu vực</label>
                <div class="display-flex">
                    <select v-model="formData.area" class="input flex-1 no-radius-right">
                    <option value="">Chọn giá trị</option>
                    <option>Hà Nội</option>
                    <option>TP. HCM</option>
                    </select>
                    <button type="button" class="btn-more-options">···</button>
                </div>
                </div>

                <div class="form-row mb-12">
                <div class="col-6">
                    <label>Số điện thoại</label>
                    <input v-model="formData.phone" class="input" placeholder="Nhập số điện thoại">
                </div>
                <div class="col-6">
                    <label>Email</label>
                    <input v-model="formData.email" class="input" placeholder="Nhập Email">
                </div>
                </div>

                <div class="form-group mb-24">
                <label>Địa chỉ</label>
                <input v-model="formData.address" class="input" placeholder="Nhập địa chỉ">
                </div>

                <div class="section-title-bold mb-16">HỌC VẤN</div>
                <div v-for="(edu, index) in formData.education" :key="index" class="education-block mb-12">
                <div class="edu-row display-flex align-items-center mb-8">
                    <span class="edu-dot">•</span>
                    <label class="edu-label">Trình độ đào tạo</label>
                    <div class="input-combine flex-1">
                    <input v-model="edu.level" placeholder="Nhập trình độ đào tạo">
                    <div class="input-combine-icons">
                        <span class="icon-blue-plus">+</span>
                        <i class="icon-down-small"></i>
                    </div>
                    </div>
                </div>
                <div class="edu-row display-flex align-items-center mb-8">
                    <span class="edu-dot">•</span>
                    <label class="edu-label">Nơi đào tạo</label>
                    <div class="input-combine flex-1">
                    <input v-model="edu.school" placeholder="Nhập nơi đào tạo">
                    <div class="input-combine-icons">
                        <span class="icon-blue-plus">+</span>
                        <i class="icon-down-small"></i>
                    </div>
                    </div>
                </div>
                <div class="edu-row display-flex align-items-center">
                    <span class="edu-dot">•</span>
                    <label class="edu-label">Chuyên ngành</label>
                    <div class="input-combine flex-1">
                    <input v-model="edu.major" placeholder="Nhập chuyên ngành">
                    <div class="input-combine-icons">
                        <span class="icon-blue-plus">+</span>
                        <i class="icon-down-small"></i>
                    </div>
                    </div>
                </div>
                </div>

                <button type="button" class="btn-link-blue mb-24" @click="addEducation">
                <span class="fz-18 mr-4">+</span> Thêm học vấn
                </button>

                <div class="form-row mb-12">
                <div class="col-6">
                    <label>Ngày ứng tuyển <span class="text-red">*</span></label>
                    <div class="input-with-icon">
                    <input v-model="formData.applyDate" class="input">
                    <i class="icon-calendar"></i>
                    </div>
                </div>
                <div class="col-6">
                    <label>Nguồn ứng viên</label>
                    <select v-model="formData.source" class="input">
                    <option value="">Chọn nguồn ứng viên</option>
                    <option>Facebook</option>
                    <option>Website</option>
                    </select>
                </div>
                </div>

                <div class="form-row mb-16">
                <div class="col-6">
                    <label>Nhân sự khai thác</label>
                    <select v-model="formData.recruiter" class="input">
                    <option>Đinh Nga QTHT</option>
                    </select>
                </div>
                <div class="col-6">
                    <label>Cộng tác viên</label>
                    <select v-model="formData.collaborator" class="input">
                    <option value="">Chọn cộng tác viên</option>
                    </select>
                </div>
                </div>

                <div class="checkbox-row mb-12">
                <input type="checkbox" id="talentCheck" v-model="formData.talentPool">
                <label for="talentCheck" class="fz-14">Thêm nhanh người tham chiếu vào kho ứng viên</label>
                </div>

                <button type="button" class="btn-link-blue mb-16" @click="addReferrer">
                <span class="fz-18 mr-4">+</span> Thêm người giới thiệu
                </button>

                <div class="form-group mb-16">
                <label>Nơi làm việc gần đây</label>
                <input v-model="formData.lastCompany" class="input" placeholder="Nhập nơi làm việc gần đây">
                </div>

                <button type="button" class="btn-link-blue mb-16" @click="addExperience">
                <span class="fz-18 mr-4">+</span> Thêm kinh nghiệm làm việc
                </button>

                <div v-for="(exp, index) in formData.experiences" :key="index" class="experience-block">
                <div class="form-group mb-12">
                    <label>Nơi làm việc</label>
                    <input v-model="exp.company" class="input" placeholder="Nhập nơi làm việc">
                </div>
                <div class="form-group mb-12">
                    <label>Thời gian</label>
                    <div class="display-flex align-items-center">
                    <div class="input-with-icon flex-1">
                        <input v-model="exp.startDate" class="input" placeholder="MM/yyyy">
                        <i class="icon-calendar"></i>
                    </div>
                    <span class="mh-8">-</span>
                    <div class="input-with-icon flex-1">
                        <input v-model="exp.endDate" class="input" placeholder="MM/yyyy">
                        <i class="icon-calendar"></i>
                    </div>
                    </div>
                </div>
                <div class="form-group mb-12">
                    <label>Vị trí công việc</label>
                    <input v-model="exp.position" class="input" placeholder="Nhập vị trí công việc">
                </div>
                <div class="form-group mb-12">
                    <label>Mô tả công việc</label>
                    <textarea v-model="exp.description" class="input job-decri" placeholder="Nhập mô tả công việc"></textarea>
                </div>
                </div>

            </div>
            </div>
      </form>

      <div class="popup-footer">
        <button type="button" class="btn-cancel" @click="closePopup">Hủy</button>
        <button type="button" class="btn-save" @click="saveCandidate">Lưu</button>
      </div>
    </div>
  </div>
</template>

<style scoped>
    .mb-8  { margin-bottom: 8px; }
    .mb-12 { margin-bottom: 12px; }
    .mb-16 { margin-bottom: 16px; }
    .mb-24 { margin-bottom: 24px; }

    /* Các class bổ trợ khác đã dùng trong template */
    .cursor-pointer { cursor: pointer; }
    .text-red { color: #ef4444; }
    .text-gray { color: #9ca3af; }

    .popup-overlay {
        position: fixed;
        top: 0; left: 0; width: 100%; height: 100%;
        background: rgba(0,0,0,0.4);
        display: flex; justify-content: center; align-items: center;
        z-index: 1000;
    }

    .popup {
        background: #fff;
        width: 550px;
        max-height: 90vh;
        border-radius: 8px;
        display: flex; flex-direction: column;
        box-shadow: 0 4px 20px rgba(0,0,0,0.15);
    }
    .popup-header {
        padding: 20px 24px;
        display: flex; justify-content: space-between; align-items: center;
    }
    .popup-body {
        padding: 0 24px 24px;
        overflow-y: auto;
    }
    .cv-upload-area {
        border: 1px dashed #d1d5db;
        padding: 24px;
        border-radius: 4px;
        cursor: pointer;
        text-align: center;
    }
    .text-blue { color: #2563eb; }
    .avatar-circle {
        width: 80px; height: 80px;
        border: 1px dashed #d1d5db;
        border-radius: 50%;
        display: flex; justify-content: center; align-items: center;
        margin-right: 20px;
    }
    .input, select, textarea {
        width: 100%;
        padding: 8px 12px;
        border: 1px solid #d1d5db;
        border-radius: 4px;
        font-size: 14px;
    }
    .input-with-icon {
        position: relative;
    }
    .icon-calendar {
        position: absolute;
        right: 10px; top: 50%;
        transform: translateY(-50%);
        width: 16px; height: 16px;
        background: url('data:image/svg+xml;utf8,<svg xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24" stroke="gray"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z"/></svg>') no-repeat center;
    }

    .section-title-bold {
        font-weight: 700;
        font-size: 15px;
        color: #374151;
    }
    .btn-link-blue {
        background: none; border: none;
        color: #2563eb; font-weight: 500;
        padding: 0; cursor: pointer;
        display: flex; align-items: center;
    }
    .input-combine {
        position: relative;
        border: 1px solid #d1d5db;
        border-radius: 4px;
        display: flex;
    }
    .input-combine input {
        border: none; flex: 1; padding: 8px; outline: none;
    }
    .input-combine-icons {
        display: flex; align-items: center; padding-right: 8px;
    }

    .icon-blue-plus { color: #2563eb; font-weight: bold; margin-right: 8px; cursor: pointer; }
    .edu-label { width: 140px; font-size: 14px; }
    .edu-dot { margin-right: 8px; color: #9ca3af; }
    .job-decri { min-height: 80px; resize: vertical; }
    .popup-footer {
        padding: 16px 24px;
        border-top: 1px solid #e5e7eb;
        display: flex; justify-content: flex-end;
    }

    .btn-cancel {
        padding: 8px 24px;
        border: 1px solid transparent; /* Viền trong suốt (vẫn giữ kích thước nhưng không nhìn thấy) */
        background: transparent;
        border-radius: 4px;
        cursor: pointer;
        color: #666;
        transition: all 0.2s ease;   /* Hiệu ứng mượt mà */
    }
    .btn-save {
        padding: 8px 24px; background: #3b82f6;
        color: #fff; border: none; border-radius: 4px; cursor: pointer;
    }
    .btn-save:hover { background: #2563eb; }

    .mh-8 { margin: 0 8px; }
    .no-radius-right { border-top-right-radius: 0; border-bottom-right-radius: 0; }
    
    .btn-more-options {
        border: 1px solid #d1d5db; border-left: none;
        background: #f9fafb; padding: 0 10px;
        border-top-right-radius: 4px; border-bottom-right-radius: 4px;
    }
</style>