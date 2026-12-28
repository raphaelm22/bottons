// Desenvolvimento: sem cache, para um arquivo alterado aparecer no próximo carregamento. O service worker de
// verdade é o service-worker.published.js, que a publicação grava neste mesmo nome.
self.addEventListener('fetch', () => { });
