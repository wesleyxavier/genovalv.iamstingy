# redesenho-tela-comparar Specification

## Purpose

Redesenhar a tela de comparação de produtos (MainPage + ProductCardView) para ficar fiel ao design da tela de referência "Mão de Vaca — mercado + duelo" (arquivo HTML em Downloads), preservando toda a lógica de negócio existente (sessão, cálculo, tipos de comparação, tema, desfazer).

## Requirements

### Requirement: Layout da tela principal com header, carrossel de produtos, visor, teclado numérico e cupom
O sistema SHALL renderizar a tela principal com as seguintes seções, em ordem de cima para baixo:
1. Header com título "Mão de Vaca" (fonte Baloo 2, negrito) e botão de escolha de tema (ícone de roda de cores).
2. Seção "bolha" com título dinâmico (ex: "Bora comparar?", "Tudo pronto!", "X compensa mais!") e subtítulo.
3. Grupo "Produtos em duelo" com botões de navegação anterior/próximo, botão flutuante "+" (adicionar produto) e botão de remover do produto ativo, exibindo os cartões de produto em carrossel circular (escala e posição baseadas no ângulo).
4. Seção "Visor" com botões de PREÇO, QUANTIDADE e (quando papel) ROLOS, exibindo o valor do produto ativo.
5. Grupo "Unidade" com label e chips de unidade do tipo ativo, mais botão "Limpar tudo".
6. Teclado numérico 4x4 com teclas 7-8-9-⌫, 4-5-6-C, 1-2-3-,, 0-OK.
7. Seção "Cupom" rolável com lista de produtos, indicação "★ MELHOR" para o vencedor, texto de diferença para piores e "preencher…" para incompletos.
8. Nav inferior "Tipo de comparação" com 5 abas: Peso, Líquido, Unidade, Papel, Compr.
9. Modais: "Calcular sem produto vazio", "Confirmar limpeza", "Calculando" (spinner), "Resultado do duelo" (celebração), "Tema do app" (seletor de 4 temas), toast de notificação com desfazer.

#### Scenario: Tela inicial exibe header e carrossel vazio
- **WHEN** o usuário abre o aplicativo
- **THEN** o header exibe "Mão de Vaca" e o botão de tema; o carrossel exibe dois cartões de produto vazios (Produto A e Produto B).

### Requirement: Design dos cartões de produto em carrossel
O sistema SHALL exibir cada cartão de produto como um botão circular/arredondado com:
- Nome do produto (ex: "Produto A") e coroa (★) quando vencedor.
- Texto de preço por unidade (ex: "R$ 16,90/kg").
- Barra de progresso horizontal (track com preenchimento colorido).
- Texto de resultado/veredito (ex: "COMPENSA MAIS!", "EMPATADO", "+12%").
- Estilo variando conforme estado: ativo (borda ink), vencedor (borda win, fundo winBg), incompleto (borda line, fundo card).
- Posição e escala no carrossel baseadas no ângulo relativo ao produto ativo (escala de 0.6 a 1.0, deslocamento vertical até 12px, opacidade de 0.4 a 1.0).

#### Scenario: Cartão vencedor exibe coroa e destaque
- **WHEN** o cálculo é concluído e um produto é o vencedor
- **THEN** o cartão do vencedor exibe uma coroa dourada, borda na cor de vitória e fundo de vitória.

### Requirement: Teclado numérico na tela
O sistema SHALL exibir um teclado numérico na tela com as teclas: 7, 8, 9, ⌫ (Apagar), 4, 5, 6, C (Limpar campo), 1, 2, 3, , (vírgula), 0 (ocupa 2 colunas), OK (ocupa 2 colunas, cor de CTA).
- Tecla OK avança para o próximo campo (preço → quantidade → rolos → preço) e tenta calcular quando houver 2 produtos completos.
- Tecla C limpa o campo ativo.
- Tecla ⌫ apaga o último dígito.
- Teclas numéricas aceitam até 6 dígitos para preço e 7 para quantidade.

#### Scenario: Digitar preço via teclado
- **WHEN** o usuário pressiona 1, 6, 9, 0 no teclado com o campo de preço ativo
- **THEN** o visor exibe "R$ 16,90" e o campo de preço do produto ativo é atualizado.

