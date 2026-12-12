# Graph Report - genovalv.iamstingy  (2026-12-12)

## Corpus Check
- 107 files · ~57,371 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 757 nodes · 1241 edges · 56 communities (50 shown, 6 thin omitted)
- Extraction: 93% EXTRACTED · 7% INFERRED · 0% AMBIGUOUS · INFERRED: 91 edges (avg confidence: 0.8)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `26be54f1`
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

## God Nodes (most connected - your core abstractions)
1. `ContentView` - 43 edges
2. `MaoDeVaca.Domain.Enums` - 26 edges
3. `ComparisonType` - 24 edges
4. `ProductInput` - 22 edges
5. `ComparatorSessionTests` - 20 edges
6. `ComparatorSession` - 19 edges
7. `ProductCardViewModel` - 19 edges
8. `ComparatorViewModel` - 18 edges
9. `ComparisonEngineTests` - 18 edges
10. `ContentPage` - 16 edges

## Surprising Connections (you probably didn't know these)
- `MainPage` --inherits--> `ContentPage`  [EXTRACTED]
  src/MaoDeVaca.App/MainPage.xaml.cs → src/MaoDeVaca.App/MainPage.xaml
- `ProductCardView` --inherits--> `ContentView`  [EXTRACTED]
  src/MaoDeVaca.App/Views/ProductCardView.xaml.cs → src/MaoDeVaca.App/Views/ProductCardView.xaml
- `InMemoryStateRepository` --implements--> `IStateRepository`  [EXTRACTED]
  src/MaoDeVaca.Infrastructure/Persistence/InMemoryStateRepository.cs → src/MaoDeVaca.Application/Abstractions/IStateRepository.cs
- `ComparatorSession` --implements--> `IComparatorSession`  [EXTRACTED]
  src/MaoDeVaca.Application/Sessions/ComparatorSession.cs → src/MaoDeVaca.Application/Sessions/IComparatorSession.cs
- `ComparatorSession` --references--> `ComparisonResult`  [EXTRACTED]
  src/MaoDeVaca.Application/Sessions/ComparatorSession.cs → src/MaoDeVaca.Domain/Comparison/CostModels.cs

## Import Cycles
- None detected.

## Communities (56 total, 6 thin omitted)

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
Nodes (26): MaoDeVaca.UnitTests.Application, MaoDeVaca.UnitTests.Presentation, MaoDeVaca.Infrastructure, MaoDeVaca.Infrastructure.Persistence, MaoDeVaca.Domain.Enums, MaoDeVaca.Domain.Entities, MaoDeVaca.UnitTests.Domain, MaoDeVaca.Application.Abstractions (+18 more)

### Community 6 - "ComparatorViewModel"
Cohesion: 0.06
Nodes (29): EventArgs, ObservableObject, IReadOnlyList, IComparatorSession, CardResult, ComparisonResult, CostLine, ComparisonType (+21 more)

### Community 7 - "MaoDeVaca.UnitTests.csproj"
Cohesion: 0.07
Nodes (28): net11.0-android37, Appium.WebDriver (9.1.0), coverlet.collector (6.0.4), Microsoft.Extensions.DependencyInjection (11.0.1), Microsoft.Extensions.Logging.Debug (11.0.0), Microsoft.Maui.Controls ($(MauiVersion)), Moq (4.21.0), CommunityToolkit.Mvvm (8.4.2) (+20 more)

### Community 20 - "MaoDeVaca.App"
Cohesion: 0.15
Nodes (12): NumberFormatInfo, IReadOnlyDictionary, CostRuleRegistry, CostFormatter, Fact, InlineData, Theory, CostFormatterTests (+4 more)

### Community 21 - "ComparatorSession"
Cohesion: 0.11
Nodes (14): Dictionary, Mock, IReadOnlyList, IStateRepository, int, IReadOnlyList, List, ComparatorSession (+6 more)

### Community 22 - "AppiumSessionFixture"
Cohesion: 0.13
Nodes (17): AndroidDriver, MaoDeVaca.E2ETests, IClassFixture, IDisposable, AppiumElement, string, AppiumSessionFixture, Fact (+9 more)

### Community 23 - "InMemoryStateRepository"
Cohesion: 0.17
Nodes (11): comparison-type-selection Specification, Purpose, Requirement: Adaptação de unidades e campos conforme o tipo selecionado, Requirement: Exibição e seleção dos cinco tipos de comparação, Requirement: Preservação de preço e limpeza de medidas ao trocar de tipo, Requirements, Scenario: Alternar para Líquido e depois Unidade e Comprimento, Scenario: Alternar para Papel higiênico (+3 more)

### Community 24 - "MaoDeVaca.UnitTests.Domain"
Cohesion: 0.27
Nodes (5): MaoDeVaca.Domain.Helpers, ComparisonHelpers, InlineData, Theory, ComparisonHelpersTests

### Community 25 - ".Format"
Cohesion: 0.24
Nodes (4): AppThemeMode, IReadOnlyList, List, InMemoryStateRepository

### Community 26 - "ContentView"
Cohesion: 0.04
Nodes (44): CanRemove, CardHintAutomationId, CardLabelAutomationId, CardPositionAutomationId, CardPrimaryCostAutomationId, CardSecondaryCostAutomationId, CardVerdictAutomationId, HasSecondaryCost (+36 more)

