// =====================================================
// CineMax - Movie Page JS
// =====================================================
'use strict';

// ── Client-side Movie Filtering ───────────────────────
(function () {
    const filterContainer = document.getElementById('movie-filter-container');
    if (!filterContainer) return;

    const searchInput = document.getElementById('movie-search-input');
    const tabBtns = document.querySelectorAll('[data-movie-tab]');
    const movieCards = document.querySelectorAll('[data-movie-card]');
    const emptyState = document.getElementById('movies-empty-state');

    let activeTab = 'now_showing';
    let searchQuery = '';

    function applyFilters() {
        let visibleCount = 0;

        movieCards.forEach(function (card) {
            const status = card.dataset.status || '';
            const title = (card.dataset.title || '').toLowerCase();
            const genres = (card.dataset.genres || '').toLowerCase();

            const tabMatch = activeTab === 'all' || status === activeTab;
            const searchMatch = !searchQuery || title.includes(searchQuery) || genres.includes(searchQuery);

            if (tabMatch && searchMatch) {
                card.style.display = '';
                card.style.animationDelay = `${visibleCount * 0.05}s`;
                card.classList.add('animate-fade-up');
                visibleCount++;
            } else {
                card.style.display = 'none';
            }
        });

        if (emptyState) {
            emptyState.style.display = visibleCount === 0 ? 'block' : 'none';
        }
    }

    // Tab switching
    tabBtns.forEach(function (btn) {
        btn.addEventListener('click', function () {
            tabBtns.forEach(b => b.classList.remove('active'));
            this.classList.add('active');
            activeTab = this.dataset.movieTab;
            applyFilters();
        });
    });

    // Search
    if (searchInput) {
        searchInput.addEventListener('input', function () {
            searchQuery = this.value.trim().toLowerCase();
            applyFilters();
        });
    }

    applyFilters();
})();

// ── Cinema Selector ───────────────────────────────────
(function () {
    const cinemaCards = document.querySelectorAll('[data-cinema-card]');
    cinemaCards.forEach(function (card) {
        card.addEventListener('click', function () {
            cinemaCards.forEach(c => c.classList.remove('active'));
            this.classList.add('active');
        });
    });
})();

// ── Movie Card click navigation ───────────────────────
(function () {
    document.querySelectorAll('[data-movie-href]').forEach(function (el) {
        el.addEventListener('click', function (e) {
            if (!e.target.closest('button, a')) {
                window.location.href = this.dataset.movieHref;
            }
        });
        el.style.cursor = 'pointer';
    });
})();

// ── Movie search (server-side trigger) ───────────────
(function () {
    const form = document.getElementById('movie-search-form');
    if (!form) return;

    const input = form.querySelector('input[name="q"]');
    let timeout;

    if (input) {
        input.addEventListener('input', function () {
            clearTimeout(timeout);
            timeout = setTimeout(function () {
                form.submit();
            }, 500);
        });
    }
})();

// ── Star rating display ───────────────────────────────
(function () {
    document.querySelectorAll('[data-rating]').forEach(function (el) {
        const rating = parseFloat(el.dataset.rating);
        const max = parseFloat(el.dataset.ratingMax || '10');
        const stars = 5;
        const filled = Math.round((rating / max) * stars);
        let html = '';
        for (let i = 1; i <= stars; i++) {
            html += `<i class="bi bi-star${i <= filled ? '-fill' : ''} star-filled${i <= filled ? '' : ' text-dim'}"></i>`;
        }
        el.innerHTML = html;
    });
})();
