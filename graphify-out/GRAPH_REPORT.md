# Graph Report - uc02-selecionar-tipo  (2026-12-12)

## Corpus Check
- 81 files · ~48,800 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 487 nodes · 701 edges · 42 communities (37 shown, 5 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 56 edges (avg confidence: 0.8)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `8a7f5f96`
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
- Design

## God Nodes (most connected - your core abstractions)
1. `ContentView` - 22 edges
2. `MaoDeVaca.Domain.Enums` - 17 edges
3. `ComparisonType` - 17 edges
4. `ComparatorSessionTests` - 17 edges
5. `ComparatorSession` - 15 edges
6. `ProductCardViewModel` - 14 edges
7. `ComparatorViewModel` - 13 edges
8. `AppiumSessionFixture` - 13 edges
9. `IComparatorSession` - 12 edges
10. `ComparatorViewModelTests` - 12 edges

## Surprising Connections (you probably didn't know these)
- `MainPage` --inherits--> `ContentPage`  [EXTRACTED]
  src/MaoDeVaca.App/MainPage.xaml.cs → src/MaoDeVaca.App/MainPage.xaml
- `ProductCardView` --inherits--> `ContentView`  [EXTRACTED]
  src/MaoDeVaca.App/Views/ProductCardView.xaml.cs → src/MaoDeVaca.App/Views/ProductCardView.xaml
- `ComparatorSession` --references--> `IStateRepository`  [EXTRACTED]
  src/MaoDeVaca.Application/Sessions/ComparatorSession.cs → src/MaoDeVaca.Application/Abstractions/IStateRepository.cs
- `ComparatorSession` --implements--> `IComparatorSession`  [EXTRACTED]
  src/MaoDeVaca.Application/Sessions/ComparatorSession.cs → src/MaoDeVaca.Application/Sessions/IComparatorSession.cs
- `ComparatorSession` --references--> `ComparisonType`  [EXTRACTED]
  src/MaoDeVaca.Application/Sessions/ComparatorSession.cs → src/MaoDeVaca.Domain/Enums/ComparisonType.cs

## Import Cycles
- None detected.

## Communities (42 total, 5 thin omitted)

### Community 0 - "Mão de Vaca (genovalv.iamstingy) — Instruções para Agentes de IA"
Cohesion: 0.12
Nodes (15): Comandos, Convenções, Delegation Rule (For Parent Agent), Fluxo de especificação, Mão de Vaca (genovalv.iamstingy) — Instruções para Agentes de IA, Propósito, ⛔ REGRA ABSOLUTA DE TRIAGEM E DESENVOLVIMENTO, Regras de operação (+7 more)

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
Cohesion: 0.07
Nodes (27): MaoDeVaca.UnitTests.Application, MaoDeVaca.UnitTests.Presentation, MaoDeVaca.Infrastructure, MaoDeVaca.Infrastructure.Persistence, MaoDeVaca.Domain.Enums, MaoDeVaca.Domain.Entities, MaoDeVaca.Application.Abstractions, MaoDeVaca.UnitTests.Infrastructure (+19 more)

### Community 6 - "ComparatorViewModel"
Cohesion: 0.08
Nodes (17): EventArgs, ObservableObject, IStateRepository, IReadOnlyList, IComparatorSession, AppThemeMode, ComparisonType, List (+9 more)

### Community 7 - "MaoDeVaca.UnitTests.csproj"
Cohesion: 0.07
Nodes (28): net11.0-android37, Appium.WebDriver (9.1.0), coverlet.collector (6.0.4), Microsoft.Extensions.DependencyInjection (11.0.1), Microsoft.Extensions.Logging.Debug (11.0.0), Microsoft.Maui.Controls ($(MauiVersion)), Moq (4.21.0), CommunityToolkit.Mvvm (8.4.2) (+20 more)

### Community 20 - "MaoDeVaca.App"
Cohesion: 0.25
Nodes (5): MauiApplication, MauiApp, MauiProgram, MauiApp, MainApplication

### Community 21 - "ComparatorSession"
Cohesion: 0.14
Nodes (10): Mock, IReadOnlyList, int, IReadOnlyList, List, ComparatorSession, ProductInput, IReadOnlyList (+2 more)

### Community 22 - "AppiumSessionFixture"
Cohesion: 0.16
Nodes (12): AndroidDriver, AppiumElement, MaoDeVaca.E2ETests, IClassFixture, IDisposable, string, AppiumSessionFixture, Fact (+4 more)

### Community 23 - "InMemoryStateRepository"
Cohesion: 0.12
Nodes (12): Action, bool, int, ObservableCollection, RelayCommand, string, ProductCardViewModel, Action (+4 more)

### Community 24 - "MaoDeVaca.UnitTests.Domain"
Cohesion: 0.12
Nodes (10): MaoDeVaca.Domain.Helpers, MaoDeVaca.UnitTests.Domain, ComparisonHelpers, Fact, ComparisonConstantsTests, InlineData, Theory, ComparisonHelpersTests (+2 more)

### Community 25 - ".Format"
Cohesion: 0.12
Nodes (11): MaoDeVaca.Domain.Formatting, int, MoneyInputHelper, ProductLabelFormatter, InlineData, Theory, MoneyInputHelperTests, Fact (+3 more)

### Community 26 - "ContentView"
Cohesion: 0.08
Nodes (23): CanRemove, CardLabelAutomationId, IsPaper, Meters, MetersAutomationId, PriceAutomationId, PriceText, Qty (+15 more)

### Community 27 - "ADDED Requirements"
Cohesion: 0.17
Nodes (11): card-management Specification, Purpose, Requirement: Adição de cartões até o limite máximo, Requirement: Inicialização com quantidade mínima de cartões, Requirement: Remoção segura mantendo mínimo de 2 cartões, Requirements, Scenario: Abertura inicial da tela de comparação, Scenario: Adicionar terceiro cartão (+3 more)

### Community 28 - "Proposal"
Cohesion: 0.20
Nodes (9): ADDED Requirements, Requirement: Adição de cartões até o limite máximo, Requirement: Inicialização com quantidade mínima de cartões, Requirement: Remoção segura mantendo mínimo de 2 cartões, Scenario: Abertura inicial da tela de comparação, Scenario: Adicionar terceiro cartão, Scenario: Atingir o limite máximo de 20 cartões, Scenario: Impedir remoção abaixo do mínimo (+1 more)

### Community 29 - "MaoDeVaca.E2ETests.csproj"
Cohesion: 0.19
Nodes (9): Dictionary, IReadOnlyList, ComparisonTypeCatalog, ComparisonTypeMetadata, UnitOption, Fact, InlineData, Theory (+1 more)

### Community 31 - "Design"
Cohesion: 0.25
Nodes (7): Capabilities, Impact, Modified Capabilities, New Capabilities, Proposal, What Changes, Why

### Community 32 - "ProductCardViewModelTests"
Cohesion: 0.29
Nodes (6): 0. Branch, 1. Scaffold Clean Architecture e TDD de Domínio/Aplicação, 2. Interface MAUI MVVM (UC01) e Testes Unitários de ViewModel, 3. Build Android e Testes E2E com Appium (UC01), 4. Pré-PR e Fechamento, Tasks

### Community 34 - "Design"
Cohesion: 0.33
Nodes (5): Context, Decisions, Design, Goals / Non-Goals, Risks / Trade-offs

### Community 35 - "ContentPage"
Cohesion: 0.18
Nodes (10): AddCardCommand, BrandTitle, CanAdd, Cards, TypeOptions, ContentPage, AutomationId, IsSelected (+2 more)

### Community 36 - "ADDED Requirements"
Cohesion: 0.20
Nodes (9): ADDED Requirements, Requirement: Adaptação de unidades e campos conforme o tipo selecionado, Requirement: Exibição e seleção dos cinco tipos de comparação, Requirement: Preservação de preço e limpeza de medidas ao trocar de tipo, Scenario: Alternar para Líquido e depois Unidade e Comprimento, Scenario: Alternar para Papel higiênico, Scenario: Estado inicial do seletor de tipos, Scenario: Selecionar novamente o tipo já ativo (+1 more)

### Community 38 - "Proposal"
Cohesion: 0.25
Nodes (7): Capabilities, Impact, Modified Capabilities, New Capabilities, Proposal, What Changes, Why

### Community 39 - "Tasks"
Cohesion: 0.29
Nodes (6): 0. Branch, 1. Domínio e Aplicação (TDD), 2. Presentation MVVM e UI MAUI (TDD), 3. Build Android e Testes E2E (UC02), 4. Pré-PR e Fechamento, Tasks

### Community 40 - "App"
Cohesion: 0.33
Nodes (4): Application, IActivationState, App, Window

### Community 41 - "Design"
Cohesion: 0.33
Nodes (5): Context, Decisions, Design, Goals / Non-Goals, Risks / Trade-offs

## Knowledge Gaps
- **154 isolated node(s):** `BrandTitle`, `TypeOptions`, `Label`, `AutomationId`, `SelectCommand` (+149 more)
  These have ≤1 connection - possible missing edges or undocumented components.
- **5 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MaoDeVaca.Domain.Enums` connect `Mão de Vaca (genovalv.iamstingy)` to `MaoDeVaca.UnitTests.Domain`, `MaoDeVaca.E2ETests.csproj`, `ComparatorViewModel`?**
  _High betweenness centrality (0.051) - this node is a cross-community bridge._
- **Why does `MaoDeVaca.Presentation.ViewModels` connect `Mão de Vaca (genovalv.iamstingy)` to `InMemoryStateRepository`?**
  _High betweenness centrality (0.050) - this node is a cross-community bridge._
- **Why does `ComparisonType` connect `ComparatorViewModel` to `.Format`, `MaoDeVaca.E2ETests.csproj`, `ComparatorSession`, `InMemoryStateRepository`?**
  _High betweenness centrality (0.039) - this node is a cross-community bridge._
- **What connects `BrandTitle`, `TypeOptions`, `Label` to the rest of the system?**
  _154 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Mão de Vaca (genovalv.iamstingy) — Instruções para Agentes de IA` be split into smaller, more focused modules?**
  _Cohesion score 0.11764705882352941 - nodes in this community are weakly interconnected._
- **Should `Mão de Vaca (genovalv.iamstingy)` be split into smaller, more focused modules?**
  _Cohesion score 0.06612244897959184 - nodes in this community are weakly interconnected._
- **Should `ComparatorViewModel` be split into smaller, more focused modules?**
  _Cohesion score 0.08108108108108109 - nodes in this community are weakly interconnected._