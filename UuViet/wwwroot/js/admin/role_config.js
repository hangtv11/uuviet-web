let editor = null;
let editor_excep = null;
let categorySelect = new TomSelect("#category", {
    plugins: ['remove_button'],
    placeholder: "Chọn menu hiển thị"
});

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
                const res = await fetch(`/admin/userconfig/DetailsRole?id=${news_id}`);
                if (!res.ok) showToast_error("Không thể tải dữ liệu");

                const data = await res.json();

                // Fill dữ liệu vào form
                document.getElementById("roleid").value = data.roleid || "";
                document.getElementById("title").value = data.title;
                let categories = data.category.split(",").map(x => x.trim());
                categorySelect.setValue(categories);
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
        const postData1 = {
            roleid: document.getElementById('roleid').value || null,
            title: document.getElementById('title').value,
            category: JSON.stringify(categorySelect.getValue())
        };
        var postData = new FormData();
        postData.append("roleid", document.getElementById('roleid').value || null);
        postData.append("title", document.getElementById("title").value);
        postData.append("category", JSON.stringify(categorySelect.getValue()));
        // Kiểm tra các trường bắt buộc
        if (!postData1.title || !postData1.category ) {
            showToast_error('Vui lòng điền các trường bắt buộc (*)');
            // Thêm hiệu ứng rung cho các trường trống
            if (!postData1.title) document.getElementById('title').classList.add('animate-pulse', 'ring-2', 'ring-red-500');
            if (!postData1.category) document.getElementById('category').classList.add('animate-pulse', 'ring-2', 'ring-red-500');
            setTimeout(() => {
                document.getElementById('title').classList.remove('animate-pulse', 'ring-2', 'ring-red-500');
                document.getElementById('category').classList.remove('animate-pulse', 'ring-2', 'ring-red-500');
            }, 1000)
            return;
        }

        console.log('Dữ liệu đã lưu:', postData1);

        try {
            const response = await fetch('/admin/userconfig/SaveRole', {
                method: 'POST',
                body: postData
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
        fetch('/admin/userconfig/Menus') // URL API server trả dữ liệu
            .then(res => res.json())
            .then(data => {
                categorySelect.clearOptions();

                // thêm option mới từ server
                data.forEach(item => {
                    categorySelect.addOption({ value: item.id, text: item.name });
                });

                // render lại
                categorySelect.refreshOptions(false);

            })
            .catch(err => console.error("Lỗi load categories:", err));
    }

    const resetForm = () => {
        const form = document.getElementById("postConfigForm");
        form.reset(); // reset tất cả input, select cơ bản

        if (categorySelect) categorySelect.clearStore?.() || categorySelect.setValue([]);
        // reset hidden input
        document.getElementById("roleid").value = "";
    };
});