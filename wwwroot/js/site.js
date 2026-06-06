/* ═══════════════════════════════════════════════════════════════
   NÖBET ÇİZELGESİ — Site JavaScript
   ═══════════════════════════════════════════════════════════════ */

document.addEventListener('DOMContentLoaded', function () {

    // ── Alertleri 4 saniye sonra kapat ──────────────────────────
    setTimeout(function () {
        document.querySelectorAll('.alert-toast').forEach(function (el) {
            var bsAlert = new bootstrap.Alert(el);
            bsAlert.close();
        });
    }, 4000);

    // ── Tooltip'leri aktifleştir ─────────────────────────────────
    var tooltipEls = document.querySelectorAll('[title]');
    tooltipEls.forEach(function (el) {
        new bootstrap.Tooltip(el, { trigger: 'hover', placement: 'top' });
    });

    // ── Aktif nav linkini vurgula (URL eşleşmesi) ───────────────
    highlightActiveNav();

    // ── Tarih validasyonu (izin formu) ──────────────────────────
    setupDateValidation();
});

/* Aktif sayfa menü vurgusu */
function highlightActiveNav() {
    var path = window.location.pathname.toLowerCase();
    document.querySelectorAll('#mainNav .nav-link').forEach(function (link) {
        var href = link.getAttribute('href');
        if (href && path.startsWith(href.toLowerCase()) && href !== '/') {
            link.classList.add('active');
        }
    });
}

/* İzin başlangıç/bitiş tarih kontrolü */
function setupDateValidation() {
    var startInput = document.querySelector('input[name="StartDate"]');
    var endInput   = document.querySelector('input[name="EndDate"]');

    if (startInput && endInput) {
        startInput.addEventListener('change', function () {
            if (endInput.value < startInput.value) {
                endInput.value = startInput.value;
            }
            endInput.min = startInput.value;
        });
    }
}

/* Çizelge tablosunda gün sütununu vurgula (bugün) */
function highlightToday(year, month) {
    var today = new Date();
    if (today.getFullYear() !== year || today.getMonth() + 1 !== month) return;
    var day = today.getDate();

    var table = document.getElementById('scheduleTable');
    if (!table) return;

    var headers = table.querySelectorAll('thead th');
    var targetCol = -1;

    for (var i = 0; i < headers.length; i++) {
        var div = headers[i].querySelector('div');
        if (div && parseInt(div.textContent.trim()) === day) {
            targetCol = i;
            break;
        }
    }

    if (targetCol < 0) return;

    // Başlık hücresini vurgula
    headers[targetCol].style.background = '#ff8f00';
    headers[targetCol].style.color = '#fff';

    // Tüm satırlardaki o kolonu vurgula
    table.querySelectorAll('tbody tr').forEach(function (row) {
        var cells = row.querySelectorAll('td');
        if (cells[targetCol]) {
            cells[targetCol].style.outline = '2px solid #ff8f00';
            cells[targetCol].style.outlineOffset = '-2px';
        }
    });
}

/* Çizelge sayfasında çağrılır */
if (typeof pageYear !== 'undefined' && typeof pageMonth !== 'undefined') {
    highlightToday(pageYear, pageMonth);
}
