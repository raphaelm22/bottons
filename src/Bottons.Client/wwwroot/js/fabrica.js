// O que o Blazor não alcança: colar, arrastar, gestos na arte e a janela de impressão.

const LADO_MAXIMO = 2000;

// ---------- App instalado ----------

let registro = null;
let versaoNova = false;

// Só depois de a tela subir: instalar baixa tudo de novo e disputaria a rede com a primeira abertura.
export async function instalarApp() {
    if (registro || !('serviceWorker' in navigator)) return;
    let controlada = Boolean(navigator.serviceWorker.controller);
    navigator.serviceWorker.addEventListener('controllerchange', () => {
        versaoNova = controlada;
        controlada = true;
    });
    document.addEventListener('visibilitychange', () => {
        if (document.visibilityState === 'visible') registro?.update().catch(() => { });
    });
    registro = await navigator.serviceWorker.register('service-worker.js', { updateViaCache: 'none' }).catch(() => null);
}

/** Uma versão nova já foi baixada e esta página ainda é a antiga: recarregar traz a nova. */
export const temVersaoNova = () => versaoNova;

// ---------- Entrada de imagens ----------

export function receberImagens(tela) {
    const controle = new AbortController();
    const ouvir = (alvo, evento, acao) => alvo.addEventListener(evento, acao, { signal: controle.signal });
    let profundidade = 0;

    const arrastando = ligado => tela.invokeMethodAsync('Arrastando', ligado);
    const temImagem = dados => [...(dados?.types ?? [])].some(t => t === 'Files' || t === 'text/uri-list' || t === 'text/html');

    ouvir(window, 'dragenter', e => {
        if (!temImagem(e.dataTransfer)) return;
        e.preventDefault();
        if (profundidade++ === 0) arrastando(true);
    });
    ouvir(window, 'dragover', e => {
        if (!temImagem(e.dataTransfer)) return;
        e.preventDefault();
        e.dataTransfer.dropEffect = 'copy';
    });
    ouvir(window, 'dragleave', () => {
        if (profundidade > 0 && --profundidade === 0) arrastando(false);
    });
    ouvir(window, 'drop', e => {
        if (!temImagem(e.dataTransfer)) return;
        e.preventDefault();
        profundidade = 0;
        arrastando(false);
        receber(tela, e.dataTransfer.files);
    });
    ouvir(window, 'paste', e => {
        const arquivos = [...(e.clipboardData?.items ?? [])].filter(i => i.kind === 'file').map(i => i.getAsFile());
        const digitando = e.target instanceof Element && e.target.matches('input, textarea');
        if (digitando && arquivos.length === 0) return;
        e.preventDefault();
        receber(tela, arquivos);
    });
    ouvir(document, 'change', e => {
        if (!e.target.matches?.('input[type=file][data-entrada]')) return;
        const arquivos = [...e.target.files];
        e.target.value = '';
        receber(tela, arquivos);
    });
    ouvir(document, 'click', e => {
        if (e.target.closest?.('[data-colar]')) colar(tela);
    });
    ouvir(document, 'keydown', e => {
        const digitando = e.target instanceof Element && e.target.matches('input:not([type=range]):not([type=color]), textarea');
        if ((e.ctrlKey || e.metaKey) && !e.shiftKey && e.key.toLowerCase() === 'z' && !digitando) {
            e.preventDefault();
            tela.invokeMethodAsync('Desfazer');
        }
    });
    ouvir(document, 'visibilitychange', () => {
        if (document.visibilityState === 'visible') tela.invokeMethodAsync('VoltouParaAba');
    });

    return { desligar: () => controle.abort() };
}

// Só existe em https ou localhost; em http pela rede, sobra o Ctrl+V.
export const podeColar = () => typeof navigator.clipboard?.read === 'function';

async function colar(tela) {
    try {
        const achados = [];
        for (const item of await navigator.clipboard.read()) {
            const tipo = item.types.find(t => t.startsWith('image/'));
            if (tipo) achados.push(await item.getType(tipo));
        }
        await receber(tela, achados);
    } catch {
        await tela.invokeMethodAsync('EntradaFalhou', 'colar');
    }
}

