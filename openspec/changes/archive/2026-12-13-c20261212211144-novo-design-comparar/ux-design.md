# UX Design — Novo Design da Tela Comparar

## Fluxo de Navegação

```mermaid
graph TD
    A([Abertura do App]) --> B[Tela Comparar]
    B -->|Botão Paleta| C[Modal: Tema do app]
    C -->|Selecionar / Fechar| B
    B -->|Limpar tudo| D[Modal: Confirmar limpeza]
    D -->|Cancelar| B
    D -->|Limpar| B1[Toast: Tudo limpo + Desfazer 5s]
    B1 --> B
    B -->|OK com incompletos| E[Modal: Calcular sem X?]
    E -->|Voltar| B
    E -->|Calcular sem| F[Overlay: Roleta Calculando 1,5s]
    B -->|OK com 2+ completos| F
    F --> G[Modal: Comemoração + Confetes]
    G -->|Continuar| B
```

## Telas

### Tela Comparar (`MainPage`)

**Rota:** `//MainPage` (única tela principal)
**Ator:** Consumidor
**Use Cases atendidos:** UC-01, UC-02, UC-03

#### Wireframe

```
+--------------------------------------------------+
|  Mão de Vaca                           [Paleta]  |
+--------------------------------------------------+
|  [Avatar]  [ Balão: Bora comparar?            ]  |
|            [ Digite o preço e a quantidade... ]  |
+--------------------------------------------------+
|        [×]                               [+]     |
|  [<]   [ Produto A / R$/kg / Barra / Badge ] [>] |
+--------------------------------------------------+
|  [ PREÇO · A     ] [ QUANT. · A    ] ([ROLOS])   |
|  [ R$ 16,90      ] [ 1 kg          ] ([ 1   ])   |
+--------------------------------------------------+
|  Unidade [ g ] [ kg ]           [🗑 Limpar tudo] |
+--------------------------------------------------+
|  [ 7 ] [ 8 ] [ 9 ] [ ⌫ ]                         |
|  [ 4 ] [ 5 ] [ 6 ] [ C ]                         |
|  [ 1 ] [ 2 ] [ 3 ] [ , ]                         |
|  [     0     ] [   OK  ]                         |
+--------------------------------------------------+
|  ** CUPOM MÃO DE VACA **                         |
|  A   R$ 16,90/kg                      [★ MELHOR] |
|  B   R$ 17,90/kg                          +5,9%  |
+--------------------------------------------------+
| [Peso] [Líquido] [Unidade] [Papel] [Compr.]      |
+--------------------------------------------------+
```

#### Estados da Tela
- **Vazio / Inicial:** 2 produtos (`A`, `B`), avatar `mIdle`, balão `Bora comparar?`, barra de eficiência neutra (`acc`), cupom exibindo `preencher…` ou valores parciais.
- **Pronto para roleta:** 2+ produtos completos ainda não revelados → avatar `mIdle`, balão `Tudo pronto! Aperte OK para girar a roleta.`
- **Calculando (1,5 s):** overlay `Calculando...` com roda girando, avatar `mThink` com bolhas de pensamento, balão `Hmm, calculando…`.
- **Comemoração:** modal com confetes, avatar comemorando de braços erguidos com estrelas, `Produto X venceu!`, economia em `R$` e `%`, botão `Continuar`.
- **Resultado revelado:** vencedor com coroa, borda `win`, fundo `winBg`, barra verde (`win`) e `VENCEU` (ou `EMPATADO`); demais com barra vermelha (`bad`) e `+X,X%`; cupom com `★ MELHOR` e `+X,X%`; avatar `mWin`.
- **Validação (< 2 completos):** toast superior escuro `Preencha preço e quantidade de pelo menos 2 produtos`.

#### Componentes
- `Header`: `Mão de Vaca` (`Baloo 2`, 24px, ExtraBold) + botão `44x44` de tema.
- `AvatarSection`: SVG do usuário (`92x100`) com `mIdle`/`mThink`/`mWin` + balão de fala (`pop`).
- `Carousel`: área `116px` de altura com cartões posicionados em arco (`translateX/Y`, `scale`, `zIndex`, `opacity`), setas `<`/`>`, `+` (até 20) e `×` (a partir do 3º).
- `Visor`: 2 botões (`PREÇO`, `QUANT.`/`M/ROLO`/`COMPR.`) + 3º botão `ROLOS` (visível em `Papel`), fundo `ink`, borda `acc` no campo ativo.
- `UnitBar`: label (`Unidade` ou `Folha`) + chips (`g`/`kg`, `ml`/`L`, `un`/`dúzia`, `Simples`/`Dupla`, `cm`/`m`) + `Limpar tudo`.
- `Keypad`: grid 4 colunas × 4 linhas (`0` e `OK` com `ColumnSpan="2"`), `Baloo 2` 20px.
- `ReceiptCoupon`: fundo `#FFFEF8`, bordas superiores arredondadas `10px`, fonte monoespaçada, rolagem vertical.
- `BottomNav`: grid 5 colunas com ícones SVG (`Peso`, `Líquido`, `Unidade`, `Papel`, `Compr.`).
- `Modais / Toast`: `ThemeModal`, `ClearConfirmModal`, `SkipIncompleteModal`, `CalculatingOverlay`, `CelebrateModal`, `TopToast`.

#### Ações e Navegação
- **[Paleta]** → abre `ThemeModal` → seleciona tema e persiste.
- **[OK]** → avança `price -> qty (-> rolls em Papel)` → valida → `SkipIncompleteModal` (se houver vazio) ou `CalculatingOverlay (1,5s)` → `CelebrateModal` → revela ranking.
- **[Limpar tudo]** → abre `ClearConfirmModal` → `Limpar` reseta para 2 vazios e mostra `TopToast` com `Desfazer` por `5 s`.
- **[Abas inferiores]** → troca tipo ativo, preserva preços, limpa medidas e reseta resultado revelado.
