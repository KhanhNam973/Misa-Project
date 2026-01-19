export function useTableResize(storageKey) {
    const applySavedWidths = () => {
        const savedWidths = JSON.parse(localStorage.getItem(storageKey) || '{}');
        document.querySelectorAll('.main-table thead th').forEach(th => {
            const colId = th.getAttribute('data-col');
            if (colId && savedWidths[colId]) th.style.width = th.style.minWidth = savedWidths[colId];
        });
    };

    const initResize = (e) => {
        const th = e.target.parentElement, colId = th.getAttribute('data-col'), startX = e.pageX, startWidth = th.offsetWidth;
        document.body.style.userSelect = 'none'; document.body.style.cursor = 'col-resize';
        const onMouseMove = (moveEvent) => {
            const newWidth = startWidth + (moveEvent.pageX - startX);
            if (newWidth > 60) th.style.width = th.style.minWidth = newWidth + 'px';
        };
        const onMouseUp = () => {
            if (colId) {
                const saved = JSON.parse(localStorage.getItem(storageKey) || '{}');
                saved[colId] = th.style.width;
                localStorage.setItem(storageKey, JSON.stringify(saved));
            }
            document.body.style.userSelect = 'auto'; document.body.style.cursor = 'default';
            document.removeEventListener('mousemove', onMouseMove); document.removeEventListener('mouseup', onMouseUp);
        };
        document.addEventListener('mousemove', onMouseMove); document.addEventListener('mouseup', onMouseUp);
    };

    return { applySavedWidths, initResize };
}