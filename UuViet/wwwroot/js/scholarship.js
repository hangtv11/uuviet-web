let page = 1;
let perPage = 9;
let total = 1;
let pagination = document.getElementById('pagination');
let degreelevelSelect = document.getElementById('program');
let regionSelect = document.getElementById('region');
let typeSelect = document.getElementById('typesc');
function renderScholarships(Scholarships) {
    const container = document.getElementById('scholarship-results');
    container.innerHTML = '';

    Scholarships.forEach(s => {
        const card = document.createElement('div');
        card.className = "bg-white rounded-lg shadow-md overflow-hidden flashcard";
        card.innerHTML = `
    <div class="p-5">
        <div class="flex items-center mb-4">
            <img src="${s.path}" alt="Logo ${s.title}" class="h-12 w-12 rounded-full object-cover mr-4">
                <div>
                    <h3 class="font-bold text-lg text-gray-800">${s.title}</h3>
                </div>
        </div>
        <div class="space-y-3 text-sm text-gray-700">
            <div class="flex items-center"><i class="fas fa-graduation-cap w-5 text-center mr-2 text-blue-500"></i><span>Hệ học: <strong>${s.program}</strong></span></div>
            <div class="flex items-center"><i class="fas fa-map-marker-alt w-5 text-center mr-2 text-blue-500"></i><span>Khu vực: <strong>${s.address}</strong></span></div>
            <div class="flex items-center"><i class="fas fa-calendar-alt w-5 text-center mr-2 text-blue-500"></i><span>Hạn nộp: <strong>${s.end_date}</strong></span></div>
            <div class="flex items-start"><i class="fas fa-gift w-5 text-center mr-2 text-blue-500 mt-1"></i><span>Mức hỗ trợ: <strong>${s.support}</strong></span></div>
        </div>
    </div>
    <a href="#" class="block bg-blue-50 hover:bg-blue-100 text-blue-700 font-semibold text-center py-3 text-sm transition duration-300 detail-btn-view"
    data-from= "${s.from}" data-slug="${s.slug}">Xem chi tiết</a>
    `;
        container.appendChild(card);
    });

    // Gắn sự kiện click cho nút 'Xem chi tiết'
    const detailBtns = document.querySelectorAll('.detail-btn-view');
    detailBtns.forEach(btn => {
        btn.addEventListener('click', async function (e) {
            e.preventDefault();
            const slug = btn.getAttribute('data-slug');
            const from = btn.getAttribute('data-from');
            try {
               
                window.location.href = `/CommonShow/Details?request=${slug}&from=${from}`;
            } catch (error) {
                alert('Không lấy được dữ liệu chi tiết trường!');
            }
        });
    });
}

//document.getElementById('loadMoreButton').addEventListener('click', async () => {
//    page++;
//    await getData();
//    renderScholarships();
//    renderPagination(data.total);
//});

// Giả lập dữ liệu ban đầu cho demo
window.addEventListener('DOMContentLoaded', async () => {
    renderDataRegion();
    renderDataDegreeLevel();
    renderDataTypesc();
    await getData();

    document.getElementById('btnSearch').addEventListener('click', () => {
        page = 1; // reset về trang đầu khi tìm kiếm
        getData();
    });

});


async function getData() {
    const filters = getFilterValues();

    const response = await fetch('/Scholarship/GetData', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
            index: page,
            program: filters.program,
            region: filters.region,
            scholarshipType: filters.scholarshipType
        })
    });

    if (!response.ok) throw new Error("Lỗi khi gọi API");

    const data = await response.json();
    renderScholarships(data.thong_tin);
    renderPagination(data.total);
}

