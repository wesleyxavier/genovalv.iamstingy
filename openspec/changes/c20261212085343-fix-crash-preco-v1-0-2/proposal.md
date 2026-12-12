# Proposal

## Why

O app `1.0.1` fecha ao digitar o segundo dígito do `Preço` pelo teclado numérico na tela. A exceção é `IllegalArgumentException: end should be < than charSequence length`. O erro impede a função principal do app.

A suíte E2E nunca tinha rodado e não detectou o erro. Com o emulador funcionando, os 13 testes falham.

## What Changes

- Corrigir o crash e a posição do cursor na digitação do `Preço`.
- Corrigir os testes E2E: busca por `resource-id`, rolagem, isolamento de estado e execução em série.
- Adicionar um teste E2E que digita por eventos de tecla.
- Publicar a versão `1.0.2` (`versionCode 3`).

## Capabilities

### New Capabilities

Nenhuma.

### Modified Capabilities

- `price-comparison-ranking`: passa a exigir que a digitação nos campos numéricos não feche o app e que o `Preço` se forme da direita para a esquerda.

## Impact

- **App:** `MaoDeVaca.App` (configuração do `Entry` no Android e `ProductCardView`).
- **Testes:** `tests/MaoDeVaca.E2ETests`.
- **Documentação:** `CHANGELOG.md`, `README.md` e `AGENTS.md`.
- **Ambiente:** os testes usam o emulador de `docker-composes/AndroidEmulator`, fora deste repositório.
- **Fora do escopo:** mudança de layout da tela e anexo do APK à release.
