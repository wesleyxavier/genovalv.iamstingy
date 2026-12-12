# Graph Report - genovalv.iamstingy  (2026-12-12)

## Corpus Check
- 70 files · ~45,216 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 367 nodes · 489 edges · 35 communities (31 shown, 4 thin omitted)
- Extraction: 93% EXTRACTED · 7% INFERRED · 0% AMBIGUOUS · INFERRED: 36 edges (avg confidence: 0.8)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `d4f4dfa4`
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
- `ComparatorSession` --implements--> `IComparatorSession`  [EXTRACTED]
  src/MaoDeVaca.Application/Sessions/ComparatorSession.cs → src/MaoDeVaca.Application/Sessions/IComparatorSession.cs
- `IComparatorSession` --references--> `ProductInput`  [EXTRACTED]
  src/MaoDeVaca.Application/Sessions/IComparatorSession.cs → src/MaoDeVaca.Domain/Entities/ProductInput.cs
- `AppShell` --inherits--> `Shell`  [EXTRACTED]
  src/MaoDeVaca.App/AppShell.xaml.cs → src/MaoDeVaca.App/AppShell.xaml

## Import Cycles
- None detected.

## Communities (35 total, 4 thin omitted)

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
Nodes (18): MaoDeVaca.UnitTests.Application, MaoDeVaca.UnitTests.Presentation, MaoDeVaca.Infrastructure, MaoDeVaca.Infrastructure.Persistence, MaoDeVaca.Domain.Enums, MaoDeVaca.Domain.Entities, MaoDeVaca.Application.Abstractions, MaoDeVaca.UnitTests.Infrastructure (+10 more)

### Community 6 - "ComparatorViewModel"
Cohesion: 0.12
Nodes (13): Action, EventArgs, ObservableCollection, ObservableObject, IReadOnlyList, IComparatorSession, bool, RelayCommand (+5 more)

### Community 7 - "MaoDeVaca.UnitTests.csproj"
Cohesion: 0.09
Nodes (22): net11.0-android37, coverlet.collector (6.0.4), Microsoft.Extensions.DependencyInjection (11.0.1), Microsoft.Extensions.Logging.Debug (11.0.0), Microsoft.Maui.Controls ($(MauiVersion)), Moq (4.21.0), CommunityToolkit.Mvvm (8.4.2), Microsoft.NET.Sdk (+14 more)

### Community 20 - "MaoDeVaca.App"
Cohesion: 0.07
Nodes (20): Application, AddCardCommand, BrandTitle, CanAdd, Cards, MaoDeVaca.App, IActivationState, MauiAppCompatActivity (+12 more)

### Community 21 - "ComparatorSession"
Cohesion: 0.35
Nodes (3): Mock, Fact, ComparatorSessionTests

### Community 22 - "AppiumSessionFixture"
Cohesion: 0.19
Nodes (10): AndroidDriver, AppiumElement, MaoDeVaca.E2ETests, IClassFixture, IDisposable, string, AppiumSessionFixture, Fact (+2 more)

### Community 23 - "InMemoryStateRepository"
Cohesion: 0.13
Nodes (12): IReadOnlyList, IStateRepository, int, IReadOnlyList, List, ComparatorSession, ProductInput, AppThemeMode (+4 more)

### Community 24 - "MaoDeVaca.UnitTests.Domain"
Cohesion: 0.09
Nodes (14): MaoDeVaca.Domain.Helpers, MaoDeVaca.UnitTests.Domain, MaoDeVaca.Domain, decimal, int, ComparisonConstants, ComparisonHelpers, Fact (+6 more)

### Community 25 - ".Format"
Cohesion: 0.22
Nodes (6): MaoDeVaca.Domain.Formatting, ProductLabelFormatter, Fact, InlineData, Theory, ProductLabelFormatterTests

### Community 26 - "ContentView"
Cohesion: 0.20
Nodes (8): CanRemove, CardLabelAutomationId, Label, RemoveButtonAutomationId, RemoveCommand, MaoDeVaca.App.Views, ContentView, ProductCardView

### Community 27 - "ADDED Requirements"
Cohesion: 0.17
Nodes (11): card-management Specification, Purpose, Requirement: Adição de cartões até o limite máximo, Requirement: Inicialização com quantidade mínima de cartões, Requirement: Remoção segura mantendo mínimo de 2 cartões, Requirements, Scenario: Abertura inicial da tela de comparação, Scenario: Adicionar terceiro cartão (+3 more)

### Community 28 - "Proposal"
Cohesion: 0.20
Nodes (9): ADDED Requirements, Requirement: Adição de cartões até o limite máximo, Requirement: Inicialização com quantidade mínima de cartões, Requirement: Remoção segura mantendo mínimo de 2 cartões, Scenario: Abertura inicial da tela de comparação, Scenario: Adicionar terceiro cartão, Scenario: Atingir o limite máximo de 20 cartões, Scenario: Impedir remoção abaixo do mínimo (+1 more)

### Community 29 - "MaoDeVaca.E2ETests.csproj"
Cohesion: 0.29
Nodes (6): Appium.WebDriver (9.1.0), net11.0, Microsoft.NET.Test.Sdk (17.14.1), xunit (2.9.3), xunit.runner.visualstudio (3.1.5), Microsoft.NET.Sdk

### Community 31 - "Design"
Cohesion: 0.25
Nodes (7): Capabilities, Impact, Modified Capabilities, New Capabilities, Proposal, What Changes, Why

### Community 32 - "ProductCardViewModelTests"
Cohesion: 0.29
Nodes (6): 0. Branch, 1. Scaffold Clean Architecture e TDD de Domínio/Aplicação, 2. Interface MAUI MVVM (UC01) e Testes Unitários de ViewModel, 3. Build Android e Testes E2E com Appium (UC01), 4. Pré-PR e Fechamento, Tasks

### Community 34 - "Design"
Cohesion: 0.33
Nodes (5): Context, Decisions, Design, Goals / Non-Goals, Risks / Trade-offs

## Knowledge Gaps
- **113 isolated node(s):** `BrandTitle`, `Cards`, `CanAdd`, `AddCardCommand`, `net11.0-android37` (+108 more)
  These have ≤1 connection - possible missing edges or undocumented components.
- **4 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MaoDeVaca.Application.Sessions` connect `Mão de Vaca (genovalv.iamstingy)` to `MaoDeVaca.UnitTests.Domain`?**
  _High betweenness centrality (0.052) - this node is a cross-community bridge._
- **Why does `MaoDeVaca.Presentation.ViewModels` connect `Mão de Vaca (genovalv.iamstingy)` to `.Format`, `MaoDeVaca.App`?**
  _High betweenness centrality (0.051) - this node is a cross-community bridge._
- **Why does `MaoDeVaca.App` connect `MaoDeVaca.App` to `Mão de Vaca (genovalv.iamstingy)`?**
  _High betweenness centrality (0.042) - this node is a cross-community bridge._
- **What connects `BrandTitle`, `Cards`, `CanAdd` to the rest of the system?**
  _113 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Mão de Vaca (genovalv.iamstingy) — Instruções para Agentes de IA` be split into smaller, more focused modules?**
  _Cohesion score 0.11764705882352941 - nodes in this community are weakly interconnected._
- **Should `Mão de Vaca (genovalv.iamstingy)` be split into smaller, more focused modules?**
  _Cohesion score 0.07681365576102418 - nodes in this community are weakly interconnected._
- **Should `ComparatorViewModel` be split into smaller, more focused modules?**
  _Cohesion score 0.11904761904761904 - nodes in this community are weakly interconnected._