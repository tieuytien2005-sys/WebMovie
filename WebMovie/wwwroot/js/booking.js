// =====================================================
// CineMax - Booking Flow JS
// =====================================================
'use strict';

// ── Date Selector (Showtime Page) ────────────────────
(function () {
    const dateBtns = document.querySelectorAll('[data-date-btn]');
    const showtimeGroups = document.querySelectorAll('[data-showtime-date]');

    function filterByDate(date) {
        showtimeGroups.forEach(function (group) {
            const matches = group.dataset.showtimeDate === date;
            group.style.display = matches ? '' : 'none';
        });
        checkNoShowtimes();
    }

    function checkNoShowtimes() {
        const emptyEl = document.getElementById('no-showtimes-msg');
        const visibleGroups = Array.from(showtimeGroups).filter(g => g.style.display !== 'none');
        if (emptyEl) {
            emptyEl.style.display = visibleGroups.length === 0 ? 'block' : 'none';
        }
    }

    if (dateBtns.length > 0) {
        dateBtns.forEach(function (btn) {
            btn.addEventListener('click', function () {
                dateBtns.forEach(b => b.classList.remove('active'));
                this.classList.add('active');
                filterByDate(this.dataset.dateBtn);
            });
        });

        // Apply initial
        const firstActive = document.querySelector('[data-date-btn].active');
        if (firstActive) filterByDate(firstActive.dataset.dateBtn);
    }
})();

// ── Format Filter (Showtime Page) ────────────────────
(function () {
    const formatBtns = document.querySelectorAll('[data-format-btn]');
    const showtimeBtns = document.querySelectorAll('[data-showtime-format]');

    formatBtns.forEach(function (btn) {
        btn.addEventListener('click', function () {
            formatBtns.forEach(b => b.classList.remove('active'));
            this.classList.add('active');
            const fmt = this.dataset.formatBtn;

            showtimeBtns.forEach(function (stBtn) {
                if (fmt === 'all' || stBtn.dataset.showtimeFormat === fmt) {
                    stBtn.style.display = '';
                } else {
                    stBtn.style.display = 'none';
                }
            });
        });
    });
})();

// ── Seat Selection ────────────────────────────────────
(function () {
    const seatMap = {};            // seatId -> { type, price }
    const selectedSeats = new Set();

    const selectedCountEl = document.getElementById('selected-seat-count');
    const totalPriceEl = document.getElementById('seat-total-price');
    const selectedSeatsList = document.getElementById('selected-seats-list');
    const emptySeatState = document.getElementById('empty-seat-state');
    const continueBtn = document.getElementById('seat-continue-btn');
    const orderSummaryDivider = document.getElementById('order-summary-divider');
    const hiddenSeatsInput = document.getElementById('hidden-selected-seats');

    // Build seat map from DOM
    document.querySelectorAll('[data-seat-id]').forEach(function (btn) {
        seatMap[btn.dataset.seatId] = {
            type: btn.dataset.seatType || 'standard',
            price: parseInt(btn.dataset.seatPrice || '0', 10),
        };

        btn.addEventListener('click', function () {
            if (this.disabled) return;
            const id = this.dataset.seatId;
            if (selectedSeats.has(id)) {
                selectedSeats.delete(id);
                this.classList.remove('selected');
                this.classList.add('available');
            } else {
                selectedSeats.add(id);
                this.classList.remove('available');
                this.classList.add('selected');
            }
            updateOrderPanel();
        });
    });

    function updateOrderPanel() {
        const ids = Array.from(selectedSeats);
        const total = ids.reduce((acc, id) => acc + (seatMap[id]?.price || 0), 0);

        if (selectedCountEl) selectedCountEl.textContent = ids.length;
        if (totalPriceEl) totalPriceEl.textContent = formatVND(total);

        // Update hidden input for form submission
        if (hiddenSeatsInput) hiddenSeatsInput.value = ids.join(',');

        // Update list
        if (selectedSeatsList) {
            if (ids.length === 0) {
                selectedSeatsList.innerHTML = '';
                if (emptySeatState) emptySeatState.style.display = '';
                if (orderSummaryDivider) orderSummaryDivider.style.display = 'none';
                if (continueBtn) continueBtn.disabled = true;
            } else {
                if (emptySeatState) emptySeatState.style.display = 'none';
                if (orderSummaryDivider) orderSummaryDivider.style.display = '';
                if (continueBtn) continueBtn.disabled = false;

                selectedSeatsList.innerHTML = ids.map(function (id) {
                    const info = seatMap[id] || {};
                    const typeLabel = ({ vip: 'VIP', premium: 'Premium', standard: 'Standard' })[info.type] || 'Standard';
                    return `
                        <div class="seat-chip">
                            <div class="d-flex align-items-center gap-2">
                                <div class="seat-chip-id">${id}</div>
                                <span class="seat-chip-label">${typeLabel}</span>
                            </div>
                            <div class="d-flex align-items-center gap-2">
                                <span class="seat-chip-price">${formatVND(info.price)}</span>
                                <button class="seat-chip-remove" data-remove="${id}" type="button">✕</button>
                            </div>
                        </div>`;
                }).join('');

                // Remove buttons
                selectedSeatsList.querySelectorAll('[data-remove]').forEach(function (btn) {
                    btn.addEventListener('click', function () {
                        const id = this.dataset.remove;
                        selectedSeats.delete(id);
                        const seatBtn = document.querySelector(`[data-seat-id="${id}"]`);
                        if (seatBtn) {
                            seatBtn.classList.remove('selected');
                            seatBtn.classList.add('available');
                        }
                        updateOrderPanel();
                    });
                });
            }
        }
    }

    function formatVND(amount) {
        return amount.toLocaleString('vi-VN') + '₫';
    }

    updateOrderPanel();
})();

