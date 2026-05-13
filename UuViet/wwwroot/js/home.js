let config = {};
let hero = document.getElementById('hero');
let timeline = document.getElementById('timeline');
let services = document.getElementById('services');
let testimonials = document.getElementById('testimonials');


document.addEventListener('DOMContentLoaded', function () {
    GetDataConfig();
    initSlider();
    initRegionMap();
    initPopup();
});

/* =========================
   SLIDER
========================= */
async function initSlider() {
    const VISIBLE_COUNT = 3;
    let currentIndex = 0;
    let schools = [];

    try {
        const res = await fetch('/Home/GetPartnerSchools');
        schools = await res.json();
    } catch (e) {
        console.error('Load schools error', e);
    }

    const logoSlider = document.getElementById('logo-slider');
    const arrowLeft = document.getElementById('arrowLeft');
    const arrowRight = document.getElementById('arrowRight');

    function render() {
        const visible = schools.slice(currentIndex, currentIndex + VISIBLE_COUNT);

        logoSlider.innerHTML = visible.map(s => `
            <div class="flex-shrink-0 w-[280px] cursor-pointer" onclick="window.location.href='/School/Index'">
                <div class="bg-white rounded-lg p-4 shadow-sm border flex items-center space-x-4">
                    <img src="${s.logo}" class="w-12 h-12 object-contain rounded-md">
                    <div>
                        <h3 class="text-sm font-semibold">${s.name}</h3>
                        <p class="text-xs text-gray-500">${s.city}</p>
                    </div>
                </div>
            </div>
        `).join('');

        arrowLeft.disabled = currentIndex === 0;
        arrowRight.disabled = currentIndex + VISIBLE_COUNT >= schools.length;
    }

    arrowLeft?.addEventListener('click', () => {
        currentIndex = Math.max(0, currentIndex - 2);
        render();
    });

    arrowRight?.addEventListener('click', () => {
        currentIndex = Math.min(schools.length - VISIBLE_COUNT, currentIndex + 2);
        render();
    });

    document.addEventListener('keydown', e => {
        if (e.key === 'ArrowLeft') arrowLeft.click();
        if (e.key === 'ArrowRight') arrowRight.click();
    });

    render();
}

/* =========================
   MAP REGION
========================= */
function initRegionMap() {
    const cards = document.querySelectorAll('.region-card');
    const dots = document.querySelectorAll('.floating-dot');

    cards.forEach(card => {
        card.addEventListener('mouseenter', () => {
            const region = card.dataset.region;

            cards.forEach(c => c.classList.remove('active'));
            card.classList.add('active');

            dots.forEach(dot => {
                if (dot.dataset.region === region) {
                    dot.style.transform = 'scale(1.6)';
                } else {
                    dot.style.transform = 'scale(1)';
                }
            });
        });
    });
}

