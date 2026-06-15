// =====================================================
// CineMax - Global Site JS
// =====================================================
'use strict';

// ── Navbar Scroll Effect ──────────────────────────────
(function () {
    const navbar = document.getElementById('cinemax-navbar');
    if (!navbar) return;

    function handleScroll() {
        if (window.scrollY > 20) {
            navbar.classList.add('scrolled');
        } else {
            navbar.classList.remove('scrolled');
        }
    }

    window.addEventListener('scroll', handleScroll, { passive: true });
    handleScroll();
})();

// ── Mobile Menu Toggle ────────────────────────────────
(function () {
    const mobileToggle = document.getElementById('mobile-menu-toggle');
    const mobileMenu = document.getElementById('mobile-nav-menu');
    if (!mobileToggle || !mobileMenu) return;

    mobileToggle.addEventListener('click', function () {
        const isOpen = mobileMenu.classList.toggle('show');
        mobileToggle.setAttribute('aria-expanded', String(isOpen));
    });

    // Close on outside click
    document.addEventListener('click', function (e) {
        if (!mobileMenu.contains(e.target) && !mobileToggle.contains(e.target)) {
            mobileMenu.classList.remove('show');
        }
    });
})();

// ── Stagger animation on page load ───────────────────
(function () {
    const staggerItems = document.querySelectorAll('[data-stagger]');
    staggerItems.forEach((el, i) => {
        el.style.animationDelay = `${i * 0.06}s`;
        el.classList.add('animate-fade-up');
    });
})();

// ── Search input with clear button ───────────────────
(function () {
    document.querySelectorAll('.search-clearable').forEach(function (wrap) {
        const input = wrap.querySelector('input');
        const clearBtn = wrap.querySelector('.search-clear-btn');
        if (!input || !clearBtn) return;

        function toggleClear() {
            clearBtn.style.display = input.value ? 'flex' : 'none';
        }

        input.addEventListener('input', function () {
            toggleClear();
            // Trigger live filter if present
            const filterId = input.dataset.filterTarget;
            if (filterId) {
                const event = new CustomEvent('cinema:search', { detail: { query: input.value, target: filterId } });
                document.dispatchEvent(event);
            }
        });

        clearBtn.addEventListener('click', function () {
            input.value = '';
            toggleClear();
            input.focus();
            const filterId = input.dataset.filterTarget;
            if (filterId) {
                const event = new CustomEvent('cinema:search', { detail: { query: '', target: filterId } });
                document.dispatchEvent(event);
            }
        });

        toggleClear();
    });
})();

// ── Toast notifications ───────────────────────────────
const CineToast = (function () {
    function show(message, type = 'info', duration = 3000) {
        let container = document.getElementById('toast-container');
        if (!container) {
            container = document.createElement('div');
            container.id = 'toast-container';
            container.style.cssText = 'position:fixed;top:1.5rem;right:1.5rem;z-index:9999;display:flex;flex-direction:column;gap:0.5rem;';
            document.body.appendChild(container);
        }

        const colors = {
            success: { bg: 'rgba(57,211,83,0.12)', border: 'rgba(57,211,83,0.25)', text: '#39D353', icon: '✓' },
            error:   { bg: 'rgba(255,59,48,0.12)',  border: 'rgba(255,59,48,0.25)',  text: '#FF3B30', icon: '✕' },
            warning: { bg: 'rgba(245,166,35,0.12)', border: 'rgba(245,166,35,0.25)', text: '#F5A623', icon: '!' },
            info:    { bg: 'rgba(59,130,246,0.12)',  border: 'rgba(59,130,246,0.25)', text: '#3B82F6', icon: 'i' },
        };

        const c = colors[type] || colors.info;
        const toast = document.createElement('div');
        toast.style.cssText = `
            display:flex;align-items:center;gap:0.75rem;
            padding:0.75rem 1rem;border-radius:12px;
            background-color:${c.bg};border:1px solid ${c.border};
            color:${c.text};font-size:0.875rem;font-weight:500;
            max-width:320px;box-shadow:0 8px 24px rgba(0,0,0,0.3);
            animation:fadeIn 0.25s ease;font-family:Inter,sans-serif;
        `;
        toast.innerHTML = `<span style="font-weight:700;">${c.icon}</span><span>${message}</span>`;

        container.appendChild(toast);

        setTimeout(() => {
            toast.style.opacity = '0';
            toast.style.transform = 'translateX(20px)';
            toast.style.transition = 'all 0.3s ease';
            setTimeout(() => toast.remove(), 300);
        }, duration);
    }

    return { show };
})();

