<script setup>
import { ref, reactive, computed, onMounted, onUnmounted, watch } from 'vue';
import { shiftService } from '@/services/shift_service.js';
import Warning from '@/conpoments/Warning.vue';

const showWarning = ref(false);
const warningMessage = ref('');

const props = defineProps({
  mode: { type: String, default: 'add' },
  initialData: Object
});

const isBackendError = ref(false);

const emit = defineEmits(['close', 'save']);

// 1. Khởi tạo Dữ liệu Form
const form = reactive({
  shiftId: null,
  shiftCode: '',
  shiftName: '',
  beginShiftTime: '',
  endShiftTime: '',
  beginBreakTime: '',
  endBreakTime: '',
  description: '',
  inactive: false,
  createdDate: null,
  createdBy: '',
});

const validateForm = () => {
  // 1. Kiểm tra bắt buộc nhập
  if (!form.shiftCode.trim()) {
    warningMessage.value = "Mã ca không được để trống.";
    return false;
  }
  if (!form.shiftName.trim()) {
    warningMessage.value = "Tên ca không được để trống.";
    return false;
  }
  if (!form.beginShiftTime) {
    warningMessage.value = "Giờ vào ca không được để trống.";
    return false;
  }
  if (!form.endShiftTime) {
    warningMessage.value = "Giờ hết ca không được để trống.";
    return false;
  }

  // 2. Kiểm tra độ dài tối đa
  if (form.shiftCode.length > 20) {
    warningMessage.value = "Mã ca tối đa 20 ký tự.";
    return false;
  }
  if (form.shiftName.length > 50) {
    warningMessage.value = "Tên ca tối đa 50 ký tự.";
    return false;
  }

  return true;
};

const localMode = ref(props.mode);

// Tiêu đề modal (Theo ý bạn: Nhân bản vẫn là "Thêm Ca làm việc")
const modalTitle = computed(() => {
  return localMode.value === 'edit' ? 'Sửa Ca làm việc' : 'Thêm Ca làm việc';
});

// Quản lý trạng thái focus/touched để validate
const touched = reactive({
  shiftCode: false,
  shiftName: false,
  beginShiftTime: false,
  endShiftTime: false
});

// 2. Logic cho Custom Time Picker
const activePicker = ref(null);
const timeOptions = [];
for (let i = 0; i < 24; i++) {
  const hour = i.toString().padStart(2, '0');
  timeOptions.push(`${hour}:00`);
  timeOptions.push(`${hour}:30`);
}

const togglePicker = (field) => {
  activePicker.value = activePicker.value === field ? null : field;
  if (activePicker.value) touched[field] = true;
};

const selectTime = (field, value) => {
  form[field] = value;
  activePicker.value = null;
};

const closePickers = (e) => {
  if (!e.target.closest('.m-time-picker-container')) {
    activePicker.value = null;
  }
};

const onInputTime = (e, field) => {
  let val = e.target.value.replace(/[^0-9]/g, '');
  if (val.length > 4) val = val.slice(0, 4);
  if (val.length >= 3) {
    val = val.slice(0, 2) + ':' + val.slice(2);
  }
  form[field] = val;
};

const validateTimeBlur = (field) => {
  touched[field] = true;
  let val = form[field].replace(/[^0-9]/g, '');
  if (!val) return;

  let h = 0, m = 0;
  if (val.length <= 2) {
    h = Math.min(parseInt(val), 23);
  } else {
    h = Math.min(parseInt(val.slice(0, 2)), 23);
    m = Math.min(parseInt(val.slice(2, 4) || 0), 59);
  }
  form[field] = `${h.toString().padStart(2, '0')}:${m.toString().padStart(2, '0')}`;
};

// Hàm xử lý phím tắt
const handleKeyDown = (e) => {
  // ESC: Thoát popup
  if (e.key === 'Escape') {
    e.preventDefault();
    emit('close');
  }
  if (e.ctrlKey || e.metaKey) {
    if (e.shiftKey && e.key.toLowerCase() === 's') {
      e.preventDefault();
      onSave(true);
      console.log("Shortcut: Lưu và Thêm");
    }
    else if (e.key.toLowerCase() === 's') {
      e.preventDefault();
      onSave(false);
      console.log("Shortcut: Lưu");
    }
  }
};

onMounted(() => {
  window.addEventListener('click', closePickers);
  window.addEventListener('keydown', handleKeyDown);
});

