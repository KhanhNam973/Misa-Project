// src/composables/usePagination.js
export function usePagination(pageIndex, totalPages) {
    const goToFirstPage = () => {
        if (pageIndex.value > 1) pageIndex.value = 1;
    };

    const goToPreviousPage = () => {
        if (pageIndex.value > 1) pageIndex.value--;
    };

    const goToNextPage = () => {
        if (pageIndex.value < totalPages.value) pageIndex.value++;
    };

    const goToLastPage = () => {
        if (pageIndex.value < totalPages.value) pageIndex.value = totalPages.value;
    };

    return { goToFirstPage, goToPreviousPage, goToNextPage, goToLastPage };
}