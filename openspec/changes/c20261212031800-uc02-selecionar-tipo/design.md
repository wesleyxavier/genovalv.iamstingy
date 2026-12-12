# Design

## Context

Veja `proposal.md` para motivação. UC01 estabeleceu `MaoDeVaca.Domain`, `MaoDeVaca.Application`, `MaoDeVaca.Presentation` e `MaoDeVaca.App` com Clean Architecture + MVVM. UC02 estende essa base com seleção de tipo de comparação e adaptação de campos por cartão.

## Goals / Non-Goals

**Goals:**
- Centralizar a definição dos 5 tipos (`Peso`, `Líquido`, `Unidade`, `Papel`, `Comprimento`) em `ComparisonTypeCatalog` no `Domain`.
- Suportar atualização de campos do cartão em `ComparatorSession` e preservação de `PriceCents` ao trocar tipo.
- Expor `AutomationId`s previsíveis na UI MAUI para todos os botões de tipo, campos de entrada e chips de unidade.

**Non-Goals:**
- Cálculo de custo normalizado e ranking (UC03) e modo `Camada | Metro` (UC04).

## Decisions

1. **Catálogo Único de Tipos no Domínio:**
   - `ComparisonTypeCatalog` mantém a ordem fixa (`Peso`, `Liquido`, `Unidade`, `Papel`, `Comprimento`), rótulos (`Peso`, `Líquido`, `Unidade`, `Papel hig.`, `Comprimento`), lista de `UnitOption` e `DefaultUnit`.
   - *Alternativa descartada:* switch espalhado em ViewModels/XAML, o que duplicaria configuração.
2. **Plano Macro E2E (UC02):**
   - Compilar APK -> abrir app -> confirmar tipo inicial `Peso` com chips `g` e `kg` -> digitar preço e quantidade em `Produto A` -> alternar para `Líquido` -> validar preservação de preço, limpeza de quantidade e exibição de `ml`/`L` -> alternar para `Unidade` (sem chips), `Comprimento` (`cm`/`m`) e `Papel hig.` (`RolosEntry_0`, `MetersEntry_0`).
3. **Plano Submacro TDD (UC02):**
   - Red: testes de `ComparisonTypeCatalog`, `ComparatorSession.SetType` (troca e no-op), `ComparatorViewModel.SelectTypeCommand` e `ProductCardViewModel` (`IsPaper`, `ShowUnitSelector`).
   - Green: implementar catálogo, sessão, ViewModels e XAML.
   - Refactor: garantir zero duplicação e 100% de testes verdes.

## Risks / Trade-offs

- [Binding de chips dinâmicos em MAUI com Native AOT] → Usar `BindableLayout.ItemsSource` com `x:DataType="vm:UnitOptionViewModel"` e `x:DataType="vm:ComparisonTypeOptionViewModel"` compilados.
