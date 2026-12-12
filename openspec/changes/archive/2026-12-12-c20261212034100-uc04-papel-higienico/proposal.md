# Proposal

## Why

O cálculo de papel higiênico exige considerar rolos, metragem por rolo e tipo de folha (`Simples` = 1 camada, `Dupla` = 2 camadas — RN10), além da alternância entre ranquear por camada (`R$/100 m de camada`) ou por metro linear (`R$/100 m`), para evitar que embalagens de folha simples pareçam falsamente mais baratas que pacotes de folha dupla.

## What Changes

- Implementar `PapelCostRule` em `MaoDeVaca.Domain` substituindo o placeholder em `CostRuleRegistry`:
  - Rolos vazio equivale a `1`; `totalMeters = rolos * metros`.
  - Cálculo exato de `R$/100 m` e `R$/100 m de camada`, alternando `Primary`/`Secondary` conforme `RuleOptions.PaperMode`.
- Estender `IComparatorSession`/`ComparatorSession` em `MaoDeVaca.Application` com `PaperMode` (padrão `Camada`) e `SetPaperMode(PaperMode mode)`.
- Estender `ComparatorViewModel` e `ProductCardViewModel` em `MaoDeVaca.Presentation` e atualizar `MainPage.xaml` e `ProductCardView.xaml` com:
  - Chave `Comparar por: Camada | Metro` visível apenas quando o tipo ativo for `Papel`.
  - Seletor `Folha: Simples | Dupla` no cartão visível apenas quando `IsPaper && PaperMode == Camada`.
  - `AutomationId`s para Appium E2E.
- Cobrir 100% via TDD em `MaoDeVaca.UnitTests` e adicionar `ToiletPaperE2ETests.cs` em `MaoDeVaca.E2ETests`.

## Capabilities

### New Capabilities
- `toilet-paper-comparison`: Regra de papel higiênico por camada e por metro linear (RN10), rolos padrão 1, folha simples/dupla e alternância de modo de ranking.

### Modified Capabilities
<!-- Nenhuma capability existente modificada. -->

## Impact

- `src/MaoDeVaca.Domain`, `src/MaoDeVaca.Application`, `src/MaoDeVaca.Presentation`, `src/MaoDeVaca.App`.
- `tests/MaoDeVaca.UnitTests` e `tests/MaoDeVaca.E2ETests`.
