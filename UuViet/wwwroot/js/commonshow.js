
const API_BASE = '/api';          // ← đổi thành URL BE thật, vd: 'https://api.uuviet.vn'
const PAGE_SIZE = 6;

let filters = { region: 'all', level: 'all', major: 'all', deadline: 'all' };
let currentPage = 1;
let totalItems  = 0;
let sortValue   = 'relevant';
let isFetching  = false;

const levelMap = { dh: 'Đại học', th: 'Thạc sĩ', ts: 'Tiến sĩ', nn: 'Ngôn ngữ' };
const idMap    = { region: 'regionChips', level: 'levelChips', major: 'majorChips', deadline: 'deadlineChips' };
const chipLabels = {
  region:   { tw: '🇹🇼 Đài Loan', jp: '🇯🇵 Nhật', kr: '🇰🇷 Hàn Quốc', us: '🇺🇸 Mỹ', au: '🇦🇺 Úc', sg: '🇸🇬 Singapore' },
  level:    { dh: 'Đại học', th: 'Thạc sĩ', ts: 'Tiến sĩ', nn: 'Ngôn ngữ' },
  major:    { cntt: 'CNTT & AI', kt: 'Kỹ thuật', kinh: 'Kinh doanh', ngon: 'Ngôn ngữ', yte: 'Y tế', nt: 'Nghệ thuật' },
  deadline: { '1m': '1 tháng tới', '3m': '3 tháng tới', '6m': '6 tháng tới' },
};

function buildParams(page = 1) {
  const p = new URLSearchParams();

  // Core filters
  if (filters.region   && filters.region   !== 'all') p.append('region',   filters.region);
  if (filters.level    && filters.level    !== 'all') p.append('level',    filters.level);
  if (filters.major    && filters.major    !== 'all') p.append('major',    filters.major);
  if (filters.deadline && filters.deadline !== 'all') p.append('deadline', filters.deadline);

  // Checkboxes — Loại học bổng
  if (document.getElementById('chkFull100')?.checked) p.append('type', 'full');
  if (document.getElementById('chkPartial')?.checked) p.append('type', 'partial');
  if (document.getElementById('chkGov')?.checked)     p.append('type', 'gov');
  if (document.getElementById('chkSchool')?.checked)  p.append('type', 'school');

  // Checkboxes — Bậc học
  if (document.getElementById('chkFulltime')?.checked) p.append('schedule', 'fulltime');
  if (document.getElementById('chkParttime')?.checked) p.append('schedule', 'parttime');

  // Fee range
  const feeMax = document.getElementById('feeRange')?.value;
  if (feeMax && feeMax < 60000) p.append('feeMax', feeMax);
  if (document.getElementById('chkFree')?.checked) p.append('feeMax', 0);

  // Quick toggles
  if (document.getElementById('tVisa')?.classList.contains('active'))  p.append('hasVisa', 1);
  if (document.getElementById('tKtx')?.classList.contains('active'))   p.append('hasDorm', 1);
  if (document.getElementById('tAllow')?.classList.contains('active')) p.append('hasAllowance', 1);
  if (document.getElementById('tWork')?.classList.contains('active'))  p.append('allowWork', 1);

  // Active hashtags
  const activeTags = [...document.querySelectorAll('.htag.active')].map(h => h.textContent.replace('#','').trim());
  activeTags.forEach(t => p.append('tag', t));

  // Sort & pagination
  p.append('sort',     sortValue);
  p.append('page',     page);
  p.append('pageSize', PAGE_SIZE);

  return p;
}