onUnmounted(() => {
  window.removeEventListener('click', closePickers);
  window.removeEventListener('keydown', handleKeyDown);
});

// 3. Logic Tính toán và Validate
const getError = (field) => {
  return touched[field] && (!form[field] || form[field].trim() === '');
};

const calculateDuration = (start, end) => {
  if (!start || !end || start.length < 5 || end.length < 5) return "0,00";
  const [sH, sM] = start.split(':').map(Number);
  const [eH, eM] = end.split(':').map(Number);
  let diff = (eH * 60 + eM) - (sH * 60 + sM);
  if (diff < 0) diff += 1440;
  return (diff / 60).toLocaleString('vi-VN', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
};

const workDuration = computed(() => calculateDuration(form.beginShiftTime, form.endShiftTime));
const breakDuration = computed(() => calculateDuration(form.beginBreakTime, form.endBreakTime));

// 4. THE CHỐT: Theo dõi props.initialData để đổ dữ liệu
watch(() => props.initialData, (newVal) => {
  if (newVal) {

    form.shiftId = props.mode === 'edit' ? newVal.shiftId : null;
    form.shiftCode = newVal.shiftCode || '';
    form.shiftName = newVal.shiftName || '';
    form.description = newVal.description || '';
    form.inactive = newVal.inactive || false;
    form.createdDate = newVal.createdDate || null;
    form.createdBy = newVal.createdBy || '';
    const fixTime = (t) => (t && t.length >= 5) ? t.substring(0, 5) : t;
    form.beginShiftTime = fixTime(newVal.beginShiftTime);
    form.endShiftTime = fixTime(newVal.endShiftTime);
    form.beginBreakTime = fixTime(newVal.beginBreakTime);
    form.endBreakTime = fixTime(newVal.endBreakTime);
  } else {
    Object.assign(form, {
      shiftId: null, shiftCode: '', shiftName: '',
      beginShiftTime: '', endShiftTime: '', beginBreakTime: '',
      endBreakTime: '', description: '', inactive: false,
      createdDate: null, createdBy: ''
    });
  }
  Object.keys(touched).forEach(k => touched[k] = false);
}, { immediate: true });


onMounted(() => {
  window.addEventListener('click', closePickers);
});

onUnmounted(() => {
  window.removeEventListener('click', closePickers);
});

// 5. Lưu dữ liệu
// Thêm tham số isAddMore (mặc định là false)
const onSave = async (isAddMore = false) => {
  Object.keys(touched).forEach(k => touched[k] = true);

  if (!validateForm()) {
    isBackendError.value = false;
    showWarning.value = true;
    return;
  }

  try {
    let response;
    if (props.mode === 'edit') {
      response = await shiftService.update(form, workDuration.value, breakDuration.value);
    } else {
      response = await shiftService.postShift(form, workDuration.value, breakDuration.value);
    }

    if (response && (response.status === 200 || response.status === 201)) {
      // 1. Luôn báo cho cha biết là đã lưu thành công để load lại Grid
      emit('save', response.data);

      if (isAddMore) {
        // 2. Nếu là Lưu và Thêm: Reset form và giữ nguyên Modal
        resetForm();
      } else {
        // 3. Nếu là Lưu: Đóng Modal
        emit('close');
      }
    }
  } catch (error) {
    // Giữ nguyên logic xử lý lỗi của bạn
    isBackendError.value = true;
    console.log(error);
    if (error.response && error.response.data) {
      const data = error.response.data;
      if (data.errors && Array.isArray(data.errors) && data.errors.length > 0) {
        let msg = data.errors[0];
        msg = msg.replace(/<b><(.*?)><\/b>/g, "<b>&lt;$1&gt;</b>");
        warningMessage.value = msg;
      } else {
        warningMessage.value = data.userMsg || data.message || "Có lỗi xảy ra.";
      }
    } else {
      warningMessage.value = "Không thể kết nối đến máy chủ.";
    }
    showWarning.value = true;
  }
};

// Hàm bổ trợ để xóa sạch dữ liệu cho ca tiếp theo
const resetForm = () => {
  // 1. Quan trọng: Đổi chế độ sang 'add'
  localMode.value = 'add';

  // 2. Xóa sạch dữ liệu form
  Object.assign(form, {
    shiftId: null,
    shiftCode: '',
    shiftName: '',
    beginShiftTime: '',
    endShiftTime: '',
    beginBreakTime: '',
    endBreakTime: '',
    description: '',
    inactive: false,
    createdDate: null,
    createdBy: '',
  });

  // 3. Xóa trạng thái validate báo đỏ
  Object.keys(touched).forEach(k => touched[k] = false);
};
// const onSave = async () => {
//   Object.keys(touched).forEach(k => touched[k] = true);

//   // 1. Lỗi validate phía Client (Trống tên, mã...)
//   if (!validateForm()) {
//     isBackendError.value = false; // Dùng icon cảnh báo vàng
//     showWarning.value = true;
//     return;
//   }

//   try {
//     let response;
//     if (props.mode === 'edit') {
//       response = await shiftService.update(form, workDuration.value, breakDuration.value);
//     } else {
//       response = await shiftService.postShift(form, workDuration.value, breakDuration.value);
//     }

//     if (response && (response.status === 200 || response.status === 201)) {
//       emit('save', response.data);
//       emit('close');
//     }
//   } catch (error) {
//     // 2. Lỗi từ Backend (Trùng mã ca, lỗi DB...)
//     isBackendError.value = true; // Chuyển sang icon lỗi đỏ
//     console.log(error)

//     if (error.response && error.response.data) {
//       const data = error.response.data;
//       if (data.errors && Array.isArray(data.errors) && data.errors.length > 0) {
//         let msg = data.errors[0];
//         // Xử lý giữ nguyên dấu <> trong chuỗi in đậm
//         msg = msg.replace(/<b><(.*?)><\/b>/g, "<b>&lt;$1&gt;</b>");
//         warningMessage.value = msg;
//       } else {
//         warningMessage.value = data.userMsg || data.message || "Có lỗi xảy ra.";
//       }
//     } else {
//       warningMessage.value = "Không thể kết nối đến máy chủ.";
//     }
//     showWarning.value = true;
//   }
// };
</script>

<template>
  <div class="m-modal">
    <div class="m-modal-container">
      <div class="m-modal-header">
        <div class="m-modal-title">{{ modalTitle }}</div>
        <div class="m-header-actions">
          <div class="icon-shift icon-help"></div>
          <div class="icon-shift icon-close" @click="$emit('close')"></div>
        </div>
      </div>

      <div class="m-modal-body">
        <div class="m-row">
          <div class="m-label-container">Mã ca <span class="red">*</span></div>
          <div class="m-input-container">
            <input v-model="form.shiftCode" type="text" class="m-input"
              :class="{ 'm-input-error': getError('shiftCode') }" @blur="touched.shiftCode = true" />
          </div>
        </div>

        <div class="m-row">
          <div class="m-label-container">Tên ca <span class="red">*</span></div>
          <div class="m-input-container">
            <input v-model="form.shiftName" type="text" class="m-input"
              :class="{ 'm-input-error': getError('shiftName') }" @blur="touched.shiftName = true" />
          </div>
        </div>

        <div class="m-row m-flex-2">
          <div class="m-flex-item">
            <div class="m-label-container">Giờ vào ca <span class="red">*</span></div>
            <div class="m-time-picker-container">
              <input :value="form.beginShiftTime" @input="onInputTime($event, 'beginShiftTime')"
                @blur="validateTimeBlur('beginShiftTime')" placeholder="HH:mm" class="m-input m-input-icon"
                :class="{ 'm-input-error': getError('beginShiftTime'), 'm-input-focus': activePicker === 'beginShiftTime' }"
                @click="activePicker = null" />
              <div class="icon-shift icon-clock" @click.stop="togglePicker('beginShiftTime')"></div>
              <div class="m-time-dropdown" v-if="activePicker === 'beginShiftTime'">
                <div v-for="t in timeOptions" :key="t" class="m-time-item" @click="selectTime('beginShiftTime', t)">{{ t
                }}</div>
              </div>
            </div>
          </div>
          <div class="m-flex-item">
            <div class="m-label-container padd-l-20">Giờ hết ca <span class="red">*</span></div>
            <div class="m-time-picker-container">
              <input :value="form.endShiftTime" @input="onInputTime($event, 'endShiftTime')"
                @blur="validateTimeBlur('endShiftTime')" placeholder="HH:mm" class="m-input m-input-icon"
                :class="{ 'm-input-error': getError('endShiftTime'), 'm-input-focus': activePicker === 'endShiftTime' }"
                @click="activePicker = null" />
              <div class="icon-shift icon-clock" @click.stop="togglePicker('endShiftTime')"></div>
              <div class="m-time-dropdown" v-if="activePicker === 'endShiftTime'">
                <div v-for="t in timeOptions" :key="t" class="m-time-item" @click="selectTime('endShiftTime', t)">{{ t
                }}</div>
              </div>
            </div>
          </div>
        </div>

        <div class="m-row m-flex-2">
          <div class="m-flex-item">
            <div class="m-label-container">Bắt đầu nghỉ giữa ca</div>
            <div class="m-time-picker-container">
              <input :value="form.beginBreakTime" @input="onInputTime($event, 'beginBreakTime')"
                @blur="validateTimeBlur('beginBreakTime')" placeholder="HH:mm" class="m-input m-input-icon"
                :class="{ 'm-input-focus': activePicker === 'beginBreakTime' }" @click="activePicker = null" />
              <div class="icon-shift icon-clock" @click.stop="togglePicker('beginBreakTime')"></div>
              <div class="m-time-dropdown" v-if="activePicker === 'beginBreakTime'">
                <div v-for="t in timeOptions" :key="t" class="m-time-item" @click="selectTime('beginBreakTime', t)">{{ t
                }}</div>
              </div>
            </div>
          </div>
          <div class="m-flex-item">
            <div class="m-label-container padd-l-20">Kết thúc nghỉ giữa ca</div>
            <div class="m-time-picker-container">
              <input :value="form.endBreakTime" @input="onInputTime($event, 'endBreakTime')"
                @blur="validateTimeBlur('endBreakTime')" placeholder="HH:mm" class="m-input m-input-icon"
                :class="{ 'm-input-focus': activePicker === 'endBreakTime' }" @click="activePicker = null" />
              <div class="icon-shift icon-clock" @click.stop="togglePicker('endBreakTime')"></div>
              <div class="m-time-dropdown" v-if="activePicker === 'endBreakTime'">
                <div v-for="t in timeOptions" :key="t" class="m-time-item" @click="selectTime('endBreakTime', t)">{{ t
                }}</div>
              </div>
            </div>
          </div>
        </div>

        <div class="m-row m-flex-2">
          <div class="m-flex-item">
            <div class="m-label-container">Thời gian làm việc (giờ)</div>
            <div class="m-input-container">
              <div class="m-input m-calc-read-only">{{ workDuration }}</div>
            </div>
          </div>
          <div class="m-flex-item">
            <div class="m-label-container padd-l-20">Thời gian nghỉ giữa ca (giờ)</div>
            <div class="m-input-container">
              <div class="m-input m-calc-read-only">{{ breakDuration }}</div>
            </div>
          </div>
        </div>

        <div class="m-row align-start">
          <div class="m-label-container">Mô tả</div>
          <textarea v-model="form.description" class="m-textarea"></textarea>
        </div>

        <div v-if="localMode === 'edit'" class="m-row mt-12">
          <div class="m-label-container">Trạng thái</div>
          <div class="m-radio-group">
            <label class="m-radio-item">
              <input type="radio" :value="false" v-model="form.inactive" />
              <span>Đang sử dụng</span>
            </label>
            <label class="m-radio-item ml-20">
              <input type="radio" :value="true" v-model="form.inactive" />
              <span>Ngừng sử dụng</span>
            </label>
          </div>
        </div>
      </div>

      <div class="m-modal-footer">
        <button class="m-btn m-btn-white" @click="$emit('close')">Hủy</button>
        <button class="m-btn m-btn-white" @click="onSave(true)">Lưu và Thêm</button>
        <button class="m-btn m-btn-green" @click="onSave(false)">Lưu</button>
      </div>
    </div>

    <Warning v-if="showWarning" :message="warningMessage" :is-error="isBackendError" @close="showWarning = false" />

  </div>
</template>

<style scoped>
@import "./css/index.css";

.m-btn {
  height: 34px;
  padding: 0 16px;
  border-radius: 3px;
  font-size: 13px;
  font-weight: 500;
  cursor: pointer;
  border: 1px solid #bababa;
  background: #fff;
}

.m-btn-green {
  background: #009b71;
  color: #fff;
  border: none;
}
</style>