// Cache DOM elements
const elements = {
    loading: document.getElementById('loading-indicator'),
    form: document.getElementById('search-form'),
    region: document.getElementById('region'),
    city: document.getElementById('city'),
    university: document.getElementById('university'),
    results: document.getElementById('school-results'),
    pagination: document.getElementById('pagination'),
    noResults: document.getElementById('no-results')
};

// State management
const state = {
    allSchoolsData: [],
    currentPage: 1,
    perPage: 9,
    isLoading: false
};

// Show/hide loading
const toggleLoading = (show) => {
    state.isLoading = show;
    elements.loading.classList.toggle('hidden', !show);
};

// API calls with error handling
const fetchAPI = async (url, options = {}) => {
    try {
        toggleLoading(true);
        const response = await fetch(url, {
            ...options,
            headers: { 'Content-Type': 'application/json' }
        });
        if (!response.ok) throw new Error(`API Error: ${response.status}`);
        return await response.json();
    } catch (error) {
        console.error('API Error:', error);
        throw error;
    } finally {
        toggleLoading(false);
    }
};

// Update city options
function updateCityOptions() {
    const region = elements.region.value;
    let filteredSchools = state.allSchoolsData;
    if (region) {
        filteredSchools = filteredSchools.filter(s => s.area === region);
    }
    const uniqueCities = [...new Set(filteredSchools.map(s => s.city))].sort();
    elements.city.innerHTML = '<option style="line-height: 3px;" value="">Tất cả thành phố</option>' +
        uniqueCities.map(c => `<option style="line-height: 3px;" value="${c}">${c}</option>`).join('');
    elements.city.value = '';
    updateUniversityOptions(filteredSchools);
}

// Update university options
function updateUniversityOptions(filteredByRegion) {
    const city = elements.city.value;
    let filteredSchools = filteredByRegion;
    if (city) {
        filteredSchools = filteredSchools.filter(s => s.city === city);
    }
    const uniqueUniversities = [
        ...new Map(filteredSchools.map(s => [s.id, { name: s.name, id: s.id }])).values()
    ].sort((a, b) => a.name.localeCompare(b.name));
    elements.university.innerHTML = '<option style="line-height: 3px;" value="">Tất cả trường</option>' +
        uniqueUniversities.map(u => `<option style="line-height: 3px;" value="${u.id}">${u.name}</option>`).join('');
    elements.university.value = '';
}

// Render schools
function renderSchools(schools) {
    elements.results.innerHTML = '';
    if (!schools || !schools.length) {
        elements.noResults.classList.remove('hidden');
        elements.pagination.innerHTML = '';
        return;
    }
    elements.noResults.classList.add('hidden');
    schools.forEach(s => {
        const card = document.createElement('div');
        card.className = "bg-white rounded-lg shadow-md overflow-hidden flashcard flex flex-col h-full";
        card.innerHTML = `
            <div class="p-5 flex-1 flex flex-col" id="univesity_detail" value="${s.id}">
                <div class="flex items-center mb-4 min-h-[64px]">
                    <img src="${s.logo}" alt="Logo ${s.nameEn}" class="h-12 w-12 rounded-full object-cover mr-4 flex-shrink-0">
                    <div class="min-w-0 flex-1">
                        <h3 class="font-bold text-lg text-gray-800 truncate">${s.name}</h3>
                        <p class="text-sm text-gray-500 truncate">${s.nameEn}</p>
                    </div>
                </div>
                <div class="space-y-3 text-sm text-gray-700 flex-1">
                    <div class="flex items-center">
                        <i class="fas fa-graduation-cap w-5 text-center mr-2 text-blue-500 flex-shrink-0"></i>
                        <span class="min-w-0 flex-1"><span class="text-gray-600">Hệ học:</span> <strong class="truncate">${s.educationLevel}</strong></span>
                    </div>
                    <div class="flex items-center">
                        <i class="fas fa-map-marker-alt w-5 text-center mr-2 text-blue-500 flex-shrink-0"></i>
                        <span class="min-w-0 flex-1"><span class="text-gray-600">Khu vực:</span> <strong class="truncate">${s.area}</strong></span>
                    </div>
                    <div class="flex items-center">
                        <i class="fas fa-calendar-alt w-5 text-center mr-2 text-blue-500 flex-shrink-0"></i>
                        <span class="min-w-0 flex-1"><span class="text-gray-600">Hạn nộp:</span> <strong class="truncate">${s.deadline}</strong></span>
                    </div>
                </div>
            </div>
            <a href="#" class="block bg-blue-50 hover:bg-blue-100 text-blue-700 font-semibold text-center py-3 text-sm transition duration-300 mt-auto school-detail-btn" data-from = "${s.from}" data-id="${s.id}">Xem chi tiết</a>
        `;
        elements.results.appendChild(card);
    });

    // Gắn sự kiện click cho nút 'Xem chi tiết'
    const detailBtns = document.querySelectorAll('.school-detail-btn');
    detailBtns.forEach(btn => {
        btn.addEventListener('click', async function(e) {
            e.preventDefault();
            const schoolId = btn.getAttribute('data-id');
            try {
                toggleLoading(true);
                const response = await fetch('/School/GetPostsOfSchool', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ id: schoolId, index: 1, page_size: 1 })
                });
                const data = await response.json();
                // Lưu data vào localStorage để truyền sang trang chi tiết
                localStorage.setItem('schoolDetailData', JSON.stringify(data));
               /* window.location.href = `/CommonShow/Details?request=${data.thong_tin[0].slug}`;*/
                window.location.href = `/CommonShow/Details?request=${data.thong_tin[0].slug}&from=${data.thong_tin[0].from}`;
            } catch (error) {
                alert('Không lấy được dữ liệu chi tiết trường!');
            } finally {
                toggleLoading(false);
            }
        });
    });
}

