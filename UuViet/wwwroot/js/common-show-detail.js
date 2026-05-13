document.addEventListener("DOMContentLoaded", () => {
    loadRelatedScholarships();
});

function truncateWords(text) {
    if (!text) return "";
    const maxWords = window.innerWidth < 640 ? 18 : 22;

    const plainText = text.replace(/<\/?[^>]+(>|$)/g, "").trim();
    const words = plainText.split(/\s+/);

    return words.length > maxWords
        ? words.slice(0, maxWords).join(" ") + "..."
        : plainText;
}

async function loadRelatedScholarships() {
    const container = document.getElementById("relatedScholarships");

    try {
        const currentId = window.pageData.id;
        const from = window.pageData.from;
        const response = await fetch(`/home/GetRelatedInfo?id=${currentId}`);
        const data = await response.json();

        if (!data || data.length === 0) {
            container.innerHTML = `<p class="text-sm text-slate-500">Không có thông tin</p>`;
            return;
        }

        // 👉 layout gọn + sạch
        container.className = "flex gap-4 overflow-x-auto pb-2 snap-x snap-mandatory lg:block lg:space-y-3 lg:overflow-visible";

        container.innerHTML = data.map(item => `
                <a
                data-slug="${item.slug}" data-from=${from}
                   class="detail-btn-view group flex gap-3 p-3 rounded-xl hover:bg-gray-50 transition-all duration-200  min-w-[260px] max-w-[260px] snap-start lg:min-w-0 lg:max-w-none">
                    <div class=" relative w-16 h-16 shrink-0 rounded-lg overflow-hidden bg-gray-100">
                        <img src="${item.imageUrl || 'https://via.placeholder.com/150'}"
                             class="w-full h-full object-cover">
                        ${item.percent ? `
                            <div class="absolute top-1 left-1 bg-orange-500 text-white text-[9px] font-bold px-1.5 py-0.5 rounded">
                                ${item.percent}%
                            </div>
                        ` : ""}
                    </div>
                    <div class="flex-1 min-w-0">
                        <div class="text-[13px] font-semibold text-gray-800 line-clamp-2 group-hover:text-blue-600 transition">
                            ${item.title}
                        </div>
                        <div class="text-[12px] text-gray-500 mt-1 line-clamp-2">
                            ${truncateWords(item.description)}
                        </div>
                        <div class="flex items-center justify-between mt-2">
                            <span class="text-[11px] text-blue-500 opacity-0 group-hover:opacity-100 transition">
                                Xem chi tiết
                            </span>
                            <span class="text-gray-300 group-hover:text-blue-400 transition transform group-hover:translate-x-1">
                                →
                            </span>

                        </div>
                    </div>
                </a>
            `).join("");

        // Gắn sự kiện click cho nút 'Xem chi tiết'
        container.addEventListener('click', function (e) {
            const btn = e.target.closest('.detail-btn-view');
            if (!btn) return;

            e.preventDefault();
            const slug = btn.dataset.slug;
            const from = btn.dataset.from;
            window.location.href = `/CommonShow/Details?request=${slug}&from=${from}`;
        });

    } catch (err) {
        console.error(err);
        container.innerHTML = `<p class="text-sm text-red-500">Lỗi tải dữ liệu</p>`;
    }
}