/* ═══════════════════════════════════════════
   FETCH từ BE
═══════════════════════════════════════════ */
async function fetchScholarships(page = 1) {
  if (isFetching) return;
  isFetching = true;

  showSkeleton();
  hideError();

  try {
    const params = buildParams(page);
    const url    = `${API_BASE}/scholarships?${params.toString()}`;

    const res = await fetch(url, {
      method:  'GET',
      headers: { 'Accept': 'application/json' },
    });

    if (!res.ok) throw new Error(`HTTP ${res.status}: ${res.statusText}`);

    const json = await res.json();

    /*
      BE trả về format:
      {
        data:  [...],   // mảng học bổng
        total: 70,      // tổng số bản ghi khớp filter
        page:  1,
        pageSize: 6
      }
    */
    const list  = json.data?? json.items ?? json ?? [];
    const total = json.total?? json.totalCount ?? list.length;

    totalItems  = total;
    currentPage = page;

    renderScholarships(list);
    renderPagination(total, page);
    updateCounts(list.length, total);
    document.getElementById('applyCount').textContent = total;

  } catch (err) {
      console.error('[fetchScholarships]', err);
      showToast_error(err.message || 'Không thể tải dữ liệu.');
      renderScholarships([]);   // xóa skeleton
  } finally {
    isFetching = false;
  }
}

function retryFetch() { fetchScholarships(currentPage); }

/* ═══════════════════════════════════════════
   RENDER CARDS
═══════════════════════════════════════════ */
function renderScholarships(list) {
  const container = document.getElementById('scholarship-results');
  container.innerHTML = '';

  if (!list.length) {
    container.innerHTML = `
      <div class="col-span-full flex flex-col items-center py-20 text-gray-400">
        <i class="fas fa-search text-4xl mb-4 opacity-40"></i>
        <p class="text-base font-medium">Không tìm thấy học bổng phù hợp</p>
        <p class="text-sm mt-1">Thử thay đổi bộ lọc hoặc mở rộng tiêu chí tìm kiếm</p>
      </div>`;
    return;
  }

  list.forEach(s => {
    const card = document.createElement('div');
    card.className = 'flashcard bg-white rounded-lg shadow-md overflow-hidden flex flex-col';
    card.innerHTML = `
      <div class="p-5 flex flex-col flex-1">
        <div class="flex items-start mb-4">
          <img src="${s.logo || ''}" alt="Logo ${s.name}"
            class="h-12 w-12 rounded-full object-cover mr-4 border-2 flex-shrink-0"
            style="border-color:var(--brand-soft-orange);background:var(--brand-soft-orange)"
            onerror="this.src='https://placehold.co/48x48/fff8eb/f9a31a?text=${encodeURIComponent((s.school||'?').charAt(0))}'">
          <div class="min-w-0 flex-1">
            <h3 class="font-bold text-lg text-gray-800 leading-snug line-clamp-2">${s.name}</h3>
            <span class="text-xs text-gray-400 block mt-0.5">${s.school}</span>
          </div>
        </div>
        <div class="space-y-3 text-sm text-gray-700 flex-1">
          <div class="flex items-center">
            <i class="fas fa-graduation-cap w-5 text-center mr-2 text-blue-500 flex-shrink-0"></i>
            <span>Hệ học: <strong>${levelMap[s.level] || s.level || '–'}</strong></span>
          </div>
          <div class="flex items-center">
            <i class="fas fa-map-marker-alt w-5 text-center mr-2 text-blue-500 flex-shrink-0"></i>
            <span>Khu vực: <strong>${s.school || '–'}</strong></span>
          </div>
          <div class="flex items-center">
            <i class="fas fa-calendar-alt w-5 text-center mr-2 text-blue-500 flex-shrink-0"></i>
            <span class="${s.urgent ? 'text-red-600' : ''}">Hạn nộp: <strong>${s.deadline || '–'}</strong></span>
          </div>
          <div class="flex items-start">
            <i class="fas fa-gift w-5 text-center mr-2 text-blue-500 mt-0.5 flex-shrink-0"></i>
            <span>Mức hỗ trợ: <strong>${s.support || '–'}</strong></span>
          </div>
        </div>
      </div>
      <a href="#" class="block text-white font-bold text-center py-3 text-sm transition duration-300 detail-btn-view hover:opacity-90"
        style="background:linear-gradient(to right,#f9a31a,#f97316);border-radius:0 0 0.5rem 0.5rem;"
        data-from="${s.type || ''}" data-slug="${s.id}">
        Xem chi tiết
      </a>`;
    container.appendChild(card);
  });

  // Gắn sự kiện nút xem chi tiết
  document.querySelectorAll('.detail-btn-view').forEach(btn => {
    btn.addEventListener('click', e => {
      e.preventDefault();
      const slug = btn.getAttribute('data-slug');
      const from = btn.getAttribute('data-from');
      window.location.href = `/CommonShow/Details?request=${slug}&from=${from}`;
    });
  });
}

