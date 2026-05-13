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
        // Nếu không truyền -> news_id sẽ là PointerEvent
        if (news_id instanceof PointerEvent) {
            news_id = null;
        }
        // Nếu là edit -> gọi API lấy dữ liệu
        if (news_id) {
            try {
                const res = await fetch(`/admin/campaign/Details?id=${news_id}`);
                if (!res.ok) showToast_error("Không thể tải dữ liệu");

                const data = await res.json();

                // Fill dữ liệu vào form
                document.getElementById("campaign_id").value = data.campaignId || "";
                document.getElementById("campaign_name").value = data.campaignName;
                document.getElementById("code").value = data.code;
                document.getElementById("status").value = data.status;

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
        const campaignId = document.getElementById('campaign_id').value || null;

        const postData = {
            campaignId: campaignId,
            campaignName: document.getElementById('campaign_name').value,
            code: document.getElementById('code').value,
            status: document.getElementById('status').value !== ""
                ? parseInt(document.getElementById('status').value, 10)
                : null
        };

        // Kiểm tra các trường bắt buộc
        if (!postData.code || !postData.campaignName ) {
            showToast_error('Vui lòng điền các trường bắt buộc (*)');
            // Thêm hiệu ứng rung cho các trường trống
            if (!postData.campaignName) document.getElementById('campaign_name').classList.add('animate-pulse', 'ring-2', 'ring-red-500');
            if (!postData.code) document.getElementById('code').classList.add('animate-pulse', 'ring-2', 'ring-red-500');
            setTimeout(() => {
                document.getElementById('campaign_name').classList.remove('animate-pulse', 'ring-2', 'ring-red-500');
                document.getElementById('code').classList.remove('animate-pulse', 'ring-2', 'ring-red-500');
            }, 1000)
            return;
        }

        console.log('Dữ liệu đã lưu:', postData);

        try {
            const response = await fetch('/admin/campaign/Save', {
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
    const resetForm = () => {
        const form = document.getElementById("postConfigForm");
        form.reset(); // reset tất cả input, select cơ bản

        // reset hidden input
        document.getElementById("campaign_id").value = "";
    };

    document.addEventListener("click", function (e) {
        const cell = e.target.closest(".copy-url");
        if (!cell) return;

        const url = cell.dataset.url;

        function showSuccess() {
            cell.classList.add("text-green-600");
            const oldText = cell.innerText;
            cell.innerText = "✔ Đã copy";

            setTimeout(() => {
                cell.innerText = oldText;
                cell.classList.remove("text-green-600");
            }, 1000);
        }

        // Trường hợp hỗ trợ Clipboard API (HTTPS / localhost)
        if (navigator.clipboard && window.isSecureContext) {
            navigator.clipboard.writeText(url)
                .then(showSuccess)
                .catch(copyFallback);
        } else {
            copyFallback();
        }

        function copyFallback() {
            try {
                const textarea = document.createElement("textarea");
                textarea.value = url;
                textarea.style.position = "fixed";
                textarea.style.opacity = "0";
                document.body.appendChild(textarea);
                textarea.select();
                document.execCommand("copy");
                document.body.removeChild(textarea);
                showSuccess();
            } catch (err) {
                alert("Không thể copy URL");
            }
        }
    });


});