# Proposal

## Why

O usuário precisa escolher o tipo de produto que está comparando no corredor do supermercado (`Peso`, `Líquido`, `Unidade`, `Papel hig.`, `Comprimento`) para que cada cartão exiba as unidades e os campos adequados antes de informar quantidades e calcular o custo.

## What Changes

- Adicionar catálogo de metadados de tipos de comparação no `Domain` (`Peso`, `Líquido`, `Unidade`, `Papel hig.`, `Comprimento`), com suas unidades e unidade padrão (`g`, `ml`, `un`, `m`).
- Adicionar seleção de tipo em `IComparatorSession`/`ComparatorSession` e atualização de campos de entrada do cartão (`PriceCents`, `Qty`, `Unit`, `Rolls`, `Meters`, `Layers`), preservando o preço ao trocar de tipo e zerando quantidades/rolos/metros/folhas.
- Atualizar `ComparatorViewModel` e `ProductCardViewModel` com seletor de tipos, chips de unidade condicionais e campos de entrada com `AutomationId`s para Appium.
- Atualizar `MainPage.xaml` e `ProductCardView.xaml` com a barra de tipos e os campos de preço, quantidade/unidade e papel higiênico.
- Adicionar testes unitários TDD em `MaoDeVaca.UnitTests` e cenário E2E Appium em `MaoDeVaca.E2ETests`.

## Capabilities

### New Capabilities
- `comparison-type-selection`: Seleção do tipo de comparação (`Peso`, `Líquido`, `Unidade`, `Papel hig.`, `Comprimento`), adaptação de unidades/campos por cartão e preservação de preço ao alternar tipo.

### Modified Capabilities
<!-- Nenhuma capability existente modificada. -->

## Impact

- `src/MaoDeVaca.Domain`, `src/MaoDeVaca.Application`, `src/MaoDeVaca.Presentation`, `src/MaoDeVaca.App`.
- `tests/MaoDeVaca.UnitTests` e `tests/MaoDeVaca.E2ETests`.
