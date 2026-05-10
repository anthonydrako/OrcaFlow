/* OrcaFlow — app.js */

document.addEventListener('DOMContentLoaded', function () {

    // ── Sidebar Toggle ──────────────────────────────────────
    const sidebarToggle = document.getElementById('sidebarToggle');
    const sidebar = document.getElementById('sidebar');
    if (sidebarToggle && sidebar) {
        sidebarToggle.addEventListener('click', () => sidebar.classList.toggle('open'));
        document.addEventListener('click', (e) => {
            if (!sidebar.contains(e.target) && !sidebarToggle.contains(e.target)) {
                sidebar.classList.remove('open');
            }
        });
    }

    // ── Auto-dismiss alerts ─────────────────────────────────
    document.querySelectorAll('.alert').forEach(alert => {
        setTimeout(() => {
            const bsAlert = bootstrap.Alert.getOrCreateInstance(alert);
            if (bsAlert) bsAlert.close();
        }, 5000);
    });

    // ── Confirm delete buttons ──────────────────────────────
    document.querySelectorAll('[data-confirm]').forEach(btn => {
        btn.addEventListener('click', function (e) {
            if (!confirm(this.dataset.confirm || 'Confirmar esta ação?')) {
                e.preventDefault();
                e.stopPropagation();
            }
        });
    });

    // ── Currency formatting ─────────────────────────────────
    document.querySelectorAll('[data-currency]').forEach(el => {
        const val = parseFloat(el.textContent.replace(/[^\d.,-]/g, '').replace(',', '.'));
        if (!isNaN(val)) {
            el.textContent = val.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });
        }
    });

    // ── Product autocomplete in quote item form ─────────────
    const productSearch = document.getElementById('productSearch');
    const productResults = document.getElementById('productResults');
    const productIdInput = document.getElementById('ProductId');
    const productNameInput = document.getElementById('ProductName');
    const unitPriceInput = document.getElementById('UnitPrice');
    const unitInput = document.getElementById('Unit');

    if (productSearch) {
        let searchTimeout;
        productSearch.addEventListener('input', function () {
            clearTimeout(searchTimeout);
            const term = this.value.trim();
            if (term.length < 2) { productResults.innerHTML = ''; return; }

            searchTimeout = setTimeout(() => {
                fetch(`/Quotes/SearchProducts?term=${encodeURIComponent(term)}`)
                    .then(r => r.json())
                    .then(products => {
                        productResults.innerHTML = '';
                        if (!products.length) {
                            productResults.innerHTML = '<div class="dropdown-item text-muted">Nenhum produto encontrado</div>';
                            return;
                        }
                        products.forEach(p => {
                            const item = document.createElement('button');
                            item.type = 'button';
                            item.className = 'dropdown-item d-flex justify-content-between align-items-center';
                            item.innerHTML = `
                                <div>
                                    <div class="fw-semibold">${escapeHtml(p.name)}</div>
                                    <small class="text-muted">${escapeHtml(p.category || '')} · ${escapeHtml(p.unit)}</small>
                                </div>
                                <span class="badge bg-primary ms-2">${formatCurrency(p.unitPrice)}</span>`;
                            item.addEventListener('click', () => {
                                productSearch.value = p.name;
                                if (productIdInput) productIdInput.value = p.id;
                                if (productNameInput) productNameInput.value = p.name;
                                if (unitPriceInput) unitPriceInput.value = p.unitPrice.toFixed(2);
                                if (unitInput) unitInput.value = p.unit;
                                productResults.innerHTML = '';
                                updateItemTotal();
                            });
                            productResults.appendChild(item);
                        });
                    })
                    .catch(() => { productResults.innerHTML = ''; });
            }, 300);
        });

        document.addEventListener('click', e => {
            if (!productSearch.contains(e.target)) productResults.innerHTML = '';
        });
    }

    // ── Real-time item total calculation ────────────────────
    function updateItemTotal() {
        const price = parseFloat(document.getElementById('UnitPrice')?.value || 0);
        const qty = parseFloat(document.getElementById('Quantity')?.value || 0);
        const disc = parseFloat(document.getElementById('DiscountPercent')?.value || 0);
        const totalEl = document.getElementById('itemTotal');
        if (totalEl) {
            const total = price * qty * (1 - disc / 100);
            totalEl.textContent = formatCurrency(total);
        }
    }

    ['UnitPrice', 'Quantity', 'DiscountPercent'].forEach(id => {
        const el = document.getElementById(id);
        if (el) el.addEventListener('input', updateItemTotal);
    });

    // ── Win rate animation ──────────────────────────────────
    const winRateFill = document.querySelector('.win-rate-fill');
    if (winRateFill) {
        const pct = winRateFill.dataset.rate || '0';
        setTimeout(() => { winRateFill.style.width = pct + '%'; }, 100);
    }

    // ── Tooltips ────────────────────────────────────────────
    document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(el => {
        new bootstrap.Tooltip(el);
    });

    // ── Helpers ─────────────────────────────────────────────
    function formatCurrency(val) {
        return parseFloat(val).toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });
    }

    function escapeHtml(str) {
        if (!str) return '';
        return str.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');
    }
});
