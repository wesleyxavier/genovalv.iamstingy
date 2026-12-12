# Design

## Context

Veja `proposal.md`. `ComparatorSession` precisa suportar limpeza com rollback temporário de 5 segundos sem acoplar testes unitários a atrasos reais de relógio.

## Goals / Non-Goals

**Goals:**
- Garantir reversão exata do snapshot (`Type`, `PaperMode`, `Cards`) via `ClearAll()` / `UndoClear()`.
- Tornar o temporizador de 5 segundos determinístico nos testes unitários usando `IUndoTimer` injetado via DI (`SystemUndoTimer` em `Infrastructure`, fake nos testes).
- Expor `AutomationId`s (`ClearAllButton`, `UndoSnackbar`, `UndoClearButton`) na `MainPage.xaml`.

**Non-Goals:**
- Persistência durável em SQLite e alternância de tema claro/escuro (UC06).

## Decisions

1. **Abstração `IUndoTimer`:**
   - `IUndoTimer` em `MaoDeVaca.Application` (`Schedule(TimeSpan delay, Action onTimeout)`, `Cancel()`), implementado em `MaoDeVaca.Infrastructure` usando `CancellationTokenSource` + `Task.Delay` (sem bloquear threads ou depender de `Dispatcher` em camadas puras).
   - No ViewModel/MAUI, alterações de propriedades disparam `PropertyChanged` com segurança ou na thread UI.
2. **Plano Macro E2E (UC05):**
   - Adicionar 3º cartão e preencher valores -> tocar `ClearAllButton` -> validar retorno para 2 cartões vazios (`Produto A`, `Produto B`) e exibição de `UndoSnackbar` + `UndoClearButton` -> tocar `UndoClearButton` -> validar restauração de 3 cartões e preço preenchido + ocultação do snackbar.
3. **Plano Submacro TDD (UC05):**
   - Red: testes com fake `IUndoTimer` cobrindo snapshot de 3 cartões, `UndoClear`, expiração em 4,9s (ainda visível) vs 5,0s (ocultado) e múltiplos `ClearAll` consecutivos.
   - Green: implementar `IUndoTimer`, `ComparatorSession.ClearAll`/`UndoClear`/`DismissUndo`, `ComparatorViewModel` e `MainPage.xaml`.

## Risks / Trade-offs

- [Callback assíncrono de `Task.Delay` em thread de pool na UI MAUI] → No `ComparatorViewModel`, despachar atualização ou usar `MainThread` apenas se necessário; propriedades observáveis e `CancellationTokenSource` evitam condições de corrida ao cancelar no `UndoClear`.
