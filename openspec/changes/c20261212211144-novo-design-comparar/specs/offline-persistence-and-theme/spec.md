## MODIFIED Requirements

### Requirement: Alternância e persistência de tema claro e escuro
O sistema SHALL permitir escolher entre os quatro temas completos (`Lavanda`, `Lavanda + laranja`, `Vivo` e `Terracota`) por meio de um modal com preview de cores (swatches), aplicando as cores imediatamente na interface e persistindo a escolha localmente (SQLite / Preferences), com `Lavanda` como padrão.

#### Scenario: Selecionar tema Vivo e persistir
- **WHEN** o usuário abre o seletor de tema pelo botão do cabeçalho, escolhe `Vivo` e fecha ou reinicia o aplicativo
- **THEN** toda a interface (fundo, blobs, marca d'água, cartões, teclado, visor e barra inferior) assume imediatamente a paleta `Vivo` e permanece com ela após reiniciar.
