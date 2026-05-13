// ==============================
// User Menu + Profile Modal
// ==============================

document.addEventListener('DOMContentLoaded', () => {

    // Init Lucide icons
    if (window.lucide) {
        lucide.createIcons();
    }

    // ---------- Elements ----------
    const userMenuBtn = document.getElementById('user-menu-btn');
    const userMenuContainer = document.getElementById('user-menu-container');

    const profileModal = document.getElementById('profile-modal');
    const openProfileBtn = document.getElementById('open-profile-btn');
    const closeModalBtn = document.getElementById('close-modal-btn');
    const cancelModalBtn = document.getElementById('cancel-modal-btn');
    const profileForm = document.getElementById('profile-form');
    const logoutBtn = document.getElementById('logout-btn');
    const logoutForm = document.getElementById('logout-form');
    // ---------- Dropdown ----------
    if (userMenuBtn && userMenuContainer) {

        userMenuBtn.addEventListener('click', (e) => {
            e.stopPropagation();
            userMenuContainer.classList.toggle('user-menu-active');
        });

        document.addEventListener('click', (e) => {
            if (
                !userMenuContainer.contains(e.target) &&
                !userMenuBtn.contains(e.target)
            ) {
                userMenuContainer.classList.remove('user-menu-active');
            }
        });
    }

    // ---------- Modal ----------
    const closeModal = () => {
        profileModal?.classList.remove('active');
    };

    if (openProfileBtn && profileModal) {
        openProfileBtn.addEventListener('click', (e) => {
            e.stopPropagation();
            userMenuContainer?.classList.remove('user-menu-active');
            profileModal.classList.add('active');
        });
    }

    closeModalBtn?.addEventListener('click', closeModal);
    cancelModalBtn?.addEventListener('click', closeModal);

    profileModal?.addEventListener('click', (e) => {
        if (e.target === profileModal) closeModal();
    });


    logoutBtn.addEventListener('click', (e) => {
        e.preventDefault();
        logoutForm.submit();
    });

    profileForm?.addEventListener('submit', async (e) => {
        e.preventDefault();

        const fullName = profileForm.querySelector('input[name="name"]')?.value;
        const email = profileForm.querySelector('input[name="email"]')?.value;

        if (!fullName || !email) {
            alert('Vui lòng nhập đầy đủ thông tin');
            return;
        }

        try {
            const res = await fetch('/admin/login/update', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify({
                    fullName,
                    email
                })
            });

            const result = await res.json();

            if (result.success) {
                closeModal();
                // reload để cập nhật lại Claims (Name / Email)
                location.reload();
            } else {
                alert(result.message || 'Cập nhật thất bại');
            }
        } catch (err) {
            console.error(err);
            alert('Có lỗi xảy ra, vui lòng thử lại');
        }
    });


});
