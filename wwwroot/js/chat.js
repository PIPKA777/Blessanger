// Blessanger client helpers

window.scrollToBottom = (containerId) => {
    const el = document.getElementById(containerId);
    if (el) {
        el.scrollTop = el.scrollHeight;
    }
};

window.focusElement = (el) => {
    if (el) el.focus();
};

// Auto-resize textarea
document.addEventListener('input', (e) => {
    if (e.target && e.target.classList && e.target.classList.contains('compose-input')) {
        const ta = e.target;
        ta.style.height = 'auto';
        ta.style.height = Math.min(ta.scrollHeight, 120) + 'px';
    }
});