### Community 27 - "ADDED Requirements"
Cohesion: 0.17
Nodes (11): card-management Specification, Purpose, Requirement: Adição de cartões até o limite máximo, Requirement: Inicialização com quantidade mínima de cartões, Requirement: Remoção segura mantendo mínimo de 2 cartões, Requirements, Scenario: Abertura inicial da tela de comparação, Scenario: Adicionar terceiro cartão (+3 more)

### Community 28 - "Proposal"
Cohesion: 0.20
Nodes (9): ADDED Requirements, Requirement: Adição de cartões até o limite máximo, Requirement: Inicialização com quantidade mínima de cartões, Requirement: Remoção segura mantendo mínimo de 2 cartões, Scenario: Abertura inicial da tela de comparação, Scenario: Adicionar terceiro cartão, Scenario: Atingir o limite máximo de 20 cartões, Scenario: Impedir remoção abaixo do mínimo (+1 more)

### Community 29 - "MaoDeVaca.E2ETests.csproj"
Cohesion: 0.17
Nodes (11): price-comparison-ranking Specification, Purpose, Requirement: Cartões incompletos fora do ranking e verificação de compatibilidade, Requirement: Normalização em unidade-base e custo secundário com aritmética decimal exata, Requirement: Ranking instantâneo sem reordenação de cartões e diferença percentual, Requirements, Scenario: Apenas um cartão completo ou um cartão incompleto entre três, Scenario: Comparar 700 g por R$ 8,33 contra 1 kg por R$ 12,00 (+3 more)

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
Cohesion: 0.05
Nodes (30): Application, AddCardCommand, BrandTitle, CanAdd, Cards, IsCamadaMode, IsMetroMode, IsPaperModeVisible (+22 more)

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
Nodes (5): Context, Decisions, Design, Goals / Non-Goals, Risks / Trade-offs

### Community 41 - ".Compare"
Cohesion: 0.21
Nodes (7): IEnumerable, IReadOnlyList, string, ComparisonEngine, Fact, int, ComparisonEngineTests

### Community 42 - "DecimalInputHelper"
Cohesion: 0.09
Nodes (21): GeneratedRegex, Regex, Cost, RuleOptions, ICostRule, decimal, IReadOnlyDictionary, string (+13 more)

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
Cohesion: 0.27
Nodes (5): int, MoneyInputHelper, InlineData, Theory, MoneyInputHelperTests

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
Cohesion: 0.33
Nodes (4): Fact, InlineData, Theory, ComparisonTypeCatalogTests

### Community 53 - "Design"
Cohesion: 0.29
Nodes (6): ADDED Requirements, Requirement: Alternância entre modo Camada e modo Metro, Requirement: Cálculo de papel higiênico por camada e por metro, Scenario: Alternar para modo Metro, Scenario: Comparação clássica simples contra dupla no modo padrão Camada, Scenario: Rolos vazio equivale a 1 rolo

### Community 54 - "Tasks"
Cohesion: 0.29
Nodes (6): 0. Branch, 1. Regra de Papel Higiênico no Domínio e Aplicação (TDD), 2. Presentation MVVM e UI MAUI (TDD), 3. Build Android e Testes E2E (UC04), 4. Pré-PR e Fechamento, Tasks

### Community 55 - "Design"
Cohesion: 0.33
Nodes (5): Context, Decisions, Design, Goals / Non-Goals, Risks / Trade-offs

## Knowledge Gaps
- **232 isolated node(s):** `BrandTitle`, `TypeOptions`, `Label`, `AutomationId`, `SelectCommand` (+227 more)
  These have ≤1 connection - possible missing edges or undocumented components.
- **6 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `ComparisonType` connect `ComparatorViewModel` to `.Compare`, `DecimalInputHelper`, `MaoDeVaca.App`, `ComparatorSession`, `.Get_ShouldReturnExpectedLabelDefaultUnitAndUnitOptions`, `.Format`?**
  _High betweenness centrality (0.048) - this node is a cross-community bridge._
- **Why does `MaoDeVaca.Presentation.ViewModels` connect `Mão de Vaca (genovalv.iamstingy)` to `ContentPage`, `ComparatorViewModel`?**
  _High betweenness centrality (0.040) - this node is a cross-community bridge._
- **Why does `MaoDeVaca.Domain.Enums` connect `Mão de Vaca (genovalv.iamstingy)` to `.Format`, `ComparatorSession`, `ComparatorViewModel`?**
  _High betweenness centrality (0.039) - this node is a cross-community bridge._
- **What connects `BrandTitle`, `TypeOptions`, `Label` to the rest of the system?**
  _232 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Mão de Vaca (genovalv.iamstingy) — Instruções para Agentes de IA` be split into smaller, more focused modules?**
  _Cohesion score 0.11764705882352941 - nodes in this community are weakly interconnected._
- **Should `Mão de Vaca (genovalv.iamstingy)` be split into smaller, more focused modules?**
  _Cohesion score 0.07062146892655367 - nodes in this community are weakly interconnected._
- **Should `ComparatorViewModel` be split into smaller, more focused modules?**
  _Cohesion score 0.05807622504537205 - nodes in this community are weakly interconnected._