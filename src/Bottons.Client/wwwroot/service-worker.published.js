// Guarda os arquivos que a publicação lista (service-worker-assets.js, gerado pelo Blazor com o hash de cada um) para a
// fábrica abrir depressa e, sem rede, ainda mostrar a tela "A fábrica está desligada". A API nunca passa por aqui: os
// bottons e as imagens vêm sempre do servidor.
importScripts('./service-worker-assets.js');

const PREFIXO = 'bottons-';
const CACHE = PREFIXO + self.assetsManifest.version;
const ESPERA_DA_REDE = 3000;

// Os .map constam da lista, mas a publicação não os entrega: um 404 derrubaria a instalação inteira.
const arquivos = self.assetsManifest.assets.filter(a => !/^service-worker|\.map$/.test(a.url));
const doServidor = url => /^\/(api|health)(\/|$)/.test(url.pathname);
// O nome com fingerprint (dotnet.4murs8sz6l.js) muda quando o conteúdo muda: o do cache é sempre o certo.
const temFingerprint = url => /\.[a-z0-9]{10}\.\w+$/.test(url.pathname);

const doCache = requisicao => caches.match(requisicao, { cacheName: CACHE });

async function instalar() {
    const existia = await caches.has(CACHE);
    const cache = await caches.open(CACHE);
    try {
        await cache.addAll(arquivos.map(a => new Request(a.url, { integrity: a.hash, cache: 'no-cache' })));
    } catch (erro) {
        if (!existia) await caches.delete(CACHE);
        throw erro;
    }
    // Assume logo: a página aberta já carregou tudo de que precisa e troca de versão sozinha (ver temVersaoNova).
    await self.skipWaiting();
}

async function ativar() {
    const nomes = await caches.keys();
    await Promise.all(nomes.filter(n => n.startsWith(PREFIXO) && n !== CACHE).map(n => caches.delete(n)));
    await self.clients.claim();
}

// Rede primeiro, para página, estilos e scripts serem sempre da mesma versão; sem rede, ou com ela lenta, o cache.
async function daRede(requisicao, reserva) {
    const rede = fetch(requisicao);
    let prazo;
    const esgotado = new Promise(pronto => { prazo = setTimeout(pronto, ESPERA_DA_REDE); });
    const resposta = await Promise.race([rede.catch(() => undefined), esgotado]);
    clearTimeout(prazo);
    if (resposta && resposta.status < 500) return resposta;
    return await doCache(reserva) ?? rede;
}

self.addEventListener('install', e => e.waitUntil(instalar()));
self.addEventListener('activate', e => e.waitUntil(ativar()));
self.addEventListener('fetch', e => {
    const requisicao = e.request;
    const url = new URL(requisicao.url);
    if (requisicao.method !== 'GET' || url.origin !== self.location.origin || doServidor(url)) return;
    e.respondWith(temFingerprint(url)
        ? doCache(requisicao).then(r => r ?? fetch(requisicao))
        : daRede(requisicao, requisicao.mode === 'navigate' ? 'index.html' : requisicao));
});