/* ═══════════════════════════════════════════
   SKELETON LOADING
═══════════════════════════════════════════ */
function showSkeleton() {
  const container = document.getElementById('scholarship-results');
  container.innerHTML = Array.from({ length: PAGE_SIZE }).map(() => `
    <div class="bg-white rounded-lg shadow-md overflow-hidden flex flex-col">
      <div class="p-5 flex flex-col gap-4 flex-1">
        <div class="flex items-start gap-4">
          <div class="skeleton h-12 w-12 rounded-full flex-shrink-0"></div>
          <div class="flex-1 flex flex-col gap-2">
            <div class="skeleton h-4 w-3/4 rounded"></div>
            <div class="skeleton h-3 w-1/2 rounded"></div>
          </div>
        </div>
        <div class="space-y-3">
          <div class="skeleton h-3 w-full rounded"></div>
          <div class="skeleton h-3 w-5/6 rounded"></div>
          <div class="skeleton h-3 w-4/6 rounded"></div>
          <div class="skeleton h-3 w-full rounded"></div>
        </div>
      </div>
      <div class="skeleton h-11 mx-0" style="border-radius:0 0 0.5rem 0.5rem"></div>
    </div>`).join('');
}

/* ═══════════════════════════════════════════
   PAGINATION
═══════════════════════════════════════════ */
function renderPagination(total, page) {
  const totalPages = Math.ceil(total / PAGE_SIZE);
  const wrap = document.getElementById('pagination');
  wrap.innerHTML = '';
  if (totalPages <= 1) return;

  const makeBtn = (label, pg, disabled = false, active = false) => {
    const btn = document.createElement('button');
    btn.className = 'page-btn' + (active ? ' active' : '');
    btn.textContent = label;
    btn.disabled = disabled;
    btn.onclick = () => { if (!disabled && !active) fetchScholarships(pg); };
    return btn;
  };

  wrap.appendChild(makeBtn('‹', page - 1, page === 1));

  // Show max 5 page numbers centered around current
  let start = Math.max(1, page - 2);
  let end   = Math.min(totalPages, start + 4);
  start = Math.max(1, end - 4);

  if (start > 1) {
    wrap.appendChild(makeBtn(1, 1));
    if (start > 2) { const dots = document.createElement('span'); dots.textContent = '…'; dots.className = 'text-gray-400 text-sm px-1'; wrap.appendChild(dots); }
  }
  for (let i = start; i <= end; i++) wrap.appendChild(makeBtn(i, i, false, i === page));
  if (end < totalPages) {
    if (end < totalPages - 1) { const dots = document.createElement('span'); dots.textContent = '…'; dots.className = 'text-gray-400 text-sm px-1'; wrap.appendChild(dots); }
    wrap.appendChild(makeBtn(totalPages, totalPages));
  }

  wrap.appendChild(makeBtn('›', page + 1, page === totalPages));
}

/* ═══════════════════════════════════════════
   COUNT & ERROR UI
═══════════════════════════════════════════ */
function updateCounts(shown, total) {
  document.getElementById('showN').textContent  = shown;
  document.getElementById('totalN').textContent = total;
}
/* ═══════════════════════════════════════════
   FILTER MODAL
═══════════════════════════════════════════ */
function openFilter()  {
  const bd = document.getElementById('filterBackdrop');
  const md = document.getElementById('filterModal');
  bd.style.display = 'block'; bd.getBoundingClientRect();
  bd.classList.add('visible'); md.classList.add('show');
  document.body.style.overflow = 'hidden';
}
function closeFilter() {
  const bd = document.getElementById('filterBackdrop');
  const md = document.getElementById('filterModal');
  bd.classList.remove('visible'); md.classList.remove('show');
  document.body.style.overflow = '';
  setTimeout(() => { bd.style.display = 'none'; }, 300);
}
document.addEventListener('keydown', e => { if (e.key === 'Escape') closeFilter(); });

