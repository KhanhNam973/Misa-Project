import { ref, computed } from 'vue';

export function useTableSelection(items, idField) {
    // Khởi tạo mảng rỗng để tránh lỗi .length khi chưa có dữ liệu
    const selectedIds = ref([]);

    const isAllSelected = computed(() =>
        items.value && items.value.length > 0 &&
        items.value.every(item => selectedIds.value.includes(item[idField]))
    );

    const toggleSelectAll = () => {
        const currentIds = items.value.map(s => s[idField]);
        if (isAllSelected.value) {
            selectedIds.value = selectedIds.value.filter(id => !currentIds.includes(id));
        } else {
            items.value.forEach(item => {
                if (!selectedIds.value.includes(item[idField])) selectedIds.value.push(item[idField]);
            });
        }
    };

    const toggleSelectItem = (id) => {
        const index = selectedIds.value.indexOf(id);
        index > -1 ? selectedIds.value.splice(index, 1) : selectedIds.value.push(id);
    };

    // QUAN TRỌNG: Phải return selectedIds ở đây
    return { selectedIds, isAllSelected, toggleSelectAll, toggleSelectItem };
}