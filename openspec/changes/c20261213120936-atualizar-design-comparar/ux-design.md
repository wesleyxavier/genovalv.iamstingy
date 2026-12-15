## Fluxo de Navegação

```mermaid
graph TD
    A(["Abertura do App"]) --> B["Tela Comparar"]
    B -->|"Botao Paleta"| C["Modal: Tema do app"]
    C -->|"Seleciona tema / Fechar"| B
    B -->|"Lixeira no Cupom (Limpar tudo)"| D["Modal: Limpar tudo?"]
    D -->|"Cancelar / Limpar"| B
    B -->|"OK final com item incompleto"| E["Modal: Calcular sem?"]
    E -->|"Voltar e preencher"| B
    E -->|"Calcular sem"| F["Overlay: Calculando... (1,5s)"]
    B -->|"OK final com todos completos"| F
    F --> G["Modal: Melhor economia (Vaca celebrate)"]
    G -->|"Continuar"| B
```

## Telas

### Tela Comparar

**Rota:** `/comparar` (`MainPage`)  
**Ator:** Consumidor  
**Use Cases atendidos:** UC-01, UC-02

#### Wireframe

```
+--------------------------------------------------+
| Mão de Vaca                              [Paleta]|
| [Vaca]  (Balão: Bora comparar? / compensa mais!) |
|   . . . . . (Elipse pontilhada) . . . . .        |
|  [Card B 124px]  [Card A 124px *]         (+)    |
|  [PRECO · A]   [QUANT. · A]   ([ROLOS · A])      |
|  (  [ g ]  |   kg   )  <- Segmented track        |
|  [ 7 ] [ 8 ] [ 9 ] [ < ]                         |
|  [ 4 ] [ 5 ] [ 6 ] [ C ]                         |
|  [ 1 ] [ 2 ] [ 3 ] [ , ]                         |
|  [   0   ]   [   OK    ]                         |
|  ** CUPOM MÃO DE VACA **               [Lixeira] |
|  A  R$ 16,90/kg   [★ MELHOR PREÇO]     [Lixeira] |
|  B  R$ 17,90/kg   +5,9%                [Lixeira] |
| [Peso] [Liquido] [Unidade] [Papel] [Compr.]      |
+--------------------------------------------------+
```

#### Estados da Tela
- **Vazio / Ocioso (`mIdle`):** Vaca com 3 cédulas verdes, balão `"Bora comparar?"` (ou `"Tudo pronto!"` se ≥2 completos), barra de progresso neutra.
- **Loading (`mThink` / Roleta):** Vaca pensando com moeda dourada, overlay `"Calculando..."` com roleta girando por `1,5 s`.
- **Erro de validação (`skipAsk` / Toast):** Toast de `3 s` se `<2` produtos completos; modal `"Calcular sem {skipNames}?"` se ≥2 completos e algum incompleto.
- **Sucesso (`mWin` / `celebrate`):** Modal `"Melhor economia: {winnerName}"` com Vaca comemorando; após `Continuar`, balão `"{winnerName} compensa mais!"`, pill `Melhor`/`Empate` e selo `★ MELHOR PREÇO`.

#### Componentes
- `AvatarView` — Vaca desenhada via `ICanvas` (`mIdle`, `mThink`, `mWin`, `celebrate`).
- `ProductCardView` — Card de `124px` posicionado sobre a elipse pontilhada, com pill `Melhor`/`Empate`/`+X,X%`.
- `SegmentedControl` — Barra `var(--track)` com botões de largura igual e ativo em `var(--acc)`.
- `Visor + Keypad` — Campos escuros e teclado numérico 4 colunas.
- `Cupom` — Lista monoespaçada com selo `★ MELHOR PREÇO`, lixeira individual (`rows.length > 2`) e toast `Desfazer` (`3 s`).

#### Ações e Navegação
- **[Card lateral]** → Seleciona produto ativo no centro da elipse.
- **[Botão `+`]** → Adiciona novo produto (até 20).
- **[Botão `OK` final]** → Se há incompleto com ≥2 completos, abre modal `skipAsk`; senão inicia roleta e abre `celebrate`.
- **[Lixeira do item no cupom]** → Remove item (`rows.length > 2`), salva backup e exibe toast `Desfazer` por `3 s`.
- **[Botão Paleta]** → Abre modal `Tema do app`.
