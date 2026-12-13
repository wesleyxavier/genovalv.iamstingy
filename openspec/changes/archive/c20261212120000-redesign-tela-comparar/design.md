# Design — Redesign Tela Comparar

## Referência

Arquivo de origem: `C:\Users\User\Downloads\Mão de Vaca — tela Comparar.html`
Exportado do Figma/Hydrator. Canvas: 390×844 px.

## Estrutura do Layout

```
┌─────────────────────────────────────┐
│  Header: "Mão de Vaca" + botão 🎨  │  ← Grid.Row 0
├─────────────────────────────────────┤
│  Mascote SVG + speech bubble        │  ← Grid.Row 1 (104px)
│  [←] Produto cards [→] [+] [×]     │
├─────────────────────────────────────┤
│  Visor escuro (Preço | Quant.)      │  ← Grid.Row 2
│  [Unidade: g | un] [🗑 Limpar tudo] │
│  Teclado numérico (4 colunas)       │
├─────────────────────────────────────┤
│  Cupom/recibo (scroll)              │  ← Grid.Row 3 (flex:1)
├─────────────────────────────────────┤
│  Nav inferior: Peso|Liq|Unid|Papel  │  ← Grid.Row 4
│           Compr.                      │
└─────────────────────────────────────┘
```

## Temas (4)

Cada tema define ~50 variáveis de cor mapeadas para `StaticResource`:

| Tema     | Swatch                          | Background       | Accent        |
|----------|---------------------------------|-------------------|---------------|
| Lavanda  | `#E6DFF5 #C4B5E8 #6D58B5`      | `#F7F3EE`         | `#C4B5E8`     |
| Lav+Lar  | `#E6DFF5 #C4B5E8 #F5821F`      | `#F7F3EE`         | `#C4B5E8`     |
| Vivo     | `#FFD23F #F5821F #E53935`      | gradiente 160°    | `#FFD23F`     |
| Terracota| `#F1EBDD #E3B04F #B83A22`      | `#F1EBDD`         | `#E3B04F`     |

Mapeamento de variáveis → `StaticResource`:

```
var.bg          → BackgroundLight / BackgroundDark
var.card        → CardLight / CardDark
var.ink         → PrimaryLight / PrimaryDark
var.muted       → Gray500 / Gray300
var.line        → CardBorderLight / CardBorderDark
var.line2       → SecondaryLight / SecondaryDark
var.line3       → CardBorderLight (leve)
var.track       → TrackLight / TrackDark
var.acc         → AccentLight / AccentDark
var.win         → WinLight / WinDark
var.winInk      → WinTextLight / WinTextDark
var.winBg       → WinBgLight / WinBgDark
var.winSh       → WinShadowLight / WinShadowDark
var.btn         → DangerLight / DangerDark
var.btnInk      → White / PrimaryDarkText
var.btnSh       → DangerShadowLight / DangerShadowDark
var.cta         → CtaLight / CtaDark
var.ctaInk      → White / PrimaryDarkText
var.ctaSh       → CtaShadowLight / CtaShadowDark
var.save        → SaveLight / SaveDark
var.saveInk     → SaveTextLight / SaveTextDark
var.saveSh      → SaveShadowLight / SaveShadowDark
var.bad         → DangerLight / DangerDark
var.badTxt      → BadTextLight / BadTextDark
var.badSh       → DangerShadowLight / DangerShadowDark
var.nav         → NavBgLight / NavBgDark
var.navBd       → NavBorderLight / NavBorderDark
var.navInk      → NavTextLight / NavTextDark
var.navOn       → NavOnBgLight / NavOnBgDark
var.navOnInk    → NavOnTextLight / NavOnTextDark
var.visorLabel  → VisorLabelLight / VisorLabelDark
var.visorTxt    → VisorTextLight / VisorTextDark
var.keyAlt      → KeyAltLight / KeyAltDark
var.keySh       → KeyShadowLight / KeyShadowDark
var.ov          → OverlayLight / OverlayDark
var.ov2         → Overlay2Light / Overlay2Dark
var.wheel       → WheelLight / WheelDark
var.cel         → CelLight / CelDark
var.celBg       → CelBgLight / CelBgDark
var.save        → SaveLight / SaveDark
var.saveInk     → SaveTextLight / SaveTextDark
var.saveSh      → SaveShadowLight / SaveShadowDark
```

