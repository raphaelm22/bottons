"""Confere o app instalável num servidor no ar: python deploy/conferir-pwa.py http://localhost:8080

O service worker só instala se cada arquivo da lista existir com o hash anunciado. Um único erro cancela a instalação
sem nada aparecer na tela, então é aqui que ele precisa aparecer.
"""
import base64
import hashlib
import json
import re
import sys
import urllib.request

base = sys.argv[1].rstrip("/") + "/"


def ler(caminho):
    with urllib.request.urlopen(base + caminho, timeout=20) as resposta:
        return resposta.read()


assert b"importScripts" in ler("service-worker.js"), "service-worker.js é o de desenvolvimento, não o publicado"
lista = ler("service-worker-assets.js").decode()
arquivos = json.loads(lista[lista.index("{"):lista.rindex("}") + 1])["assets"]
erros = []
conferidos = 0
for arquivo in arquivos:
    if re.search(r"^service-worker|\.map$", arquivo["url"]):
        continue
    try:
        achado = "sha256-" + base64.b64encode(hashlib.sha256(ler(arquivo["url"])).digest()).decode()
    except OSError as erro:
        achado = str(erro)
    conferidos += 1
    if achado != arquivo["hash"]:
        erros.append(f"{arquivo['url']}: {achado}")

manifesto = json.loads(ler("manifest.webmanifest"))
for icone in manifesto["icons"]:
    ler(icone["src"])

print("\n".join(erros) or f"ok: {conferidos} arquivos com o hash certo e {len(manifesto['icons'])} ícones")
sys.exit(bool(erros))
