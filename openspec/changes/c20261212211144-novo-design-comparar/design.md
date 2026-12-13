# Technical Design — Novo Design da Tela Comparar

## Context

O aplicativo `Mão de Vaca` roda em `.NET 11` + `.NET MAUI` com `Native AOT` no Android (`net11.0-android37`, `minSdk 24`). Atualmente `MainPage.xaml` e `ProductCardView.xaml` usam controles padrão MAUI (`Entry`, `CollectionView`, `AppThemeBinding` claro/escuro) e não refletem o protótipo `Mão de Vaca — mercado + duelo`.

## Goals / Non-Goals

**Goals:**
- Reconstruir `MainPage.xaml` e `ProductCardView.xaml` do zero com fidelidade visual e interativa ao protótipo HTML enviado.
- Implementar os 4 temas (`Lavanda`, `Lavanda + laranja`, `Vivo`, `Terracota`) via `DynamicResource` AOT-safe.
- Renderizar marca d'água SVG, avatar (4 poses/estados), coroa, ícones de navegação e roleta usando `Shapes` / `GraphicsView` nativos do MAUI.
- Centralizar a digitação no teclado próprio + visor escuro (`price`, `qty`, `rolls`), mantendo aritmética decimal exata (RN09) e persistência offline em SQLite.

**Non-Goals:**
- Câmera / OCR local (explicitamente fora desta entrega).
- Criação de servidor ou qualquer chamada de rede (100% offline).

## Decisions

### 1. Temas dinâmicos via `ResourceDictionary` + `DynamicResource` (AOT-safe)
- **Escolha:** Criar `ThemePalette` com os 4 temas (`lav`, `lar`, `viv`, `ter`) e aplicar as cores e brushes (incluindo `LinearGradientBrush` para o fundo do tema `Vivo`) diretamente no `Application.Current.Resources` usando chaves fixas (`ThemeBgBrush`, `ThemeInk`, `ThemeAcc`, etc.) referenciadas via `{DynamicResource}`.
- **Alternativa descartada:** `VisualStateManager` por tema ou `AppThemeBinding` (só suporta 2 temas: Light/Dark).
- **Motivo:** Suporta 4 temas completos sem reflection e atualiza toda a árvore visual instantaneamente.

### 2. Avatar, Marca d'Água e Ícones via `Microsoft.Maui.Controls.Shapes` e `GraphicsView`
- **Escolha:** Converter os paths SVG do protótipo diretamente para `Path` / `Ellipse` / `RoundRectangle` nativos do MAUI (e `IDrawable` em `GraphicsView` para o padrão repetido rotacionado `-14°` da marca d'água).
- **Alternativa descartada:** `WebView` ou biblioteca SVG pesada de terceiros.
- **Motivo:** Zero overhead de `WebView`, 100% compatível com `Native AOT`, suporta `{DynamicResource}` e animações nativas (`ScaleTo`, `RotateTo`, `TranslateTo`).

### 3. Carrossel Circular em `AbsoluteLayout` com matemática do protótipo
- **Escolha:** Renderizar os cartões em um container `AbsoluteLayout` de `116px` de altura e calcular `TranslationX = sin(ang) * 100`, `TranslationY = (1 - depth) * -12`, `Scale = 0.6 + 0.4 * depth`, `Opacity = 0.4 + 0.6 * depth` e `ZIndex = round(depth * 10)` para cada item relativo ao índice ativo, animando em `400ms` (ou imediato se animações reduzidas estiverem ativas).
- **Alternativa descartada:** `CarouselView` padrão do MAUI (não reproduz o arco circular com sobreposição por `ZIndex`).

### 4. Entrada via Teclado Próprio + Visor Escuro
- **Escolha:** Substituir `Entry` por botões de visor (`PREÇO`, `QUANT.`/`M/ROLO`/`COMPR.`, `ROLOS`) e grid `4x4` de botões (`7 8 9 ⌫`, `4 5 6 C`, `1 2 3 ,`, `0` span 2, `OK` span 2) ligados ao comando `PressKeyCommand` no `ComparatorViewModel`.
- **Motivo:** Elimina o teclado virtual do sistema, mantém foco automático entre campos e reproduz fielmente a ergonomia do protótipo.

### 5. Unidade `dúzia` e Fluxo de Roleta / Revelação Tardia
- **Escolha:** Adicionar `dúzia` (fator `12`) nas unidades de `Unidade` e separar o cálculo interno (`HasCalculatedPairs`) da exibição do ranking (`IsResultRevealed`), que só passa a `true` após o acionamento de `OK` final e o timer de `1,5 s` da roleta (exibindo `CelebrationModal` em seguida).
- **Motivo:** No protótipo, os cartões permanecem neutros enquanto o usuário digita e o vencedor só é revelado após a roleta.

## Risks / Trade-offs

- **Desalinhamento de testes E2E existentes** → Atualizar `AutomationId` e fluxos em `MaoDeVaca.E2ETests` para o teclado próprio, visor e modais.
- **Performance de animação de confete no Android** → Limitar a 14 partículas em `AbsoluteLayout` com `TranslateTo` + `RotateTo` nativos e respeitar configuração de redução de movimento.
- **Persistência de tema legado** → Mapear valores antigos (`Light`/`Dark`) para `lav` (`Lavanda`) na leitura do SQLite para evitar quebra de estado salvo.
