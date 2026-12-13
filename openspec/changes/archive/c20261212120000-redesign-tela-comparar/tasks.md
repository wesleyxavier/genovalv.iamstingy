# Tasks

Cada `git commit`, `git push`, PR, merge, tag e release exige `sim` explícito.

## 0. Branch

- [x] 0.1 Criar o worktree `worktrees/c20261212120000-redesign-tela-comparar` na branch `feature/redesign-tela-comparar`, a partir de `develop`; verificar com `git worktree list`

## 1. Fontes e Recursos

- [ ] 1.1 Adicionar `Baloo 2` (weights 700, 800) e `Nunito` (weights 600, 700, 800) como `MauiFont` no `MaoDeVaca.App.csproj`; verificar com `dotnet build`
- [ ] 1.2 Baixar as fontes do Google Fonts e colocar em `Resources/Fonts/`; verificar com `Get-ChildItem Resources/Fonts/`

## 2. Sistema de Temas

- [ ] 2.1 Criar `Resources/Styles/Themes.xaml` com os 4 temas (Lavanda, Lavanda+Laranja, Vivo, Terracota) definindo ~50 `StaticResource`; verificar com `dotnet build`
- [ ] 2.2 Atualizar `App.xaml` para carregar `Themes.xaml`; verificar com `dotnet build`
- [ ] 2.3 Implementar troca de tema via `Preferences.Default` no `ComparatorViewModel`; verificar com teste unitário
- [ ] 2.4 Verificar que todos os `StaticResource` existentes são mapeados para as novas variáveis de tema

## 3. Mascote SVG e Header

- [ ] 3.1 Adicionar SVG do porco como `FontImageSource` ou `ImageSource` embutido no XAML; verificar renderização
- [ ] 3.2 Implementar 3 estados do mascote (idle/think/win) com `IsVisible` binding; verificar troca de estado
- [ ] 3.3 Implementar speech bubble com título e texto dinâmicos e animação `pop`; verificar animação
- [ ] 3.4 Reestruturar o header para: brand name + botão tema (sem "Limpar Tudo" no header)

## 4. Product Cards Redesign

- [ ] 4.1 Reescrever `ProductCardView.xaml` com layout: nome + coroa, texto por-unidade, barra de progresso, badge; verificar renderização
- [ ] 4.2 Implementar barra de progresso com track e fill condicional (verde/vermelho); verificar cores
- [ ] 4.3 Implementar coroa SVG do vencedor; verificar renderização
- [ ] 4.4 Implementar estilos de card: vencedor (borda win + bg winBg), ativo (borda ink), normal (borda line); verificar transições
- [ ] 4.5 Adicionar botões prev/next/circle +/-/× ao redor dos cards; verificar posicionamento
- [ ] 4.6 Implementar animação `ring` na transição de card ativo; verificar animação

## 5. Visor Escuro

- [ ] 5.1 Implementar visor com dois botões grandes (Preço e Quantidade) com fundo escuro; verificar layout
- [ ] 5.2 Implementar label superior e valor grande em Baloo 2; verificar tipografia
- [ ] 5.3 Implementar borda accent no botão ativo; verificar cor
- [ ] 5.4 Implementar terceiro botão "Rolos" para modo papel; verificar `IsVisible`

## 6. Seção de Unidade

- [ ] 6.1 Implementar label de unidade à esquerda; verificar texto
- [ ] 6.2 Implementar botões de unidade (chip style); verificar seleção
- [ ] 6.3 Implementar botão "Limpar tudo" com ícone de lixeira à direita; verificar ícone

## 7. Teclado Numérico

- [ ] 7.1 Implementar grid 4 colunas com teclas 7 8 9 / 4 5 6 / 1 2 3 / 0 C < OK; verificar layout
- [ ] 7.2 Implementar tecla OK com grid-column span 2 e cor de destaque; verificar estilo
- [ ] 7.3 Implementar teclas C e < com background alternativo; verificar estilo
- [ ] 7.4 Implementar sombra inferior em cada tecla; verificar aparência
- [ ] 7.5 Conectar teclas ao `ComparatorViewModel.Press()` existente; verificar digitação

