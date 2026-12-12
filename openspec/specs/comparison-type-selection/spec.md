# comparison-type-selection Specification

## Purpose

TBD - created by archiving change c20261212031800-uc02-selecionar-tipo. Update Purpose after archive.

## Requirements

### Requirement: Exibição e seleção dos cinco tipos de comparação
O sistema SHALL exibir em ordem fixa os tipos `Peso`, `Líquido`, `Unidade`, `Papel hig.` e `Comprimento`, iniciando selecionado em `Peso`.

#### Scenario: Estado inicial do seletor de tipos
- **WHEN** o usuário abre o aplicativo pela primeira vez
- **THEN** o tipo `Peso` está selecionado e os cartões exibem o campo `Quantidade` com os chips de unidade `g` (selecionado) e `kg`.

### Requirement: Adaptação de unidades e campos conforme o tipo selecionado
O sistema SHALL adaptar os campos e opções de unidade de cada cartão de acordo com o tipo ativo (`Peso`: `g`/`kg`; `Líquido`: `ml`/`L`; `Unidade`: `un` sem chips extras; `Comprimento`: `cm`/`m` padrão `m`; `Papel hig.`: `Rolos` e `Metros por rolo`).

#### Scenario: Alternar para Líquido e depois Unidade e Comprimento
- **WHEN** o usuário seleciona `Líquido`, depois `Unidade` e depois `Comprimento`
- **THEN** o sistema exibe chips `ml` e `L` (padrão `ml`) em `Líquido`, oculta o seletor de chips em `Unidade` e exibe `cm` e `m` (padrão `m`) em `Comprimento`.

#### Scenario: Alternar para Papel higiênico
- **WHEN** o usuário seleciona `Papel hig.`
- **THEN** o sistema substitui o campo `Quantidade` pelos campos `Rolos` e `Metros por rolo`.

### Requirement: Preservação de preço e limpeza de medidas ao trocar de tipo
Ao trocar o tipo ativo para um tipo diferente do atual, o sistema SHALL manter o valor de preço já digitado em cada cartão, zerar `Quantidade`, `Rolos` e `Metros por rolo`, redefinir a unidade para o padrão do novo tipo e redefinir folhas para simples (`1`).

#### Scenario: Trocar de Peso para Líquido com cartão preenchido
- **WHEN** `Produto A` possui preço `R$ 5,90`, quantidade `2` e unidade `kg`, e o usuário altera o tipo para `Líquido`
- **THEN** `Produto A` mantém o preço `5,90`, limpa a quantidade para vazio e assume a unidade padrão `ml`.

#### Scenario: Selecionar novamente o tipo já ativo
- **WHEN** o tipo `Peso` já está ativo e o usuário seleciona `Peso` novamente
- **THEN** o sistema mantém inalterados os preços, quantidades e unidades dos cartões.