// Render pagination
function renderPagination(total) {
    const totalPages = Math.ceil(total / perPage);
    pagination.innerHTML = '';
    if (totalPages <= 1) return;

    // Previous button
    const prevButton = document.createElement('button');
    prevButton.className = `px-3 py-2 rounded-md ${page === 1 ? 'bg-gray-200 text-gray-500 cursor-not-allowed' : 'bg-blue-600 text-white hover:bg-blue-700'}`;
    prevButton.innerHTML = '<i class="fas fa-chevron-left"></i>';
    prevButton.disabled = page === 1;
    prevButton.onclick = () => {
        if (page > 1) {
            page--;
            getData();
        }
    };
    pagination.appendChild(prevButton);

    // Page numbers
    const totalPagesToShow = 5;
    let startPage = Math.max(1, page - Math.floor(totalPagesToShow / 2));
    let endPage = Math.min(totalPages, startPage + totalPagesToShow - 1);
    if (endPage - startPage < totalPagesToShow - 1) {
        startPage = Math.max(1, endPage - totalPagesToShow + 1);
    }
    for (let i = startPage; i <= endPage; i++) {
        const pageButton = document.createElement('button');
        pageButton.className = `px-3 py-2 rounded-md ${page === i ? 'bg-blue-600 text-white' : 'bg-gray-200 hover:bg-gray-300'}`;
        pageButton.textContent = i;
        pageButton.onclick = () => {
            page = i;
            getData();
        };
        pagination.appendChild(pageButton);
    }

    // Next button
    const nextButton = document.createElement('button');
    nextButton.className = `px-3 py-2 rounded-md ${page === totalPages ? 'bg-gray-200 text-gray-500 cursor-not-allowed' : 'bg-blue-600 text-white hover:bg-blue-700'}`;
    nextButton.innerHTML = '<i class="fas fa-chevron-right"></i>';
    nextButton.disabled = page === totalPages;
    nextButton.onclick = () => {
        if (page < totalPages) {
            page++;
            getData();
        }
    };
    pagination.appendChild(nextButton);
}
function renderDataRegion() {
    // Khởi tạo TomSelect trước (chưa có dữ liệu)

    // Gọi API lấy dữ liệu
    fetch('/Scholarship/ListRegion') // URL API server trả dữ liệu
        .then(res => res.json())
        .then(data => {
            //// clear option cũ
            //regionSelect.clearOptions();

            //// thêm option mới từ server
            //data.forEach(item => {
            //    regionSelect.addOption({ value: item.id, text: item.name });
            //});

            //// render lại
            //regionSelect.refreshOptions(false);

            const datamap = data.sort((a, b) =>
                (a.title || '').localeCompare(b.title || '')
            );

            regionSelect.innerHTML =
                '<option value="">Chọn khu vực</option>' +
                datamap.map(c => `<option value="${c.id}">${c.name}</option>`).join('');

            regionSelect.value = '';

        })
        .catch(err => console.error("Lỗi load categories:", err));
}
function renderDataDegreeLevel() {
    // Khởi tạo TomSelect trước (chưa có dữ liệu)

    // Gọi API lấy dữ liệu
    fetch('/Scholarship/ListProgram') // URL API server trả dữ liệu
        .then(res => res.json())
        .then(data => {
            //// clear option cũ
            //degreelevelSelect.clearOptions();

            //// thêm option mới từ server
            //data.forEach(item => {
            //    degreelevelSelect.addOption({ value: item.id, text: item.name });
            //});

            //// render lại
            //degreelevelSelect.refreshOptions(false);


            const datamap = data.sort((a, b) =>
                (a.title || '').localeCompare(b.title || '')
            );

            degreelevelSelect.innerHTML =
                '<option value="">Chọn hệ học</option>' +
            datamap.map(c => `<option value="${c.id}">${c.name}</option>`).join('');

            degreelevelSelect.value = '';
        })
        .catch(err => console.error("Lỗi load categories:", err));
}
function renderDataTypesc() {
   

    const data = [
        { id: 'government', name: 'Chính phủ (MOE, ICDF, OCAC)' },
        { id: 'school', name: 'Học bổng trường' },
        { id: 'enterprise', name: 'Học bổng doanh nghiệp' },
        { id: 'internal', name: 'Học bổng nội bộ / ngành' }
    ];


    const datamap = data.sort((a, b) =>
        (a.title || '').localeCompare(b.title || '')
    );

    typeSelect.innerHTML =
        '<option value="">Chọn loại học bổng</option>' +
        datamap.map(c => `<option value="${c.id}">${c.name}</option>`).join('');

    typeSelect.value = '';
}
function getFilterValues() {
    return {
        program: document.getElementById('program')?.value || null,
        region: document.getElementById('region')?.value || null,
        scholarshipType: document.getElementById('scholarship-type')?.value || null
    };
}