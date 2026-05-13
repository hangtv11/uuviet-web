let editor = null;
let editor_excep = null;
let categorySelect = new TomSelect("#category", {
    plugins: ['remove_button'],
    placeholder: "Chọn nhóm bài viết"
});
let tagSelect = new TomSelect("#tags", {
    plugins: ['remove_button'],
    placeholder: "Chọn nhóm bài viết"
});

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
        // reset form
        resetForm();

        postConfigModal.classList.remove('hidden');
        postConfigModal.classList.add('flex');
        modalContent.classList.remove('modal-scale-leave');
        modalContent.classList.add('modal-scale-enter');
        // render texeditor
        initializeTiny();

        // render dropdown category
        renderDataCategory();
        renderDataTag();

        // Nếu không truyền -> news_id sẽ là PointerEvent
        if (news_id instanceof PointerEvent) {
            news_id = null;
        }
        // Nếu là edit -> gọi API lấy dữ liệu
        if (news_id) {
            try {
                const res = await fetch(`/admin/news/Details?id=${news_id}`);
                if (!res.ok) showToast_error("Không thể tải dữ liệu");

                const data = await res.json();

                // Fill dữ liệu vào form
                document.getElementById("title").value = data.title || "";
                document.getElementById("news_id").value = data.newsId || "";
                document.getElementById("id").value = data.id || "";
                document.getElementById("slug").value = data.slug || "";
           
                document.getElementById("status").value = data.status || "Draft";
                document.getElementById("priority").value = data.priority;
                let categories = data.category.split(",").map(c => c.trim());
                let tags = data.tags.split(",").map(c => c.trim());
                categorySelect.setValue(categories);
                tagSelect.setValue(tags);
                // Ảnh bìa
                if (data.featuredImage) {
                    const preview = document.getElementById("imagePreview");
                    preview.src = data.featuredImage;
                    preview.classList.remove("hidden");
                    document.getElementById("imageUploadPrompt").classList.add("hidden");
                    document.getElementById("removeImageBtn").classList.remove("hidden");
                }

                // Nội dung bài viết
                if (data.content && editor) {
                    tinymce.get('editor-container').setContent(data.content);
                } if (data.excerpt && editor_excep) {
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
        const news_id = document.getElementById('news_id').value || null;
        const title = document.getElementById('title').value;
        const slug = document.getElementById('slug').value;
        const excerpt = tinymce.get('editor-excep').getContent();
        const content = tinymce.get('editor-container').getContent();

        const postData = new FormData();
        postData.append("newsId", news_id);
        postData.append("title", title);
        postData.append("slug", slug);
        postData.append("status", parseInt(document.getElementById('status').value));
        postData.append("category", JSON.stringify(categorySelect.getValue()));
        postData.append("tags", JSON.stringify(tagSelect.getValue()));

        // file upload
        if (coverImageInput.files.length > 0) {
            formData.append("coverImage", coverImageInput.files[0]);
        }

        // nội dung editor
        postData.append("content", content);
        postData.append("excerpt", excerpt);

        // số ưu tiên
        postData.append("priority", parseInt(document.getElementById('priority').value));


        // Kiểm tra các trường bắt buộc
   

        if (!title || !excerpt || !content || !slug) {
            showToast_error('Vui lòng điền các trường bắt buộc (*)');

            if (!title) document.getElementById('title').classList.add('animate-pulse', 'ring-2', 'ring-red-500');
            if (!excerpt) document.getElementById('editor-excep').classList.add('animate-pulse', 'ring-2', 'ring-red-500');
            if (!content) document.getElementById('editor').classList.add('animate-pulse', 'ring-2', 'ring-red-500');
            if (!slug) document.getElementById('slug').classList.add('animate-pulse', 'ring-2', 'ring-red-500');

            setTimeout(() => {
                document.getElementById('title').classList.remove('animate-pulse', 'ring-2', 'ring-red-500');
                document.getElementById('editor-excep').classList.remove('animate-pulse', 'ring-2', 'ring-red-500');
                document.getElementById('editor').classList.remove('animate-pulse', 'ring-2', 'ring-red-500');
                document.getElementById('slug').classList.remove('animate-pulse', 'ring-2', 'ring-red-500');
            }, 1000);
            return;
        }

        console.log('Dữ liệu đã lưu:', postData);

        try {
            const response = await fetch('/admin/news/Save', {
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
        if (!editor) {
            tinymce.init({
                selector: '#editor-container',
                height: 400,
                menubar: false,

                plugins: [
                    'advlist', 'autolink', 'lists', 'link', 'image', 'charmap',
                    'preview', 'anchor', 'searchreplace', 'visualblocks',
                    'code', 'fullscreen', 'insertdatetime', 'media', 'table'
                ],

                toolbar: `
                undo redo |
                formatselect |
                bold italic underline strikethrough |
                forecolor |
                alignleft aligncenter alignright alignjustify |
                bullist numlist |
                link image table |
                preview code fullscreen
            `,

                // 👇 Upload ảnh custom
                images_upload_handler: async (blobInfo, success, failure) => {
                    try {
                        const formData = new FormData();
                        formData.append('file', blobInfo.blob(), blobInfo.filename());

                        const res = await fetch('/admin/news/UploadImage', {
                            method: 'POST',
                            body: formData
                        });

                        if (!res.ok) throw new Error('Upload failed');

                        const data = await res.json();

                        if (!data.url) throw new Error('No URL returned');

                        return data.url;

                    } catch (err) {
                        console.error(err);
                        failure('Upload ảnh thất bại');
                    }
                },

                setup: (ed) => {
                    editor = ed;

                    ed.on('change keyup', () => {
                        const content = ed.getContent();
                        // autosave hoặc sync hidden input
                        // document.getElementById('hiddenContent').value = content;
                    });
                }
            });
        }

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

    function renderDataCategory() {
        // Khởi tạo TomSelect trước (chưa có dữ liệu)

        // Gọi API lấy dữ liệu
        fetch('/admin/news/categories') // URL API server trả dữ liệu
            .then(res => res.json())
            .then(data => {
                // clear option cũ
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
    function renderDataTag() {
        // Khởi tạo TomSelect trước (chưa có dữ liệu)

        // Gọi API lấy dữ liệu
        fetch('/admin/news/tags') // URL API server trả dữ liệu
            .then(res => res.json())
            .then(data => {
                // clear option cũ
                tagSelect.clearOptions();

                // thêm option mới từ server
                data.forEach(item => {
                    tagSelect.addOption({ value: item.id, text: item.name });
                });

                // render lại
                tagSelect.refreshOptions(false);

            })
            .catch(err => console.error("Lỗi load categories:", err));
    }
    const resetForm = () => {
        const form = document.getElementById("postConfigForm");
        form.reset(); // reset tất cả input, select cơ bản

        // reset hidden input
        document.getElementById("news_id").value = "";
        document.getElementById("id").value = "";

        // reset dropdown custom (nếu bạn dùng select2/choices.js/quill)
        if (categorySelect) categorySelect.clearStore?.() || categorySelect.setValue([]);
        if (tagSelect) tagSelect.clearStore?.() || tagSelect.setValue([]);

        // reset ảnh
        const preview = document.getElementById("imagePreview");
        preview.src = "";
        preview.classList.add("hidden");
        document.getElementById("imageUploadPrompt").classList.remove("hidden");
        document.getElementById("removeImageBtn").classList.add("hidden");

        // reset editor quill
        tinymce.get('editor-excep').setContent('');
        tinymce.get('editor-container').setContent('');
    };
});