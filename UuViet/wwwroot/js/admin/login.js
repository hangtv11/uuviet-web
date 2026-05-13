// ==============================
// Login Page JS
// ==============================

document.addEventListener('DOMContentLoaded', () => {

    const togglePassword = document.getElementById('togglePassword');
    const passwordInput = document.getElementById('password');
    const eyeOpenIcon = document.getElementById('eye-open');
    const eyeClosedIcon = document.getElementById('eye-closed');

    const loginForm = document.getElementById('loginForm');
    const submitBtn = document.getElementById('submitBtn');
    const btnText = document.getElementById('btnText');
    const btnLoader = document.getElementById('btnLoader');

    const errorAlert = document.getElementById('errorAlert');

    // ---------- Toggle password ----------
    if (togglePassword && passwordInput) {
        togglePassword.addEventListener('click', () => {
            const type =
                passwordInput.getAttribute('type') === 'password'
                    ? 'text'
                    : 'password';

            passwordInput.setAttribute('type', type);
            eyeOpenIcon?.classList.toggle('hidden');
            eyeClosedIcon?.classList.toggle('hidden');
        });
    }

    // ---------- Submit loading effect ----------
    if (loginForm) {
        loginForm.addEventListener('submit', () => {
            if (submitBtn) {
                submitBtn.disabled = true;
                submitBtn.classList.add('opacity-80', 'cursor-not-allowed');
            }

            btnText?.classList.add('hidden');
            btnLoader?.classList.remove('hidden');
        });
    }

    // ---------- Auto hide error ----------
    if (errorAlert) {
        setTimeout(() => {
            errorAlert.style.transition = 'opacity 0.5s ease';
            errorAlert.style.opacity = '0';

            setTimeout(() => {
                errorAlert.remove();
            }, 500);
        }, 5000);
    }

});
