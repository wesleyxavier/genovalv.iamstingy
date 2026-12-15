## Visão

**Problema:** A tela Comparar atual exibe o mascote humano antigo, textos de vitória inconsistentes, carrossel sem trilha em elipse, botões de unidade soltos, bloqueio de remoção dos produtos A e B e ausência do fluxo de confirmação quando há produto incompleto (`skipAsk`).
**Solução:** Atualizar a tela Comparar conforme `Mão de Vaca — tela Comparar (1).html`: substituir o mascote pela vaca (`idle`, `thinking`, `win` e `celebrate`), atualizar textos/selos, desenhar a elipse pontilhada com cards de `124px`, adotar segmented control para unidades/folha, liberar remoção com `Desfazer` em qualquer produto (quando houver mais de 2) e adicionar o modal `skipAsk`.
**Usuários-alvo:** Consumidores no corredor do supermercado que comparam preços de produtos offline pelo celular.

## Mapa Funcional

```mermaid
mindmap
  root((Mão de Vaca - Tela Comparar v2))
    Identidade Visual
      Mascote Vaca
        Estado idle com 3 cedulas
        Estado thinking com moeda e balao
        Estado win com patinhas erguidas
        Celebracao com vaca inteira e estrelas
      Textos e Selos
        Balao vencedor compensa mais
        Modal Melhor economia
        Pill Melhor e Empate no card
        Selo MELHOR PRECO no cupom
    Carrossel e Entrada
      Carrossel em Elipse
        Trilha em elipse pontilhada
        Cards 124px na curvatura da elipse
      Seletor de Unidade e Folha
        Segmented control em track arredondado
        Opcao ativa em destaque sem borda
    Fluxos do Cupom e Comparacao
      Remocao e Desfazer
        Remover qualquer produto se total maior que 2
        Toast com botao Desfazer na remocao
      Produto Incompleto
        Modal Calcular sem produto vazio
        Botoes Voltar e preencher e Calcular sem
```

## Jornadas de Usuário

```mermaid
flowchart TD
    A(["Ator: Consumidor"]) --> B["Abre app na tela Comparar (Vaca idle)"]
    B --> C["Seleciona tipo de comparacao e produto no carrossel"]
    C --> D["Digita preco e quantidade e escolhe unidade/folha"]
    D --> E{"Ha produto incompleto?"}
    E -->|"Nao"| F["Aperta OK para calcular (Vaca thinking / roleta)"]
    E -->|"Sim (ao menos 2 completos)"| G["Modal: Calcular sem produto vazio?"]
    G -->|"Voltar e preencher"| D
    G -->|"Calcular sem"| F
    F --> H["Modal: Melhor economia e Vaca celebrate"]
    H --> I["Fecha modal e confere ★ MELHOR PRECO no cupom"]
    I --> J(["Fim"])
```

## Arquitetura Macro

```mermaid
graph LR
    U(["Consumidor"]) --> UI["MaoDeVaca.App (MainPage, ProductCardView, AvatarView)"]
    UI --> VM["MaoDeVaca.Presentation (ComparatorViewModel, ProductCardViewModel)"]
    VM --> DOM["MaoDeVaca.Domain (Calculo Decimal Exato, Enums)"]
    VM --> DB[("SQLite Local (Tema e Estado)")]
```

## Funcionalidades por Área

| Funcionalidade | Ator | Prioridade | Complexidade |
|---|---|---|---|
| Mascote Vaca (`idle`, `thinking`, `win`, `celebrate`) | Consumidor | Alta | M |
| Textos e selos atualizados (`compensa mais!`, `Melhor economia`, `Melhor`, `★ MELHOR PREÇO`) | Consumidor | Alta | P |
| Carrossel em elipse pontilhada com cards `124px` | Consumidor | Alta | M |
| Segmented control de unidade e folha | Consumidor | Média | P |
| Remoção de qualquer produto (`rows.length > 2`) com toast `Desfazer` | Consumidor | Média | P |
| Modal `skipAsk` (`Calcular sem {skipNames}?`) | Consumidor | Média | P |

## Viabilidade

- [x] A solução resolve o problema declarado
- [x] Não duplica funcionalidade já existente no sistema
- [x] Stack tecnológica disponível ou definida
- [x] Escopo é delimitável (sem feature creep)
- [x] Estimativa de esforço é aceitável para o valor entregue

## Riscos Iniciais

| Risco | Probabilidade | Impacto | Mitigação |
|---|---|---|---|
| Regressão em testes unitários ou E2E que validam textos antigos (`VENCEU`, `EMPATADO`) | Alta | Médio | Atualizar asserções nos testes unitários e E2E e rodar a suíte completa em Docker |
| Desenho Skia/MAUI Graphics da vaca desalinhado em diferentes densidades de tela | Média | Médio | Usar `viewBox` proporcional (`0 0 120 130` e `-14 -14 148 158`) e validar visualmente no emulador Android |

## Fora de Escopo

- Alteração dos 4 temas existentes (`Lavanda`, `Lavanda + laranja`, `Vivo`, `Terracota`).
- Integração com câmera / OCR.
- Habilitação de Native AOT (tratada na change `c20261213020304-habilitar-native-aot`).
