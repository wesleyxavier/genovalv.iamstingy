## ADDED Requirements

### Requirement: Digitação estável nos campos numéricos
O sistema SHALL permanecer aberto durante a digitação nos campos numéricos. O campo `Preço` SHALL formar o valor em centavos, da direita para a esquerda, a cada dígito digitado.

#### Scenario: Preço digitado pelo teclado numérico
- **WHEN** o usuário digita `8`, `3` e `3` no `Preço` de `Produto A`
- **THEN** o campo exibe `0,08`, `0,83` e `8,33`, nesta ordem, e o app permanece aberto
