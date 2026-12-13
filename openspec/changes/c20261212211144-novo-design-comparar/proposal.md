# Proposal — Novo Design da Tela Comparar

## Why

A tela `Comparar` atual usa layout padrão do `.NET MAUI` sem a identidade visual, o carrossel circular, o teclado numérico integrado, o cupom resumo e os fluxos visuais de roleta e comemoração definidos no novo protótipo `Mão de Vaca — mercado + duelo`. Esta mudança reconstrói a tela do zero para entregar exatamente a experiência visual e interativa do protótipo aprovado.

## What Changes

- Reconstruir `MainPage.xaml` e `ProductCardView.xaml` do zero em `.NET MAUI`, seguindo fielmente o layout, espaçamentos, bordas, sombras e animações do protótipo HTML `Mão de Vaca — mercado + duelo`.
- Embutir as fontes `Baloo 2` (700, 800) e `Nunito` (600, 700, 800) como `MauiFont` em `MaoDeVaca.App`.
- Substituir o tema claro/escuro por 4 temas completos selecionáveis em modal e persistidos localmente: `Lavanda` (padrão), `Lavanda + laranja`, `Vivo` e `Terracota`.
- Adicionar fundo com blobs circulares e padrão SVG de marca d'água de alimentos.
- Adicionar cabeçalho compacto (`Mão de Vaca` + botão de tema) e seção de avatar do usuário com 3 expressões (`mIdle`, `mThink`, `mWin`) e balão de fala dinâmico.
- Implementar carrossel circular de produtos (2 a 20 cartões, `A` até `T`) com botões anterior/próximo, `+` para adicionar e `×` para remover a partir do 3º cartão, além de coroa e barra de eficiência após a roleta.
- Substituir inputs nativos por visor escuro (`PREÇO`, `QUANT.`/`M/ROLO`/`COMPR.`, `ROLOS` no modo papel), chips de unidade/folha e teclado numérico próprio de 4 colunas (`0-9`, `,`, `⌫`, `C`, `OK`).
- Adicionar cupom resumo monoespaçado (`** CUPOM MÃO DE VACA **`) com selo `★ MELHOR` e diferença percentual.
- Reestruturar o menu inferior para 5 abas com ícones SVG (`Peso`, `Líquido`, `Unidade`, `Papel`, `Compr.`).
- Implementar fluxo de cálculo com modal de aviso para produtos incompletos (`Calcular sem`), roleta `Calculando...` de `1,5 s`, modal de comemoração com confetes e avatar comemorando, modal de confirmação de limpeza e toast superior com `Desfazer` por `5 s`.
- Manter esta entrega sem câmera/OCR.

## Capabilities

### New Capabilities
- `novo-design-comparar`: layout completo da tela `Comparar` fiel ao protótipo `Mão de Vaca — mercado + duelo` (carrossel circular, avatar, visor escuro, teclado próprio, cupom, roleta, comemoração e animações).

### Modified Capabilities
- `comparison-type-selection`: inclui a 5ª aba `Compr.` (`cm`, `m`, critério `R$/m`) na barra inferior de tipos.
- `offline-persistence-and-theme`: substitui a alternância simples claro/escuro pelos 4 temas completos (`Lavanda`, `Lavanda + laranja`, `Vivo`, `Terracota`) selecionáveis por modal e persistidos localmente.
- `price-comparison-ranking`: os resultados só são revelados após o `OK` e a roleta de `1,5 s` (neutro durante digitação), exibindo coroa, barra proporcional, badge (`VENCEU`/`EMPATADO`/`+X%`) e cupom resumo.
- `clear-and-undo`: move o botão `Limpar tudo` para a faixa de unidades, exibe modal de confirmação e substitui o snackbar por toast superior com `Desfazer` por `5 s`.

## Impact

- **App (`MaoDeVaca.App`):** `MainPage.xaml`, `MainPage.xaml.cs`, `Views/ProductCardView.xaml`, `App.xaml`, `Resources/Styles/`, `Resources/Fonts/`, `MaoDeVaca.App.csproj`.
- **Presentation (`MaoDeVaca.Presentation`):** `ComparatorViewModel.cs`, `ProductCardViewModel.cs`, `ComparisonTypeOptionViewModel.cs`.
- **Domain / Application:** inclusão de `ComparisonType.Length` (`cm`, `m`) mantendo aritmética decimal exata (RN09).
- **Testes:** `MaoDeVaca.UnitTests` (novas regras de `Comprimento`, teclado próprio e estados de roleta/tema) e `MaoDeVaca.E2ETests` (adaptação dos `AutomationId` e fluxo com teclado próprio).
