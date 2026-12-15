## Context

A tela `Comparar` atual em `develop` implementa a versão anterior do protótipo (`AvatarView` humano, cards de `116px` sem trilha elíptica, botões de unidade com borda, remoção bloqueada para índices `0` e `1`, e textos `"VENCEU"` / `"EMPATADO"`). O protótipo atualizado em `Mão de Vaca — tela Comparar (1).html` introduz o mascote oficial da Vaca, carrossel com elipse pontilhada e cards `124px`, segmented control de unidades/folha, remoção individual com `Desfazer` (`3 s`) para qualquer item quando `rows.length > 2`, modal `skipAsk` e textos revisados.

## Goals / Non-Goals

**Goals:**
- Desenhar o mascote Vaca nos 4 estados (`mIdle`, `mThink`, `mWin`, `celebrate`) usando `Microsoft.Maui.Graphics` (`ICanvas`) sem assets externos ou SVG webview.
- Atualizar o carrossel em `MainPage` / `ProductCardView` para `124px`, posicionamento na elipse (`yy`, `translateX`, `scale 0.8..1.0`, `opacity 0.6..1.0`) e trilha pontilhada (`Ellipse` ou `IDrawable` com `StrokeDashArray`).
- Converter o seletor de unidade/folha em segmented control (`var(--track)` / `var(--acc)`).
- Permitir remoção individual no cupom para qualquer item quando `Cards.Count > 2`, salvando backup e exibindo toast `Desfazer` por `3 s`.
- Garantir o fluxo `skipAsk` (`Calcular sem {skipNames}?`) e atualizar textos/selos (`compensa mais!`, `Melhor economia`, `Melhor`, `Empate`, `★ MELHOR PREÇO`).

**Non-Goals:**
- Alterar paletas dos 4 temas existentes (`Lavanda`, `Lavanda + laranja`, `Vivo`, `Terracota`).
- Alterar regras de cálculo decimal do domínio (`MaoDeVaca.Domain`).
- Habilitar Native AOT (escopo exclusivo de `c20261213020304-habilitar-native-aot`).

## Decisions

1. **Vaca via `ICanvas` em `AvatarView.xaml.cs`:**
   - *Por quê:* Mantém renderização vetorial nítida, zero dependências externas, compatível com Native AOT e consistente com `WatermarkDrawable` já existente.
   - *Alternativa descartada:* Imagens PNG por densidade (aumenta APK e exige múltiplos recortes por estado).
2. **Elipse pontilhada via `Ellipse` nativa MAUI com `StrokeDashArray="3,7"`:**
   - *Por quê:* Simples, reage dinamicamente ao `Line2` do tema ativo e não exige `GraphicsView` adicional no carrossel.
3. **Timer do toast `Desfazer` de `3 s` em `ComparatorViewModel`:**
   - *Por quê:* Definido explicitamente pelo usuário na revisão de `UC-02` (`3 s` em vez de `5 s`), usando `CancellationTokenSource` para cancelar o timer anterior quando um novo toast ou `Undo` ocorre.
4. **Segmented control com `Border` (`Track`) + `Grid` de colunas iguais:**
   - *Por quê:* Em MAUI Android, `BindableLayout` dentro de `Grid` empilha itens na coluna 0; usar `HorizontalStackLayout` ou `FlexLayout` (`Basis="50%"`) garante distribuição uniforme sem bug de layout.

## Risks / Trade-offs

- **Asserções em testes unitários e E2E antigos** → Atualizar testes em `MaoDeVaca.UnitTests` e `MaoDeVaca.E2ETests` que ainda buscam `"VENCEU"`, `"EMPATADO"` ou bloqueio de remoção dos itens A/B.
- **Animação `bounce` no modal `celebrate`** → Usar animação finita/cancelável ao fechar o modal para não travar `waitForIdle` do `UiAutomator2` nos testes E2E.
