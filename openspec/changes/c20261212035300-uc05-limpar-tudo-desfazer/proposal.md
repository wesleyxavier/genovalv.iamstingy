# Proposal

## Why

No corredor do supermercado, o usuário frequentemente precisa começar uma nova comparação rapidamente tocando em `Limpar Tudo`, com segurança para desfazer um toque acidental durante 5 segundos sem perder os preços e produtos já digitados.

## What Changes

- Adicionar suporte a `ClearAll()`, `UndoClear()`, `DismissUndo()` e `UndoVisible` (janela de 5 segundos via abstração `IUndoScheduler` / `TimeProvider` testável) em `IComparatorSession`/`ComparatorSession`.
- Preservar snapshot imutável de `CurrentType`, `PaperMode` e `Cards` ao acionar `ClearAll()`, restaurando 2 cartões vazios no tipo atual e ocultando o snackbar após 5 s ou ao acionar `Desfazer`.
- Expor `ClearAllCommand`, `UndoClearCommand` e `UndoVisible` em `ComparatorViewModel`.
- Atualizar `MainPage.xaml` com botão `Limpar Tudo` (`AutomationId="ClearAllButton"`) no cabeçalho e snackbar `Cartões limpos` + botão `Desfazer` (`AutomationId="UndoSnackbar"`, `AutomationId="UndoClearButton"`).
- Cobrir 100% via TDD em `MaoDeVaca.UnitTests` e adicionar `ClearAndUndoE2ETests.cs` em `MaoDeVaca.E2ETests`.

## Capabilities

### New Capabilities
- `clear-and-undo`: Limpeza rápida da comparação para 2 cartões vazios com barra `Desfazer` temporária de 5 segundos.

### Modified Capabilities
<!-- Nenhuma capability existente modificada. -->

## Impact

- `src/MaoDeVaca.Application`, `src/MaoDeVaca.Infrastructure`, `src/MaoDeVaca.Presentation`, `src/MaoDeVaca.App`.
- `tests/MaoDeVaca.UnitTests` e `tests/MaoDeVaca.E2ETests`.
