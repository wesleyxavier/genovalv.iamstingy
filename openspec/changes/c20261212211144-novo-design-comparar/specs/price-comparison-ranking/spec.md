## MODIFIED Requirements

### Requirement: Ranking instantâneo sem reordenação de cartões e diferença percentual
O sistema SHALL manter todos os cartões em estado visual neutro enquanto o usuário digita e revelar o ranking somente após o acionamento de `OK` e a conclusão da roleta de `1,5 s`, mantendo a ordem fixa dos cartões no carrossel e exibindo no vencedor a coroa, borda/fundo de vitória e selo `VENCEU`, `EMPATADO` quando a diferença não arredondada for estritamente menor que `1%`, e `+X,X%` nos demais, acompanhados de barra de eficiência proporcional.

#### Scenario: Cartões permanecem neutros durante a digitação e revelam após a roleta
- **WHEN** o usuário preenche preço e quantidade de `Produto A` (`R$ 16,90 / 1 kg`) e `Produto B` (`R$ 17,90 / 1 kg`) sem acionar `OK` final
- **THEN** os cartões exibem o preço normalizado (`R$ 16,90/kg` e `R$ 17,90/kg`) sem coroa nem badge de vencedor; após acionar `OK` e concluir a roleta de `1,5 s`, `Produto A` exibe coroa, barra verde 100% e `VENCEU`, enquanto `Produto B` exibe `+5,9%` e barra proporcional.
