// service-worker.js
const CACHE_NAME = 'tarefas-bruno-v1';
const assetsToCache = [
  '/',
  '/index.html',
  '/assets/css/style.css',
  '/assets/css/animations.css',
  '/assets/css/mobile.css',
  '/assets/css/themes.css',
  '/js/storage.js',
  '/js/tasks.js',
  '/js/ui.js',
  '/js/dragdrop.js',
  '/js/theme.js',
  '/js/app.js'
];

// Instala o Service Worker e guarda os arquivos em cache
self.addEventListener('install', event => {
  event.waitUntil(
    caches.open(CACHE_NAME)
      .then(cache => {
        return cache.addAll(assetsToCache);
      })
  );
});

// Responde com os arquivos em cache quando offline
self.addEventListener('fetch', event => {
  event.respondWith(
    caches.match(event.request)
      .then(response => {
        return response || fetch(event.request);
      })
  );
});