// ── Payment Method Selector (Checkout) ───────────────
(function () {
    const paymentBtns = document.querySelectorAll('[data-payment-method]');
    const cardFormWrap = document.getElementById('card-form-wrap');
    const qrWrap = document.getElementById('qr-form-wrap');
    const hiddenMethod = document.getElementById('hidden-payment-method');

    paymentBtns.forEach(function (btn) {
        btn.addEventListener('click', function () {
            paymentBtns.forEach(b => b.classList.remove('selected'));
            this.classList.add('selected');
            const method = this.dataset.paymentMethod;
            if (hiddenMethod) hiddenMethod.value = method;

            if (cardFormWrap) {
                cardFormWrap.style.display = method === 'credit' ? '' : 'none';
            }
            if (qrWrap) {
                qrWrap.style.display = method !== 'credit' ? '' : 'none';
            }

            // Update selected payment label name
            const selectedName = this.querySelector('.payment-name')?.textContent || '';
            const qrLabel = document.getElementById('qr-method-label');
            if (qrLabel) qrLabel.textContent = selectedName;
        });
    });
})();

// ── Credit Card Preview ───────────────────────────────
(function () {
    const cardNumberInput = document.getElementById('card-number-input');
    const cardNameInput = document.getElementById('card-name-input');
    const cardExpiryInput = document.getElementById('card-expiry-input');
    const cardPreviewNumber = document.getElementById('card-preview-number');
    const cardPreviewName = document.getElementById('card-preview-name');
    const cardPreviewExpiry = document.getElementById('card-preview-expiry');

    if (cardNumberInput) {
        cardNumberInput.addEventListener('input', function () {
            let val = this.value.replace(/\D/g, '').slice(0, 16);
            val = val.replace(/(.{4})/g, '$1 ').trim();
            this.value = val;
            if (cardPreviewNumber) {
                cardPreviewNumber.textContent = val || '•••• •••• •••• ••••';
                cardPreviewNumber.classList.toggle('placeholder', !val);
            }
        });
    }

    if (cardNameInput) {
        cardNameInput.addEventListener('input', function () {
            this.value = this.value.toUpperCase();
            if (cardPreviewName) {
                cardPreviewName.textContent = this.value || 'CARD HOLDER';
                cardPreviewName.classList.toggle('placeholder', !this.value);
            }
        });
    }

    if (cardExpiryInput) {
        cardExpiryInput.addEventListener('input', function () {
            const digits = this.value.replace(/\D/g, '').slice(0, 4);
            if (digits.length >= 3) {
                this.value = digits.slice(0, 2) + '/' + digits.slice(2);
            } else {
                this.value = digits;
            }
            if (cardPreviewExpiry) {
                cardPreviewExpiry.textContent = this.value || 'MM/YY';
                cardPreviewExpiry.classList.toggle('placeholder', !this.value);
            }
        });
    }
})();

// ── Pay Button Loading State ──────────────────────────
(function () {
    const payForm = document.getElementById('checkout-form');
    const payBtn = document.getElementById('pay-btn');

    if (payForm && payBtn) {
        payForm.addEventListener('submit', function () {
            payBtn.disabled = true;
            payBtn.innerHTML = '<div class="spinner-cinema"></div> Processing...';
        });
    }
})();

// ── Promo Code ────────────────────────────────────────
(function () {
    const promoInput = document.getElementById('promo-code-input');
    const promoBtn = document.getElementById('promo-apply-btn');
    const promoResult = document.getElementById('promo-result');

    if (!promoBtn || !promoInput) return;

    // Mock codes for demo
    const validCodes = {
        'CINE20': { type: 'percent', value: 20, label: '20% off applied!' },
        'SAVE50K': { type: 'fixed', value: 50000, label: '50,000₫ off applied!' },
    };

    promoBtn.addEventListener('click', function () {
        const code = promoInput.value.trim().toUpperCase();
        if (!code) return;

        const promotion = validCodes[code];
        if (promoResult) {
            if (promotion) {
                promoResult.textContent = '✓ ' + promotion.label;
                promoResult.style.color = '#39D353';
                // Update hidden field
                const hiddenPromo = document.getElementById('hidden-promo-code');
                if (hiddenPromo) hiddenPromo.value = code;
            } else {
                promoResult.textContent = '✕ Invalid promo code';
                promoResult.style.color = '#FF3B30';
            }
        }
    });
})();
