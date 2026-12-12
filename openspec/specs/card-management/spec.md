# card-management Specification

## Purpose

TBD - created by archiving change c20261212030200-uc01-gerenciar-cartoes. Update Purpose after archive.

## Requirements

### Requirement: Inicialização com quantidade mínima de cartões
O sistema SHALL iniciar a comparação com exatamente 2 cartões de produto (`Produto A` e `Produto B`), sem exibir ação de remoção nesses dois cartões.

#### Scenario: Abertura inicial da tela de comparação
- **WHEN** o usuário abre o aplicativo pela primeira vez
- **THEN** o sistema exibe exatamente 2 cartões rotulados `Produto A` e `Produto B`, nenhum botão de remoção visível e o botão `Adicionar produto` habilitado.

### Requirement: Adição de cartões até o limite máximo
O sistema SHALL permitir adicionar novos cartões até o limite de 20 cartões (`Produto A` até `Produto T`) e SHALL ocultar ou desabilitar a ação de adição ao atingir 20 cartões.

#### Scenario: Adicionar terceiro cartão
- **WHEN** o usuário aciona `Adicionar produto` com 2 cartões existentes
- **THEN** o sistema cria o cartão `Produto C` no fim da lista com botão de remoção visível apenas no `Produto C`.

#### Scenario: Atingir o limite máximo de 20 cartões
- **WHEN** o usuário adiciona cartões até alcançar 20 itens (`Produto T`)
- **THEN** o sistema não permite adicionar o 21º cartão e oculta o botão `Adicionar produto`.

### Requirement: Remoção segura mantendo mínimo de 2 cartões
O sistema SHALL permitir remover apenas cartões a partir da 3ª posição (índice >= 2) enquanto houver mais de 2 cartões, reindexando os rótulos dos cartões restantes em sequência (`Produto A..T`).

#### Scenario: Remover cartão na 3ª posição
- **WHEN** existem 3 cartões (`Produto A`, `Produto B`, `Produto C`) e o usuário remove `Produto C`
- **THEN** restam apenas `Produto A` e `Produto B` sem botão de remoção, e o botão `Adicionar produto` permanece visível.

#### Scenario: Impedir remoção abaixo do mínimo
- **WHEN** existem 2 cartões e uma solicitação de remoção é feita para o índice 0 ou 1
- **THEN** o sistema ignora a remoção e mantém exatamente 2 cartões.
