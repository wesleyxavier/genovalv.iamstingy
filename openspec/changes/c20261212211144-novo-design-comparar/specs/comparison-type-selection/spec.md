## MODIFIED Requirements

### Requirement: Exibição e seleção dos cinco tipos de comparação
O sistema SHALL exibir em ordem fixa na barra inferior os tipos `Peso`, `Líquido`, `Unidade`, `Papel` e `Compr.`, com ícones SVG, iniciando selecionado em `Peso`.

#### Scenario: Estado inicial do seletor de tipos
- **WHEN** o usuário abre o aplicativo pela primeira vez
- **THEN** o tipo `Peso` está selecionado e a faixa de unidades exibe os chips `g` (selecionado) e `kg`.

### Requirement: Adaptação de unidades e campos conforme o tipo selecionado
O sistema SHALL adaptar os campos do visor escuro e os chips de unidade de acordo com o tipo ativo (`Peso`: `QUANT.` com `g`/`kg` padrão `g`; `Líquido`: `QUANT.` com `ml`/`L` padrão `ml`; `Unidade`: `QUANT.` com `un`/`dúzia` padrão `un`; `Papel`: `M/ROLO` e `ROLOS` com chips `Simples`/`Dupla` padrão `Simples`; `Compr.`: `COMPR.` com `cm`/`m` padrão `m`).

#### Scenario: Alternar para Unidade e depois Papel
- **WHEN** o usuário seleciona `Unidade` e depois `Papel`
- **THEN** em `Unidade` o sistema exibe os chips `un` e `dúzia`; em `Papel`, exibe o terceiro campo `ROLOS` no visor escuro, altera o rótulo de quantidade para `M/ROLO` e exibe os chips `Simples` e `Dupla` na faixa de unidade.