window.CineToast = CineToast;

// ── Confirm Dialog Helper ─────────────────────────────
window.cineConfirm = function (message, onConfirm) {
    const overlay = document.createElement('div');
    overlay.style.cssText = 'position:fixed;inset:0;z-index:9998;display:flex;align-items:center;justify-content:center;padding:1rem;background:rgba(0,0,0,0.7);backdrop-filter:blur(4px);';

    const modal = document.createElement('div');
    modal.style.cssText = 'background:#12121A;border:1px solid rgba(255,255,255,0.1);border-radius:20px;padding:1.5rem;max-width:360px;width:100%;text-align:center;animation:fadeInUp 0.25s ease;';
    modal.innerHTML = `
        <p style="color:#F0F0F5;font-size:0.9rem;margin-bottom:1.25rem;line-height:1.6;">${message}</p>
        <div style="display:flex;gap:0.75rem;justify-content:center;">
            <button id="cine-cancel" style="flex:1;padding:0.625rem 1rem;background:#1C1C26;color:#A0A0B8;border:1px solid rgba(255,255,255,0.08);border-radius:10px;cursor:pointer;font-size:0.875rem;">Cancel</button>
            <button id="cine-confirm" style="flex:1;padding:0.625rem 1rem;background:linear-gradient(135deg,#E8441F,#FF6B35);color:white;border:none;border-radius:10px;cursor:pointer;font-size:0.875rem;font-weight:600;">Confirm</button>
        </div>`;

    overlay.appendChild(modal);
    document.body.appendChild(overlay);

    overlay.querySelector('#cine-confirm').addEventListener('click', () => {
        overlay.remove();
        onConfirm && onConfirm();
    });
    overlay.querySelector('#cine-cancel').addEventListener('click', () => overlay.remove());
    overlay.addEventListener('click', (e) => { if (e.target === overlay) overlay.remove(); });
};

// ── Loading overlay ───────────────────────────────────
window.showLoading = function () {
    let el = document.getElementById('global-loader');
    if (!el) {
        el = document.createElement('div');
        el.id = 'global-loader';
        el.innerHTML = '<div class="spinner-cinema"></div>';
        el.style.cssText = 'position:fixed;inset:0;z-index:9999;display:flex;align-items:center;justify-content:center;background:rgba(10,10,15,0.7);backdrop-filter:blur(4px);';
        document.body.appendChild(el);
    }
    el.style.display = 'flex';
};

window.hideLoading = function () {
    const el = document.getElementById('global-loader');
    if (el) el.style.display = 'none';
};

// ── Smooth scroll for anchor links ───────────────────
document.querySelectorAll('a[href^="#"]').forEach(function (anchor) {
    anchor.addEventListener('click', function (e) {
        const target = document.querySelector(this.getAttribute('href'));
        if (target) {
            e.preventDefault();
            target.scrollIntoView({ behavior: 'smooth', block: 'start' });
        }
    });
});

// ── Toggle switches ───────────────────────────────────
document.querySelectorAll('.toggle-switch').forEach(function (toggle) {
    toggle.addEventListener('click', function () {
        this.classList.toggle('active');
        const name = this.dataset.name;
        const isActive = this.classList.contains('active');
        const hidden = document.querySelector(`input[name="${name}"]`);
        if (hidden) hidden.value = isActive ? 'true' : 'false';
    });
});
