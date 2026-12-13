# Concept — Novo Design da Tela Comparar (Mão de Vaca)

## Visão

**Problema:** A tela `Comparar` atual usa layout padrão do `.NET MAUI`, sem identidade visual, sem o carrossel circular, sem teclado numérico integrado, sem cupom resumo e sem os fluxos visuais de roleta e comemoração definidos no novo design.
**Solução:** Reconstruir a tela `Comparar` do zero em `.NET MAUI` fielmente ao protótipo `Mão de Vaca — mercado + duelo`, com 4 temas dinâmicos, fontes `Baloo 2` e `Nunito`, marca d'água SVG, avatar do usuário com 3 expressões, carrossel circular, visor escuro, teclado numérico próprio, cupom monoespaçado, 5 abas inferiores, roleta de 1,5 s, modal de comemoração com confete e toast com `Desfazer` (sem câmera/OCR por enquanto).
**Usuários-alvo:** Consumidores em supermercados e atacarejos que comparam embalagens rapidamente no celular, offline e sem fricção.

## Mapa Funcional

```mermaid
mindmap
  root((Mão de Vaca - Tela Comparar))
    Comparação de Preços
      Tipos de Comparação
        Peso (g, kg)
        Líquido (ml, L)
        Unidade (un, dúzia)
        Papel (rolos, m/rolo, simples/dupla)
        Comprimento (cm, m)
      Carrossel de Produtos
        De 2 a 20 cartões (A até T)
        Navegação circular (setas e toque)
        Adicionar (+) e remover (× a partir do 3º)
      Entrada de Dados
        Visor escuro (Preço, Quantidade, Rolos)
        Chips de unidade ou folha
        Teclado numérico próprio (0-9, vírgula, apagar, C, OK)
      Cálculo e Resultado
        Aviso para produtos incompletos (Calcular sem)
        Roleta Calculando (1,5 s)
        Ranking visual (coroa, barra de progresso, VENCEU/EMPATADO/+X%)
        Cupom resumo (MELHOR e diferenças)
        Modal de comemoração com confete e economia
    Identidade Visual e UX
      Temas Dinâmicos
        Lavanda (padrão)
        Lavanda + laranja
        Vivo
        Terracota
        Persistência local do tema
      Avatar e Balão de Fala
        Estado ocioso (mIdle)
        Estado pensando (mThink)
        Estado vencedor (mWin)
        Balão dinâmico de orientação
      Limpeza e Recuperação
        Botão Limpar tudo
        Modal de confirmação
        Toast com Desfazer por 5 s
```

## Jornadas de Usuário

```mermaid
flowchart TD
    A([Ator: Consumidor]) --> B[Abre direto na tela Comparar]
    B --> C[Escolhe tipo na barra inferior]
    C --> D[Preenche preço, quantidade/rolos e unidade pelo teclado próprio]
    D --> E{Menos de 2 completos?}
    E -->|Sim| F[Exibe toast para preencher 2 produtos]
    E -->|Não| G{Há produto incompleto?}
    G -->|Sim| H[Modal: Calcular sem produto vazio?]
    H -->|Voltar| D
    H -->|Calcular sem| I[Remove vazios e gira roleta 1,5 s]
    G -->|Não| I
    I --> J[Modal de comemoração com economia]
    J --> K[Exibe vencedor no carrossel e no cupom]
    K --> L([Fim])
```

## Arquitetura Macro

```mermaid
graph LR
    U([Consumidor]) --> UI[MaoDeVaca.App - MainPage / Views / Temas]
    UI --> VM[MaoDeVaca.Presentation - ComparatorViewModel]
    VM --> APP[MaoDeVaca.Application - Casos de Uso]
    APP --> DOM[MaoDeVaca.Domain - Regras RN01-RN10]
    APP --> INFRA[MaoDeVaca.Infrastructure - SQLite / Preferences]
```

## Funcionalidades por Área

| Funcionalidade | Ator | Prioridade | Complexidade |
|---|---|---|---|
| 4 temas dinâmicos com persistência | Consumidor | Alta | M |
| Marca d'água SVG e blobs de fundo | Consumidor | Média | M |
| Avatar SVG com 3 expressões e balão dinâmico | Consumidor | Alta | M |
| Carrossel circular (2 a 20 cartões) com coroa e barra | Consumidor | Alta | G |
| Visor escuro (Preço, Quantidade, Rolos) e chips | Consumidor | Alta | M |
| Teclado numérico próprio (0-9, vírgula, apagar, C, OK) | Consumidor | Alta | M |
| Cupom resumo monoespaçado | Consumidor | Alta | M |
| Barra inferior com 5 tipos (inclui Compr.) | Consumidor | Alta | M |
| Roleta de cálculo (1,5 s) + modal de comemoração com confete | Consumidor | Alta | G |
| Modais de confirmação (Limpar tudo / Calcular sem) e toast Desfazer | Consumidor | Alta | M |

## Viabilidade

- [x] A solução resolve o problema declarado
- [x] Não duplica funcionalidade já existente no sistema
- [x] Stack tecnológica disponível ou definida (.NET 11 MAUI + SkiaSharp/Shapes/Graphics)
- [x] Escopo é delimitável (sem câmera/OCR por enquanto)
- [x] Estimativa de esforço é aceitável para o valor entregue

## Riscos Iniciais

| Risco | Probabilidade | Impacto | Mitigação |
|---|---|---|---|
| Fidelidade de SVG complexo e animações CSS no Android MAUI | Média | Alto | Usar `Microsoft.Maui.Controls.Shapes` / `SkiaSharp` ou `GraphicsView` com paths exatos do protótipo e testes visuais no emulador Android |
| Quebra de testes E2E por remoção do teclado nativo e alteração de `AutomationId` | Alta | Médio | Manter/documentar `AutomationId` consistentes e atualizar `MaoDeVaca.E2ETests` na change |
| Adição do tipo `Comprimento` (`cm`, `m`) exigir ajuste no domínio/regras | Baixa | Médio | Adicionar `ComparisonType.Length` isolado seguindo exatamente o padrão de `Weight`/`Liquid` (RN01/RN09) |

## Fora de Escopo

- Câmera e leitura por OCR local (ficam para uma change futura).
- Listas de compras, histórico, minha compra e anúncios.
- Modo escuro separado (o protótipo define 4 temas completos).
