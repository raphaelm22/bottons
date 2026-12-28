#!/usr/bin/env bash
# Backup diário da fábrica de bottons: a pasta dados/ inteira para o HD externo, com 30 dias de retenção.
# Cron (root): 15 3 * * * /opt/bottons/backup.sh >>/var/log/bottons-backup.log 2>&1
#
# Sem o HD montado, falha sem gravar nada (o cartão SD nunca recebe o backup);
# os 7 arquivos mais novos ficam sempre, para semanas de falha não apagarem o último backup bom.
#
# BOTTONS_HD troca o ponto de montagem (padrão /media/hd).
set -euo pipefail
umask 077
cd "$(dirname "$0")"

readonly RETENCAO_EM_MINUTOS=$((30 * 24 * 60))
readonly MANTER_SEMPRE=7
hd=${BOTTONS_HD:-/media/hd}
destino=$hd/backups/bottons

if ! mountpoint -q "$hd"; then
    echo "$(date -Iseconds) ERRO: $hd não está montado; backup não feito." >&2
    exit 1
fi

mkdir -p "$destino"
exec 9>"$destino/.backup.lock"
if ! flock -n 9; then
    echo "$(date -Iseconds) Outro backup.sh já está rodando; nada feito."
    exit 0
fi

# A poda vem antes: com o HD cheio, o backup falharia e uma poda feita depois nunca rodaria.
find "$destino" -maxdepth 1 -name 'bottons-*.tar.gz' -printf '%T@ %p\n' | sort -rn |
    tail -n +$((MANTER_SEMPRE + 1)) | cut -d' ' -f2- |
    while read -r velho; do
        if [[ -n $(find "$velho" -mmin +"$RETENCAO_EM_MINUTOS") ]]; then
            rm -f -- "$velho"
            echo "Apagado (mais de 30 dias): $velho"
        fi
    done
find "$destino" -maxdepth 1 -name 'bottons-*.parcial' -delete

arquivo=$destino/bottons-$(date +%Y%m%d-%H%M%S).tar.gz
parcial=$arquivo.parcial
trap 'rm -f "$parcial"' EXIT

# O app grava cada arquivo de uma vez (temporário + troca de nome), então dá para copiar com ele ligado.
# O tar sai com 1 quando algo muda durante a leitura; só 2 em diante é erro de verdade.
tar -czf "$parcial" dados || (($? == 1))
quantos=$(tar -tzf "$parcial" | grep -c '^dados/bottons/.*\.json$' || true)
mv "$parcial" "$arquivo"

echo "$(date -Iseconds) Backup ok: $arquivo ($quantos bottons, $(du -h "$arquivo" | cut -f1))"
