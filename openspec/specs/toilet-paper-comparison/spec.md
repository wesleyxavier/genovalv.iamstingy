# toilet-paper-comparison Specification

## Purpose

TBD - created by archiving change c20261212034100-uc04-papel-higienico. Update Purpose after archive.

## Requirements

### Requirement: Cálculo de papel higiênico por camada e por metro
O sistema SHALL calcular o custo do papel higiênico usando `metragem total = rolos * metros por rolo` (considerando `rolos` vazio como `1`), gerando ambos os valores `R$/100 m de camada` e `R$/100 m` com aritmética decimal exata.

#### Scenario: Comparação clássica simples contra dupla no modo padrão Camada
- **WHEN** `Produto A` tem preço `R$ 21,90`, `12` rolos, `30` m, folha `Simples` (`1`) e `Produto B` tem preço `R$ 15,90`, `4` rolos, `60` m, folha `Dupla` (`2`) no modo padrão `Camada`
- **THEN** `Produto B` vence com `R$ 3,31/100 m de camada` (secundário `R$ 6,63/100 m`) e `Produto A` exibe `+83,6% que o vencedor` com `R$ 6,08/100 m de camada`.

#### Scenario: Rolos vazio equivale a 1 rolo
- **WHEN** `Produto A` deixa `Rolos` vazio com `100` m e `Produto B` informa `1` rolo com `100` m pelo mesmo preço
- **THEN** ambos possuem o mesmo custo e `Produto B` recebe status `EMPATADO`.

### Requirement: Alternância entre modo Camada e modo Metro
O sistema SHALL exibir o seletor `Comparar por: Camada | Metro` exclusivamente no tipo `Papel hig.`, ocultar o seletor `Folha` (`Simples`/`Dupla`) quando o modo `Metro` estiver ativo, e ranquear pelo custo primário do modo selecionado mantendo os dois valores visíveis no cartão.

#### Scenario: Alternar para modo Metro
- **WHEN** o usuário alterna o modo de `Camada` para `Metro` no exemplo `21,90` (12x30 Simples) vs `15,90` (4x60 Dupla)
- **THEN** o seletor `Folha` é ocultado, `Produto A` passa a vencer com `R$ 6,08/100 m` e `Produto B` exibe `+8,9% que o vencedor` mantendo `R$ 3,31/100 m de camada` como secundário.
