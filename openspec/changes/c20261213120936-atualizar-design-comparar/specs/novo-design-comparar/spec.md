## MODIFIED Requirements

### Requirement: Estrutura visual e identidade da tela Comparar
O sistema SHALL exibir a tela `Comparar` com fundo temático `MVP laranja` (`#FFF2D9`), dois blobs circulares e padrão SVG de marca d'água de alimentos, cabeçalho contendo o mascote Vaca à esquerda, o título `Mão de Vaca` ao centro-esquerda e o botão à direita, seguido pelo balão de fala dinâmico em largura total logo abaixo do cabeçalho.

#### Scenario: Abertura da tela Comparar com tema padrão
- **WHEN** o usuário abre o aplicativo
- **THEN** a tela `Comparar` é exibida diretamente com o tema único `MVP laranja`, marca d'água de alimentos no fundo, mascote Vaca e título `Mão de Vaca` no cabeçalho e balão de fala em largura total abaixo.

### Requirement: Avatar do usuário e balão de fala dinâmico
O sistema SHALL exibir o mascote Vaca (`#FFFBF3` com mancha `#3A2F36`, chifres `#F3D9A4` e focinho `#F4A6A0`) no cabeçalho com três expressões (`mIdle` ocioso com 3 cédulas verdes, `mThink` calculando com moeda dourada e bolhas de pensamento, `mWin` vencedor com olhos em arco, boca aberta e 2 cédulas nas patinhas erguidas), e logo abaixo um balão de fala dinâmico em largura total (`Bora comparar?`, `Tudo pronto!` com subtítulo `Toque em Comparar para girar a roleta.`, `Hmm, calculando…`, `Produto X compensa mais!`).

#### Scenario: Transição de expressões do avatar durante o duelo
- **WHEN** o usuário digita, aciona `Comparar` com 2+ produtos completos e a roleta termina
- **THEN** o mascote Vaca no cabeçalho muda de `mIdle` para `mThink` durante a roleta de `1,5 s` e para `mWin` ao revelar o vencedor, atualizando o título para `"{winnerName} compensa mais!"` e o subtítulo do balão.

### Requirement: Carrossel circular de produtos
O sistema SHALL exibir os produtos (`A` até `T`, de 2 a 20) em um carrossel circular ampliado proporcionalmente (~1,2x por dimensões reais, sem uso de propriedade `zoom`) sobre uma trilha em elipse pontilhada (`stroke-dasharray 3 7`), com cards ampliados (`~148px` de largura), escala (`0.8..1.0`), opacidade (`0.6..1.0`) e posição vertical na curvatura da elipse, navegação por toque ou gesto de arraste horizontal (swipe `>= 36dp`), botão `+` para adicionar (oculto no 20º cartão) e pills `Melhor` / `Empate` / `+X,X%`.

#### Scenario: Navegação circular e adição de produto
- **WHEN** o usuário toca em um cartão lateral, desliza horizontalmente no carrossel ou toca em `+`
- **THEN** o carrossel gira suavemente na elipse destacando o produto selecionado ou adiciona um novo produto no fim da lista.

### Requirement: Visor escuro e teclado numérico próprio
O sistema SHALL exibir o visor com labels acima dos campos (`PREÇO · X`, `QUANT./M/ROLO/COMPR. · X` e `ROLOS · X` no modo `Papel`), caixas em formato pílula clara (`#FFFAF1`, borda arredondada `20px`, borda `2px` escura no campo ativo e suave no inativo, texto escuro `var(--ink)`), com a unidade exibida fora da pílula à direita, avanço automático de foco por `Enter`/`Next`, combinado com o botão único `Comparar` abaixo do seletor de unidade/folha.

#### Scenario: Fluxo de digitação e avanço com OK
- **WHEN** o usuário digita no campo `PREÇO` pelo teclado nativo e confirma `Next`, preenche `QUANT.` e toca em `Comparar` (ou `Done`)
- **THEN** os valores são formatados/validados em tempo real e a comparação é iniciada ao tocar em `Comparar`.

### Requirement: Cupom resumo e navegação inferior
O sistema SHALL exibir o cupom monoespaçado `** CUPOM MÃO DE VACA **`, com rolagem vertical, uma linha por produto (`letra`, valor normalizado e `★ MELHOR PREÇO`, `+X,X%` ou `preencher…`) e botão de remoção individual em qualquer produto quando houver 3 ou mais produtos (`rows.length > 2`), acima da barra inferior fixa de 5 abas com ícones SVG (`Peso`, `Líquido`, `Unidade`, `Papel`, `Compr.`).

#### Scenario: Atualização do cupom após cálculo
- **WHEN** o cálculo é concluído para 2 ou mais produtos completos
- **THEN** o cupom exibe o selo `★ MELHOR PREÇO` no vencedor e o percentual `+X,X%` nos demais produtos completos.

#### Scenario: Remoção de qualquer produto com opção Desfazer
- **WHEN** existem 3 ou mais produtos e o usuário remove qualquer produto (incluindo A ou B) no cupom
- **THEN** o produto é removido, o estado anterior é preservado em backup e um toast exibe `"{Produto X} removido"` com o botão `Desfazer` por `3 s`.

### Requirement: Roleta de cálculo, aviso de incompletos e modal de comemoração
Ao acionar `Comparar` com pelo menos 2 produtos completos e algum incompleto, o sistema SHALL exibir o modal `Calcular sem {skipNames}?` com botões `Voltar e preencher` e `Calcular sem`; após a roleta `Calculando...` de `1,5 s`, SHALL exibir o modal de comemoração com confetes, mascote Vaca comemorando com braços erguidos, cédulas e estrelas douradas, título `Melhor economia: {winnerName}`, economia em valor e percentual e botão `Continuar`.

#### Scenario: Cálculo com produto vazio e comemoração
- **WHEN** existem 2 produtos completos e 1 vazio (`Produto C`) e o usuário confirma `Calcular sem`
- **THEN** `Produto C` é removido, a roleta gira por `1,5 s`, o modal de comemoração exibe `Melhor economia: {winnerName}` com a Vaca comemorando e, ao tocar `Continuar`, o carrossel foca no produto vencedor.

## ADDED Requirements

### Requirement: Seletor de unidade e folha em segmented control
O sistema SHALL exibir o seletor de unidade (`g`/`kg`, `ml`/`L`, `un`/`dúzia`, `cm`/`m`) ou tipo de folha (`Simples`/`Dupla` no modo `Papel`) como um segmented control dentro de uma trilha arredondada (`var(--track)`), com botões de largura igual e opção ativa destacada com fundo `var(--acc)` sem borda.

#### Scenario: Alternância de unidade no segmented control
- **WHEN** o usuário toca em uma opção do segmented control (ex.: `kg` ou `Dupla`)
- **THEN** a opção selecionada recebe destaque em `var(--acc)` dentro da trilha e o cálculo/visor do produto ativo é atualizado imediatamente.

### Requirement: Tema único MVP laranja
O sistema SHALL utilizar exclusivamente o tema `MVP laranja` (`#FFF2D9`, `#F5A623`, `#231A14`), removendo os demais temas (`Lavanda`, `Lavanda + laranja`, `Vivo`, `Terracota`).

#### Scenario: Aplicação exclusiva do tema MVP laranja
- **WHEN** o aplicativo é aberto ou restaurado do armazenamento local
- **THEN** a tela `Comparar` aplica sempre o tema `MVP laranja`.
