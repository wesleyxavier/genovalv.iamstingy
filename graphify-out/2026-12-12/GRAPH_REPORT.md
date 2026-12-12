# Graph Report - uc01-gerenciar-cartoes  (2026-12-12)

## Corpus Check
- 69 files · ~44,886 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 355 nodes · 478 edges · 34 communities (30 shown, 4 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 36 edges (avg confidence: 0.8)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `aecd5ac1`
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

## God Nodes (most connected - your core abstractions)
1. `AppiumSessionFixture` - 12 edges
2. `ComparatorSession` - 11 edges
3. `InMemoryStateRepository` - 11 edges
4. `ComparatorSessionTests` - 11 edges
5. `IStateRepository` - 10 edges
6. `ComparatorViewModel` - 10 edges
7. `⛔ REGRA ABSOLUTA DE TRIAGEM E DESENVOLVIMENTO` - 10 edges
8. `IComparatorSession` - 9 edges
9. `ComparatorViewModelTests` - 9 edges
10. `MaoDeVaca.Application.Sessions` - 8 edges

## Surprising Connections (you probably didn't know these)
- `MainPage` --inherits--> `ContentPage`  [EXTRACTED]
  src/MaoDeVaca.App/MainPage.xaml.cs → src/MaoDeVaca.App/MainPage.xaml
- `ProductCardView` --inherits--> `ContentView`  [EXTRACTED]
  src/MaoDeVaca.App/Views/ProductCardView.xaml.cs → src/MaoDeVaca.App/Views/ProductCardView.xaml
- `ComparatorSession` --references--> `IStateRepository`  [EXTRACTED]
  src/MaoDeVaca.Application/Sessions/ComparatorSession.cs → src/MaoDeVaca.Application/Abstractions/IStateRepository.cs
- `ComparatorSession` --implements--> `IComparatorSession`  [EXTRACTED]
  src/MaoDeVaca.Application/Sessions/ComparatorSession.cs → src/MaoDeVaca.Application/Sessions/IComparatorSession.cs
- `IComparatorSession` --references--> `ProductInput`  [EXTRACTED]
  src/MaoDeVaca.Application/Sessions/IComparatorSession.cs → src/MaoDeVaca.Domain/Entities/ProductInput.cs

## Import Cycles
- None detected.

## Communities (34 total, 4 thin omitted)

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
Cohesion: 0.08
Nodes (20): MaoDeVaca.UnitTests.Application, MaoDeVaca.UnitTests.Presentation, MaoDeVaca.Infrastructure, MaoDeVaca.Infrastructure.Persistence, MaoDeVaca.Domain.Helpers, MaoDeVaca.Domain.Entities, MaoDeVaca.Application.Abstractions, MaoDeVaca.UnitTests.Infrastructure (+12 more)

### Community 6 - "ComparatorViewModel"
Cohesion: 0.10
Nodes (15): Action, EventArgs, ObservableCollection, ObservableObject, IReadOnlyList, IComparatorSession, bool, RelayCommand (+7 more)

### Community 7 - "MaoDeVaca.UnitTests.csproj"
Cohesion: 0.09
Nodes (22): net11.0-android37, coverlet.collector (6.0.4), Microsoft.Extensions.DependencyInjection (11.0.1), Microsoft.Extensions.Logging.Debug (11.0.0), Microsoft.Maui.Controls ($(MauiVersion)), Moq (4.21.0), CommunityToolkit.Mvvm (8.4.2), Microsoft.NET.Sdk (+14 more)

### Community 20 - "MaoDeVaca.App"
Cohesion: 0.07
Nodes (20): Application, AddCardCommand, BrandTitle, CanAdd, Cards, MaoDeVaca.App, IActivationState, MauiAppCompatActivity (+12 more)

### Community 21 - "ComparatorSession"
Cohesion: 0.17
Nodes (10): Mock, IReadOnlyList, int, IReadOnlyList, List, ComparatorSession, ProductInput, IReadOnlyList (+2 more)

### Community 22 - "AppiumSessionFixture"
Cohesion: 0.19
Nodes (10): AndroidDriver, AppiumElement, MaoDeVaca.E2ETests, IClassFixture, IDisposable, string, AppiumSessionFixture, Fact (+2 more)

### Community 23 - "InMemoryStateRepository"
Cohesion: 0.14
Nodes (8): MaoDeVaca.Domain.Enums, IStateRepository, AppThemeMode, CardStatus, ComparisonType, PaperMode, List, InMemoryStateRepository

### Community 24 - "MaoDeVaca.UnitTests.Domain"
Cohesion: 0.16
Nodes (7): MaoDeVaca.UnitTests.Domain, ComparisonHelpers, InlineData, Theory, ComparisonHelpersTests, Fact, DomainEnumsTests

### Community 25 - ".Format"
Cohesion: 0.22
Nodes (6): MaoDeVaca.Domain.Formatting, ProductLabelFormatter, Fact, InlineData, Theory, ProductLabelFormatterTests

### Community 26 - "ContentView"
Cohesion: 0.20
Nodes (8): CanRemove, CardLabelAutomationId, Label, RemoveButtonAutomationId, RemoveCommand, MaoDeVaca.App.Views, ContentView, ProductCardView

### Community 27 - "ADDED Requirements"
Cohesion: 0.20
Nodes (9): ADDED Requirements, Requirement: Adição de cartões até o limite máximo, Requirement: Inicialização com quantidade mínima de cartões, Requirement: Remoção segura mantendo mínimo de 2 cartões, Scenario: Abertura inicial da tela de comparação, Scenario: Adicionar terceiro cartão, Scenario: Atingir o limite máximo de 20 cartões, Scenario: Impedir remoção abaixo do mínimo (+1 more)

### Community 28 - "Proposal"
Cohesion: 0.25
Nodes (7): Capabilities, Impact, Modified Capabilities, New Capabilities, Proposal, What Changes, Why

### Community 29 - "MaoDeVaca.E2ETests.csproj"
Cohesion: 0.29
Nodes (6): Appium.WebDriver (9.1.0), net11.0, Microsoft.NET.Test.Sdk (17.14.1), xunit (2.9.3), xunit.runner.visualstudio (3.1.5), Microsoft.NET.Sdk

### Community 30 - "Tasks"
Cohesion: 0.29
Nodes (6): 0. Branch, 1. Scaffold Clean Architecture e TDD de Domínio/Aplicação, 2. Interface MAUI MVVM (UC01) e Testes Unitários de ViewModel, 3. Build Android e Testes E2E com Appium (UC01), 4. Pré-PR e Fechamento, Tasks

### Community 31 - "Design"
Cohesion: 0.33
Nodes (5): Context, Decisions, Design, Goals / Non-Goals, Risks / Trade-offs

## Knowledge Gaps
- **107 isolated node(s):** `BrandTitle`, `Cards`, `CanAdd`, `AddCardCommand`, `net11.0-android37` (+102 more)
  These have ≤1 connection - possible missing edges or undocumented components.
- **4 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MaoDeVaca.Presentation.ViewModels` connect `Mão de Vaca (genovalv.iamstingy)` to `.Format`, `MaoDeVaca.App`?**
  _High betweenness centrality (0.054) - this node is a cross-community bridge._
- **Why does `MaoDeVaca.App` connect `MaoDeVaca.App` to `Mão de Vaca (genovalv.iamstingy)`?**
  _High betweenness centrality (0.045) - this node is a cross-community bridge._
- **What connects `BrandTitle`, `Cards`, `CanAdd` to the rest of the system?**
  _107 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Mão de Vaca (genovalv.iamstingy) — Instruções para Agentes de IA` be split into smaller, more focused modules?**
  _Cohesion score 0.11764705882352941 - nodes in this community are weakly interconnected._
- **Should `Mão de Vaca (genovalv.iamstingy)` be split into smaller, more focused modules?**
  _Cohesion score 0.08095238095238096 - nodes in this community are weakly interconnected._
- **Should `ComparatorViewModel` be split into smaller, more focused modules?**
  _Cohesion score 0.0989247311827957 - nodes in this community are weakly interconnected._
- **Should `MaoDeVaca.UnitTests.csproj` be split into smaller, more focused modules?**
  _Cohesion score 0.09247311827956989 - nodes in this community are weakly interconnected._