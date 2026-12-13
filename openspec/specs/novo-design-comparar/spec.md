# novo-design-comparar Specification

## Purpose

TBD - created by archiving change c20261212211144-novo-design-comparar. Update Purpose after archive.

## Requirements

### Requirement: Estrutura visual e identidade da tela Comparar
O sistema SHALL exibir a tela `Comparar` fiel ao protótipo `Mão de Vaca — mercado + duelo`, com fundo temático contendo dois blobs circulares e padrão SVG de marca d'água de alimentos, cabeçalho com título `Mão de Vaca` em `Baloo 2` e botão de seleção de tema à direita, sem botões extras no cabeçalho.

#### Scenario: Abertura da tela Comparar com tema padrão
- **WHEN** o usuário abre o aplicativo
- **THEN** a tela `Comparar` é exibida diretamente com o tema `Lavanda`, marca d'água de alimentos no fundo, título `Mão de Vaca` e botão de paleta no cabeçalho.

### Requirement: Avatar do usuário e balão de fala dinâmico
O sistema SHALL exibir o avatar SVG do usuário com três expressões (`mIdle` ocioso, `mThink` calculando, `mWin` vencedor) ao lado de um balão de fala dinâmico (`Bora comparar?`, `Tudo pronto!`, `Hmm, calculando…`, `Produto X compensa mais!`).

#### Scenario: Transição de expressões do avatar durante o duelo
- **WHEN** o usuário digita, aciona `OK` com 2+ produtos completos e a roleta termina
- **THEN** o avatar muda de `mIdle` para `mThink` durante a roleta de `1,5 s` e para `mWin` ao revelar o vencedor, atualizando o título e subtítulo do balão.

### Requirement: Carrossel circular de produtos
O sistema SHALL exibir os produtos (`A` até `T`, de 2 a 20) em um carrossel circular com escala, profundidade e opacidade graduais, setas laterais (`<` e `>`), botão `+` para adicionar (oculto no 20º cartão) e botão `×` para remover o produto ativo quando houver 3 ou mais produtos.

#### Scenario: Navegação circular e adição de produto
- **WHEN** o usuário toca em `>` ou em um cartão lateral, ou toca em `+`
- **THEN** o carrossel gira suavemente destacando o produto selecionado ou adiciona um novo produto no fim da lista.

### Requirement: Visor escuro e teclado numérico próprio
O sistema SHALL substituir os campos de entrada nativos por um visor escuro interativo (`PREÇO · X`, `QUANT./M/ROLO/COMPR. · X`, e `ROLOS · X` no modo `Papel`) combinado com um teclado numérico próprio de 4 colunas (`7 8 9 ⌫ / 4 5 6 C / 1 2 3 , / 0 OK`).

#### Scenario: Fluxo de digitação e avanço com OK
- **WHEN** o usuário digita no campo `PREÇO` e toca em `OK`
- **THEN** o foco avança para `QUANT.` (e para `ROLOS` quando o tipo for `Papel`) e, ao tocar `OK` no último campo do produto, inicia a validação e cálculo do duelo.

### Requirement: Cupom resumo e navegação inferior
O sistema SHALL exibir o cupom monoespaçado `** CUPOM MÃO DE VACA **`, com rolagem vertical e uma linha por produto (`letra`, valor normalizado e `★ MELHOR`, `+X,X%` ou `preencher…`), acima da barra inferior fixa de 5 abas com ícones SVG (`Peso`, `Líquido`, `Unidade`, `Papel`, `Compr.`).

#### Scenario: Atualização do cupom após cálculo
- **WHEN** o cálculo é concluído para 2 ou mais produtos completos
- **THEN** o cupom exibe o selo `★ MELHOR` no vencedor e o percentual `+X,X%` nos demais produtos completos.

### Requirement: Roleta de cálculo, aviso de incompletos e modal de comemoração
Ao acionar `OK` final com pelo menos 2 produtos completos e algum incompleto, o sistema SHALL exibir o modal `Calcular sem {nomes}?` permitindo voltar ou remover os incompletos; após a roleta `Calculando...` de `1,5 s`, SHALL exibir o modal de comemoração com confetes, avatar comemorando, economia em valor e percentual e botão `Continuar`.

#### Scenario: Cálculo com produto vazio e comemoração
- **WHEN** existem 2 produtos completos e 1 vazio (`Produto C`) e o usuário confirma `Calcular sem`
- **THEN** `Produto C` é removido, a roleta gira por `1,5 s`, o modal de comemoração exibe o vencedor e a economia e, ao tocar `Continuar`, o carrossel foca no produto vencedor.