function applyFilters() {
  currentPage = 1;
  updateActiveChips();
  updateFilterBadge();
  closeFilter();
  fetchScholarships(1);   // ← gọi BE với filter mới
}

function resetFilters() {
  ['regionChips','levelChips','majorChips','deadlineChips'].forEach(id => {
    const c = document.getElementById(id); if (!c) return;
    c.querySelectorAll('.chip').forEach(ch => ch.classList.remove('active'));
    c.querySelector('[data-v="all"]')?.classList.add('active');
  });
  document.querySelectorAll('#filterModal input[type="checkbox"]').forEach(cb => cb.checked = false);
  ['tVisa','tKtx','tAllow','tWork'].forEach(id => document.getElementById(id)?.classList.remove('active'));
  const r = document.getElementById('feeRange'); if (r) { r.value = 60000; updateFee(60000); }
  document.querySelectorAll('.htag').forEach(h => h.classList.remove('active'));
  filters = { region: 'all', level: 'all', major: 'all', deadline: 'all' };
  currentPage = 1;
  updateActiveChips(); updateFilterBadge();
  fetchScholarships(1);   // ← reload từ BE sau khi reset
  closeFilter();
}

/* ═══════════════════════════════════════════
   ACTIVE CHIPS ROW
═══════════════════════════════════════════ */
function updateActiveChips() {
  const row = document.getElementById('activeChipsRow'); if (!row) return;
  row.innerHTML = '';
  ['region','level','major','deadline'].forEach(g => {
    const val = filters[g]; if (!val || val === 'all') return;
    const label = chipLabels[g]?.[val] || val;
    const span = document.createElement('span');
    span.className = 'inline-flex items-center gap-1 whitespace-nowrap text-[11px] font-semibold px-2.5 py-1 rounded-full border cursor-pointer hover:opacity-70 transition-opacity flex-shrink-0';
    span.style.cssText = 'background:var(--brand-soft-orange);color:var(--brand-orange);border-color:rgba(249,163,26,0.35)';
    span.innerHTML = `${label} <span style="font-size:12px">✕</span>`;
    span.onclick = () => {
      filters[g] = 'all';
      const c = document.getElementById(idMap[g]);
      if (c) { c.querySelectorAll('.chip').forEach(ch => ch.classList.remove('active')); c.querySelector('[data-v="all"]')?.classList.add('active'); }
      updateActiveChips(); updateFilterBadge();
      fetchScholarships(1);   // ← gọi BE khi xóa 1 chip
    };
    row.appendChild(span);
  });
}

function updateFilterBadge() {
  const active = Object.values(filters).filter(v => v && v !== 'all').length;
  const badge  = document.getElementById('filterCountBadge');
  const btn    = document.getElementById('filterToggleBtn');
  if (!badge || !btn) return;
  if (active > 0) { badge.textContent = active; badge.classList.remove('hidden'); btn.classList.add('filter-btn-active'); }
  else            { badge.classList.add('hidden'); btn.classList.remove('filter-btn-active'); }
}

/* ═══════════════════════════════════════════
   MISC HELPERS
═══════════════════════════════════════════ */
function toggleSection(id) {
  document.getElementById(id)?.classList.toggle('hidden');
  document.getElementById('arr-' + id)?.classList.toggle('open');
}
function chipClick(group, btn) {
  const c = document.getElementById(idMap[group]); if (!c) return;
  c.querySelectorAll('.chip').forEach(ch => ch.classList.remove('active'));
  btn.classList.add('active');
  filters[group] = btn.dataset.v;
}
function toggleHash(el) { el.classList.toggle('active'); }
function quickToggle(id) { document.getElementById(id)?.classList.toggle('active'); }
function updateFee(v) {
  const o = document.getElementById('feeOut'); if (o) o.textContent = '$' + Number(v).toLocaleString();
}
function onSortChange() {
  sortValue = document.getElementById('sortSelect').value;
  fetchScholarships(1);   // ← gọi BE khi đổi sort
}

/* ═══════════════════════════════════════════
   INIT
═══════════════════════════════════════════ */
document.addEventListener('DOMContentLoaded', () => {
  updateActiveChips();
  updateFilterBadge();
  fetchScholarships(1);   // ← load lần đầu
});