## MODIFIED Requirements

### Requirement: Alternância e persistência de tema claro e escuro
O sistema SHALL permitir escolher entre os quatro temas completos (`Lavanda`, `Lavanda + laranja`, `Vivo` e `Terracota`) por meio de um modal com preview de cores (swatches), aplicando as cores imediatamente na interface e persistindo a escolha localmente (SQLite), com `Lavanda` como padrão.

#### Scenario: Alternar para tema escuro e persistir
- **WHEN** o usuário abre o seletor de tema pelo botão do cabeçalho, escolhe `Vivo` e reinicia o aplicativo
- **THEN** toda a interface assume imediatamente a paleta `Vivo`, persiste no SQLite e permanece com ela após reiniciar.
