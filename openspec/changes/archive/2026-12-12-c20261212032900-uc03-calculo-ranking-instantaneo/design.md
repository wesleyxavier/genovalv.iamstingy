# Design

## Context

Veja `proposal.md`. UC01 e UC02 entregaram cartões (`2..20`), seleção de tipos e entrada de preço/quantidade. UC03 adiciona o motor puro de cálculo e ranking em `MaoDeVaca.Domain` e a exibição reativa em `ProductCardView`.

## Goals / Non-Goals

**Goals:**
- Portar fielmente todas as regras RN01, RN02, RN04, RN05, RN06, RN07, RN08 e RN09 de `mvp/src/app/core/` para `MaoDeVaca.Domain` usando `System.Decimal` (128 bits, sem ponto flutuante).
- Garantir formatação pt-BR consistente (`R$ 11,90/kg`, `+5,9%`) com `MidpointRounding.AwayFromZero` apenas na exibição.
- Expor `AutomationId`s no rodapé do cartão (`CardPosition_{Index}`, `CardPrimaryCost_{Index}`, `CardSecondaryCost_{Index}`, `CardVerdict_{Index}`, `CardHint_{Index}`) para Appium E2E.

**Non-Goals:**
- Cálculo específico de papel higiênico (`Camada | Metro` — RN10), que será implementado na change UC04.

## Decisions

1. **Aritmética Decimal Exata (`decimal`):**
   - `decimal` no .NET garante representação exata em base 10 para preços em centavos e quantidades comerciais, atendendo RN09 (`0.03m / 0.3m == 0.1m`, `0.30m / 3m == 0.1m`).
   - Fórmula única de normalização (`MeasureCostRule`): `cost = (priceCents / 100m) * perBase / qty` (uma só divisão para minimizar truncamento de casas além da 28ª).
2. **Plano Macro E2E (UC03):**
   - Compilar APK -> abrir app -> preencher `Produto A` (`833` -> `8,33` e `700` g) e `Produto B` (`1200` -> `12,00` e `1` `kg`) -> validar `R$ 11,90/kg`, `R$ 1,19/100g`, `COMPENSA MAIS!` em A e `EMPATADO` em B; alterar B para `1500` (`15,00`) -> validar `2º` e `+26,1%` sem reordenar cartões.
3. **Plano Submacro TDD (UC03):**
   - Red: portar todos os testes de `rules.spec.ts`, `compare.spec.ts` e `money.spec.ts` (exceto papel higiênico, reservado ao UC04) para `MaoDeVaca.UnitTests`.
   - Green: implementar `DecimalInputHelper`, `CostFormatter`, `MeasureCostRule`, `CostRuleRegistry` e `ComparisonEngine`, depois integrar em `ComparatorSession` e ViewModels.
   - Refactor: garantir zero duplicação entre regras de medida e 100% de testes aprovados.

## Risks / Trade-offs

- [CultureInfo do sistema operacional/emulador pode variar entre `pt-BR` e `en-US`] → Usar `CultureInfo.GetCultureInfo("pt-BR")` explícito ou formatação determinística independente de locale do SO.
