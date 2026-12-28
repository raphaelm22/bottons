# Implantação no Raspberry Pi

A fábrica roda em `/opt/bottons`: imagem no GHCR, nenhuma porta publicada e o Nginx Proxy Manager na frente. Não há banco: tudo fica em arquivos em `/opt/bottons/dados`.

**Não há login.** Quem alcança o endereço vê, muda e apaga os bottons. Mantenha o host do proxy acessível só pela rede de casa (ou VPN).

## Primeira instalação

Pré-requisitos: Docker, o Nginx Proxy Manager numa rede Docker própria e, enquanto o pacote do GHCR for privado, `docker login ghcr.io`.

1. Copiar o compose:

   ```sh
   scp deploy/compose.yml pi:/tmp/bottons-compose.yml
   scp deploy/backup.sh pi:/tmp/bottons-backup.sh
   ssh pi
   sudo mkdir -p /opt/bottons/dados
   sudo mv /tmp/bottons-compose.yml /opt/bottons/compose.yml
   sudo mv /tmp/bottons-backup.sh /opt/bottons/backup.sh && sudo chmod 755 /opt/bottons/backup.sh
   ```

2. Dar a pasta de dados ao usuário do container (uid 1654). Sem isso, o app não sobe e o log diz "Access to the path '/dados/…' is denied":

   ```sh
   sudo chown -R 1654:1654 /opt/bottons/dados
   ```

3. Escolher a versão (o sha do commit publicado pelo CI, na aba Packages) e dizer em qual rede Docker está o proxy (`docker network ls`):

   ```sh
   printf 'BOTTONS_TAG=<sha>\nBOTTONS_REDE=<rede do proxy>\n' | sudo tee /opt/bottons/.env
   ```

   Para a placa dizer de quem é a fábrica ("Fulana, fábrica de bottons"), acrescentar `BOTTONS_NOME=<nome>`. O nome fica só nesse arquivo.

4. Subir e conferir:

   ```sh
   cd /opt/bottons
   sudo docker compose pull
   sudo docker compose up -d --wait
   ```

5. No Cloudflare, criar um registro **A** com o IP do Pi **na rede de casa** (192.168.x.x ou 10.x.x.x) e a nuvem **cinza** ("DNS only"). Não usar túnel nem a nuvem laranja com o IP público: o app não tem senha e ficaria aberto na internet.

6. No Nginx Proxy Manager, criar o host apontando para `http://bottons-app:8080`, **com o certificado HTTPS**. Em HTTP o botão Colar não aparece, porque o navegador só libera a área de transferência em HTTPS; o Ctrl+V funciona nos dois.

7. Agendar o backup no cron do root (`sudo crontab -e`):

   ```cron
   15 3 * * * /opt/bottons/backup.sh >>/var/log/bottons-backup.log 2>&1
   ```

## Atualizar e voltar uma versão

Trocar `BOTTONS_TAG` no `.env` e rodar `sudo docker compose pull && sudo docker compose up -d --wait`. Para voltar, a tag anterior.

## Os dados

| Caminho em `/opt/bottons/dados` | O que é |
|---|---|
| `bottons/<id>.json` | Um arquivo por botton |
| `imagens/` | As imagens enviadas. As que ninguém usa somem depois de um dia, quando o app reinicia |
| `lixeira/` | Bottons jogados fora nos últimos 30 dias |
| `medidas.json` | O diâmetro do papel de cada tamanho e o ajuste da impressora |

**Backup:** `backup.sh` grava a pasta inteira em `/media/hd/backups/bottons/bottons-AAAAMMDD-HHMMSS.tar.gz`, guarda 30 dias (e sempre os 7 mais novos) e falha sem gravar nada se o HD não estiver montado. O resultado de cada noite fica em `/var/log/bottons-backup.log`.

**Restaurar um backup** (troca tudo o que está lá; a pasta atual fica guardada ao lado):

```sh
cd /opt/bottons
sudo docker compose down
sudo mv dados dados.antes
sudo tar -xzpf /media/hd/backups/bottons/bottons-AAAAMMDD-HHMMSS.tar.gz
sudo docker compose up -d --wait
```

**Recuperar um botton da lixeira:** mover o arquivo de `lixeira/` para `bottons/` e rodar `sudo docker compose restart`.