## 8. Cupom/Recibo

- [ ] 8.1 Implementar container amarelado com border-radius superior e sombra; verificar estilo
- [ ] 8.2 Implementar cabeçalho "** CUPOM MÃO DE VACA **" com tracejado; verificar texto
- [ ] 8.3 Implementar linha por produto com letra, texto por-unidade, badge MELHOR ou diff %; verificar layout
- [ ] 8.4 Implementar scroll vertical; verificar rolagem

## 9. Navegação Inferior

- [ ] 9.1 Implementar grid 5 colunas com abas Peso/Líquido/Unidade/Papel/Compr.; verificar layout
- [ ] 9.2 Adicionar ícones SVG para cada tipo de comparação; verificar ícones
- [ ] 9.3 Implementar estilo ativo (background claro, texto escuro); verificar seleção
- [ ] 9.4 Conectar abas ao `ComparatorViewModel` existente; verificar troca de tipo

## 10. Modais

- [ ] 10.1 Implementar modal de celebração com overlay, confetti (13 elementos), porco animado, resultado; verificar animações
- [ ] 10.2 Implementar modal de seletor de tema com 4 swatches; verificar seleção
- [ ] 10.3 Implementar modal de cálculo com spinner SVG; verificar animação spin
- [ ] 10.4 Implementar modais de confirmação (limpar/calcular sem); verificar botões
- [ ] 10.5 Implementar toast com mensagem e botão desfazer; verificar auto-dismiss

## 11. Animações

- [ ] 11.1 Implementar animação `pop` (scale 0.94 → 1.04 → 1); verificar com `AnimatedVisualView` ou `Storyboard`
- [ ] 11.2 Implementar animação `bounce` (translateY + rotate); verificar com `Storyboard`
- [ ] 11.3 Implementar `press:active` (translateY 2px); verificar com `VisualStateManager`
- [ ] 11.4 Implementar `prefers-reduced-motion` (desliga animações); verificar com `DeviceInfo`
- [ ] 11.5 Implementar animação `spin` no spinner; verificar com `Storyboard`
- [ ] 11.6 Implementar animação `blink` nos dots; verificar com `Storyboard`

## 12. Integração e Limpeza

- [ ] 12.1 Remover botão "Limpar Tudo" do header (mover para seção de unidade); verificar layout
- [ ] 12.2 Remover layout antigo de type options do header (mover para navegação inferior); verificar layout
- [ ] 12.3 Remover botão "Adicionar produto" antigo (integrar como botão + circular); verificar layout
- [ ] 12.4 Remover snackbar antigo (substituir por toast); verificar comportamento
- [ ] 12.5 Verificar que todos os `AutomationId` existentes ainda existem (ou atualizar testes E2E)

## 13. Testes

- [ ] 13.1 Executar testes unitários em Docker; verificar aprovação
- [ ] 13.2 Executar build APK Release arm64 em Docker; verificar geração do APK
- [ ] 13.3 Executar build APK Release x64 em Docker; verificar geração do APK
- [ ] 13.4 Executar testes E2E no emulador; verificar aprovação (ajustar seletores se necessário)
- [ ] 13.5 Verificar que o app abre e exibe o novo design no emulador

## 14. Documentação

- [ ] 14.1 Atualizar `README.md` com nota sobre o redesign; verificar leitura
- [ ] 14.2 Atualizar `CHANGELOG.md` com a mudança de design; verificar entrada
- [ ] 14.3 Registrar decisão no `MemoryGraph`; verificar com `memorygraph search`

## 15. Pré-PR

- [ ] 15.1 Executar `git fetch` e `git merge origin/develop`; verificar merge sem conflitos
- [ ] 15.2 Repetir testes unitários, builds e E2E após merge; verificar aprovação
- [ ] 15.3 Executar `graphify update .`; verificar reconstrução do grafo

## 16. PR

- [ ] 16.1 Fazer `git commit` final, `git push` e criar PR → `develop`, com autorização

## Workflow follow-up

- Fazer merge do PR, arquivar a change e remover o worktree.
