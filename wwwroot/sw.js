// LifeSaver Service Worker - PWA offline support
const CACHE_NAME = 'lifesaver-v1';
const ASSETS = [
    '/',
    '/css/site.css',
    '/js/site.js',
    '/manifest.json',
    'https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@300;400;500;600;700;800&display=swap',
    'https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css',
    'https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.0/font/bootstrap-icons.css',
];

// Install: cache core assets
self.addEventListener('install', (event) => {
    event.waitUntil(
        caches.open(CACHE_NAME).then((cache) => {
            return cache.addAll(ASSETS).catch(err => {
                console.warn('Cache addAll partial fail:', err);
            });
        })
    );
    self.skipWaiting();
});

// Activate: remove old caches
self.addEventListener('activate', (event) => {
    event.waitUntil(
        caches.keys().then((keys) =>
            Promise.all(keys.filter(k => k !== CACHE_NAME).map(k => caches.delete(k)))
        )
    );
    self.clients.claim();
});

// Fetch: Network first, fallback to cache
self.addEventListener('fetch', (event) => {
    if (event.request.method !== 'GET') return;
    
    event.respondWith(
        fetch(event.request)
            .then((response) => {
                // Cache successful responses
                if (response.ok) {
                    const clone = response.clone();
                    caches.open(CACHE_NAME).then(cache => cache.put(event.request, clone));
                }
                return response;
            })
            .catch(() => {
                // Fallback to cache when offline
                return caches.match(event.request).then(cached => {
                    if (cached) return cached;
                    // Return offline page for navigation requests
                    if (event.request.mode === 'navigate') {
                        return new Response(
                            `<!DOCTYPE html>
                            <html><head><meta charset="utf-8">
                            <meta name="viewport" content="width=device-width,initial-scale=1">
                            <title>LifeSaver - Offline</title>
                            <style>
                                body{font-family:'Plus Jakarta Sans',sans-serif;
                                    background:#0f172a;color:#fff;display:flex;
                                    align-items:center;justify-content:center;
                                    min-height:100vh;text-align:center;padding:20px;}
                                h2{color:#ef4444;}
                            </style></head>
                            <body>
                                <div>
                                    <div style="font-size:3rem">❤️</div>
                                    <h2>You're Offline</h2>
                                    <p style="color:#94a3b8">Please check your internet connection.</p>
                                    <button onclick="location.reload()" 
                                        style="background:#ef4444;color:#fff;border:none;
                                        padding:12px 28px;border-radius:12px;font-weight:700;cursor:pointer;">
                                        Try Again
                                    </button>
                                </div>
                            </body></html>`,
                            { headers: { 'Content-Type': 'text/html' } }
                        );
                    }
                });
            })
    );
});

// Push Notifications (Web Push)
self.addEventListener('push', (event) => {
    const data = event.data ? event.data.json() : { title: 'LifeSaver', body: 'New update!' };
    event.waitUntil(
        self.registration.showNotification(data.title || 'LifeSaver Alert', {
            body: data.body || data.message,
            icon: '/images/icon-192.png',
            badge: '/images/icon-192.png',
            vibrate: [200, 100, 200],
            tag: 'lifesaver-notif',
            requireInteraction: true,
            actions: [
                { action: 'view', title: 'View Dashboard' }
            ]
        })
    );
});

self.addEventListener('notificationclick', (event) => {
    event.notification.close();
    event.waitUntil(
        clients.openWindow('/')
    );
});
