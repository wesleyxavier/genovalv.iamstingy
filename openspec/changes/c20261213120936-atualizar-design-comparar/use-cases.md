## UC-01: Comparar produtos com o novo design da tela Comparar

**Ator:** Consumidor  
**Tipo:** `Frontend only`  
**Pré-condição:** Usuário está na tela Comparar (`Lavanda` padrão ou tema salvo).

### Fluxo Principal
1. O app exibe o mascote Vaca no estado `mIdle` (3 cédulas verdes), carrossel com trilha em elipse pontilhada e cards de `124px`, e segmented control de unidade/folha.
2. O consumidor preenche preço e quantidade de pelo menos 2 produtos no visor e seleciona unidades no segmented control.
3. O consumidor toca em `OK` no último campo; a Vaca entra em `mThink` e a roleta gira por `1,5 s`.
4. O modal de comemoração abre com a Vaca inteira (`bounce`), confetes, título `Melhor economia: {winnerName}`, economia e botão `Continuar`.
5. Ao tocar `Continuar`, o balão exibe `"{winnerName} compensa mais!"`, o card vencedor exibe pill `Melhor` e o cupom exibe `★ MELHOR PREÇO`.

### Fluxos Alternativos
- **2a.** Há produto incompleto ao tocar `OK` final (com ao menos 2 completos) → Exibe modal `Calcular sem {skipNames}?` com `Voltar e preencher` (retorna à edição) e `Calcular sem` (remove incompletos e inicia roleta).
- **4a.** Empate entre produtos (`diff < 1%`) → Pill do card empatado exibe `Empate`.

### Cenários de Teste — Frontend Unit
- **Given** `ComparatorViewModel` com 2 produtos completos (`A` e `B`) e resultado revelado  
  **When** lê `WinnerBubbleTitle`, `WinnerModalTitle`, `ProductCardViewModel.PillText` e selo do cupom  
  **Then** retornam respectivamente `"{WinnerName} compensa mais!"`, `"Melhor economia: {WinnerName}"`, `"Melhor"` (ou `"Empate"`) e `"★ MELHOR PREÇO"`.
- **Given** `ComparatorViewModel` com 2 produtos completos (`A` e `B`) e 1 incompleto (`C`)  
  **When** usuário aciona `OK` no último campo  
  **Then** `ShowSkipAsk` torna-se `true` com `SkipNames = "Produto C"`; ao confirmar `Calcular sem`, `C` é removido e o cálculo inicia.

### Cenários de Teste — Frontend E2E
- **Given** usuário na tela Comparar com 2 produtos preenchidos  
  **When** toca `OK` final, aguarda a roleta e fecha o modal de comemoração  
  **Then** o modal exibe `"Melhor economia: Produto A"`, o cupom exibe `"★ MELHOR PREÇO"` e o carrossel mantém o vencedor em destaque.

---

## UC-02: Remover qualquer produto do cupom com Desfazer

**Ator:** Consumidor  
**Tipo:** `Frontend only`  
**Pré-condição:** Há 3 ou mais produtos na comparação (`rows.length > 2`).

### Fluxo Principal
1. O consumidor toca no ícone de lixeira de qualquer linha no cupom (inclusive `Produto A` ou `Produto B`).
2. O app salva o estado atual em backup e remove o produto selecionado.
3. Os produtos restantes são reindexados (`A`, `B`, ...) e o produto ativo passa a ser o primeiro caso o removido estivesse ativo.
4. O toast exibe `"{Produto X} removido"` com o botão `Desfazer` por `3 s`.

### Fluxos Alternativos
- **4a.** Consumidor toca em `Desfazer` dentro de `3 s` → O estado anterior completo é restaurado e o toast fecha.
- **1a.** Há apenas 2 produtos (`rows.length == 2`) → Ícones individuais de remoção ficam ocultos.

### Cenários de Teste — Frontend Unit
- **Given** `ComparatorViewModel` com 3 produtos (`A`, `B`, `C`)  
  **When** usuário remove `Produto A`  
  **Then** restam 2 produtos (`A` e `B`), `CanRemove` passa a `false` em ambos e o toast exibe `"Produto A removido"` com `CanUndo = true` por `3 s`.
- **Given** toast de remoção ativo dentro de `3 s`  
  **When** usuário executa `UndoCommand`  
  **Then** os 3 produtos originais são restaurados com valores intactos e o toast fecha.

### Cenários de Teste — Frontend E2E
- **Given** tela Comparar com 3 produtos (`A`, `B`, `C`)  
  **When** toca na lixeira do `Produto A` no cupom e toca em `Desfazer` dentro de `3 s`  
  **Then** o `Produto A` é removido temporariamente e restaurado após o `Desfazer`.
