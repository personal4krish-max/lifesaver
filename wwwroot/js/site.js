// LifeSaver - site.js

// ─── PWA Install Prompt ──────────────────────────────────────────
let deferredPrompt;

window.addEventListener('beforeinstallprompt', (e) => {
    e.preventDefault();
    deferredPrompt = e;

    // Show install button
    let btn = document.getElementById('pwa-install-btn');
    if (!btn) {
        btn = document.createElement('button');
        btn.id = 'pwa-install-btn';
        btn.innerHTML = '<i class="bi bi-download me-2"></i>Install App';
        btn.style.cssText = `
            position:fixed; bottom:20px; right:20px;
            background:linear-gradient(135deg,#ef4444,#b91c1c);
            color:#fff; border:none; padding:14px 22px; border-radius:50px;
            font-weight:700; font-size:.9rem; cursor:pointer; z-index:9000;
            box-shadow:0 10px 25px rgba(239,68,68,.4); font-family:'Plus Jakarta Sans',sans-serif;
            display:flex; align-items:center;
        `;
        document.body.appendChild(btn);

        btn.addEventListener('click', async () => {
            deferredPrompt.prompt();
            const { outcome } = await deferredPrompt.userChoice;
            if (outcome === 'accepted') { btn.remove(); }
            deferredPrompt = null;
        });
    }
    btn.style.display = 'flex';
});

window.addEventListener('appinstalled', () => {
    console.log('✅ LifeSaver App installed!');
    const btn = document.getElementById('pwa-install-btn');
    if (btn) btn.remove();
});

// ─── Request Notification Permission ────────────────────────────
document.addEventListener('DOMContentLoaded', () => {
    if ('Notification' in window && Notification.permission === 'default') {
        // Ask after 3 seconds
        setTimeout(() => {
            Notification.requestPermission().then(perm => {
                if (perm === 'granted') {
                    console.log('✅ Notification permission granted');
                }
            });
        }, 3000);
    }
});