// Render pagination
function renderPagination(total) {
    const totalPages = Math.ceil(total / state.perPage);
    elements.pagination.innerHTML = '';
    if (totalPages <= 1) return;

    // Previous button
    const prevButton = document.createElement('button');
    prevButton.className = `px-3 py-2 rounded-md ${state.currentPage === 1 ? 'bg-gray-200 text-gray-500 cursor-not-allowed' : 'bg-blue-600 text-white hover:bg-blue-700'}`;
    prevButton.innerHTML = '<i class="fas fa-chevron-left"></i>';
    prevButton.disabled = state.currentPage === 1;
    prevButton.onclick = () => {
        if (state.currentPage > 1) {
            state.currentPage--;
            getData();
        }
    };
    elements.pagination.appendChild(prevButton);

    // Page numbers
    const totalPagesToShow = 5;
    let startPage = Math.max(1, state.currentPage - Math.floor(totalPagesToShow / 2));
    let endPage = Math.min(totalPages, startPage + totalPagesToShow - 1);
    if (endPage - startPage < totalPagesToShow - 1) {
        startPage = Math.max(1, endPage - totalPagesToShow + 1);
    }
    for (let i = startPage; i <= endPage; i++) {
        const pageButton = document.createElement('button');
        pageButton.className = `px-3 py-2 rounded-md ${state.currentPage === i ? 'bg-blue-600 text-white' : 'bg-gray-200 hover:bg-gray-300'}`;
        pageButton.textContent = i;
        pageButton.onclick = () => {
            state.currentPage = i;
            getData();
        };
        elements.pagination.appendChild(pageButton);
    }

    // Next button
    const nextButton = document.createElement('button');
    nextButton.className = `px-3 py-2 rounded-md ${state.currentPage === totalPages ? 'bg-gray-200 text-gray-500 cursor-not-allowed' : 'bg-blue-600 text-white hover:bg-blue-700'}`;
    nextButton.innerHTML = '<i class="fas fa-chevron-right"></i>';
    nextButton.disabled = state.currentPage === totalPages;
    nextButton.onclick = () => {
        if (state.currentPage < totalPages) {
            state.currentPage++;
            getData();
        }
    };
    elements.pagination.appendChild(nextButton);
}

// Lấy dữ liệu trường theo filter và phân trang
async function getData() {
    try {
        const area = elements.region.value;
        const city = elements.city.value;
        const university = elements.university.value;
        const url = `/School/GetData?area=${encodeURIComponent(area)}&city=${encodeURIComponent(city)}&universityId=${encodeURIComponent(university)}&index=${encodeURIComponent(state.currentPage)}&page_size=${encodeURIComponent(state.perPage)}`;
        const data = await fetchAPI(url);
        renderSchools(data.thong_tin);
        renderPagination(data.total);
    } catch (error) {
        console.error('Error fetching filtered data:', error);
    }
}

// Sự kiện thay đổi region
elements.region.addEventListener('change', () => {
    updateCityOptions();
});

// Sự kiện thay đổi city
elements.city.addEventListener('change', () => {
    const city = elements.city.value;
    if (city) {
        const found = state.allSchoolsData.find(s => s.city === city);
        if (found) {
            if (elements.region.value !== found.area) {
                elements.region.value = found.area;
                updateCityOptions();
                elements.city.value = city;
            }
        }
    }
    let filteredByRegion = state.allSchoolsData;
    if (elements.region.value) {
        filteredByRegion = state.allSchoolsData.filter(s => s.area === elements.region.value);
    }
    updateUniversityOptions(filteredByRegion);
});

// Sự kiện thay đổi university
elements.university.addEventListener('change', () => {
    const universityId = elements.university.value;
    if (universityId) {
        const found = state.allSchoolsData.find(s => s.id == universityId);
        if (found) {
            let needUpdate = false;
            if (elements.region.value !== found.area) {
                elements.region.value = found.area;
                needUpdate = true;
            }
            if (elements.city.value !== found.city) {
                if (needUpdate) updateCityOptions();
                elements.city.value = found.city;
            }
            updateUniversityOptions(state.allSchoolsData.filter(s => s.area === found.area));
            elements.university.value = universityId;
        }
    }
});

// Sự kiện submit form
elements.form.addEventListener('submit', (e) => {
    e.preventDefault();
    state.currentPage = 1;
    getData();
});

// Khởi tạo
window.addEventListener('DOMContentLoaded', async () => {
    try {
        const data = await fetchAPI('/School/GetAllSchools');
        state.allSchoolsData = data;
        updateCityOptions();
        await getData();
    } catch (error) {
        console.error('Initialization error:', error);
    }
});