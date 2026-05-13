class DataTable {
    constructor(config) {
        this.url = config.url;                 // API url
        this.tableBody = config.tableBody;     // tbody element
        this.paginationContainer = config.paginationContainer;     // tbody element
        this.renderRow = config.renderRow;     // function render row HTML
        this.currentPage = 0;
        this.data = [];
        this.perPage = 15;
        this.total = 0;
        this.start = 0;
        this.end = 15;
        this.skip_index = 1;
        // 🔥 filter chung
        this.filters = {
            keyword: "",
            status: "",
            fromDate: "",
            toDate: ""
        };
    }

    async loadData() {
        this.data = [];
        const requestBody = {
            index: this.currentPage,
            keyword: this.filters.keyword ?? "",   // thêm search vào POST body
            status: this.filters.status
                ? parseInt(this.filters.status)
                : null,
            fromDate: this.filters.fromDate
                ? new Date(this.filters.fromDate).toISOString()
                : null,
            toDate: this.filters.toDate
                ? new Date(this.filters.toDate).toISOString()
                : null
        };
        const response = await fetch(this.url, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(requestBody)
        });

        if (!response.ok) throw new Error("Lỗi khi gọi API"); 

        const res = await response.json();
        this.data.push(...res.thong_tin);
        this.skip_index = res.index;
        this.currentPage = res.index;
        this.perPage = res.page_size;
        this.total = res.total;
        this.start = res.start;
        this.end = res.end;

        this.renderTable();

        document.getElementById("page-info-start").textContent = this.start + 1;
        document.getElementById("page-info-end").textContent = this.end;
        document.getElementById("page-info-total").textContent = this.total;
    }

    renderTable() {
        const paginatedItems = this.data.slice(this.start, this.end);
        this.tableBody.innerHTML = "";
        paginatedItems.forEach((item, index) => {
            const row = document.createElement('tr');
            const rowClass = index % 2 === 0 ? 'bg-white' : 'bg-slate-50';
            row.className = `${rowClass} border-b hover:bg-blue-50 transition-colors duration-150`;
            row.innerHTML = this.renderRow(item);
            this.tableBody.appendChild(row);
        });

        this.setupPagination();
    }

    setupPagination() {
        this.paginationContainer.innerHTML = ''; // Xóa các nút cũ
        const pageCount = Math.ceil(this.total / this.perPage);
        if (pageCount <= 1) return;

        const ul = document.createElement('ul');
        ul.className = 'flex flex-wrap gap-1'; // Thêm khoảng cách giữa các nút, cho phép xuống hàng

        // Nút "Previous"
        ul.appendChild(this.createPageButton(this.currentPage > 1 ? this.currentPage - 1 : 1, 'Trước', this.currentPage === 1));

        // Hiển thị số trang với ellipsis
        const maxVisible = 5;
        let start = Math.max(1, this.currentPage - 2);
        let end = Math.min(this.pageCount, this.currentPage + 2);

        if (this.currentPage <= 3) {
            end = Math.min(pageCount, maxVisible);
        } else if (this.currentPage >= pageCount - 2) {
            start = Math.max(1, pageCount - maxVisible + 1);
        }

        if (start > 1) {
            ul.appendChild(this.createPageButton(1, 1, false, this.currentPage === 1));
            if (start > 2) {
                ul.appendChild(this.createEllipsis());
            }
        }

        for (let i = start; i <= end; i++) {
            ul.appendChild(this.createPageButton(i, i, false, i === this.currentPage));
        }

        if (end < pageCount) {
            if (end < pageCount - 1) {
                ul.appendChild(this.createEllipsis());
            }
            ul.appendChild(this.createPageButton(pageCount, pageCount, false, this.currentPage === pageCount));
        }

        // Nút "Next"
        ul.appendChild(this.createPageButton(this.currentPage < pageCount ? this.currentPage + 1 : pageCount, 'Sau', this.currentPage === pageCount));

        this.paginationContainer.appendChild(ul);
    }

    createEllipsis() {
        const li = document.createElement('li');
        li.className = 'px-3 py-1 text-gray-400 select-none';
        li.innerText = '...';
        return li;
    }

    createPageButton(page, content, disabled = false, active = false) {
        const li = document.createElement('li');
        const a = document.createElement('a');
        a.href = '#';
        a.dataset.page = page;
        a.innerHTML = content;

        // Base style cho tất cả nút
        let baseClasses = 'mx-1 flex items-center justify-center w-8 h-8 text-sm font-medium transition-colors duration-150';

        let stateClasses = '';
        if (disabled) {
            stateClasses = 'text-gray-400 cursor-not-allowed';
        } else if (active) {
            // Active = số có viền tròn xanh
            stateClasses = 'text-green-600 border border-green-600 rounded-full';
        } else {
            stateClasses = 'text-gray-700 hover:text-green-600';
        }

        a.className = `${baseClasses} ${stateClasses}`;

        if (!disabled) {
            a.addEventListener('click', (e) => {
                e.preventDefault();
                const pageNum = parseInt(e.target.dataset.page, 10);
                this.currentPage = pageNum;
                if (this.currentPage != this.skip_index)
                    this.loadData();
            });
        }
        li.appendChild(a);
        return li;
    }

    //// Hàm tìm kiếm
    //search(keyword) {
    //   this.searchKey = keyword;
    //    this.currentPage = 1;
    //    this.data = [];
    //    this.loadData();
    //}

    setFilter(key, value) {
        this.filters[key] = value;
        this.currentPage = 1;
        //this.loadData();
    }

}
