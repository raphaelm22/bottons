# Ícones

Os 23 ícones da interface, desenhados para este app. A fonte é `icons.json` (formas) com `icon-style.json` (grade, cantos e cores).

Para mudar ou acrescentar um, edite `icons.json` e rode, com a pasta da skill `generate-icons` no lugar de `<skill>`:

```sh
python <skill>/scripts/validate.py arte/icones/icons.json
python <skill>/scripts/build.py arte/icones/icons.json --out .icon-work/pacote --framework svg
cp .icon-work/pacote/sprite.svg src/Bottons.Client/wwwroot/icones.svg
```

O `.icon-work/` é descartável e fica fora do git.
