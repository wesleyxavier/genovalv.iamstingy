## MODIFIED Requirements

### Requirement: Limpar todos os cartões mantendo o estado mínimo inicial
Ao acionar `Limpar tudo` na faixa de unidades, o sistema SHALL exibir o modal de confirmação `Limpar tudo e começar de novo?` e, após confirmação em `Limpar`, substituir a lista atual por exatamente 2 cartões vazios no tipo de comparação ativo, armazenar snapshot do estado anterior e exibir o toast superior `Tudo limpo` com o botão `Desfazer`.

#### Scenario: Confirmar limpeza de comparação com 3 cartões preenchidos
- **WHEN** existem 3 cartões preenchidos, o usuário toca em `Limpar tudo` e confirma em `Limpar`
- **THEN** restam 2 cartões vazios (`Produto A`, `Produto B`), o resultado revelado é limpo e o toast superior `Tudo limpo` com botão `Desfazer` é exibido por `5 s`.
