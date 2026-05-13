//let config = {
//    hero: {
//        badge: "Cử nhân thiết kế bởi Đại học Top 1% Thế giới",
//        title: "NHẬN BẰNG QUỐC TẾ TẠI VIỆT NAM",
//        highlight: "QUỐC TẾ",
//        description: "Lộ trình giáo dục tinh hoa chuyển tiếp từ các đại học hàng đầu Thế giới dành cho sinh viên Việt Nam.",
//        buttons: [
//            { text: "Lộ trình học", link: "#" },
//            { text: "Tư vấn ngay", link: "#" }
//        ]
//    },
//    stats: [
//        { value: "17", label: "Đại học" },
//        { value: "20+", label: "Bằng cấp" },
//        { value: "125+", label: "Ngành" },
//        { value: "75%", label: "Học bổng" }
//    ],
//    partners: [
//        { name: "NTU", logo: "https://www.unirank.org/i/logos-seals/national-taiwan-university-tw-logo-seal.png" },
//        { name: "NYCU", logo: "https://www.unirank.org/i/logos-seals/national-yang-ming-chiao-tung-university-tw-logo-seal.png" }
//    ],
//    timeline: [
//        { time: "01 - 03 tháng đầu", title: "Định hướng & Ngoại ngữ", description: "Xác định mục tiêu ngành học và nâng cao năng lực tiếng Anh học thuật." }
//    ],
//    services: [
//        { title: "Tư Vấn 1:1 Miễn Phí", description: "Phân tích hồ sơ năng lực và định hướng lộ trình phù hợp nhất.", icon: "fa-comments", color: "blue" },
//        { title: "Săn Học Bổng Toàn Phần", description: "Chiến lược săn học bổng và hỗ trợ hoàn thiện bài luận cá nhân.", icon: "fa-award", color: "indigo" }
//    ],
//    testimonials: [
//        { content: "Nhờ chương trình, em đã apply thành công học bổng toàn phần. Quy trình cực kỳ chuyên nghiệp!", name: "Nguyễn Thu Trang", meta: "Học bổng 100% - NTU", avatar: "https://i.pravatar.cc/150?u=trang" }
//    ]
//};
let config = {};
function esc(str) { return String(str || '').replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;'); }

function updateConfig(section, key, value) { config[section][key] = value; renderPreview(); }
function updateHeroBtn(idx, key, value) { config.hero.buttons[idx][key] = value; renderPreview(); }

function addItem(type) {
    const templates = {
        stats: { value: '0', label: 'Nhãn' },
        partners: { name: '', logo: '' },
        timeline: { time: '', title: '', description: '' },
        services: { title: '', description: '', icon: 'fa-star', color: 'blue' },
        testimonials: { content: '', name: '', meta: '', avatar: 'https://placehold.co/48' }
    };
    config[type].push({ ...templates[type] });
    renderEditors();
    renderPreview();
}

function removeItem(type, idx) {
    config[type].splice(idx, 1);
    renderEditors();
    renderPreview();
}
function updateHeroBgPreview() {
    const el = document.getElementById("hero-bg-preview");
    if (!el) return;

    el.src = config.hero?.background || "https://placehold.co/600x200";
}
async function uploadImageBase64(event, callback) {
  const file = event.target.files[0];
    if (!file) return;

    const formData = new FormData();
    formData.append("file", file);

    try {
        const res = await fetch('/admin/news/UploadImage', {
            method: 'POST',
            body: formData
        });

        const data = await res.json();
        if (!res.ok) throw new Error(data.message);

        callback(data.url); // ✅ trả url

    } catch (err) {
        console.error(err);
        showToast_error("Upload hình ảnh lỗi");
    }
}
//function uploadAvatar(event, index) {
//    const file = event.target.files[0];
//    if (!file) return;

//    const reader = new FileReader();

//    reader.onload = function (e) {
//        config.testimonials[index].avatar = e.target.result;
//        renderPreview();
//        // render lại editor để update ảnh preview
//        document.getElementById('editor-testimonials').dispatchEvent(new Event('refresh'));
//    };

//    reader.readAsDataURL(file);
//}
function renderEditors() {
    // Hero
    document.getElementById('hero-badge').value = config.hero.badge;
    document.getElementById('hero-title').value = config.hero.title;
    document.getElementById('hero-highlight').value = config.hero.highlight;
    document.getElementById('hero-desc').value = config.hero.description;
    document.getElementById('hero-btn1').value = config.hero.buttons[0]?.text || '';
    document.getElementById('hero-btn2').value = config.hero.buttons[1]?.text || '';
    document.getElementById('hero-background').value = config.hero?.background || '';

    // Stats
    document.getElementById('editor-stats').innerHTML = config.stats.map((s, i) => `
            <div class="flex gap-2">
                <input class="w-1/4" value="${esc(s.value)}" oninput="config.stats[${i}].value=this.value;renderPreview()">
                <input class="w-2/3" value="${esc(s.label)}" oninput="config.stats[${i}].label=this.value;renderPreview()">
                <button class="btn-delete" onclick="removeItem('stats', ${i})"><i class="fa-solid fa-trash-can"></i></button>
            </div>`).join('');

    // Services
    document.getElementById('editor-services').innerHTML = config.services.map((s, i) => `
            <div class="bg-slate-50 p-3 rounded-lg space-y-2 relative">
                <button class="btn-delete absolute top-2 right-2" onclick="removeItem('services', ${i})"><i class="fa-solid fa-xmark"></i></button>
                <input value="${esc(s.title)}" placeholder="Tên dịch vụ" oninput="config.services[${i}].title=this.value;renderPreview()">
                <textarea placeholder="Mô tả" oninput="config.services[${i}].description=this.value;renderPreview()">${esc(s.description)}</textarea>
                <div class="grid grid-cols-2 gap-2">
                    <select onchange="config.services[${i}].color=this.value;renderPreview()">
                        <option value="blue" ${s.color === 'blue' ? 'selected' : ''}>Xanh dương</option>
                        <option value="indigo" ${s.color === 'indigo' ? 'selected' : ''}>Tím</option>
                        <option value="green" ${s.color === 'green' ? 'selected' : ''}>Xanh lá</option>
                    </select>
                    <input value="${esc(s.icon)}" placeholder="Icon (fa-icon)" oninput="config.services[${i}].icon=this.value;renderPreview()">
                </div>
            </div>`).join('');

    // Timeline
    document.getElementById('editor-timeline').innerHTML = config.timeline.map((t, i) => `
            <div class="bg-slate-50 p-3 rounded-lg space-y-2 relative">
                <button class="btn-delete absolute top-2 right-2" onclick="removeItem('timeline', ${i})"><i class="fa-solid fa-xmark"></i></button>
                <input value="${esc(t.time)}" placeholder="Thời gian (vd: Tháng 01)" oninput="config.timeline[${i}].time=this.value;renderPreview()">
                <input value="${esc(t.title)}" placeholder="Tiêu đề" oninput="config.timeline[${i}].title=this.value;renderPreview()">
                <textarea placeholder="Mô tả" oninput="config.timeline[${i}].description=this.value;renderPreview()">${esc(t.description)}</textarea>
            </div>`).join('');

    // Testimonials
    document.getElementById('editor-testimonials').innerHTML = config.testimonials.map((t, i) => `
            <div class="bg-slate-50 p-3 rounded-lg space-y-2 relative">
                <button class="btn-delete absolute top-2 right-2" onclick="removeItem('testimonials', ${i})"><i class="fa-solid fa-xmark"></i></button>
                <textarea oninput="config.testimonials[${i}].content=this.value;renderPreview()">${esc(t.content)}</textarea>
                <div class="grid grid-cols-2 gap-2">
                    <input value="${esc(t.name)}" placeholder="Tên" oninput="config.testimonials[${i}].name=this.value;renderPreview()">
                    <input value="${esc(t.meta)}" placeholder="Thông tin thêm" oninput="config.testimonials[${i}].meta=this.value;renderPreview()">
                </div>
         
            <div class="flex items-center gap-2">
                <img src="${t.avatar || 'https://placehold.co/60x60'}"
                     class="w-12 h-12 rounded-full object-cover border" />

                <input value="${esc(t.avatar || '')}"
                    placeholder="Link ảnh"
                    class="flex-1"
                    oninput="config.testimonials[${i}].avatar=this.value;renderPreview()">

                <input type="file" accept="image/*"
                    onchange="uploadImageBase64(event, (url) => {  config.testimonials[${i}].avatar = url;renderPreview();})"
                    class="text-xs">
            </div>
            </div>`).join('');

    // Partners
    document.getElementById('editor-partners').innerHTML = config.partners.map((p, i) => `
            <div class="flex gap-2">
                <input class="w-1/3" value="${esc(p.name)}" placeholder="Tên" oninput="config.partners[${i}].name=this.value;renderPreview()">
                <input class="w-2/3" value="${esc(p.logo)}" placeholder="URL Logo" oninput="config.partners[${i}].logo=this.value;renderPreview()">
                <button class="btn-delete" onclick="removeItem('partners', ${i})"><i class="fa-solid fa-trash-can"></i></button>
            </div>`).join('');
}

function renderPreview() {
    const h = config.hero || {};

    const highlightedTitle = (h.title || "")
        .replace(h.highlight || "", `<span class="text-brand-orange">${esc(h.highlight)}</span>`);

    document.getElementById('preview-content').innerHTML = `

        <!-- HERO -->
        <section class="hero-section pt-10 pb-10 md:pt-16 md:pb-16 px-4" style=" background-image: url('${config.hero?.background || ''}');background-size: cover; background-position: center;">
         ${config.hero?.background ? `<div class="absolute inset-0 "></div>` : ''}   
        <div class="container mx-auto max-w-5xl relative z-10">

                <div class="flex flex-col items-center text-center mb-10">

                    ${h.badge ? `
                    <div class="inline-block px-4 py-1.5 rounded-full bg-brand-soft mb-6">
                        <span class="text-[10px] md:text-sm font-bold uppercase tracking-widest text-brand-brown">
                            ${esc(h.badge)}
                        </span>
                    </div>` : ''}

                    <h1 class="text-3xl md:text-5xl font-black mb-6 tracking-tight leading-tight text-brand-brown max-w-4xl">
                        ${highlightedTitle}
                    </h1>

                    <p class="text-sm md:text-lg font-medium max-w-2xl mx-auto mb-8 text-gray-600">
                        ${esc(h.description)}
                    </p>

                    <div class="flex flex-row gap-4 justify-center w-full max-w-md">
                        <a href="#" class="btn-primary px-8 py-3.5 rounded-xl font-bold text-xs uppercase tracking-wider flex-1">
                            ${esc(h.buttons?.[0]?.text || '')}
                        </a>
                        <a href="#" class="btn-outline px-8 py-3.5 rounded-xl font-bold text-xs uppercase tracking-wider flex-1">
                            ${esc(h.buttons?.[1]?.text || '')}
                        </a>
                    </div>
                </div>

                <!-- STATS -->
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

            <!-- PARTNER SLIDER -->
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
        </section>


        <!-- TIMELINE -->
        <section id="timeline" class="py-20 bg-white">
            <div class="container mx-auto px-4 max-w-5xl">
                <h2 class="section-title text-3xl font-bold text-center text-brand-brown mb-16">
                    LỘ TRÌNH CHUẨN BỊ DU HỌC
                </h2>

                <div class="timeline-container">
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

                                <div class="md:w-5/12 pl-12">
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

                </div>
            </div>
        </section>


        <!-- SERVICES -->
        <section id="services" class="py-10 md:py-8">
            <div class="container mx-auto px-6">
                <div class="text-center mb-12">
                    <h2 class="section-title text-3xl font-bold text-brand-brown">
                        Dịch Vụ Toàn Diện
                    </h2>
                </div>

                <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-8">
                    ${config.services?.map(s => `
                        <div class="bg-white p-8 rounded-xl shadow-lg feature-card text-center">
                            <div class="bg-${s.color}-100 text-${s.color}-600 rounded-full w-16 h-16 flex items-center justify-center mx-auto mb-6">
                                <i class="fas ${esc(s.icon)} text-3xl"></i>
                            </div>
                            <h3 class="text-xl font-bold mb-3">${esc(s.title)}</h3>
                            <p class="text-gray-600">${esc(s.description)}</p>
                        </div>
                    `).join('') || ''}
                </div>
            </div>
        </section>


        <!-- TESTIMONIAL -->
        <section id="testimonials" class="py-10 md:py-8">
            <div class="container mx-auto px-6">
                <div class="text-center mb-12">
                    <h2 class="section-title text-3xl font-bold text-brand-brown">
                        Học Viên Nói Gì
                    </h2>
                </div>

                <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-8">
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
                </div>
            </div>
        </section>`;
}

async function saveData() {
    try {
        // ===== HERO =====
        config.hero = {
            badge: document.getElementById('hero-badge')?.value || '',
            title: document.getElementById('hero-title')?.value || '',
            highlight: document.getElementById('hero-highlight')?.value || '',
            description: document.getElementById('hero-desc')?.value || '',
            background: document.getElementById('hero-background')?.value || '',
            buttons: [
                {
                    text: document.getElementById('hero-btn1')?.value || '',
                    link: "#"
                },
                {
                    text: document.getElementById('hero-btn2')?.value || '',
                    link: "#"
                }
            ]
        };

        // ===== STATS =====
        config.stats = [...document.querySelectorAll('#editor-stats > div')].map(row => {
            const inputs = row.querySelectorAll('input');
            return {
                value: inputs[0]?.value || '',
                label: inputs[1]?.value || ''
            };
        });

        // ===== SERVICES =====
        config.services = [...document.querySelectorAll('#editor-services > div')].map(card => {
            const inputs = card.querySelectorAll('input');
            const textarea = card.querySelector('textarea');
            const select = card.querySelector('select');

            return {
                title: inputs[0]?.value || '',
                description: textarea?.value || '',
                icon: inputs[1]?.value || '',
                color: select?.value || 'blue'
            };
        });

        // ===== TIMELINE =====
        config.timeline = [...document.querySelectorAll('#editor-timeline > div')].map(card => {
            const inputs = card.querySelectorAll('input');
            const textarea = card.querySelector('textarea');

            return {
                time: inputs[0]?.value || '',
                title: inputs[1]?.value || '',
                description: textarea?.value || ''
            };
        });

        // ===== TESTIMONIALS =====
        config.testimonials = [...document.querySelectorAll('#editor-testimonials > div')].map(card => {
            const textarea = card.querySelector('textarea');
            const inputs = card.querySelectorAll('input');

            return {
                content: textarea?.value || '',
                name: inputs[0]?.value || '',
                meta: inputs[1]?.value || '',
                avatar: inputs[2]?.value || ''
            };
        });

        // ===== PARTNERS =====
        config.partners = [...document.querySelectorAll('#editor-partners > div')].map(row => {
            const inputs = row.querySelectorAll('input');

            return {
                name: inputs[0]?.value || '',
                logo: inputs[1]?.value || ''
            };
        });

        const res = await fetch('/admin/homepageconfig/save', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(config)
        });

        const data = await res.json();

        if (!res.ok) throw new Error(data.message || 'Save failed');

        showToast("Lưu thành công ✅");

    } catch (err) {
        showToast_error(err);
    }
}
async function loadConfig() {
    try {
        const res = await fetch('/admin/homepageconfig/get');
        const data = await res.json();

        // nếu BE trả null / rỗng → giữ default
        if (!data || Object.keys(data).length === 0) return;
        config = data;
        // render lại UI
        renderEditors();
        renderPreview();

    } catch (err) {
        showToast_error("Load config lỗi:", err);
    }
}

//renderEditors();
//renderPreview();

document.addEventListener("DOMContentLoaded", () => {
    loadConfig();
});