async function receber(tela, arquivos) {
    const imagens = [...arquivos].filter(a => a && (!a.type || a.type.startsWith('image/')));
    if (imagens.length === 0) {
        await tela.invokeMethodAsync('EntradaFalhou', arquivos.length > 0 ? 'tipo' : 'vazio');
        return;
    }

    await tela.invokeMethodAsync('Recebendo');
    let motivo = null;
    let guardadas = 0;
    for (const imagem of imagens) {
        let pronta;
        try {
            pronta = await preparar(imagem);
        } catch {
            motivo = 'tipo';
            continue;
        }
        try {
            const resposta = await fetch('api/imagens', { method: 'POST', body: pronta.blob, headers: { 'Content-Type': pronta.blob.type } });
            if (!resposta.ok) throw new Error(String(resposta.status));
            await tela.invokeMethodAsync('ImagemRecebida', await resposta.text(), pronta.largura, pronta.altura, imagens.length);
            guardadas++;
        } catch {
            motivo = 'servidor';
        }
    }
    await tela.invokeMethodAsync('EntradaTerminou', guardadas);
    if (motivo) await tela.invokeMethodAsync('EntradaFalhou', motivo);
}

// Redesenha a imagem: endireita foto de celular, aceita qualquer formato que o navegador abra e limita o tamanho.
async function preparar(arquivo) {
    const endereco = URL.createObjectURL(arquivo);
    try {
        const imagem = new Image();
        imagem.src = endereco;
        await imagem.decode();
        const largura = imagem.naturalWidth || 1000;
        const altura = imagem.naturalHeight || 1000;
        const reducao = Math.min(1, LADO_MAXIMO / Math.max(largura, altura));
        const tela = document.createElement('canvas');
        tela.width = Math.max(1, Math.round(largura * reducao));
        tela.height = Math.max(1, Math.round(altura * reducao));
        const pincel = tela.getContext('2d');
        pincel.imageSmoothingQuality = 'high';
        pincel.drawImage(imagem, 0, 0, tela.width, tela.height);
        const foto = arquivo.type === 'image/jpeg';
        const blob = await new Promise(pronto => tela.toBlob(pronto, foto ? 'image/jpeg' : 'image/png', 0.93));
        if (!blob) throw new Error('sem blob');
        return { blob, largura: tela.width, altura: tela.height };
    } finally {
        URL.revokeObjectURL(endereco);
    }
}

// ---------- Gestos na arte ----------

const limitar = (valor, minimo, maximo) => Math.min(maximo, Math.max(minimo, valor));