/* =========================
   POPUP
========================= */
function initPopup() {
    const toggleBtn = document.getElementById('toggleBtn');
    const popup = document.getElementById('consultationPopup');
    const closeBtn = document.getElementById('closeBtn');
    const form = document.getElementById('consultationForm');

    function show() {
        popup.classList.add('show');
        toggleBtn.innerHTML = '✖';
    }

    function hide() {
        popup.classList.remove('show');
        toggleBtn.innerHTML = '💬';
    }

    toggleBtn?.addEventListener('click', () => {
        popup.classList.contains('show') ? hide() : show();
    });

    closeBtn?.addEventListener('click', hide);

    form?.addEventListener('submit', e => {
        e.preventDefault();
        alert('Đăng ký thành công!');
        form.reset();
        hide();
    });
}
function selectRegion(regionId) {
    // Cập nhật điểm trên bản đồ
    document.querySelectorAll('.floating-dot').forEach(dot => {
        dot.classList.remove('active');
    });
    document.getElementById(`dot-${regionId}`).classList.add('active');

    // Cập nhật thẻ danh sách
    document.querySelectorAll('.region-card').forEach(card => {
        card.classList.remove('active');
    });
    const activeCard = document.getElementById(`card-${regionId}`);
    activeCard.classList.add('active');

    // Tự động cuộn đến thẻ nếu trên mobile
    if (window.innerWidth < 1024) {
        activeCard.scrollIntoView({ behavior: 'smooth', block: 'nearest' });
    }
}
function esc(str) { return String(str || '').replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;'); }

/*Lấy data từ db để hiển thị các phần cấu hình*/
async function GetDataConfig() {
    try {
        const res = await fetch('/Home/GetHomeConfig');
        config = await res.json();
    } catch (e) {
       /* showToast_error('Lỗi lấy cấu hình', e);*/
    }
    renderConfig();
}
function renderConfig() {
    const h = config.hero || {};
    const highlightedTitle = (h.title || "")
        .replace(h.highlight || "", `<span class="text-brand-orange">${esc(h.highlight)}</span>`);
    hero.innerHTML = ``;
    hero.innerHTML =`<section  class="hero-section pt-10 pb-10 md:pt-16 md:pb-16 px-4" 
    style=" background-image: url('${config.hero?.background || ''}');background-size: cover; background-position: center;">
     ${config.hero?.background ? `<div class="absolute inset-0 "></div>` : ''}       
    <div class="container mx-auto max-w-5xl relative z-10">
            <div class="flex flex-col items-center text-center mb-10">
            ${h.badge ? `
                <div class="inline-block px-4 py-1.5 rounded-full bg-brand-soft mb-6">
                    <span class="text-[10px] md:text-sm font-bold uppercase tracking-widest text-brand-brown">
                        ${esc(h.badge)}
                    </span>
                </div>
            ` : ''}
                

                <h1 class="text-3xl md:text-5xl font-black mb-6 tracking-tight leading-tight text-brand-brown max-w-4xl">
                     ${highlightedTitle}
                </h1>

                <p class="text-sm md:text-lg font-medium max-w-2xl mx-auto mb-8 text-gray-600">
                    ${esc(h.description)}
                </p>

                <div class="flex flex-row gap-4 justify-center w-full max-w-md">
                    <a href="#timeline" class="btn-primary px-8 py-3.5 rounded-xl font-bold text-xs uppercase tracking-wider flex-1">
                         ${esc(h.buttons?.[0]?.text || '')}
                    </a>
                    <a href="#contact" class="btn-outline px-8 py-3.5 rounded-xl font-bold text-xs uppercase tracking-wider flex-1">
                        ${esc(h.buttons?.[1]?.text || '')}
                    </a>
                </div>
            </div>

            <!-- Các cấu hình chỉ số -->
            <div class="grid grid-cols-3 md:grid-cols-6 gap-1.5 md:gap-3 mb-2 md:mb-4">
                ${config.stats?.map(s => `
                        <div class="stat-card py-2 md:py-3 px-1 rounded-lg md:rounded-xl text-center">
                            <div class="text-lg md:text-2xl font-black text-brand-orange leading-none">
                                ${esc(s.value)}
                            </div>
                            <div class="text-[7px] md:text-[8px] uppercase font-extrabold text-brand-brown/60 mt-1">
                                ${esc(s.label)}
                            </div>
                        </div>
                 `).join('') || ''}

            </div>
        </div>
         <!-- Cấu hình logo các trường -->
        <div class="logo-slider mx-auto max-w-7xl">
            <div class="logo-track">
                  ${[...(config.partners || []), ...(config.partners || [])].map(p => `
                        <div class="partner-item">
                            <img src="${esc(p.logo)}" class="partner-logo" alt="${esc(p.name)}">
                            <span class="partner-text">${esc(p.name)}</span>
                        </div>
                    `).join('')}
            </div>
        </div>
    </section>`

    timeline.innerHTML = ``;
    timeline.innerHTML = `
     <div class="timeline-line"></div>

        ${config.timeline?.map((t, i) => `
                        <div class="relative mb-12 md:mb-8">
                            <div class="timeline-dot top-0"></div>

                            <div class="md:flex items-center justify-between w-full">

                                ${i % 2 === 0 ? `
                                <div class="hidden md:block w-5/12 text-right pr-12">
                                    <span class="text-brand-orange font-black text-xl">
                                        ${esc(t.time)}
                                    </span>
                                </div>
                                ` : ''}

                                <div class="md:w-5/12 pl-12 md:pl-12">
                                    <div class="md:hidden text-brand-orange font-bold mb-2">
                                        ${esc(t.time)}
                                    </div>
                                    <h4 class="text-xl font-bold text-brand-brown mb-3">
                                        ${esc(t.title)}
                                    </h4>
                                    <p class="text-gray-600 text-sm leading-relaxed">
                                        ${esc(t.description)}
                                    </p>
                                </div>

                                ${i % 2 !== 0 ? `
                                <div class="hidden md:block w-5/12 pl-12">
                                    <span class="text-brand-orange font-black text-xl">
                                        ${esc(t.time)}
                                    </span>
                                </div>
                                ` : ''}

                            </div>
                        </div>
            `).join('') || ''}
    `;

    services.innerHTML = ``;
    services.innerHTML = `
        ${config.services?.map(s => `
                        <div class="bg-white p-8 rounded-xl shadow-lg feature-card text-center">
                            <div class="bg-${s.color}-100 text-${s.color}-600 rounded-full w-16 h-16 flex items-center justify-center mx-auto mb-6">
                                <i class="fas ${esc(s.icon)} text-3xl"></i>
                            </div>
                            <h3 class="text-xl font-bold mb-3">${esc(s.title)}</h3>
                            <p class="text-gray-600">${esc(s.description)}</p>
                        </div>
        `).join('') || ''}
    `;

    testimonials.innerHTML = ``;
    testimonials.innerHTML = `
        ${config.testimonials?.map(t => `
                        <div class="bg-white p-8 rounded-xl shadow-lg feature-card">
                            <p class="text-gray-600 mb-6 italic">
                                "${esc(t.content)}"
                            </p>
                            <div class="flex items-center">
                                <img src="${esc(t.avatar)}" class="w-12 h-12 rounded-full mr-4">
                                <div>
                                    <p class="font-bold text-gray-900">${esc(t.name)}</p>
                                    <p class="text-sm text-blue-600">${esc(t.meta)}</p>
                                </div>
                            </div>
                        </div>
        `).join('') || ''}
    `;

}