
export function hide(modalElementId) {
    const modalElement = document.getElementById(modalElementId);
    const modalInstance = bootstrap.Modal.getInstance(modalElement);
    if (modalInstance) {
        modalInstance.hide();
        modalInstance.hide();
    }
}