export function montarPalco(svg, palco) {
    const dedos = new Map();
    const selecao = svg.querySelector('[data-selecao]');
    const moldura = selecao.querySelector('rect');
    const alca = selecao.querySelector('[data-alca]');
    let escolhido = null;
    let gesto = null;
    let roda = null;

    const ponto = e => new DOMPoint(e.clientX, e.clientY).matrixTransform(svg.getScreenCTM().inverse());
    const achar = id => id && svg.querySelector(`[data-alvo="${id}"]`);
    const ler = el => ({ x: +el.dataset.x, y: +el.dataset.y, escala: +el.dataset.escala, rotacao: +el.dataset.rotacao });
    const limites = el => el.dataset.alvo === 'imagem' ? [0.2, 8] : [0.25, 5];

    function pintar(el, p) {
        el.setAttribute('transform', `translate(${p.x} ${p.y}) rotate(${p.rotacao}) scale(${p.escala})`);
        marcar(p);
    }

    function marcar(posicao) {
        const el = achar(escolhido);
        const mostrar = el && escolhido !== 'imagem';
        selecao.style.display = mostrar ? '' : 'none';
        if (!mostrar) return;
        const p = posicao ?? ler(el);
        const caixa = el.getBBox();
        const folga = 5 / p.escala;
        selecao.setAttribute('transform', `translate(${p.x} ${p.y}) rotate(${p.rotacao}) scale(${p.escala})`);
        moldura.setAttribute('x', caixa.x - folga);
        moldura.setAttribute('y', caixa.y - folga);
        moldura.setAttribute('width', caixa.width + 2 * folga);
        moldura.setAttribute('height', caixa.height + 2 * folga);
        moldura.setAttribute('rx', 5 / p.escala);
        alca.setAttribute('transform', `translate(${caixa.x + caixa.width + folga} ${caixa.y + caixa.height + folga}) scale(${1 / p.escala})`);
        alca.style.display = el.dataset.curvo === 'true' ? 'none' : '';
    }

    function contar(el, p) {
        const redondo = v => Math.round(v * 1000) / 1000;
        palco.invokeMethodAsync('Mexeu', el.dataset.alvo, redondo(p.x), redondo(p.y), redondo(p.escala), redondo(p.rotacao));
    }

    function comecar() {
        const el = achar(escolhido) ?? achar('imagem');
        const pontos = [...dedos.values()];
        gesto = el && { ...gesto, el, de: ler(el), agora: gesto?.el === el ? gesto.agora ?? ler(el) : ler(el), pontos };
        if (gesto) gesto.de = gesto.agora;
    }

    svg.addEventListener('pointerdown', e => {
        if (e.button !== 0) return;
        svg.setPointerCapture(e.pointerId);
        const naAlca = e.target.closest('[data-alca]');
        if (dedos.size === 0) {
            gesto = null;
            if (!naAlca) {
                const tocado = e.target.closest('[data-alvo]')?.dataset.alvo ?? 'imagem';
                if (tocado !== escolhido) {
                    escolhido = tocado;
                    palco.invokeMethodAsync('Escolheu', tocado);
                    marcar();
                }
            }
        }
        dedos.set(e.pointerId, ponto(e));
        comecar();
        if (gesto) gesto.alca = Boolean(naAlca);
    });

    svg.addEventListener('pointermove', e => {
        if (!dedos.has(e.pointerId) || !gesto) return;
        dedos.set(e.pointerId, ponto(e));
        const { el, de, pontos } = gesto;
        const [a, b] = [...dedos.values()];
        const [a0, b0] = pontos;
        const [menor, maior] = limites(el);
        const p = { ...de };
        if (gesto.alca || (b && b0)) {
            const [c0, c] = gesto.alca ? [de, de] : [a0, a];
            const [d0, d] = gesto.alca ? [a0, a] : [b0, b];
            const v0 = { x: d0.x - c0.x, y: d0.y - c0.y };
            const v = { x: d.x - c.x, y: d.y - c.y };
            if (el.dataset.curvo !== 'true') {
                p.escala = limitar(de.escala * Math.hypot(v.x, v.y) / Math.max(1, Math.hypot(v0.x, v0.y)), menor, maior);
            }
            if (el.dataset.alvo !== 'imagem') {
                const giro = (Math.atan2(v.y, v.x) - Math.atan2(v0.y, v0.x)) * 180 / Math.PI;
                p.rotacao = ((de.rotacao + giro + 540) % 360) - 180;
                if (Math.abs(p.rotacao) < 4) p.rotacao = 0;
            }
            if (!gesto.alca) {
                // A imagem cresce a partir do ponto entre os dedos, não do centro dela.
                const meio0 = { x: (a0.x + b0.x) / 2, y: (a0.y + b0.y) / 2 };
                const meio = { x: (a.x + b.x) / 2, y: (a.y + b.y) / 2 };
                const fator = p.escala / de.escala;
                p.x = meio.x + (de.x - meio0.x) * fator;
                p.y = meio.y + (de.y - meio0.y) * fator;
            }
        } else {
            p.x = de.x + a.x - a0.x;
            p.y = de.y + a.y - a0.y;
        }
        p.x = limitar(p.x, -400, 400);
        p.y = limitar(p.y, -400, 400);
        gesto.agora = p;
        gesto.mexeu = true;
        pintar(el, p);
    });

    const soltar = e => {
        if (!dedos.delete(e.pointerId) || !gesto) return;
        if (dedos.size > 0) {
            comecar();
            return;
        }
        if (gesto.mexeu) contar(gesto.el, gesto.agora);
        gesto = null;
    };
    svg.addEventListener('pointerup', soltar);
    svg.addEventListener('pointercancel', soltar);

    svg.addEventListener('wheel', e => {
        const el = achar(escolhido) ?? achar('imagem');
        if (!el || el.dataset.curvo === 'true') return;
        e.preventDefault();
        const p = roda?.el === el ? roda.p : ler(el);
        const [menor, maior] = limites(el);
        p.escala = limitar(p.escala * Math.exp(-e.deltaY * 0.0012), menor, maior);
        pintar(el, p);
        clearTimeout(roda?.relogio);
        roda = { el, p, relogio: setTimeout(() => { roda = null; contar(el, p); }, 180) };
    }, { passive: false });

    svg.addEventListener('keydown', e => {
        const el = achar(escolhido) ?? achar('imagem');
        if (!el) return;
        const p = ler(el);
        const passo = e.shiftKey ? 10 : 2;
        const [menor, maior] = limites(el);
        switch (e.key) {
            case 'ArrowLeft': p.x -= passo; break;
            case 'ArrowRight': p.x += passo; break;
            case 'ArrowUp': p.y -= passo; break;
            case 'ArrowDown': p.y += passo; break;
            case '+': case '=': p.escala = limitar(p.escala * 1.06, menor, maior); break;
            case '-': p.escala = limitar(p.escala / 1.06, menor, maior); break;
            case 'Delete': case 'Backspace': palco.invokeMethodAsync('PediuParaApagar'); break;
            default: return;
        }
        e.preventDefault();
        if (e.key.length > 1 && !e.key.startsWith('Arrow')) return;
        pintar(el, p);
        contar(el, p);
    });

    document.fonts?.ready.then(() => marcar());
    return {
        atualizar(id) {
            escolhido = id;
            if (!gesto) marcar();
        },
    };
}

