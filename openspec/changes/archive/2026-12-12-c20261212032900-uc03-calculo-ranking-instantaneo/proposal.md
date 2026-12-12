# Proposal

## Why

Após gerenciar cartões (UC01) e selecionar o tipo de comparação (UC02), o aplicativo precisa calcular instantaneamente o custo normalizado e ranquear os produtos com aritmética decimal exata (RN01, RN02, RN04–RN09) para indicar qual embalagem compensa mais no corredor do supermercado.

## What Changes

- Implementar no `Domain` o motor de cálculo decimal exato e formatação pt-BR:
  - `DecimalInputHelper` (parser e sanitizador decimal com vírgula/ponto).
  - `CostLine`, `Cost`, `CardResult`, `ComparisonResult` e `CostFormatter` (`R$ 11,90/kg`, `+5,9%` com arredondamento half-up somente na exibição — RN09).
  - Regras de custo (`ICostRule`, `MeasureCostRule` para `Peso`, `Liquido`, `Unidade`, `Comprimento`) cobrindo normalização (RN01) e sub-unidade `/100g` e `/100ml` abaixo de 1 unidade-base (RN02), além de `/100 m` sempre em `Comprimento`.
  - `ComparisonEngine` com ranking sem reordenar cartões (RN04), diferença percentual (RN05), empate `< 1%` (RN06), tratamento de incompletos `>= 2` (RN07) e verificação de compatibilidade de tipos (RN08).
- Integrar `ComparisonResult` reativo na `ComparatorSession` (`Application`) e nos ViewModels (`ComparatorViewModel`, `ProductCardViewModel` em `Presentation`).
- Exibir posição (`1º`, `2º`), custo primário/secundário e veredito (`COMPENSA MAIS!`, `EMPATADO`, `+X,X% que o vencedor`, `Preencha os campos`) em `ProductCardView.xaml` com `AutomationId`s para Appium.
- Cobrir 100% via TDD em `MaoDeVaca.UnitTests` e adicionar cenários E2E em `MaoDeVaca.E2ETests`.

## Capabilities

### New Capabilities
- `price-comparison-ranking`: Normalização decimal exata, cálculo de custo por unidade-base/sub-unidade, ranking estável sem reordenar cartões, empate < 1% e exibição instantânea do veredito.

### Modified Capabilities
<!-- Nenhuma capability existente modificada. -->

## Impact

- `src/MaoDeVaca.Domain`, `src/MaoDeVaca.Application`, `src/MaoDeVaca.Presentation`, `src/MaoDeVaca.App`.
- `tests/MaoDeVaca.UnitTests` e `tests/MaoDeVaca.E2ETests`.
