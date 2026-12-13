## MODIFIED Requirements

### Requirement: Ranking instantâneo sem reordenação de cartões e diferença percentual
O sistema SHALL manter todos os cartões em estado visual neutro enquanto o usuário digita e revelar o ranking somente após o acionamento de `OK` e a conclusão da roleta de `1,5 s`, mantendo a ordem fixa dos cartões no carrossel e exibindo no vencedor a coroa, borda/fundo de vitória e selo `VENCEU`, `EMPATADO` quando a diferença não arredondada for estritamente menor que `1%`, e `+X,X%` nos demais, acompanhados de barra de eficiência proporcional.

#### Scenario: Menor custo vence sem reordenar cartões e exibe percentual
- **WHEN** `Produto A` custa `R$ 10,00/kg`, `Produto B` custa `R$ 8,33/kg` e `Produto C` custa `R$ 9,00/kg` e o usuário aciona `OK` final concluindo a roleta
- **THEN** os cartões permanecem na ordem A, B, C no carrossel com `VENCEU` (coroa) em B, `+8,0%` em C e `+20,0%` em A.

#### Scenario: Empate abaixo de 1% e limite exato de 1%
- **WHEN** `Produto A` custa `R$ 1,00/un` e `Produto B` custa `R$ 1,0099/un` (`+0,99%`) após a roleta
- **THEN** `Produto B` exibe `EMPATADO`; se custar `R$ 1,0100/un` (`+1,0%`), exibe `+1,0%`.
