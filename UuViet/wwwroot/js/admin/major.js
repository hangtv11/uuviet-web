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
    const imageUploader = document.getElementById('imageUploader');
    const coverImageInput = document.getElementById('coverImage');
    const imagePreview = document.getElementById('imagePreview');
    const imageUploadPrompt = document.getElementById('imageUploadPrompt');
    const removeImageBtn = document.getElementById('removeImageBtn');

    document.addEventListener("click", function (e) {
        const btn = e.target.closest(".edit-btn");
        if (btn) {
            const id = btn.dataset.id;   // lấy GUID từ data-id
            openModal(id);               // truyền vào openModal
        }
    });

    // Hàm để mở modal
    const openModal = async (news_id = null) => {
        postConfigModal.classList.remove('hidden');
        postConfigModal.classList.add('flex');
        modalContent.classList.remove('modal-scale-leave');
        modalContent.classList.add('modal-scale-enter');
        // render texeditor
        initializeTiny();

        // Nếu không truyền -> news_id sẽ là PointerEvent
        if (news_id instanceof PointerEvent) {
            news_id = null;
        }
        // Nếu là edit -> gọi API lấy dữ liệu
        if (news_id) {
            try {
                const res = await fetch(`/admin/major/Details?id=${news_id}`);
                if (!res.ok) showToast_error("Không thể tải dữ liệu");

                const data = await res.json();

                // Fill dữ liệu vào form
                document.getElementById("title").value = data.title || "";
                document.getElementById("id").value = data.id;
                document.getElementById("status").value = data.status;
                document.getElementById("duration_time").value = data.durationTime;
                document.getElementById("slug").value = data.slug;

                document.getElementById("deadline").value = data.deadline ? data.deadline.slice(0, 16) : "";
                //let categories = data.category.split(",").map(c => c.trim());
                //categorySelect.setValue(categories);
                // Ảnh bìa
                if (data.featuredImage) {
                    const preview = document.getElementById("imagePreview");
                    preview.src = data.featuredImage;
                    preview.classList.remove("hidden");
                    document.getElementById("imageUploadPrompt").classList.add("hidden");
                    document.getElementById("removeImageBtn").classList.remove("hidden");
                }

                // Nội dung bài viết
                if (data.excerpt && editor_excep) {
                    tinymce.get('editor-excep').setContent(data.excerpt);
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

    // Xử lý sự kiện upload ảnh
    imageUploader.addEventListener('click', () => coverImageInput.click());

    coverImageInput.addEventListener('change', function (event) {
        const file = event.target.files[0];
        if (file) {
            const reader = new FileReader();
            reader.onload = function (e) {
                imagePreview.src = e.target.result;
                imagePreview.classList.remove('hidden');
                imageUploadPrompt.classList.add('hidden');
                removeImageBtn.classList.remove('hidden');
            }
            reader.readAsDataURL(file);
        }
    });

    removeImageBtn.addEventListener('click', (e) => {
        e.stopPropagation(); // Ngăn sự kiện click vào imageUploader
        coverImageInput.value = ''; // Xóa file đã chọn
        imagePreview.src = '';
        imagePreview.classList.add('hidden');
        imageUploadPrompt.classList.remove('hidden');
        removeImageBtn.classList.add('hidden');
    });

    // Xử lý sự kiện lưu
    saveChangesBtn.addEventListener('click', async () => {
        //const postData = {
        //    major_name: document.getElementById('major_name').value,
        //    major_id: document.getElementById('major_id').value,
        //    id: document.getElementById('id').value,
        //    category: categorySelect.getValue(),
        //    startDate: document.getElementById('startDate').value,
        //    coverImage: coverImageInput.files[0] ? coverImageInput.files[0].name : 'Không có ảnh',
        //    description: editor_excep.getData(),
        //};

        const id = document.getElementById('id').value || null;
        const title = document.getElementById('title').value;
        const durationTime = document.getElementById('duration_time').value;
        const deadline = document.getElementById('deadline').value;
        const slug = document.getElementById('slug').value;
        const excerpt = tinymce.get('editor-container').getContent();

        const postData = new FormData();
        postData.append("id", id);
        postData.append("title", title);
        postData.append("durationTime", durationTime);
        postData.append("deadline", deadline);
        postData.append("slug", slug);
        postData.append("status", parseInt(document.getElementById('status').value));
        //postData.append("category", JSON.stringify(categorySelect.getValue()));

        // file upload
        if (coverImageInput.files.length > 0) {
            formData.append("coverImage", coverImageInput.files[0]);
        }

        // nội dung SunEditor
        postData.append("excerpt", excerpt);

        //// số ưu tiên
        //postData.append("priority", parseInt(document.getElementById('priority').value));

        // Kiểm tra các trường bắt buộc
        if (!title || !slug) {
            showToast_error('Vui lòng điền các trường bắt buộc (*)');
            // Thêm hiệu ứng rung cho các trường trống
            if (!title) document.getElementById('title').classList.add('animate-pulse', 'ring-2', 'ring-red-500');
            if (!slug) document.getElementById('slug').classList.add('animate-pulse', 'ring-2', 'ring-red-500');
            setTimeout(() => {
                document.getElementById('title').classList.remove('animate-pulse', 'ring-2', 'ring-red-500');
                document.getElementById('slug').classList.remove('animate-pulse', 'ring-2', 'ring-red-500');
            }, 1000)
            return;
        }

        console.log('Dữ liệu đã lưu:', postData);

        try {
            const response = await fetch('/admin/major/Save', {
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
});