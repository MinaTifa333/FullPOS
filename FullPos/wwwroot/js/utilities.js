// wwwroot/js/utilities.js

window.addTemporaryClassById = (id, className, duration) => {
    const el = document.getElementById(id);
    if (!el) return;

    el.classList.add(className);

    setTimeout(() => {
        el.classList.remove(className);
    }, duration);
};