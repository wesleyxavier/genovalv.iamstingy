# Tasks

## 0. Branch

- [x] 0.1 **Criar worktree e branch `feature/atualizar-design-comparar` a partir de `develop`**

---

## 1. Mascote Vaca (`AvatarView` e Celebração)

- [x] 1.1 **Substituir desenho do avatar humano pelo mascote Vaca em `src/MaoDeVaca.App/Views/AvatarView.xaml.cs`**
- [x] 1.2 **Atualizar o modal de comemoração em `src/MaoDeVaca.App/MainPage.xaml` e `src/MaoDeVaca.App/MainPage.xaml.cs`**

---

## 2. ViewModel, Textos, Remoção com Desfazer e `skipAsk`

- [x] 2.1 **Atualizar textos e selos em `src/MaoDeVaca.Presentation/ViewModels/ComparatorViewModel.cs` e `ProductCardViewModel.cs`**
- [x] 2.2 **Liberar remoção individual para qualquer item (`Cards.Count > 2`) com toast `Desfazer` (`3 s`) em `ComparatorViewModel.cs`**
- [x] 2.3 **Garantir/validar fluxo `skipAsk` (`Calcular sem {SkipNames}?`) em `ComparatorViewModel.cs` e `MainPage.xaml`**

---

## 3. Carrossel em Elipse, Segmented Control, Inputs Nativos, Botão `Comparar`, Swipe e Layout v4

- [x] 3.1 **Atualizar carrossel em `src/MaoDeVaca.App/MainPage.xaml`, `MainPage.xaml.cs` e `Views/ProductCardView.xaml`**
- [x] 3.2 **Converter seletor de unidade/folha em segmented control em `src/MaoDeVaca.App/MainPage.xaml`**
- [x] 3.3 **Substituir teclado numérico customizado por inputs nativos (`Entry`) no visor + botão `Comparar` + texto `"Toque em Comparar para girar a roleta."`**
- [x] 3.4 **Adicionar gesto de swipe horizontal no carrossel (`SwipeGestureRecognizer`)**
- [x] 3.5 **Mover Vaca para o cabeçalho ao lado de `Mão de Vaca` + balão em largura total abaixo**
- [x] 3.6 **Ampliar carrossel proporcionalmente (~1,2x por dimensões reais, sem `zoom`)**
- [x] 3.7 **Atualizar visor para pílulas claras (`#FFFAF1`, `CornerRadius="20"`, borda `2px`, label acima e unidade fora à direita)**
- [x] 3.8 **Manter exclusivamente o tema `MVP laranja` (remover os outros 4 temas)**

---

## 4. Testes (Unitários, Native AOT Publish e E2E em Docker)

- [x] 4.1 **Atualizar testes unitários e E2E para layout v4 e tema único `MVP laranja`**
- [x] 4.2 **Executar `MaoDeVaca.UnitTests` em Docker e confirmar 100% de aprovação**
- [x] 4.3 **Gerar APK `android-x64` com `dotnet publish` Native AOT em Docker e executar `MaoDeVaca.E2ETests` no `android-emulator`**

---

## 5. Pré-PR e Final (PR)

- [ ] 5.1 **Atualizar `README.md`, `AGENTS.md` (se aplicável) e `MemoryGraph`**
- [ ] 5.2 **Executar `git fetch` e `git merge origin/develop` na branch `feature/atualizar-design-comparar` e re-executar testes**
- [x] 5.3 **Commit final, `git push` e criação de PR para `develop`**
