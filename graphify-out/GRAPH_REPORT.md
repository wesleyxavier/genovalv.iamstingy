# Graph Report - c20261213120936-atualizar-design-comparar  (2026-12-14)

## Corpus Check
- 173 files · ~88,943 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 1573 nodes · 2431 edges · 126 communities (118 shown, 8 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 196 edges (avg confidence: 0.8)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `07e2a5ad`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Mão de Vaca (genovalv.iamstingy) — Instruções para Agentes de IA
- SKILL.md
- Answers to common questions
- SKILL.md
- Answers to common questions
- Mão de Vaca (genovalv.iamstingy)
- ComparatorViewModel
- MaoDeVaca.UnitTests.csproj
- where-things-stand.md
- where-things-stand.md
- MaoDeVaca.App
- ComparatorSession
- AppiumSessionFixture
- InMemoryStateRepository
- MaoDeVaca.UnitTests.Domain
- .Format
- ContentView
- ADDED Requirements
- Proposal
- MaoDeVaca.E2ETests.csproj
- Tasks
- Design
- ProductCardViewModelTests
- Colors.xaml
- Design
- ContentPage
- ADDED Requirements
- ProductCardViewModelTests
- Proposal
- Tasks
- App
- .Compare
- DecimalInputHelper
- ADDED Requirements
- .Format
- Proposal
- Tasks
- ComparisonTypeCatalog.cs
- Design
- DomainEnumsTests
- ADDED Requirements
- Tasks
- .Get_ShouldReturnExpectedLabelDefaultUnitAndUnitOptions
- Design
- Tasks
- Design
- Proposal
- ADDED Requirements
- Tasks
- Design
- Tasks
- Design
- MaoDeVaca.Application.Abstractions
- MaoDeVaca.Domain
- MaoDeVaca.App
- .CreateMauiApp
- Proposal
- ADDED Requirements
- Tasks
- Design
- ComparisonConstantsTests.cs
- DependencyInjection
- App
- Proposal
- ADDED Requirements
- Tasks
- Design
- ComparisonType
- PaperMode
- App
- Design
- Proposal
- Tasks
- Proposal
- Tasks
- CostModels.cs
- Componentes
- Requirements
- Tasks
- Requirements
- .CreateMauiApp
- Proposal
- ADDED Requirements
- EnumEqualsConverter
- Decisions
- Concept — Novo Design da Tela Comparar (Mão de Vaca)
- MoneyInputHelper
- Tela Comparar (`MainPage`)
- .RunRouletteAsync
- Proposal — Novo Design da Tela Comparar
- Tasks — Novo Design da Tela Comparar (`c20261212211144-novo-design-comparar`)
- MODIFIED Requirements
- MODIFIED Requirements
- MODIFIED Requirements
- MODIFIED Requirements
- ComparisonConstants
- CarouselHost
- CelebrateAvatar
- RouletteWheel
- CostRuleRegistry.cs
- WatermarkView
- Requirement: Ranking instantâneo sem reordenação de cartões e diferença percentual
- MODIFIED Requirements
- MODIFIED Requirements
- CardStatus.cs
- ComparisonType
- MoneyInputHelper
- .SyncFromSession
- concept.md
- Tasks
- Tela Comparar
- proposal.md
- .ForMode
- design.md
- ComparisonConstantsTests.cs

## God Nodes (most connected - your core abstractions)
1. `ContentPage` - 76 edges
2. `ComparatorViewModel` - 60 edges
3. `MainPage` - 33 edges
4. `ComparatorSession` - 32 edges
5. `MaoDeVaca.Domain.Enums` - 31 edges
6. `ComparatorSessionTests` - 31 edges
7. `ProductInput` - 27 edges
8. `ComparisonType` - 27 edges
9. `AppiumSessionFixture` - 26 edges
10. `IComparatorSession` - 24 edges

## Surprising Connections (you probably didn't know these)
- `FakeUndoTimer` --implements--> `IUndoTimer`  [EXTRACTED]
  tests/MaoDeVaca.UnitTests/Application/ComparatorSessionTests.cs → src/MaoDeVaca.Application/Abstractions/IUndoTimer.cs
- `FakeViewModelUndoTimer` --implements--> `IUndoTimer`  [EXTRACTED]
  tests/MaoDeVaca.UnitTests/Presentation/ComparatorViewModelTests.cs → src/MaoDeVaca.Application/Abstractions/IUndoTimer.cs
- `App` --inherits--> `Application`  [EXTRACTED]
  src/MaoDeVaca.App/App.xaml.cs → src/MaoDeVaca.App/App.xaml
- `App` --references--> `IComparatorSession`  [EXTRACTED]
  src/MaoDeVaca.App/App.xaml.cs → src/MaoDeVaca.Application/Sessions/IComparatorSession.cs
- `MainPage` --references--> `WatermarkDrawable`  [EXTRACTED]
  src/MaoDeVaca.App/MainPage.xaml.cs → src/MaoDeVaca.App/Drawables/WatermarkDrawable.cs

## Import Cycles
- None detected.

## Communities (126 total, 8 thin omitted)

### Community 0 - "Mão de Vaca (genovalv.iamstingy) — Instruções para Agentes de IA"
Cohesion: 0.06
Nodes (28): Comandos, Como rodar o E2E, Convenções, Delegation Rule (For Parent Agent), Fluxo de especificação, Mão de Vaca (genovalv.iamstingy) — Instruções para Agentes de IA, Propósito, ⛔ REGRA ABSOLUTA DE TRIAGEM E DESENVOLVIMENTO (+20 more)

### Community 1 - "SKILL.md"
Cohesion: 0.17
Nodes (11): Check for context, Ending Discovery, Guardrails, Handling Different Entry Points, OpenSpec Awareness, Planning a Change, The Stance, What You Don't Have To Do (+3 more)

### Community 2 - "Answers to common questions"
Cohesion: 0.25
Nodes (7): Answers to common questions, Checking things, Set up checks and actions, Setting things up, Something is wrong, Stores, Where things live

### Community 3 - "SKILL.md"
Cohesion: 0.17
Nodes (11): Check for context, Ending Discovery, Guardrails, Handling Different Entry Points, OpenSpec Awareness, Planning a Change, The Stance, What You Don't Have To Do (+3 more)

### Community 4 - "Answers to common questions"
Cohesion: 0.25
Nodes (7): Answers to common questions, Checking things, Set up checks and actions, Setting things up, Something is wrong, Stores, Where things live

### Community 5 - "Mão de Vaca (genovalv.iamstingy)"
Cohesion: 0.23
Nodes (5): MaoDeVaca.Domain.Entities, MaoDeVaca.UnitTests.Domain, MaoDeVaca.Domain.Formatting, MaoDeVaca.Domain.Comparison, MeasureUnit

### Community 6 - "ComparatorViewModel"
Cohesion: 0.14
Nodes (10): bool, CancellationTokenSource, int, IReadOnlyList, ObservableCollection, RelayCommand, string, TimeSpan (+2 more)

### Community 7 - "MaoDeVaca.UnitTests.csproj"
Cohesion: 0.06
Nodes (32): net11.0-android37, Appium.WebDriver (9.1.0), coverlet.collector (6.0.4), Microsoft.Extensions.DependencyInjection (11.0.1), Microsoft.Extensions.Logging.Debug (11.0.0), Microsoft.Maui.Controls ($(MauiVersion)), Moq (4.21.0), sqlite-net-pcl (1.11.285) (+24 more)

### Community 20 - "MaoDeVaca.App"
Cohesion: 0.12
Nodes (13): IEnumerable, NumberFormatInfo, IReadOnlyList, string, ComparisonEngine, CostFormatter, Fact, int (+5 more)

### Community 21 - "ComparatorSession"
Cohesion: 0.07
Nodes (20): ClearSnapshot, Mock, IReadOnlyList, IStateRepository, int, IReadOnlyList, List, TimeSpan (+12 more)

### Community 22 - "AppiumSessionFixture"
Cohesion: 0.10
Nodes (19): AndroidDriver, AppiumElement, MaoDeVaca.E2ETests, IClassFixture, string, TimeSpan, AppiumSessionFixture, Fact (+11 more)

### Community 23 - "InMemoryStateRepository"
Cohesion: 0.17
Nodes (11): comparison-type-selection Specification, Purpose, Requirement: Adaptação de unidades e campos conforme o tipo selecionado, Requirement: Exibição e seleção dos cinco tipos de comparação, Requirement: Preservação de preço e limpeza de medidas ao trocar de tipo, Requirements, Scenario: Alternar para Líquido e depois Unidade e Comprimento, Scenario: Alternar para Papel higiênico (+3 more)

### Community 24 - "MaoDeVaca.UnitTests.Domain"
Cohesion: 0.27
Nodes (5): MaoDeVaca.Domain.Helpers, ComparisonHelpers, InlineData, Theory, ComparisonHelpersTests

### Community 25 - ".Format"
Cohesion: 0.09
Nodes (19): Action, TimeSpan, IUndoTimer, Action, bool, CancellationTokenSource, object, Task (+11 more)

### Community 26 - "ContentView"
Cohesion: 0.10
Nodes (20): CardBadgeText, CardLabelAutomationId, CardPrimaryCostAutomationId, CardVerdictAutomationId, IsActiveCard, ShortName, ShowCrown, ShowWinVisual (+12 more)

### Community 27 - "ADDED Requirements"
Cohesion: 0.17
Nodes (11): card-management Specification, Purpose, Requirement: Adição de cartões até o limite máximo, Requirement: Inicialização com quantidade mínima de cartões, Requirement: Remoção segura mantendo mínimo de 2 cartões, Requirements, Scenario: Abertura inicial da tela de comparação, Scenario: Adicionar terceiro cartão (+3 more)

### Community 28 - "Proposal"
Cohesion: 0.20
Nodes (9): ADDED Requirements, Requirement: Adição de cartões até o limite máximo, Requirement: Inicialização com quantidade mínima de cartões, Requirement: Remoção segura mantendo mínimo de 2 cartões, Scenario: Abertura inicial da tela de comparação, Scenario: Adicionar terceiro cartão, Scenario: Atingir o limite máximo de 20 cartões, Scenario: Impedir remoção abaixo do mínimo (+1 more)

### Community 29 - "MaoDeVaca.E2ETests.csproj"
Cohesion: 0.14
Nodes (13): price-comparison-ranking Specification, Purpose, Requirement: Cartões incompletos fora do ranking e verificação de compatibilidade, Requirement: Digitação estável nos campos numéricos, Requirement: Normalização em unidade-base e custo secundário com aritmética decimal exata, Requirement: Ranking instantâneo sem reordenação de cartões e diferença percentual, Requirements, Scenario: Apenas um cartão completo ou um cartão incompleto entre três (+5 more)

### Community 30 - "Tasks"
Cohesion: 0.18
Nodes (3): Fact, Task, ComparatorViewModelTests

### Community 31 - "Design"
Cohesion: 0.25
Nodes (7): Capabilities, Impact, Modified Capabilities, New Capabilities, Proposal, What Changes, Why

### Community 32 - "ProductCardViewModelTests"
Cohesion: 0.29
Nodes (6): 0. Branch, 1. Scaffold Clean Architecture e TDD de Domínio/Aplicação, 2. Interface MAUI MVVM (UC01) e Testes Unitários de ViewModel, 3. Build Android e Testes E2E com Appium (UC01), 4. Pré-PR e Fechamento, Tasks

### Community 33 - "Colors.xaml"
Cohesion: 0.14
Nodes (9): NotifyCollectionChangedEventArgs, CancellationToken, CancellationTokenSource, Dictionary, PropertyChangedEventArgs, TappedEventArgs, Task, MainPage (+1 more)

### Community 34 - "Design"
Cohesion: 0.33
Nodes (5): Context, Decisions, Design, Goals / Non-Goals, Risks / Trade-offs

### Community 35 - "ContentPage"
Cohesion: 0.03
Nodes (62): ActiveCard.IsDupla, ActiveCard.IsSimples, ActiveCard.SetDuplaCommand, ActiveCard.SetSimplesCommand, ActiveCard.UnitOptions, ActiveLetter, ActiveRemovable, ActiveRemoveLabel (+54 more)

### Community 36 - "ADDED Requirements"
Cohesion: 0.20
Nodes (9): ADDED Requirements, Requirement: Adaptação de unidades e campos conforme o tipo selecionado, Requirement: Exibição e seleção dos cinco tipos de comparação, Requirement: Preservação de preço e limpeza de medidas ao trocar de tipo, Scenario: Alternar para Líquido e depois Unidade e Comprimento, Scenario: Alternar para Papel higiênico, Scenario: Estado inicial do seletor de tipos, Scenario: Selecionar novamente o tipo já ativo (+1 more)

### Community 37 - "ProductCardViewModelTests"
Cohesion: 0.13
Nodes (7): int, MoneyInputHelper, InlineData, Theory, MoneyInputHelperTests, Fact, ProductCardViewModelTests

### Community 38 - "Proposal"
Cohesion: 0.25
Nodes (7): Capabilities, Impact, Modified Capabilities, New Capabilities, Proposal, What Changes, Why

### Community 39 - "Tasks"
Cohesion: 0.29
Nodes (6): 0. Branch, 1. Domínio e Aplicação (TDD), 2. Presentation MVVM e UI MAUI (TDD), 3. Build Android e Testes E2E (UC02), 4. Pré-PR e Fechamento, Tasks

### Community 40 - "App"
Cohesion: 0.33
Nodes (5): Context, Decisions, Design, Goals / Non-Goals, Risks / Trade-offs

### Community 41 - ".Compare"
Cohesion: 0.11
Nodes (14): double, Action, bool, decimal, int, ObservableCollection, RelayCommand, string (+6 more)

### Community 42 - "DecimalInputHelper"
Cohesion: 0.06
Nodes (31): GeneratedRegex, Regex, CardResult, ComparisonResult, Cost, CostLine, RuleOptions, IReadOnlyDictionary (+23 more)

### Community 43 - "ADDED Requirements"
Cohesion: 0.20
Nodes (9): ADDED Requirements, Requirement: Cartões incompletos fora do ranking e verificação de compatibilidade, Requirement: Normalização em unidade-base e custo secundário com aritmética decimal exata, Requirement: Ranking instantâneo sem reordenação de cartões e diferença percentual, Scenario: Apenas um cartão completo ou um cartão incompleto entre três, Scenario: Comparar 700 g por R$ 8,33 contra 1 kg por R$ 12,00, Scenario: Comparar comprimento com cm e m, Scenario: Empate abaixo de 1% e limite exato de 1% (+1 more)

### Community 44 - ".Format"
Cohesion: 0.29
Nodes (5): ProductLabelFormatter, Fact, InlineData, Theory, ProductLabelFormatterTests

### Community 45 - "Proposal"
Cohesion: 0.25
Nodes (7): Capabilities, Impact, Modified Capabilities, New Capabilities, Proposal, What Changes, Why

### Community 46 - "Tasks"
Cohesion: 0.29
Nodes (6): 0. Branch, 1. Motor de Cálculo e Ranking no Domínio (TDD), 2. Aplicação, Presentation MVVM e UI MAUI (TDD), 3. Build Android e Testes E2E (UC03), 4. Pré-PR e Fechamento, Tasks

### Community 47 - "ComparisonTypeCatalog.cs"
Cohesion: 0.13
Nodes (15): AppSettingsRecord, IDisposable, SQLiteConnection, Action, bool, int, IReadOnlyList, object (+7 more)

### Community 48 - "Design"
Cohesion: 0.33
Nodes (5): Context, Decisions, Design, Goals / Non-Goals, Risks / Trade-offs

### Community 50 - "ADDED Requirements"
Cohesion: 0.22
Nodes (8): Purpose, Requirement: Alternância entre modo Camada e modo Metro, Requirement: Cálculo de papel higiênico por camada e por metro, Requirements, Scenario: Alternar para modo Metro, Scenario: Comparação clássica simples contra dupla no modo padrão Camada, Scenario: Rolos vazio equivale a 1 rolo, toilet-paper-comparison Specification

### Community 51 - "Tasks"
Cohesion: 0.25
Nodes (7): Capabilities, Impact, Modified Capabilities, New Capabilities, Proposal, What Changes, Why

### Community 52 - ".Get_ShouldReturnExpectedLabelDefaultUnitAndUnitOptions"
Cohesion: 0.25
Nodes (7): Context, Decisions, Design, Evidência, Goals / Non-Goals, Migration Plan, Risks / Trade-offs

### Community 53 - "Design"
Cohesion: 0.29
Nodes (6): ADDED Requirements, Requirement: Alternância entre modo Camada e modo Metro, Requirement: Cálculo de papel higiênico por camada e por metro, Scenario: Alternar para modo Metro, Scenario: Comparação clássica simples contra dupla no modo padrão Camada, Scenario: Rolos vazio equivale a 1 rolo

### Community 54 - "Tasks"
Cohesion: 0.29
Nodes (6): 0. Branch, 1. Regra de Papel Higiênico no Domínio e Aplicação (TDD), 2. Presentation MVVM e UI MAUI (TDD), 3. Build Android e Testes E2E (UC04), 4. Pré-PR e Fechamento, Tasks

### Community 55 - "Design"
Cohesion: 0.33
Nodes (5): Context, Decisions, Design, Goals / Non-Goals, Risks / Trade-offs

### Community 57 - "ADDED Requirements"
Cohesion: 0.22
Nodes (8): clear-and-undo Specification, Purpose, Requirement: Desfazer limpeza dentro da janela de 5 segundos, Requirement: Limpar todos os cartões mantendo o estado mínimo inicial, Requirements, Scenario: Acionar Desfazer antes de 5 segundos, Scenario: Expiração automática após 5 segundos, Scenario: Limpar comparação com 3 cartões preenchidos

### Community 58 - "Tasks"
Cohesion: 0.25
Nodes (7): Capabilities, Impact, Modified Capabilities, New Capabilities, Proposal, What Changes, Why

### Community 59 - "Design"
Cohesion: 0.29
Nodes (6): ADDED Requirements, Requirement: Desfazer limpeza dentro da janela de 5 segundos, Requirement: Limpar todos os cartões mantendo o estado mínimo inicial, Scenario: Acionar Desfazer antes de 5 segundos, Scenario: Expiração automática após 5 segundos, Scenario: Limpar comparação com 3 cartões preenchidos

### Community 60 - "Tasks"
Cohesion: 0.29
Nodes (6): 0. Branch, 1. Snapshot, Temporizador e Sessão (TDD), 2. Presentation MVVM e UI MAUI (TDD), 3. Build Android e Testes E2E (UC05), 4. Pré-PR e Fechamento, Tasks

### Community 61 - "Design"
Cohesion: 0.33
Nodes (5): Context, Decisions, Design, Goals / Non-Goals, Risks / Trade-offs

### Community 62 - "MaoDeVaca.Application.Abstractions"
Cohesion: 0.18
Nodes (8): MaoDeVaca.Infrastructure.Timers, MaoDeVaca.Infrastructure.Persistence, MaoDeVaca.Application.Abstractions, MaoDeVaca.UnitTests.Infrastructure, IServiceCollection, DependencyInjection, AppSettingsRecord, ProductCardRecord

### Community 63 - "MaoDeVaca.Domain"
Cohesion: 0.10
Nodes (18): AvatarDrawable, BindableProperty, ContentView, MaoDeVaca.App.Views, MaoDeVaca.App.Drawables, IDrawable, Color, ICanvas (+10 more)

### Community 64 - "MaoDeVaca.App"
Cohesion: 0.10
Nodes (12): MaoDeVaca.Infrastructure, MaoDeVaca.App, MaoDeVaca.App.Themes, MauiAppCompatActivity, MauiApplication, Shell, AppShell, MauiApp (+4 more)

### Community 65 - ".CreateMauiApp"
Cohesion: 0.25
Nodes (7): Capabilities, Impact, Modified Capabilities, New Capabilities, Proposal, What Changes, Why

### Community 66 - "Proposal"
Cohesion: 0.20
Nodes (9): Arquitetura Macro, Concept — Habilitar Native AOT no Build Android (`c20261213020304-habilitar-native-aot`), Fora de Escopo, Funcionalidades por Área, Jornadas de Usuário, Mapa Funcional, Riscos Iniciais, Viabilidade (+1 more)

### Community 67 - "ADDED Requirements"
Cohesion: 0.25
Nodes (7): Capabilities, Impact, Modified Capabilities, New Capabilities, Proposal, What Changes, Why

### Community 68 - "Tasks"
Cohesion: 0.22
Nodes (8): offline-persistence-and-theme Specification, Purpose, Requirement: Alternância e persistência de tema claro e escuro, Requirement: Persistência offline e restauração sanitizada em SQLite, Requirements, Scenario: Alternar para tema escuro e persistir, Scenario: Persistir e restaurar comparação completa após reiniciar, Scenario: Sanitizar estado corrompido ou incompleto ao carregar

### Community 69 - "Design"
Cohesion: 0.33
Nodes (5): Context, Decisions, Design, Goals / Non-Goals, Risks / Trade-offs

### Community 70 - "ComparisonConstantsTests.cs"
Cohesion: 0.14
Nodes (12): MaoDeVaca.UnitTests.Application, MaoDeVaca.UnitTests.Presentation, MaoDeVaca.Domain.Enums, MaoDeVaca.Presentation.ViewModels, MaoDeVaca.Application.Sessions, MaoDeVaca.Domain, ClearSnapshot, decimal (+4 more)

### Community 71 - "DependencyInjection"
Cohesion: 0.12
Nodes (16): Cenários de Teste — Frontend E2E, Cenários de Teste — Frontend E2E, Cenários de Teste — Frontend E2E, Cenários de Teste — Frontend Unit, Cenários de Teste — Frontend Unit, Cenários de Teste — Frontend Unit, Fluxo Principal, Fluxo Principal (+8 more)

### Community 72 - "App"
Cohesion: 0.40
Nodes (4): 0. Branch, 1. Preparação da Release v1.0.0, 2. Fechamento, PR para `main` e Tag `v1.0.0`, Tasks

### Community 73 - "Proposal"
Cohesion: 0.25
Nodes (7): Capabilities, Impact, Modified Capabilities, New Capabilities, Proposal, What Changes, Why

### Community 74 - "ADDED Requirements"
Cohesion: 0.29
Nodes (6): ADDED Requirements, Requirement: Alternância e persistência de tema claro e escuro, Requirement: Persistência offline e restauração sanitizada em SQLite, Scenario: Alternar para tema escuro e persistir, Scenario: Persistir e restaurar comparação completa após reiniciar, Scenario: Sanitizar estado corrompido ou incompleto ao carregar

### Community 75 - "Tasks"
Cohesion: 0.29
Nodes (6): 0. Branch, 1. Persistência SQLite e Tema no Domínio/Aplicação/Infra (TDD), 2. Presentation MVVM e UI MAUI (TDD), 3. Build Android e Testes E2E (UC06), 4. Pré-PR e Fechamento, Tasks

### Community 76 - "Design"
Cohesion: 0.33
Nodes (5): Context, Decisions, Design, Goals / Non-Goals, Risks / Trade-offs

### Community 77 - "ComparisonType"
Cohesion: 0.33
Nodes (5): ObservableObject, Action, bool, RelayCommand, ComparisonTypeOptionViewModel

### Community 78 - "PaperMode"
Cohesion: 0.21
Nodes (3): PaperMode, Fact, DependencyInjectionTests

### Community 79 - "App"
Cohesion: 0.25
Nodes (5): IActivationState, Application, EventArgs, App, Window

### Community 80 - "Design"
Cohesion: 0.25
Nodes (7): Context, Decisions, Design, Evidência, Goals / Non-Goals, Migration Plan, Risks / Trade-offs

### Community 81 - "Proposal"
Cohesion: 0.25
Nodes (7): Capabilities, Impact, Modified Capabilities, New Capabilities, Proposal, What Changes, Why

### Community 82 - "Tasks"
Cohesion: 0.29
Nodes (6): 0. Branch, 1. Correção da dependência, 2. Versão 1.0.1, 3. Pré-PR e PR, Tasks, Workflow follow-up

### Community 83 - "Proposal"
Cohesion: 0.25
Nodes (7): 0. Branch, 1. Correção do crash, 2. Suíte E2E, 3. Versão 1.0.2, 4. Pré-PR e PR, Tasks, Workflow follow-up

### Community 84 - "Tasks"
Cohesion: 0.12
Nodes (15): novo-design-comparar Specification, Purpose, Requirement: Avatar do usuário e balão de fala dinâmico, Requirement: Carrossel circular de produtos, Requirement: Cupom resumo e navegação inferior, Requirement: Estrutura visual e identidade da tela Comparar, Requirement: Roleta de cálculo, aviso de incompletos e modal de comemoração, Requirement: Visor escuro e teclado numérico próprio (+7 more)

### Community 85 - "CostModels.cs"
Cohesion: 0.50
Nodes (3): ADDED Requirements, Requirement: Digitação estável nos campos numéricos, Scenario: Preço digitado pelo teclado numérico

### Community 86 - "Componentes"
Cohesion: 0.09
Nodes (21): Animações, Celebração, Componentes, Confirmação (Limpar / Calcular sem), Cupom, Cálculo, Design — Redesign Tela Comparar, Estrutura do Layout (+13 more)

### Community 87 - "Requirements"
Cohesion: 0.10
Nodes (20): Out of Scope, Purpose, redesenho-tela-comparar Specification, Requirement: Cupom com resultado da comparação, Requirement: Design dos cartões de produto em carrossel, Requirement: Layout da tela principal com header, carrossel de produtos, visor, teclado numérico e cupom, Requirement: Manter comportamento existente de sessão e cálculo, Requirement: Teclado numérico na tela (+12 more)

### Community 88 - "Tasks"
Cohesion: 0.10
Nodes (19): 0. Branch, 10. Modais, 11. Animações, 12. Integração e Limpeza, 13. Testes, 14. Documentação, 15. Pré-PR, 16. PR (+11 more)

### Community 89 - "Requirements"
Cohesion: 0.13
Nodes (14): Constraints, REQ-10: Toast, REQ-11: Animações, REQ-1: Temas Dinâmicos, REQ-2: Tipografia, REQ-3: Mascote SVG, REQ-4: Product Cards Redesign, REQ-5: Visor Escuro (+6 more)

### Community 90 - ".CreateMauiApp"
Cohesion: 0.13
Nodes (14): ADDED Requirements, novo-design-comparar Specification, Requirement: Avatar do usuário e balão de fala dinâmico, Requirement: Carrossel circular de produtos, Requirement: Cupom resumo e navegação inferior, Requirement: Estrutura visual e identidade da tela Comparar, Requirement: Roleta de cálculo, aviso de incompletos e modal de comemoração, Requirement: Visor escuro e teclado numérico próprio (+6 more)

### Community 91 - "Proposal"
Cohesion: 0.25
Nodes (7): Capabilities, Impact, Modified Capabilities, New Capabilities, Proposal, What Changes, Why

### Community 92 - "ADDED Requirements"
Cohesion: 0.18
Nodes (10): 1. Temas dinâmicos via `ResourceDictionary` + `DynamicResource` (AOT-safe), 2. Avatar, Marca d'Água e Ícones via `Microsoft.Maui.Controls.Shapes` e `GraphicsView`, 3. Carrossel Circular em `AbsoluteLayout` com matemática do protótipo, 4. Entrada via Teclado Próprio + Visor Escuro, 5. Unidade `dúzia` e Fluxo de Roleta / Revelação Tardia, Context, Decisions, Goals / Non-Goals (+2 more)

### Community 93 - "EnumEqualsConverter"
Cohesion: 0.20
Nodes (8): MaoDeVaca.App.Converters, IValueConverter, CultureInfo, Type, EnumEqualsConverter, CultureInfo, Type, InverseBoolConverter

### Community 94 - "Decisions"
Cohesion: 0.20
Nodes (9): Arquitetura Macro, Concept — Novo Design da Tela Comparar (Mão de Vaca), Fora de Escopo, Funcionalidades por Área, Jornadas de Usuário, Mapa Funcional, Riscos Iniciais, Viabilidade (+1 more)

### Community 95 - "Concept — Novo Design da Tela Comparar (Mão de Vaca)"
Cohesion: 0.25
Nodes (7): 1. `PublishAot` condicional a `Release` via `dotnet publish`, 2. Análise estática `IsAotCompatible` nas bibliotecas, Context, Decisions, Goals / Non-Goals, Risks / Trade-offs, Technical Design — Habilitar Native AOT no Build Android

### Community 96 - "MoneyInputHelper"
Cohesion: 0.22
Nodes (8): Ações e Navegação, Componentes, Estados da Tela, Fluxo de Navegação, Tela Comparar (`MainPage`), Telas, UX Design — Novo Design da Tela Comparar, Wireframe

### Community 97 - "Tela Comparar (`MainPage`)"
Cohesion: 0.10
Nodes (19): ADDED Requirements, MODIFIED Requirements, Requirement: Avatar do usuário e balão de fala dinâmico, Requirement: Carrossel circular de produtos, Requirement: Cupom resumo e navegação inferior, Requirement: Estrutura visual e identidade da tela Comparar, Requirement: Roleta de cálculo, aviso de incompletos e modal de comemoração, Requirement: Seletor de unidade e folha em segmented control (+11 more)

### Community 99 - "Proposal — Novo Design da Tela Comparar"
Cohesion: 0.25
Nodes (7): Capabilities, Impact, Modified Capabilities, New Capabilities, Proposal — Novo Design da Tela Comparar, What Changes, Why

### Community 100 - "Tasks — Novo Design da Tela Comparar (`c20261212211144-novo-design-comparar`)"
Cohesion: 0.25
Nodes (7): 0. Branch, 1. Fontes e Sistema de 4 Temas Dinâmicos, 2. Domínio, Application e ViewModels para o Novo Fluxo, 3. Reconstrução da UI da Tela `Comparar` em `.NET MAUI`, 4. Testes (Unitários e E2E em Docker), 5. Pré-PR e Final (PR), Tasks — Novo Design da Tela Comparar (`c20261212211144-novo-design-comparar`)

### Community 101 - "MODIFIED Requirements"
Cohesion: 0.25
Nodes (7): Capabilities, Impact, Modified Capabilities, New Capabilities, Proposal — Habilitar Native AOT no Build Android, What Changes, Why

### Community 102 - "MODIFIED Requirements"
Cohesion: 0.25
Nodes (7): native-aot-build Specification, Purpose, Requirement: Compatibilidade runtime completa sob Native AOT, Requirement: Compilação Native AOT habilitada em Release Android, Requirements, Scenario: Execução da suíte E2E completa no APK Native AOT, Scenario: Publish Release Android com Native AOT para arm64 e x64

### Community 103 - "MODIFIED Requirements"
Cohesion: 0.29
Nodes (6): MODIFIED Requirements, Requirement: Adaptação de unidades e campos conforme o tipo selecionado, Requirement: Exibição e seleção dos cinco tipos de comparação, Scenario: Alternar para Líquido e depois Unidade e Comprimento, Scenario: Alternar para Papel higiênico, Scenario: Estado inicial do seletor de tipos

### Community 104 - "MODIFIED Requirements"
Cohesion: 0.29
Nodes (6): ADDED Requirements, native-aot-build Specification, Requirement: Compatibilidade runtime completa sob Native AOT, Requirement: Compilação Native AOT habilitada em Release Android, Scenario: Execução da suíte E2E completa no APK Native AOT, Scenario: Publish Release Android com Native AOT para arm64 e x64

### Community 105 - "ComparisonConstants"
Cohesion: 0.29
Nodes (6): Cenários de Teste — Backend Integração, Cenários de Teste — Backend Unit, Fluxo Principal, Fluxos Alternativos, UC-01: Gerar e validar APK Android com Native AOT em Docker, Use Cases — Habilitar Native AOT

### Community 106 - "CarouselHost"
Cohesion: 0.50
Nodes (3): CarouselHost, ConfettiLayer, AbsoluteLayout

### Community 107 - "CelebrateAvatar"
Cohesion: 0.67
Nodes (3): CelebrateAvatar, HeaderAvatar, AvatarView

### Community 108 - "RouletteWheel"
Cohesion: 0.67
Nodes (3): RouletteWheel, SpeechBubble, Grid

### Community 109 - "CostRuleRegistry.cs"
Cohesion: 0.33
Nodes (5): 0. Branch, 1. Configuração de Native AOT nos `.csproj` e Docker, 2. Validação de Build, Unitários e E2E com APK Native AOT, 3. Pré-PR e Final (PR), Tasks — Habilitar Native AOT (`c20261213020304-habilitar-native-aot`)

### Community 111 - "Requirement: Ranking instantâneo sem reordenação de cartões e diferença percentual"
Cohesion: 0.40
Nodes (4): MODIFIED Requirements, Requirement: Ranking instantâneo sem reordenação de cartões e diferença percentual, Scenario: Empate abaixo de 1% e limite exato de 1%, Scenario: Menor custo vence sem reordenar cartões e exibe percentual

### Community 112 - "MODIFIED Requirements"
Cohesion: 0.50
Nodes (3): MODIFIED Requirements, Requirement: Limpar todos os cartões mantendo o estado mínimo inicial, Scenario: Limpar comparação com 3 cartões preenchidos

### Community 113 - "MODIFIED Requirements"
Cohesion: 0.50
Nodes (3): MODIFIED Requirements, Requirement: Alternância e persistência de tema claro e escuro, Scenario: Alternar para tema escuro e persistir

### Community 114 - "CardStatus.cs"
Cohesion: 0.15
Nodes (10): VisorPriceInput, VisorQtyInput, VisorRollsInput, FocusEventArgs, PriceInput, QtyInput, RollsInput, EventArgs (+2 more)

### Community 116 - "ComparisonType"
Cohesion: 0.21
Nodes (4): AppThemeMode, ComparisonType, List, InMemoryStateRepository

### Community 117 - "MoneyInputHelper"
Cohesion: 0.18
Nodes (10): Cenários de Teste — Frontend E2E, Cenários de Teste — Frontend E2E, Cenários de Teste — Frontend Unit, Cenários de Teste — Frontend Unit, Fluxo Principal, Fluxo Principal, Fluxos Alternativos, Fluxos Alternativos (+2 more)

### Community 119 - "concept.md"
Cohesion: 0.22
Nodes (8): Arquitetura Macro, Fora de Escopo, Funcionalidades por Área, Jornadas de Usuário, Mapa Funcional, Riscos Iniciais, Viabilidade, Visão

### Community 120 - "Tasks"
Cohesion: 0.25
Nodes (7): 0. Branch, 1. Mascote Vaca (`AvatarView` e Celebração), 2. ViewModel, Textos, Remoção com Desfazer e `skipAsk`, 3. Carrossel em Elipse, Segmented Control, Inputs Nativos, Botão `Comparar`, Swipe e Layout v4, 4. Testes (Unitários, Native AOT Publish e E2E em Docker), 5. Pré-PR e Final (PR), Tasks

### Community 121 - "Tela Comparar"
Cohesion: 0.25
Nodes (7): Ações e Navegação, Componentes, Estados da Tela, Fluxo de Navegação, Tela Comparar, Telas, Wireframe

### Community 122 - "proposal.md"
Cohesion: 0.29
Nodes (6): Capabilities, Impact, Modified Capabilities, New Capabilities, What Changes, Why

### Community 123 - ".ForMode"
Cohesion: 0.33
Nodes (3): ResourceDictionary, IReadOnlyList, ThemePalette

### Community 124 - "design.md"
Cohesion: 0.40
Nodes (4): Context, Decisions, Goals / Non-Goals, Risks / Trade-offs

## Knowledge Gaps
- **558 isolated node(s):** `GraphicsView`, `BrandTitle`, `BubbleTitle`, `BubbleText`, `NextItemCommand` (+553 more)
  These have ≤1 connection - possible missing edges or undocumented components.
- **8 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `ComparatorViewModel` connect `ComparatorViewModel` to `Colors.xaml`, `.RunRouletteAsync`, `ComparisonConstantsTests.cs`, `.Compare`, `DecimalInputHelper`, `ComparisonType`, `PaperMode`, `ComparisonType`, `MaoDeVaca.App`, `.SyncFromSession`, `Proposal`, `Tasks`?**
  _High betweenness centrality (0.096) - this node is a cross-community bridge._
- **Why does `MainPage` connect `Colors.xaml` to `MaoDeVaca.App`, `ContentPage`, `ComparatorViewModel`, `.Compare`, `CarouselHost`, `CardStatus.cs`, `.ForMode`, `MaoDeVaca.Domain`?**
  _High betweenness centrality (0.093) - this node is a cross-community bridge._
- **Why does `ContentPage` connect `ContentPage` to `Colors.xaml`, `CarouselHost`, `CelebrateAvatar`, `RouletteWheel`, `WatermarkView`, `CardStatus.cs`?**
  _High betweenness centrality (0.048) - this node is a cross-community bridge._
- **What connects `GraphicsView`, `BrandTitle`, `BubbleTitle` to the rest of the system?**
  _558 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Mão de Vaca (genovalv.iamstingy) — Instruções para Agentes de IA` be split into smaller, more focused modules?**
  _Cohesion score 0.06451612903225806 - nodes in this community are weakly interconnected._
- **Should `ComparatorViewModel` be split into smaller, more focused modules?**
  _Cohesion score 0.13846153846153847 - nodes in this community are weakly interconnected._
- **Should `MaoDeVaca.UnitTests.csproj` be split into smaller, more focused modules?**
  _Cohesion score 0.0627177700348432 - nodes in this community are weakly interconnected._