// ---------- Alavanca e impressão ----------

const CURSO = 92;

export function prepararAlavanca(botao) {
    const cabo = botao.querySelector('[data-cabo]');
    let inicio = null;
    let descida = 0;
    const mover = y => { cabo.style.transform = y === null ? '' : `translateY(${y}px)`; };

    botao.addEventListener('pointerdown', e => {
        if (botao.disabled) return;
        inicio = e.clientY;
        descida = 0;
        botao.setPointerCapture(e.pointerId);
    });
    botao.addEventListener('pointermove', e => {
        if (inicio === null) return;
        descida = limitar(e.clientY - inicio, 0, CURSO);
        if (descida > 4) {
            botao.classList.add('na-mao');
            mover(descida);
        }
    });
    const largar = () => {
        inicio = null;
        botao.classList.remove('na-mao');
        mover(null);
    };
    botao.addEventListener('pointerup', largar);
    botao.addEventListener('pointercancel', largar);
    // Puxou só um pouco e soltou: desistiu, não é um clique.
    botao.addEventListener('click', e => {
        if (descida > 4 && descida < CURSO * 0.6) {
            e.preventDefault();
            e.stopPropagation();
        }
        descida = 0;
    }, { capture: true });
}

export async function imprimir(botao) {
    botao.classList.add('puxada');
    const enderecos = new Set([...document.querySelectorAll('.acervo image')].map(i => i.getAttribute('href')));
    const carregar = [...enderecos].map(endereco => {
        const imagem = new Image();
        imagem.src = endereco;
        return imagem.decode().catch(() => { });
    });
    const limite = new Promise(pronto => setTimeout(pronto, 5000));
    await Promise.all([
        new Promise(pronto => setTimeout(pronto, 220)),
        Promise.race([Promise.all([...carregar, document.fonts?.ready]), limite]),
    ]);
    window.print();
    botao.classList.remove('puxada');
}

export function focar(seletor) {
    document.querySelector(seletor)?.focus({ preventScroll: false });
}
