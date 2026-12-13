# Use Cases — Novo Design da Tela Comparar

## UC-01: Comparar produtos pelo novo fluxo (Visor, Teclado, Roleta e Cupom)

**Ator:** Consumidor
**Tipo:** `Frontend only` (UI + ViewModel + domínio local offline)
**Pré-condição:** Aplicativo aberto na tela `Comparar` com 2 ou mais produtos no carrossel.

### Fluxo Principal
1. O consumidor seleciona o tipo de comparação na barra inferior (`Peso`, `Líquido`, `Unidade`, `Papel`, `Compr.`).
2. O consumidor toca no visor `PREÇO`, digita os dígitos no teclado próprio e toca em `OK` (foco avança para `QUANT.`/`M/ROLO`/`COMPR.`, e para `ROLOS` no modo `Papel`).
3. O consumidor seleciona a unidade nos chips (`g`/`kg`, `ml`/`L`, `un`/`dúzia`, `Simples`/`Dupla`, `cm`/`m`).
4. O consumidor repete para os demais produtos no carrossel circular (usando `<`, `>`, toque no cartão ou `+`).
5. Ao tocar `OK` no último campo com pelo menos 2 produtos completos, o avatar muda para `mThink`, a roleta `Calculando...` gira por `1,5 s` e o modal de comemoração exibe o vencedor e a economia.
6. Ao tocar `Continuar`, o carrossel foca no produto vencedor (com coroa, barra 100% e `VENCEU`), o avatar muda para `mWin` e o cupom lista `★ MELHOR` e `+X,X%`.

### Fluxos Alternativos
- **5a.** Menos de 2 produtos completos → exibe toast superior `Preencha preço e quantidade de pelo menos 2 produtos` por `5 s`.
- **5b.** 2+ produtos completos e algum incompleto → exibe modal `Calcular sem {nomes}?`; se `Voltar e preencher`, fecha modal; se `Calcular sem`, remove os incompletos e inicia a roleta.
- **6a.** Usuário edita qualquer valor após o resultado → resultado revelado volta ao estado neutro (`revealed = false`) até novo `OK`.

### Cenários de Teste — Frontend Unit
- **Given** `ComparatorViewModel` com 2 produtos em `Peso`
  **When** `Press("1")`, `Press("6")`, `Press("9")`, `Press("0")`, `Press("OK")`, `Press("1")`, `Press("OK")`
  **Then** `Produto A` fica com `1690` centavos, `1` na quantidade, foco retorna para `price` e solicita cálculo ao completar 2 produtos.
- **Given** `ComparatorViewModel` com 2 produtos completos e 1 vazio
  **When** o cálculo é acionado
  **Then** `ShowSkipIncompleteModal` fica `true` listando o produto vazio e `ConfirmSkipIncompleteCommand` remove-o antes da roleta.

### Cenários de Teste — Frontend E2E
- **Given** usuário na tela `Comparar`
  **When** preenche `Produto A` (`R$ 16,90`, `1 kg`) e `Produto B` (`R$ 17,90`, `1 kg`) pelo teclado próprio e aciona `OK`
  **Then** após a roleta, o modal de comemoração exibe `Produto A venceu!` e, ao continuar, o cupom exibe `★ MELHOR` em `A` e `+5,9%` em `B`.

---

## UC-02: Trocar tema do app e persistir escolha

**Ator:** Consumidor
**Tipo:** `Frontend only`
**Pré-condição:** Usuário na tela `Comparar`.

### Fluxo Principal
1. O consumidor toca no botão de paleta no cabeçalho.
2. O modal `Tema do app` exibe os 4 temas (`Lavanda`, `Lavanda + laranja`, `Vivo`, `Terracota`) com swatches.
3. O consumidor seleciona um tema; a paleta inteira atualiza imediatamente e é salva localmente.

### Fluxos Alternativos
- **3a.** Usuário toca em `Fechar` → modal fecha mantendo o tema atual.

### Cenários de Teste — Frontend Unit
- **Given** tema inicial `Lavanda`
  **When** `SelectThemeCommand.Execute("viv")`
  **Then** o tema ativo muda para `Vivo` e a preferência é persistida no repositório local.

### Cenários de Teste — Frontend E2E
- **Given** usuário na tela `Comparar`
  **When** abre o seletor de tema, escolhe `Terracota` e reabre o app
  **Then** o app inicia com a paleta `Terracota`.

---

## UC-03: Limpar tudo com confirmação e Desfazer

**Ator:** Consumidor
**Tipo:** `Frontend only`
**Pré-condição:** Usuário na tela `Comparar` com produtos preenchidos.

### Fluxo Principal
1. O consumidor toca em `Limpar tudo` na faixa de unidades.
2. O modal `Limpar tudo e começar de novo?` é exibido.
3. O consumidor confirma em `Limpar`; a lista volta para 2 produtos vazios e o toast `Tudo limpo` com botão `Desfazer` aparece por `5 s`.

### Fluxos Alternativos
- **3a.** Usuário toca em `Cancelar` → modal fecha sem alterar os cartões.
- **3b.** Usuário toca em `Desfazer` dentro de `5 s` → restaura todos os cartões, valores e tipo anterior.

### Cenários de Teste — Frontend Unit
- **Given** 3 produtos preenchidos
  **When** `ConfirmClearAllCommand` executa e em seguida `UndoClearCommand` executa antes de `5 s`
  **Then** os 3 produtos originais são restaurados e o toast é ocultado.

### Cenários de Teste — Frontend E2E
- **Given** usuário com 3 produtos na tela `Comparar`
  **When** toca em `Limpar tudo`, confirma `Limpar` e depois toca em `Desfazer`
  **Then** os 3 produtos retornam com os valores anteriores.
