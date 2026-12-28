# Fábrica de bottons

Para uma criança usar sozinha a máquina de bottons 3 em 1: ela cola uma imagem, escolhe o tamanho (25, 32 ou 58 mm), diz quantos quer e puxa a alavanca. A folha A4 sai com cada círculo no tamanho exato do cortador.

![A fábrica: a máquina cor-de-rosa sobre a esteira, os bottons prontos com a quantidade de cada um e a folha A4 montada ao lado da alavanca de imprimir](docs/imagens/fabrica.png)

**A mesa de montagem.** O que fica dentro da linha tracejada é a frente do botton; o que fica fora dobra para trás.

![A mesa de montagem: um botton de coelhinho com coroa, moldura de ondas e a palavra Festa em curva, com as abas Tamanho, Imagem, Moldura, Figurinha e Texto](docs/imagens/mesa.png)

**No tablet.** As mesmas telas, com toque e pinça. Dá para instalar como app.

![A fábrica e a mesa de montagem num tablet em pé](docs/imagens/tablet.png)

Blazor WebAssembly servido por um host ASP.NET (.NET 11), sem banco e **sem login**: foi feito para a rede de casa e não deve ficar aberto na internet ([`SECURITY.md`](SECURITY.md)). O que foi decidido e por quê está em [`docs/specs/fabrica-de-bottons.md`](docs/specs/fabrica-de-bottons.md); a instalação no Raspberry Pi, em [`deploy/README.md`](deploy/README.md).

## Antes da primeira impressão

1. Corte um papel em branco com cada um dos três cortadores do kit e meça os círculos.
2. Abra **Medidas** e escreva os valores. Os que já vêm (70, 44 e 37 mm) são os usuais para essas máquinas; o de 37 é uma estimativa.
3. Imprima uma folha com papel A4 e escala 100%. Se a linha de 5 cm não medir 50 mm na régua, escreva em **Medidas** quanto mediu.

## Instalar no tablet ou no computador

O endereço precisa ser HTTPS.

- **Android e Chrome:** menu ⋮ → **Instalar app** (ou **Adicionar à tela inicial**).
- **iPad:** no Safari, **Compartilhar** → **Adicionar à Tela de Início**.

O app abre em tela cheia e mais rápido, mas precisa da rede de casa: os bottons ficam no servidor. Quando sai uma versão nova, ela entra sozinha na volta para a esteira, nunca no meio de uma edição.

## Rodar

```sh
dotnet run --project src/Bottons.Host   # http://localhost:5090, dados em src/Bottons.Host/dados
dotnet test Bottons.slnx
```

Para a placa dizer de quem é a fábrica, defina `Bottons__Nome` no ambiente do servidor.

## Estrutura

| Caminho | Papel |
|---|---|
| `src/Bottons.Core` | O botton, as medidas, o enquadramento, o encaixe na folha (`Folhas`) e a validação |
| `src/Bottons.Client` | As telas. `Arte/` tem molduras, figurinhas, letras e cores; `wwwroot/js/fabrica.js`, o que só o JavaScript faz (colar, arrastar, gestos, imprimir) |
| `src/Bottons.Host` | A API e os arquivos em disco (`Deposito`) |
| `arte/icones` | A fonte dos ícones de `wwwroot/icones.svg` |
| `arte/app` | A fonte do ícone do app instalado (`wwwroot/icons`) |

**Figurinha ou moldura nova:** acrescentar em `Arte/Figurinhas.cs` ou `Arte/Molduras.cs`. O nome fica gravado nos bottons, então não mude o de uma que já existe.

## Licença

[MIT](LICENSE).