### Requirement: Visor contextual (PREÇO / QUANTIDADE / ROLOS)
O sistema SHALL exibir um visor com até 3 botões (PREÇO, QUANTIDADE, ROLOS quando papel) que indicam qual campo está sendo editado, com borda de destaque (cor de acento) no ativo.
- O visor exibe o valor formatado do produto ativo para o campo selecionado.

#### Scenario: Alternar campo ativo no visor
- **WHEN** o usuário toca no botão QUANTIDADE do visor
- **THEN** o botão QUANTIDADE recebe borda de acento e o teclado passa a editar a quantidade do produto ativo.

### Requirement: Cupom com resultado da comparação
O sistema SHALL exibir um cupom rolável listando todos os produtos com:
- Letra do produto (A, B, …).
- Texto de preço por unidade.
- "★ MELHOR" para o vencedor.
- Texto de diferença percentual para produtos piores que o vencedor.
- "preencher…" para produtos incompletos.

#### Scenario: Cupom exibe vencedor e perdedor
- **WHEN** dois produtos estão completos e o cálculo é feito
- **THEN** o cupom exibe "★ MELHOR" no vencedor e "+X%" no produto pior.

### Requirement: Temas de cores
O sistema SHALL suportar 4 temas de cores (Lavanda, Lavanda + laranja, Vivo, Terracota) selecionáveis via modal "Tema do app", aplicando variáveis de cor a toda a interface (fundo, texto, bordas, acento, vitória, CTA, etc.).
- O tema selecionado persiste (localStorage no HTML; no app, usar o mecanismo de tema existente).

#### Scenario: Alterar tema para Vivo
- **WHEN** o usuário abre o modal de tema e seleciona "Vivo"
- **THEN** toda a interface muda para as cores do tema Vivo (fundo gradiente laranja/amarelo, navegação vermelha, etc.).

### Requirement: Manter comportamento existente de sessão e cálculo
O sistema SHALL preservar todo o comportamento existente da `ComparatorSession`, `ComparatorViewModel`, `ProductCardViewModel` e `ComparisonEngine`, incluindo:
- Mínimo 2 e máximo 20 cartões.
- Tipos de comparação: Peso, Líquido, Unidade, Papel, Comprimento.
- Modo papel: Camada/Metro com campos Rolos e Metros por rolo.
- Tema claro/escuro existente.
- Desfazer limpeza com toast.
- Cálculo de preço por unidade e ranking.

### Requirement: Validação E2E do redesenho no emulador Android
O sistema SHALL ser validado por testes E2E (`tests/MaoDeVaca.E2ETests`) executados contra o APK `android-x64` instalado no emulador Android (`android-emulator`, tela em `http://localhost:6080`), cobrindo o fluxo redesenhado: digitação pelo teclado numérico na tela, visor, carrossel de produtos, cupom com vencedor e seleção de tipo de comparação.
- Os testes E2E existentes SHALL continuar passando após o redesenho; quando um `AutomationId` ou fluxo mudar por causa do novo design, o teste correspondente SHALL ser atualizado para o novo identificador/fluxo, sem reduzir a cobertura.
- A execução E2E SHALL seguir o procedimento documentado em `AGENTS.md` ("Como rodar o E2E"): build `android-x64`, `docker cp` do APK para o emulador, desinstalação prévia (assinatura de debug muda por container) e `dotnet test` do projeto E2E na rede do emulador.

#### Scenario: E2E digita preço e quantidade pelo teclado e vê o vencedor no cupom
- **WHEN** o teste E2E digita preço e quantidade de dois produtos usando o teclado numérico da tela e confirma com OK
- **THEN** o cupom exibe o produto vencedor com o selo de melhor e o outro produto com a diferença percentual.

#### Scenario: E2E navega pelo carrossel e troca o produto ativo
- **WHEN** o teste E2E toca em próximo/anterior no carrossel de produtos
- **THEN** o visor passa a exibir os valores do novo produto ativo.

## Out of Scope

- Alterar a camada de domínio (Application, Domain) — apenas Presentation (Views/XAML e ViewModels) e recursos (cores, fontes).
- Persistência de tema via localStorage (o app já persiste tema via IStateRepository).
- Navegação entre telas além da MainPage existente.
