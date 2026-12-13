# Proposal

## Why

A tela `Comparar` atual usa um layout genérico com botões padrão do MAUI, cores neutras e sem identidade visual. O design aprovado (exportado do Figma/Hydrator) traz:

- Mascote porco SVG com estados animados (pensando, ocioso, vencedor).
- 4 temas de cores (Lavanda, Lavanda+Laranja, Vivo, Terracota) com variáveis CSS mapeadas para `ResourceDictionary`.
- Teclado numérico grande estilo calculadora com `Baloo 2`.
- Visor escuro para preço/quantidade.
- Cupom estilo recibo com fonte monoespaçada.
- Navegação inferior com ícones SVG por tipo de comparação.
- Modais de celebração com confetti e animações.
- Tipografia com `Baloo 2` (títulos) e `Nunito` (corpo).

O redesign transforma a experiência visual sem alterar a lógica de negócio (que já está no Sidecar/ViewModel).

## What Changes

- Substituir o layout XAML da `MainPage` pelo novo design fiel ao HTML de referência.
- Reestruturar `ProductCardView` com barra de progresso, coroa do vencedor e badge de status.
- Adicionar mascote SVG com estados (idle/think/win) na seção superior.
- Implementar visor escuro para preço e quantidade.
- Implementar teclado numérico grande (4 colunas) com `Baloo 2`.
- Implementar seção de cupom/recibo com fonte monoespaçada.
- Implementar navegação inferior com 5 abas e ícones SVG.
- Mapear os 4 temas para `ResourceDictionary` dinâmico.
- Adicionar fontes `Baloo 2` e `Nunito` como recursos embutidos.
- Adicionar modais: celebração (confetti), seletor de tema, spinner de cálculo.
- Adicionar toast com desfazer.

## Capabilities

### New Capabilities

- `redesign-comparar`: a tela `Comparar` passa a exibir o novo design fiel ao protótipo Figma, com mascote, temas, teclado numérico, visor, cupom e navegação inferior.

### Modified Capabilities

- `card-management`: os cartões de produto agora incluem barra de progresso horizontal, coroa SVG do vencedor e badge de texto (COMPENSA MAIS / EMPATADO).
- `price-comparison-ranking`: o ranking visual passa a usar barra de progresso proporcional e cores temáticas.
- `clear-and-undo`: o snackbar é substituído por toast animado com botão "Desfazer".

## Impact

- **App:** `MaoDeVaca.App` (`MainPage.xaml`, `ProductCardView.xaml`, `App.xaml`, `Resources/Styles/`).
- **Presentation:** `MaoDeVaca.Presentation` (`ComparatorViewModel.cs` — propriedades de estilo e tema).
- **Fonts:** adicionar `Baloo 2` e `Nunito` como `MauiFont` no `.csproj`.
- **Testes:** E2E precisa adaptar seletores de `AutomationId` para os novos elementos.
- **Fora do escopo:** alteração de lógica de cálculo, OCR, ou comportamento do ViewModel além de propriedades de UI.
