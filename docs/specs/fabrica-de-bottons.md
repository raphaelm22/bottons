# Fábrica de bottons

## Problema

Uma criança cria as imagens, mas não acerta o tamanho de impressão para a máquina de bottons 3 em 1 (25, 32 e 58 mm). O papel precisa ser maior que o botton, porque a borda dobra para trás, e nenhum programa de desenho mostra isso.

**Pronto quando:** sozinha, ela cola uma imagem, escolhe o tamanho, diz quantos quer, imprime e o papel cortado serve na máquina.

## Decisões

| Tema | Decisão |
|---|---|
| Aparelhos | PC/notebook (Ctrl+V, arrastar) e tablet (toque, pinça) |
| Montagem | Várias imagens, cada uma com a sua quantidade; o sistema encaixa tudo na folha A4 e diz quantas ainda cabem |
| Edição | Mover e dar zoom, cor de fundo, texto (reto ou em curva), figurinhas e molduras |
| Corte | Os três cortadores circulares do kit, com lâmina. Linha fina no corte, quatro marcas de mira por fora e 4 mm entre os círculos |
| Medidas do papel | 58 → 70 mm, 32 → 44 mm, 25 → 37 mm (estimativa). Ajustáveis em `/medidas`, depois de cortar um papel com cada cortador e medir |
| Guardar | No Raspberry Pi, em Docker, com os dados em `/opt/bottons/dados` |
| Acesso | Só rede local, sem usuário nem senha |
| Visual | Fábrica de brinquedo: a máquina rosa do kit, a esteira e a alavanca |

## Requisitos

1. Colar, arrastar ou escolher uma imagem cria um botton e abre a edição.
2. A edição mostra o que fica na frente e o que dobra para trás.
3. Trocar o tamanho mantém a arte e nunca deixa sobra de papel sem tinta onde antes não havia.
4. Imagem pequena demais para o tamanho escolhido gera aviso, sem impedir.
5. A folha nunca sobrepõe círculos nem invade a margem que a impressora não alcança.
6. O círculo impresso tem o diâmetro de corte em milímetros reais. A folha traz uma linha de 5 cm para conferir, e `/medidas` corrige impressora que encolhe ou estica.
7. Tudo é guardado sozinho; apagar tem desfazer.
8. O que é feito no tablet aparece no PC.
9. A placa pode dizer de quem é a fábrica. O nome vem da configuração do servidor (`Bottons:Nome`), nunca do código.
10. Instala como app no tablet e no computador. A versão nova entra sozinha, nunca no meio de uma edição.

## Fora desta versão

Login, uso fora de casa, vários perfis, controle de estoque dos insumos, baixar imagem a partir de um endereço, girar a imagem principal, papel que não seja A4.

## Direção visual

- **Quem e o quê:** uma criança; pôr a imagem e imprimir no tamanho certo.
- **Ideia:** a fábrica dela. A máquina do kit recebe a imagem, a esteira leva os bottons prontos e a alavanca imprime. A mesa de edição é a base de corte rosa quadriculada que veio no kit.
- **Referência:** Toca Boca (formas cheias, cor chapada, objetos que reagem ao toque).
- **Tipos:** Lilita One na placa e nos títulos, Nunito no resto.
- **Cor:** rosa da máquina como única cor de ação; amarelo do folheto e cinza-metal só nos objetos.
- **Movimento:** a prensa desce ao terminar um botton, a alavanca desce ao imprimir, botões afundam. Com movimento reduzido, nada se desloca.
