# price-comparison-ranking Specification

## Purpose

TBD - created by archiving change c20261212032900-uc03-calculo-ranking-instantaneo. Update Purpose after archive.

## Requirements

### Requirement: Normalização em unidade-base e custo secundário com aritmética decimal exata
O sistema SHALL calcular os custos unitários usando aritmética decimal exata (`decimal`) arredondando somente na exibição (half-up, 2 casas decimais para moeda): `Peso` em `R$/kg` (exibindo `R$/100g` quando `< 1 kg`), `Líquido` em `R$/L` (exibindo `R$/100ml` quando `< 1 L`), `Unidade` em `R$/un` e `Comprimento` em `R$/m` (exibindo sempre `R$/100 m`).

#### Scenario: Comparar 700 g por R$ 8,33 contra 1 kg por R$ 12,00
- **WHEN** `Produto A` tem preço `R$ 8,33` e `700 g` e `Produto B` tem preço `R$ 12,00` e `1 kg`
- **THEN** o custo primário de `Produto A` é `R$ 11,90/kg` com secundário `R$ 1,19/100g`, e o de `Produto B` é `R$ 12,00/kg` sem secundário.

#### Scenario: Comparar comprimento com cm e m
- **WHEN** um cartão informa `R$ 12,00` para `50 m`
- **THEN** o sistema exibe `R$ 0,24/m` e custo secundário `R$ 24,00/100 m`.

### Requirement: Ranking instantâneo sem reordenação de cartões e diferença percentual
O sistema SHALL manter todos os cartões em estado visual neutro enquanto o usuário digita e revelar o ranking somente após o acionamento de `OK` e a conclusão da roleta de `1,5 s`, mantendo a ordem fixa dos cartões no carrossel e exibindo no vencedor a coroa, borda/fundo de vitória e selo `VENCEU`, `EMPATADO` quando a diferença não arredondada for estritamente menor que `1%`, e `+X,X%` nos demais, acompanhados de barra de eficiência proporcional.

#### Scenario: Menor custo vence sem reordenar cartões e exibe percentual
- **WHEN** `Produto A` custa `R$ 10,00/kg`, `Produto B` custa `R$ 8,33/kg` e `Produto C` custa `R$ 9,00/kg` e o usuário aciona `OK` final concluindo a roleta
- **THEN** os cartões permanecem na ordem A, B, C no carrossel com `VENCEU` (coroa) em B, `+8,0%` em C e `+20,0%` em A.

#### Scenario: Empate abaixo de 1% e limite exato de 1%
- **WHEN** `Produto A` custa `R$ 1,00/un` e `Produto B` custa `R$ 1,0099/un` (`+0,99%`) após a roleta
- **THEN** `Produto B` exibe `EMPATADO`; se custar `R$ 1,0100/un` (`+1,0%`), exibe `+1,0%`.

### Requirement: Cartões incompletos fora do ranking e verificação de compatibilidade
Cartões com preço zerado ou quantidade inválida/ausente SHALL permanecer com status pendente (`Preencha os campos`) e fora da classificação, e o sistema SHALL fornecer aviso explícito quando tipos incompatíveis forem comparados juntos.

#### Scenario: Apenas um cartão completo ou um cartão incompleto entre três
- **WHEN** apenas 1 cartão está completo
- **THEN** nenhum cartão exibe ranking ou veredito; quando 2 de 3 cartões estão completos, apenas os 2 completos recebem posição e o incompleto exibe `Preencha os campos`.

### Requirement: Digitação estável nos campos numéricos
O sistema SHALL permanecer aberto durante a digitação nos campos numéricos. O campo `Preço` SHALL formar o valor em centavos, da direita para a esquerda, a cada dígito digitado.

#### Scenario: Preço digitado pelo teclado numérico
- **WHEN** o usuário digita `8`, `3` e `3` no `Preço` de `Produto A`
- **THEN** o campo exibe `0,08`, `0,83` e `8,33`, nesta ordem, e o app permanece aberto
