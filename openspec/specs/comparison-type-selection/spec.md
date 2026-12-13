# comparison-type-selection Specification

## Purpose

TBD - created by archiving change c20261212031800-uc02-selecionar-tipo. Update Purpose after archive.

## Requirements

### Requirement: Exibição e seleção dos cinco tipos de comparação
O sistema SHALL exibir em ordem fixa na barra inferior os tipos `Peso`, `Líquido`, `Unidade`, `Papel` e `Compr.`, com ícones SVG, iniciando selecionado em `Peso`.

#### Scenario: Estado inicial do seletor de tipos
- **WHEN** o usuário abre o aplicativo pela primeira vez
- **THEN** o tipo `Peso` está selecionado e a faixa de unidades exibe os chips `g` (selecionado) e `kg`.

### Requirement: Adaptação de unidades e campos conforme o tipo selecionado
O sistema SHALL adaptar os campos do visor escuro e os chips de unidade de acordo com o tipo ativo (`Peso`: `QUANT.` com `g`/`kg` padrão `g`; `Líquido`: `QUANT.` com `ml`/`L` padrão `ml`; `Unidade`: `QUANT.` com `un`/`dúzia` padrão `un`; `Papel`: `M/ROLO` e `ROLOS` com chips `Simples`/`Dupla` padrão `Simples`; `Compr.`: `COMPR.` com `cm`/`m` padrão `m`).

#### Scenario: Alternar para Líquido e depois Unidade e Comprimento
- **WHEN** o usuário seleciona `Líquido`, depois `Unidade` e depois `Compr.`
- **THEN** o sistema exibe chips `ml` e `L` (padrão `ml`) em `Líquido`, exibe `un` e `dúzia` em `Unidade` e exibe `cm` e `m` (padrão `m`) em `Compr.`.

#### Scenario: Alternar para Papel higiênico
- **WHEN** o usuário seleciona `Papel`
- **THEN** o sistema exibe o campo `ROLOS` no visor escuro, altera o rótulo de quantidade para `M/ROLO` e exibe os chips `Simples` e `Dupla` na faixa de unidade.

### Requirement: Preservação de preço e limpeza de medidas ao trocar de tipo
Ao trocar o tipo ativo para um tipo diferente do atual, o sistema SHALL manter o valor de preço já digitado em cada cartão, zerar `Quantidade`, `Rolos` e `Metros por rolo`, redefinir a unidade para o padrão do novo tipo e redefinir folhas para simples (`1`).

#### Scenario: Trocar de Peso para Líquido com cartão preenchido
- **WHEN** `Produto A` possui preço `R$ 5,90`, quantidade `2` e unidade `kg`, e o usuário altera o tipo para `Líquido`
- **THEN** `Produto A` mantém o preço `5,90`, limpa a quantidade para vazio e assume a unidade padrão `ml`.

#### Scenario: Selecionar novamente o tipo já ativo
- **WHEN** o tipo `Peso` já está ativo e o usuário seleciona `Peso` novamente
- **THEN** o sistema mantém inalterados os preços, quantidades e unidades dos cartões.
