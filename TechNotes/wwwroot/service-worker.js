const CACHE_NAME = 'ims-stock-cache-v1';
const assetsToCache = [
    '/',
    '/index.html',
    '/manifest.json',
    '/css/app.css', // Asegurate que la ruta a tu CSS de Tailwind sea correcta
    '/icon-192.png',
    '/icon-512.png',
    '/_framework/blazor.web.js'
];

// Instalar el Service Worker y cachear recursos estáticos
self.addEventListener('install', (event) => {
    event.waitUntil(
        caches.open(CACHE_NAME).then((cache) => {
            return cache.addAll(assetsToCache);
        })
    );
});

// Interceptar peticiones para servir desde el caché
self.addEventListener('fetch', (event) => {
    event.respondWith(
        caches.match(event.request).then((response) => {
            return response || fetch(event.request);
        })
    );
});