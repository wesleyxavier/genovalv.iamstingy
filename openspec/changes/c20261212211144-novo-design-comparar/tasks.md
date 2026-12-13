# Tasks — Novo Design da Tela Comparar (`c20261212211144-novo-design-comparar`)

> **Regra:** Todo `git commit`, `git push` e criação de PR exige autorização explícita (`sim`) do usuário.

## 0. Branch

- [x] 0.1 Criar worktree `worktrees/c20261212211144-novo-design-comparar` na branch `feature/novo-design-comparar` a partir de `develop` e validar com `git worktree list`

---

## 1. Fontes e Sistema de 4 Temas Dinâmicos

- [x] 1.1 Adicionar fontes TTF `Baloo 2` (700, 800) e `Nunito` (600, 700, 800) em `src/MaoDeVaca.App/Resources/Fonts/` e registrá-las como `MauiFont` em `MaoDeVaca.App.csproj` e `MauiProgram.cs`
- [x] 1.2 Implementar `ThemePalette` e `ThemeService` com os 4 temas exatos do protótipo (`Lavanda`, `Lavanda + laranja`, `Vivo` com gradiente, `Terracota`) e chaves `DynamicResource` em `Resources/Styles/`
- [x] 1.3 Atualizar `AppThemeMode` / persistência SQLite (`SqliteStateRepository`) para salvar/restaurar os 4 temas (`lav`, `lar`, `viv`, `ter`), mapeando valores legados para `lav`
- [x] 1.4 Verificar vulnerabilidades (`dotnet list package --vulnerable`) e atualizar `SQLitePCLRaw.*` / `sqlite-net-pcl` em `src/MaoDeVaca.Infrastructure/MaoDeVaca.Infrastructure.csproj` para a versão mais recente sem vulnerabilidades
- [x] 1.5 **Commit + push do grupo 1** (somente após autorização explícita)

---

## 2. Domínio, Application e ViewModels para o Novo Fluxo

- [x] 2.1 Adicionar unidade `dúzia` (fator `12`) em `Unidade` mantendo aritmética decimal exata (RN09) e compatibilidade com estado persistido
- [x] 2.2 Atualizar `ComparatorViewModel` e `ProductCardViewModel` para suportar: campo ativo (`price`, `qty`, `rolls`), comando `PressKeyCommand`, navegação circular (`PrevItemCommand`/`NextItemCommand`/`PickItemCommand`), roleta (`IsCalculating`, `IsResultRevealed`, `ShowCelebrateModal`), aviso de incompletos (`ShowSkipIncompleteModal`, `SkipIncompleteNames`, `ConfirmSkipIncompleteCommand`), balão dinâmico e estado do avatar (`mIdle`/`mThink`/`mWin`), `ShowThemeModal`, `ShowClearConfirmModal` e `Toast` com `Desfazer` (5 s)
- [x] 2.3 **Commit + push do grupo 2** (somente após autorização explícita)

---

## 3. Reconstrução da UI da Tela `Comparar` em `.NET MAUI`

- [x] 3.1 Construir fundo com 2 blobs circulares e `GraphicsView` (`WatermarkDrawable`) reproduzindo o padrão SVG rotacionado `-14°`
- [x] 3.2 Construir cabeçalho (`Mão de Vaca` em `Baloo 2` + botão paleta `44x44`) e seção do avatar SVG com 3 expressões (`mIdle`, `mThink`, `mWin`) + balão de fala animado (`pop`)
- [x] 3.3 Construir carrossel circular de produtos em `AbsoluteLayout` (`116px`) com `ProductCardView.xaml` (coroa SVG, preço normalizado, barra de eficiência, badge `VENCEU`/`EMPATADO`/`+X,X%`), setas `<`/`>`, botão `+` e botão `×`
- [x] 3.4 Construir visor escuro (`PREÇO · X`, `QUANT.`/`M/ROLO`/`COMPR. · X`, `ROLOS · X` no modo `Papel`), faixa de chips de unidade/folha + `Limpar tudo`, e teclado numérico `4x4` com `Baloo 2` e sombra inferior
- [x] 3.5 Construir cupom resumo monoespaçado (`** CUPOM MÃO DE VACA **`) e barra inferior fixa de 5 abas com ícones SVG (`Peso`, `Líquido`, `Unidade`, `Papel`, `Compr.`)
- [x] 3.6 Construir modais e overlays: `ThemeModal` (4 swatches), `ClearConfirmModal`, `SkipIncompleteModal`, `CalculatingOverlay` (roda girando + `...`), `CelebrateModal` (14 confetes, avatar comemorando com estrelas, economia em `R$` e `%`), e `TopToast` com `Desfazer`
- [x] 3.7 **Commit + push do grupo 3** (somente após autorização explícita)

---

## 4. Testes (Unitários e E2E em Docker)

- [x] 4.1 Atualizar e ampliar `MaoDeVaca.UnitTests` cobrindo teclado próprio, `dúzia`, roleta/revelação tardia, aviso de incompletos e persistência dos 4 temas; executar em Docker (`dotnet test tests/MaoDeVaca.UnitTests/MaoDeVaca.UnitTests.csproj`)
- [x] 4.2 Atualizar `MaoDeVaca.E2ETests` para os novos `AutomationId` e fluxo com teclado próprio/modais; executar no emulador Android em Docker
- [x] 4.3 **Commit + push do grupo 4** (somente após autorização explícita)

---

## 5. Pré-PR e Final (PR)

- [x] 5.1 Atualizar `README.md`, `AGENTS.md` (se aplicável) e registrar decisões/achados no `MemoryGraph`
- [x] 5.2 Executar `git fetch` e `git merge origin/develop` na branch `feature/novo-design-comparar`, resolver eventuais conflitos e re-executar os testes em Docker
- [x] 5.3 **Commit final + push + criar PR** de `feature/novo-design-comparar` para `develop` (somente após autorização explícita)