## Tipografia

| Uso              | Fonte      | Peso  | Tamanho (MAUI) |
|------------------|------------|-------|----------------|
| Brand/H1         | Baloo 2    | 800   | 24             |
| Bubble title     | Baloo 2    | 800   | 16             |
| Product name     | Baloo 2    | 800   | 15             |
| Badge/visor      | Baloo 2    | 800   | 24             |
| Winner name      | Baloo 2    | 800   | 26             |
| Save amount      | Baloo 2    | 800   | 26             |
| Continue button  | Baloo 2    | 800   | 20             |
| Key buttons      | Baloo 2    | 800   | 20             |
| Body/labels      | Nunito     | 700   | 12-14          |
| Tab labels       | Nunito     | 800   | 13             |
| Coupon           | Monospace  | 700   | 14             |

## Componentes

### Mascote SVG
- Porco desenhado à mão com 3 estados: `mThink`, `mIdle`, `mWin`.
- Posicionado à esquerda do speech bubble.
- Speech bubble com título e texto, borda inferior esquerda pontiaguda.
- Animação `bounce` no estado vencedor.

### Product Cards
- Dois cards lado a lado (116px cada, gap 6px).
- Botões prev/next na lateral.
- Botão "+" para adicionar (direita superior).
- Botão "×" para remover (esquerda superior, apenas produto 2+).
- Conteúdo: nome, coroa SVG (se vencedor), texto por-unidade, barra de progresso, badge de texto.
- Barra de progresso: track cinza, fill verde (vencedor) ou vermelho (perdedor).
- Card vencedor: borda roxa/laranja (depende do tema), background claro.

### Visor
- Dois botões grandes (Preço e Quantidade) com fundo escuro.
- Borda colorida no ativo.
- Label superior com letra do produto e tipo.
- Valor grande em Baloo 2.
- Terceiro botão para papel higiênico (Rolos).

### Unidade
- Label "g" ou "kg" à esquerda.
- Botões de unidade (chip style).
- Botão "Limpar tudo" com ícone de lixeira à direita.

### Teclado Numérico
- Grid 4 colunas × 4 linhas.
- Teclas: 7 8 9 / 4 5 6 / 1 2 3 / 0 C < OK
- OK ocupa 2 colunas.
- C e < ocupam background diferente.
- Sombra inferior em cada tecla.

### Cupom
- Fundo amarelado (`#FFFEF8`).
- Sombra superior.
- Cabeçalho: "** CUPOM MÃO DE VACA **" com tracejado.
- Linha por produto: letra, texto por-unidade, badge "★ MELHOR" ou diff %.
- Scroll vertical.

### Navegação Inferior
- 5 abas: Peso, Líquido, Unidade, Papel, Compr.
- Cada aba com ícone SVG e label.
- Fundo verde-escuro (Terracota) ou branco (Lavanda).
- Tab ativa: background claro, texto escuro.

### Modais

#### Celebração
- Overlay escuro com confetti caindo (13 retângulos coloridos).
- Card central com porco animado (bounce).
- Nome do vencedor, "economiza", valor em badge dourado.
- Porcentagem mais barato.
- Botão "Continuar".

#### Seletor de Tema
- 4 opções com swatch de 3 cores cada.
- Botão "Fechar".

#### Cálculo
- Spinner SVG (pizza girando).
- Texto "Calculando..." com dots piscando.

#### Confirmação (Limpar / Calcular sem)
- Overlay com card central.
- Título, descrição, dois botões.

### Toast
- Fixo no topo (70px do topo).
- Fundo escuro, texto branco.
- Botão "Desfazer" em accent.

## Animações

- `pop`: scale 0.94 → 1.04 → 1 (350ms).
- `bounce`: translateY -10px, rotate ±2° (900ms).
- `fall`: confetti caindo com rotação (2.6s).
- `spin`: 360° linear (600ms).
- `blink`: opacity 0.2 ↔ 1 (1s).
- `press:active`: translateY 2px.
- `ring`: transition transform + opacity (400ms).

## Responsividade

- Canvas fixo: 390×844 px.
- `prefers-reduced-motion`: desliga bounce, fall, spin, blink.
