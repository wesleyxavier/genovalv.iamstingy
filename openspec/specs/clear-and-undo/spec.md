# clear-and-undo Specification

## Purpose

TBD - created by archiving change c20261212035300-uc05-limpar-tudo-desfazer. Update Purpose after archive.

## Requirements

### Requirement: Limpar todos os cartões mantendo o estado mínimo inicial
Ao acionar `Limpar Tudo`, o sistema SHALL substituir a lista atual por exatamente 2 cartões vazios no tipo de comparação ativo, armazenar snapshot do estado anterior (`CurrentType`, `PaperMode` e `Cards`) e exibir a barra `Cartões limpos` com a ação `Desfazer`.

#### Scenario: Limpar comparação com 3 cartões preenchidos
- **WHEN** existem 3 cartões com valores preenchidos e o usuário aciona `Limpar Tudo`
- **THEN** restam 2 cartões vazios (`Produto A`, `Produto B`), o ranking fica pendente e a barra `Cartões limpos` com botão `Desfazer` é exibida.

### Requirement: Desfazer limpeza dentro da janela de 5 segundos
O sistema SHALL restaurar integralmente o snapshot anterior (`CurrentType`, `PaperMode` e `Cards` com preços, quantidades e unidades) quando `Desfazer` for acionado antes de 5 segundos, e SHALL ocultar automaticamente a barra `Desfazer` e descartar o snapshot após decorridos 5 segundos.

#### Scenario: Acionar Desfazer antes de 5 segundos
- **WHEN** o usuário aciona `Limpar Tudo` e em seguida aciona `Desfazer`
- **THEN** todos os cartões, preços, quantidades e tipo anteriores são restaurados e a barra `Desfazer` é ocultada.

#### Scenario: Expiração automática após 5 segundos
- **WHEN** o usuário aciona `Limpar Tudo` e transcorrem 5 segundos sem acionar `Desfazer`
- **THEN** a barra `Desfazer` é ocultada automaticamente e o snapshot anterior é descartado.
