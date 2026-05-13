document.addEventListener('DOMContentLoaded', function () {
    // Khởi tạo icons
    lucide.createIcons();

    const sidebar = document.getElementById('sidebar');
    const toggleSidebarBtn = document.getElementById('toggle-sidebar-btn');
    const sidebarOverlay = document.getElementById('sidebar-overlay');
    const menuList = document.getElementById('menu-list');
    const allDropdownToggles = menuList.querySelectorAll('.dropdown-toggle');
    const pageTitle = document.getElementById('page-title');

    let currentActiveButton = null;

    // --- 1. Xử lý ẩn/hiện Sidebar trên mobile ---
    function toggleSidebar(show) {
        if (show) {
            sidebar.classList.remove('-translate-x-full');
            sidebarOverlay.classList.remove('hidden');
        } else {
            sidebar.classList.add('-translate-x-full');
            sidebarOverlay.classList.add('hidden');
        }
    }

    toggleSidebarBtn.addEventListener('click', (e) => {
        e.stopPropagation();
        toggleSidebar(true);
    });

    sidebarOverlay.addEventListener('click', () => {
        toggleSidebar(false);
    });

    // --- 2. Xử lý Active State cho các nút menu ---
    function setActiveButton(button) {
        if (currentActiveButton) {
            currentActiveButton.classList.remove('bg-blue-100', 'text-blue-700', 'font-semibold');
        }
        button.classList.add('bg-blue-100', 'text-blue-700', 'font-semibold');
        currentActiveButton = button;
        pageTitle.textContent = button.querySelector('span')?.textContent || button.textContent.trim();
    }

    // Mặc định active nút đầu tiên
    const firstButton = menuList.querySelector('.menu-btn');
    if (firstButton) {
        setActiveButton(firstButton);
    }

    menuList.addEventListener('click', (event) => {
        const target = event.target.closest('a.menu-btn');
        if (!target) return;

        // event.preventDefault();
        setActiveButton(target);

        // Tự động đóng sidebar trên mobile sau khi chọn
        if (window.innerWidth < 1024) {
            toggleSidebar(false);
        }
    });

    // --- 3. Xử lý Dropdown Menu (Accordion) ---
    allDropdownToggles.forEach(toggle => {
        toggle.addEventListener('click', function () {
            const submenu = this.nextElementSibling;
            const chevron = this.querySelector('.chevron');
            const isOpen = submenu.style.maxHeight && submenu.style.maxHeight !== '0px';

            // Đóng tất cả các submenu khác
            allDropdownToggles.forEach(otherToggle => {
                if (otherToggle !== this) {
                    otherToggle.nextElementSibling.style.maxHeight = null;
                    otherToggle.querySelector('.chevron').classList.remove('rotate-180');
                }
            });

            // Mở hoặc đóng submenu hiện tại
            submenu.style.maxHeight = isOpen ? null : submenu.scrollHeight + 'px';
            chevron.classList.toggle('rotate-180', !isOpen);
        });
    });
    // --- 4. TỰ ĐỘNG ACTIVE MENU DỰA TRÊN URL ---
    // Chức năng này sẽ chạy mỗi khi trang được tải
    function highlightMenuActiveOnLoad() {
        const currentPath = window.location.pathname;
        const allMenuLinks = menuList.querySelectorAll('a.menu-btn');
        let bestMatch = null;

        // Nếu ở trang chủ, chọn nút dashboard
        if (currentPath === '/' || currentPath === '/admin' || currentPath === '/admin/') {
            bestMatch = menuList.querySelector('a[data-tab="dashboard"]');
        } else {
            // Tìm kiếm mục menu khớp nhất với URL
            allMenuLinks.forEach(link => {
                // lấy attribute href để check với curl
                const href = link.getAttribute('href');
                if (currentPath.startsWith(href)) {
                    // Ưu tiên link dài hơn (khớp cụ thể hơn)
                    // Ví dụ: URL là /admin/campaign/report sẽ khớp với /admin/campaign/report thay vì /admin/campaign
                    if (!bestMatch || link.pathname.length > bestMatch.pathname.length) {
                        bestMatch = link;
                    }
                }
            });
        }
        if (bestMatch == null)
            bestMatch = menuList.querySelector('a[data-tab="dashboard"]');

        if (bestMatch) {
            setActiveButton(bestMatch);

            // Nếu mục menu nằm trong dropdown, mở dropdown đó ra
            const parentSubmenu = bestMatch.closest('.submenu');
            if (parentSubmenu) {
                const toggleButton = parentSubmenu.previousElementSibling;
                if (toggleButton && toggleButton.matches('.dropdown-toggle')) {
                    parentSubmenu.style.maxHeight = parentSubmenu.scrollHeight + 'px';
                    toggleButton.querySelector('.chevron').classList.add('rotate-180');
                }
            }
        } else {
            // Nếu không tìm thấy, mặc định active mục đầu tiên
            const firstButton = menuList.querySelector('.menu-btn');
            if (firstButton) {
                setActiveButton(firstButton);
            }
        }
    }

    // Chạy hàm khi trang tải xong
    highlightMenuActiveOnLoad();

    // Xử lý đóng sidebar trên mobile sau khi chọn menu item (nếu cần)
    menuList.addEventListener('click', (event) => {
        const target = event.target.closest('a.menu-btn');
        if (!target) return;

        if (window.innerWidth < 1024) {
            toggleSidebar(false);
        }
    });
});