let editor = null;
let editor_excep = null;

document.addEventListener("DOMContentLoaded", () => {
    const openModalBtn = document.getElementById('openModalBtn');
    const postConfigModal = document.getElementById('postConfigModal');
    const modalContent = document.getElementById('modalContent');
    const closeModalBtn = document.getElementById('closeModalBtn');
    const cancelBtn = document.getElementById('cancelBtn');
    const saveChangesBtn = document.getElementById('saveChangesBtn');

    // DOM cho upload ảnh
    const coverImageInput = document.getElementById('coverImage');

    document.addEventListener("click", function (e) {
        const btn = e.target.closest(".edit-btn");
        if (btn) {
            const id = btn.dataset.id;   // lấy GUID từ data-id
            openModal(id);               // truyền vào openModal
        }
    });

    // Hàm để mở modal
    const openModal = async (news_id = null) => {
        resetForm();

        postConfigModal.classList.remove('hidden');
        postConfigModal.classList.add('flex');
        modalContent.classList.remove('modal-scale-leave');
        modalContent.classList.add('modal-scale-enter');
        
        // render học bổng
        renderRole();

        // Nếu không truyền -> news_id sẽ là PointerEvent
        if (news_id instanceof PointerEvent) {
            news_id = null;
        }
        // Nếu là edit -> gọi API lấy dữ liệu
        if (news_id) {
            try {
                const res = await fetch(`/admin/userconfig/Details?id=${news_id}`);
                if (!res.ok) showToast_error("Không thể tải dữ liệu");

                const data = await res.json();

                // Fill dữ liệu vào form
                document.getElementById("userid").value = data.userId || "";
                document.getElementById("username").value = data.username;
                document.getElementById("fullname").value = data.fullName;
                document.getElementById("role").value = data.role;
                document.getElementById("status").value = data.status;
                document.getElementById("password").value = data.password;
                document.getElementById("confirmpassword").value = data.password;

            } catch (err) {
                showToast_error("Có lỗi khi tải dữ liệu bài viết");
            }
        }

    }
    openModalBtn.addEventListener('click', openModal);
    // Hàm để đóng modal
    const closeModal = () => {
        modalContent.classList.remove('modal-scale-enter');
        modalContent.classList.add('modal-scale-leave');
        setTimeout(() => {
            postConfigModal.classList.add('hidden');
            postConfigModal.classList.remove('flex');
        }, 200); // Thời gian khớp với animation
    };

    // Gán sự kiện
    openModalBtn.addEventListener('click', openModal);
    closeModalBtn.addEventListener('click', closeModal);
    cancelBtn.addEventListener('click', closeModal);

    // Đóng modal khi nhấn phím Escape
    document.addEventListener('keydown', (event) => {
        if (event.key === 'Escape' && !postConfigModal.classList.contains('hidden')) {
            closeModal();
        }
    });

    // Xử lý sự kiện lưu
    saveChangesBtn.addEventListener('click', async () => {
        const postData = {
            userid: document.getElementById('userid').value || null,
            username: document.getElementById('username').value,
            fullname: document.getElementById('fullname').value,
            role: document.getElementById('role').value,
            password: document.getElementById('password').value,
            confirmpassword: document.getElementById('confirmpassword').value,
            status: document.getElementById('status').value,
        };

        if (postData.password != postData.confirmpassword) {
            showToast_error('Mật khẩu không chính xác');
            return;
        }
        // Kiểm tra các trường bắt buộc
        if (!postData.username || !postData.fullname || postData.password) {
            showToast_error('Vui lòng điền các trường bắt buộc (*)');
            // Thêm hiệu ứng rung cho các trường trống
            if (!postData.username) document.getElementById('username').classList.add('animate-pulse', 'ring-2', 'ring-red-500');
            if (!postData.fullname) document.getElementById('fullname').classList.add('animate-pulse', 'ring-2', 'ring-red-500');
            if (!postData.password) document.getElementById('password').classList.add('animate-pulse', 'ring-2', 'ring-red-500');
            setTimeout(() => {
                document.getElementById('username').classList.remove('animate-pulse', 'ring-2', 'ring-red-500');
                document.getElementById('fullname').classList.remove('animate-pulse', 'ring-2', 'ring-red-500');
                document.getElementById('password').classList.remove('animate-pulse', 'ring-2', 'ring-red-500');
            }, 1000)
            return;
        }

        console.log('Dữ liệu đã lưu:', postData);

        try {
            const response = await fetch('/admin/userconfig/Save', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(postData)
            });
            if (!response.ok) throw new Error("Lỗi khi gọi API");

            showToast(`Lưu dữ liệu thành công`);
            closeModal();
        } catch (e) {
            showToast_error(`Đã có lỗi xảy ra: "${e}"`);
        }
    });

    // Logic để chuyển đổi dark mode (ví dụ)
    if (window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches) {
        document.documentElement.classList.add('dark');
    }

    function renderRole() {
        fetch('/admin/userconfig/roles') // URL API server trả dữ liệu
            .then(res => res.json())
            .then(data => {
                const select = document.getElementById("role");

                // Xóa các option cũ (ngoại trừ "Chọn hệ học")
                select.querySelectorAll("option:not([value=''])").forEach(opt => opt.remove());

                // thêm option mới từ server
                data.forEach(item => {
                    const option = document.createElement("option");
                    option.value = item.id;
                    option.textContent = item.name;
                    select.appendChild(option);
                });

            })
            .catch(err => console.error("Lỗi load categories:", err));
    }

    const resetForm = () => {
        const form = document.getElementById("postConfigForm");
        form.reset(); // reset tất cả input, select cơ bản

        // reset hidden input
        document.getElementById("userid").value = "";
    };
});
function togglePassword(inputId, buttonEl) {
    const input = document.getElementById(inputId);

    const eyeIcon = `
                <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 12a3 3 0 11-6 0 3 3 0 016 0z"></path>
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M2.458 12C3.732 7.943 7.523 5 12 5c4.478 0 8.268 2.943 9.542 7-1.274 4.057-5.064 7-9.542 7-4.477 0-8.268-2.943-9.542-7z"></path>
                </svg>`;

    const eyeOffIcon = `
                <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13.875 18.825A10.05 10.05 0 0112 19c-4.478 0-8.268-2.943-9.542-7 1.274-4.057 5.064-7 9.542-7 .847 0 1.67.111 2.458.318M15 12a3 3 0 11-6 0 3 3 0 016 0zm6 0c.27.6.429 1.258.429 1.95 0 2.21-.89 4.2-2.343 5.657M21 21l-2.08-2.08M3 3l2.08 2.08m0 0A9.953 9.953 0 0112 5c4.478 0 8.268 2.943 9.542 7a10.02 10.02 0 01-2.03 3.08"></path>
                </svg>`;

    if (input && buttonEl) {
        if (input.type === "password") {
            input.type = "text";
            buttonEl.innerHTML = eyeOffIcon; // Thay thế svg bằng icon mắt-gạch-chéo
        } else {
            input.type = "password";
            buttonEl.innerHTML = eyeIcon; // Thay thế svg bằng icon mắt
        }
    }
}