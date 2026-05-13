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
        initializeTiny();

        // render học bổng
        //renderRole();

        // Nếu không truyền -> news_id sẽ là PointerEvent
        if (news_id instanceof PointerEvent) {
            news_id = null;
        }
        // Nếu là edit -> gọi API lấy dữ liệu
        if (news_id) {
            try {
                const res = await fetch(`/admin/school/Details?id=${news_id}`);
                if (!res.ok) showToast_error("Không thể tải dữ liệu");

                const data = await res.json();

                // Fill dữ liệu vào form
                document.getElementById("id").value = data.schoolId || "";
                document.getElementById("name").value = data.schoolName;
                document.getElementById("englishname").value = data.schoolNameEn;
                document.getElementById("national").value = data.rankingNational;
                document.getElementById("international").value = data.rankingInternational;
                document.getElementById("websiteurl").value = data.website;
                document.getElementById("year").value = data.establishedYear;
                document.getElementById("address").value = data.address;
                document.getElementById("slug").value = data.slug;

                // Ảnh logo trường
                if (data.logo) {
                    const preview = document.getElementById("imagePreview");
                    preview.src = data.logo;
                    preview.classList.remove("hidden");
                    document.getElementById("imageUploadPrompt").classList.add("hidden");
                    document.getElementById("removeImageBtn").classList.remove("hidden");
                }

                // Nội dung bài viết
                if (data.description && editor_excep) {
                    tinymce.get('editor-excep').setContent(data.description);
                }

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
        const id = document.getElementById('id').value || null;
        const name = document.getElementById('name').value;
        const englishname = document.getElementById('englishname').value;
        const weburl = document.getElementById('websiteurl').value;
        const address = ddocument.getElementById('address').value;
        const slug = ddocument.getElementById('slug').value;
        const description = tinymce.get('editor-container').getContent();;

        const postData = new FormData();
        postData.append("id", id);
        postData.append("name", name);
        postData.append("englishname", englishname);
        postData.append("national", document.getElementById('national').value);
        postData.append("international", document.getElementById('international').value);
        postData.append("websiteurl", weburl);
        postData.append("address", address);
        postData.append("year", document.getElementById('year').value);

        // file upload
        if (coverImageInput.files.length > 0) {
            formData.append("coverImage", coverImageInput.files[0]);
        }

        // nội dung SunEditor
        postData.append("description", description);

        // Kiểm tra các trường bắt buộc

        if (!name || !englishname || !weburl || !address || !slug) {
            showToast_error('Vui lòng điền các trường bắt buộc (*)');

            if (!name) document.getElementById('name').classList.add('animate-pulse', 'ring-2', 'ring-red-500');
            if (!englishname) document.getElementById('englishname').classList.add('animate-pulse', 'ring-2', 'ring-red-500');
            if (!weburl) document.getElementById('websiteurl').classList.add('animate-pulse', 'ring-2', 'ring-red-500');
            if (!address) document.getElementById('address').classList.add('animate-pulse', 'ring-2', 'ring-red-500');
            if (!slug) document.getElementById('slug').classList.add('animate-pulse', 'ring-2', 'ring-red-500');

            setTimeout(() => {
                document.getElementById('name').classList.remove('animate-pulse', 'ring-2', 'ring-red-500');
                document.getElementById('englishname').classList.remove('animate-pulse', 'ring-2', 'ring-red-500');
                document.getElementById('websiteurl').classList.remove('animate-pulse', 'ring-2', 'ring-red-500');
                document.getElementById('address').classList.remove('animate-pulse', 'ring-2', 'ring-red-500');
                document.getElementById('slug').classList.remove('animate-pulse', 'ring-2', 'ring-red-500');
            }, 1000);
            return;
        }

        console.log('Dữ liệu đã lưu:', postData);

        try {
            const response = await fetch('/admin/school/Save', {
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

    function initializeTiny() {

        if (!editor_excep) {
            tinymce.init({
                selector: '#editor-excep',
                height: 160,
                menubar: false,
                toolbar: 'bold italic forecolor',
                setup: (ed) => {
                    editor_excep = ed;
                }
            });
        }
    }

    // Logic để chuyển đổi dark mode (ví dụ)
    if (window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches) {
        document.documentElement.classList.add('dark');
    }

    //function renderRole() {
    //    fetch('/admin/userconfig/roles') // URL API server trả dữ liệu
    //        .then(res => res.json())
    //        .then(data => {
    //            const select = document.getElementById("role");

    //            // Xóa các option cũ (ngoại trừ "Chọn hệ học")
    //            select.querySelectorAll("option:not([value=''])").forEach(opt => opt.remove());

    //            // thêm option mới từ server
    //            data.forEach(item => {
    //                const option = document.createElement("option");
    //                option.value = item.id;
    //                option.textContent = item.name;
    //                select.appendChild(option);
    //            });

    //        })
    //        .catch(err => console.error("Lỗi load categories:", err));
    //}

    const resetForm = () => {
        const form = document.getElementById("postConfigForm");
        form.reset(); // reset tất cả input, select cơ bản

        // reset hidden input
        document.getElementById("id").value = "";
    };
});