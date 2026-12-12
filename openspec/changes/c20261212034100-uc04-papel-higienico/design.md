# Design

## Context

Veja `proposal.md`. `CostRuleRegistry` já possui o slot `ComparisonType.Papel` e `RuleOptions` já aceita `PaperMode`. UC04 substitui o placeholder pela regra completa `PapelCostRule` e expõe os controles de `PaperMode` e `Layers` na aplicação e UI.

## Goals / Non-Goals

**Goals:**
- Implementar `PapelCostRule` com paridade exata de cálculo e formatação em relação a `mvp/src/app/core/rules/papel.rule.ts`.
- Integrar `PaperMode` na `ComparatorSession` e ViewModels.
- Expor `AutomationId`s para Appium (`PaperModeCamadaButton`, `PaperModeMetroButton`, `LayersSimplesButton_{Index}`, `LayersDuplaButton_{Index}`).

**Non-Goals:**
- Limpar tudo / desfazer (UC05) e SQLite / tema (UC06).

## Decisions

1. **Inversão de Primary/Secondary conforme PaperMode:**
   - `PapelCostRule.Compute(input, options)` sempre calcula `per100m` e `per100mLayer` em `decimal` e apenas troca qual linha vai em `Primary` e qual vai em `Secondary` conforme `PaperMode` (`Camada` vs `Metro`).
2. **Plano Macro E2E (UC04):**
   - Selecionar `Papel hig.` -> preencher Produto A (`2190`, `12`, `30`, `Simples`) e Produto B (`1590`, `4`, `60`, `Dupla`) -> validar vencedor B (`R$ 3,31/100 m de camada`) e A (`+83,6% que o vencedor`) -> tocar `PaperModeMetroButton` -> validar vencedor A (`R$ 6,08/100 m`), B (`+8,9% que o vencedor`) e ocultação dos botões `LayersSimplesButton_0`/`LayersDuplaButton_0`.
3. **Plano Submacro TDD (UC04):**
   - Red: testes de `PapelCostRule`, `ComparisonEngine` em `Papel` nos modos `Camada` e `Metro`, `ComparatorSession.SetPaperMode` e ViewModels.
   - Green: implementar `PapelCostRule`, atualizar `CostRuleRegistry`, `ComparatorSession`, ViewModels e XAML.

## Risks / Trade-offs

- [Arredondamento intermediário em `TotalMeters * Layers`] → Como `price`, `rolls`, `meters` e `layers` são `decimal` e ocorre apenas uma divisão por linha (`price * 100m / divisor`), a precisão de 28 dígitos preserva exatidão antes da exibição.
