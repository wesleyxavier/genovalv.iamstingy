## Why

O protótipo de design da tela Comparar foi atualizado em `Mão de Vaca — tela Comparar (1).html` com o mascote oficial da Vaca, carrossel em elipse pontilhada, segmented control de unidades, textos/selos revisados, remoção com `Desfazer` para qualquer produto (quando há mais de 2) e confirmação para produtos incompletos (`skipAsk`). Esta mudança alinha o app `.NET MAUI` ao protótipo final.

## What Changes

- **Mascote Vaca (`AvatarView`):** Substitui o avatar humano pela Vaca (`idle` com 3 cédulas verdes, `thinking` com moeda dourada e bolhas de pensamento, `win` com patinhas erguidas e `celebrate` com vaca inteira, estrelas douradas e animação `bounce`).
- **Textos e Selos:** Atualiza balão vencedor para `"{winnerName} compensa mais!"`, título do modal de celebração para `"Melhor economia: {winnerName}"`, pills dos cards para `"Melhor"` / `"Empate"` e selo do cupom para `"★ MELHOR PREÇO"`.
- **Carrossel em Elipse:** Adiciona elipse pontilhada de fundo (`stroke-dasharray 3 7`), aumenta a largura dos cards para `124px` e ajusta escala/opacidade/posição vertical ao longo da curva elíptica.
- **Segmented Control de Unidade/Folha:** Substitui os botões soltos por barra arredondada (`var(--track)`) com botões de largura igual e opção ativa em `var(--acc)`.
- **Remoção com Desfazer e `skipAsk`:** Libera remoção individual para qualquer produto quando `rows.length > 2` com toast `Desfazer`, e adiciona o modal `"Calcular sem {skipNames}?"` ao confirmar comparação com itens incompletos (tendo ao menos 2 completos).

## Capabilities

### New Capabilities
<!-- Nenhuma nova capability isolada; todas as alterações evoluem a tela Comparar. -->

### Modified Capabilities
- `novo-design-comparar`: Atualiza mascote para Vaca, textos/selos de vitória, carrossel em elipse com cards `124px`, segmented control de unidades/folha, remoção individual com `Desfazer` quando `rows.length > 2` e modal `skipAsk`.

## Impact

- `src/MaoDeVaca.App/Views/AvatarView.xaml.cs` (e celebração em `MainPage.xaml` / `MainPage.xaml.cs`)
- `src/MaoDeVaca.App/MainPage.xaml`, `src/MaoDeVaca.App/MainPage.xaml.cs`, `src/MaoDeVaca.App/Views/ProductCardView.xaml`
- `src/MaoDeVaca.Presentation/ViewModels/ComparatorViewModel.cs` e `ProductCardViewModel.cs`
- `tests/MaoDeVaca.UnitTests` e `tests/MaoDeVaca.E2ETests`
