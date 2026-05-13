
//document.addEventListener("DOMContentLoaded", () => {
//    // DOM cho Toast
//    const toast = document.getElementById('toast');
//    const toastMessage = document.getElementById('toast-message');
//    const toastClose = document.getElementById('toast-close');

//    if (!toast || !toastMessage || !toastClose) {
//        return; // không có DOM thì thoát
//    }

//    const showToast = (message) => {
//        toastMessage.textContent = message;
//        toast.classList.remove('hidden');
//        toast.classList.add('flex');
//        setTimeout(() => {
//            toast.classList.add('hidden');
//            toast.classList.remove('flex');
//        }, 3000); // Tự động ẩn sau 3 giây
//    };

//    toastClose.addEventListener('click', () => {
//        toast.classList.add('hidden');
//        toast.classList.remove('flex');
//    });
//});

function showToast(message) {
    const toast = document.getElementById('toast');
    const toastMessage = document.getElementById('toast-message');
    const toastClose = document.getElementById('toast-close');

    if (!toast || !toastMessage || !toastClose) {
        return;
    }

    toastMessage.textContent = message;
    toast.classList.remove('hidden');
    toast.classList.add('flex');

    setTimeout(() => {
        toast.classList.add('hidden');
        toast.classList.remove('flex');
    }, 3000);

    toastClose.addEventListener('click', () => {
        toast.classList.add('hidden');
        toast.classList.remove('flex');
    });
}
function showToast_error(message) {
    const toast = document.getElementById('toast-error');
    const toastMessage = document.getElementById('toast-close-error');
    const toastClose = document.getElementById('toast-close-error');

    if (!toast || !toastMessage || !toastClose) {
        return;
    }

    toastMessage.textContent = message;
    toast.classList.remove('hidden');
    toast.classList.add('flex');

    setTimeout(() => {
        toast.classList.add('hidden');
        toast.classList.remove('flex');
    }, 3000);

    toastClose.addEventListener('click', () => {
        toast.classList.add('hidden');
        toast.classList.remove('flex');
    });
}