# offline-persistence-and-theme Specification

## Purpose

TBD - created by archiving change c20261212040300-uc06-persistencia-sqlite-tema. Update Purpose after archive.

## Requirements

### Requirement: Persistência offline e restauração sanitizada em SQLite
O sistema SHALL persistir localmente via SQLite (`sqlite-net-pcl`) o tipo de comparação, o modo de papel higiênico (`Camada`/`Metro`), o tema e a lista de cartões a cada alteração, restaurando-os ao reiniciar e sanitizando registros inválidos para manter entre 2 e 20 cartões válidos.

#### Scenario: Persistir e restaurar comparação completa após reiniciar
- **WHEN** o usuário seleciona `Líquido`, preenche preço `R$ 5,90`, quantidade `2` e unidade `L` em `Produto A`, e reinicia o aplicativo
- **THEN** o sistema restaura o tipo `Líquido`, os dados de `Produto A` e recalcula o ranking normalmente.

#### Scenario: Sanitizar estado corrompido ou incompleto ao carregar
- **WHEN** o banco SQLite contém menos de 2 cartões, unidade incompatível com o tipo salvo ou `Layers` fora de `1`/`2`
- **THEN** o sistema completa para no mínimo 2 cartões, corrige a unidade para o padrão do tipo e define `Layers = 1` (e `PaperMode = Camada` se inválido).

### Requirement: Alternância e persistência de tema claro e escuro
O sistema SHALL permitir escolher entre os quatro temas completos (`Lavanda`, `Lavanda + laranja`, `Vivo` e `Terracota`) por meio de um modal com preview de cores (swatches), aplicando as cores imediatamente na interface e persistindo a escolha localmente (SQLite), com `Lavanda` como padrão.

#### Scenario: Alternar para tema escuro e persistir
- **WHEN** o usuário abre o seletor de tema pelo botão do cabeçalho, escolhe `Vivo` e reinicia o aplicativo
- **THEN** toda a interface assume imediatamente a paleta `Vivo`, persiste no SQLite e permanece com ela após reiniciar.
