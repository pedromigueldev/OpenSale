self.addEventListener("install", event => {
    event.waitUntil(
        caches.open("app-v1")
            .then(cache => cache.addAll([
                "/",
                "/app.css",
                "/favicon.png",
                "/js/inputMask.js"
            ]))
    );
});

self.addEventListener("fetch", event => {
    event.respondWith(
        caches.match(event.request)
            .then(response => response || fetch(event.request))
    );
});