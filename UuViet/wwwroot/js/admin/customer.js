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
        // render texeditor


        // render học bổng
        renderDropdown();
        renderSurvey();

        // Nếu không truyền -> news_id sẽ là PointerEvent
        if (news_id instanceof PointerEvent) {
            news_id = null;
        }
        // Nếu là edit -> gọi API lấy dữ liệu
        if (news_id) {
            try {
                const res = await fetch(`/admin/customer/Details?id=${news_id}`);
                if (!res.ok) showToast_error("Không thể tải dữ liệu");

                const data = await res.json();

                // Fill dữ liệu vào form
                document.getElementById("report_id").value = data.reportId || "";
                document.getElementById("user_name").value = data.userName;
                document.getElementById("category").value = data.category;
                document.getElementById("status").value = data.status;
                document.getElementById("campaign_id").value = data.campaignId;
        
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
            reportId: document.getElementById('report_id').value || null,
            userName: document.getElementById('user_name').value,
            status: document.getElementById('status').value,
            category: document.getElementById('category').value,
            campaignId: document.getElementById('campaign_id').value,
        };

        // Kiểm tra các trường bắt buộc
        if (!postData.category || !postData.campaignId || !postData.status) {
            showToast_error('Vui lòng điền các trường bắt buộc (*)');
            // Thêm hiệu ứng rung cho các trường trống
            if (!postData.campaignId) document.getElementById('campaign_id').classList.add('animate-pulse', 'ring-2', 'ring-red-500');
            if (!postData.category) document.getElementById('category').classList.add('animate-pulse', 'ring-2', 'ring-red-500');
            if (!postData.status) document.getElementById('status').classList.add('animate-pulse', 'ring-2', 'ring-red-500');
            setTimeout(() => {
                document.getElementById('campaign_id').classList.remove('animate-pulse', 'ring-2', 'ring-red-500');
                document.getElementById('category').classList.remove('animate-pulse', 'ring-2', 'ring-red-500');
                document.getElementById('status').classList.remove('animate-pulse', 'ring-2', 'ring-red-500');
            }, 1000)
            return;
        }

        console.log('Dữ liệu đã lưu:', postData);

        try {
            const response = await fetch('/admin/customer/Save', {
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


    function renderDropdown() {
        fetch('/admin/news/ScholarshipTreeInfo?root=96') // URL API server trả dữ liệu
            .then(res => res.json())
            .then(data => {
                const select = document.getElementById("category");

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
    function renderSurvey() {
        fetch('/admin/campaign/surveytreeinfo') // URL API server trả dữ liệu
            .then(res => res.json())
            .then(data => {
                const select = document.getElementById("campaign_id");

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
        document.getElementById("report_id").value = "";

        // reset dropdown custom (nếu bạn dùng select2/choices.js/quill)

        const campaign_id = document.getElementById("campaign_id");
        const category = document.getElementById("category");
        if (campaign_id) campaign_id.value = "";
        if (category) category.value = "";
    };
});