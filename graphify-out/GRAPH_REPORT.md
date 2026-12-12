# Graph Report - genovalv.iamstingy  (2026-12-12)

## Corpus Check
- 140 files · ~71,226 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 1153 nodes · 1843 edges · 92 communities (85 shown, 7 thin omitted)
- Extraction: 90% EXTRACTED · 10% INFERRED · 0% AMBIGUOUS · INFERRED: 186 edges (avg confidence: 0.8)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `654b7d12`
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

## God Nodes (most connected - your core abstractions)
1. `ContentView` - 44 edges
2. `ComparatorSessionTests` - 31 edges
3. `MaoDeVaca.Domain.Enums` - 30 edges
4. `ComparatorSession` - 29 edges
5. `ComparisonType` - 26 edges
6. `ProductInput` - 24 edges
7. `ContentPage` - 22 edges
8. `IComparatorSession` - 22 edges
9. `ComparatorViewModel` - 22 edges
10. `AppiumSessionFixture` - 21 edges

## Surprising Connections (you probably didn't know these)
- `FakeUndoTimer` --implements--> `IUndoTimer`  [EXTRACTED]
  tests/MaoDeVaca.UnitTests/Application/ComparatorSessionTests.cs → src/MaoDeVaca.Application/Abstractions/IUndoTimer.cs
- `FakeViewModelUndoTimer` --implements--> `IUndoTimer`  [EXTRACTED]
  tests/MaoDeVaca.UnitTests/Presentation/ComparatorViewModelTests.cs → src/MaoDeVaca.Application/Abstractions/IUndoTimer.cs
- `App` --references--> `IComparatorSession`  [EXTRACTED]
  src/MaoDeVaca.App/App.xaml.cs → src/MaoDeVaca.Application/Sessions/IComparatorSession.cs
- `MainPage` --inherits--> `ContentPage`  [EXTRACTED]
  src/MaoDeVaca.App/MainPage.xaml.cs → src/MaoDeVaca.App/MainPage.xaml
- `InMemoryStateRepository` --implements--> `IStateRepository`  [EXTRACTED]
  src/MaoDeVaca.Infrastructure/Persistence/InMemoryStateRepository.cs → src/MaoDeVaca.Application/Abstractions/IStateRepository.cs

## Import Cycles
- None detected.

## Communities (92 total, 7 thin omitted)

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
Cohesion: 0.19
Nodes (7): MaoDeVaca.Domain.Enums, MaoDeVaca.Domain.Entities, MaoDeVaca.UnitTests.Domain, MaoDeVaca.Domain.Formatting, MaoDeVaca.Domain.Comparison, MeasureUnit, CardStatus

### Community 6 - "ComparatorViewModel"
Cohesion: 0.19
Nodes (4): bool, ObservableCollection, RelayCommand, ComparatorViewModel

### Community 7 - "MaoDeVaca.UnitTests.csproj"
Cohesion: 0.06
Nodes (32): net11.0-android37, Appium.WebDriver (9.1.0), coverlet.collector (6.0.4), Microsoft.Extensions.DependencyInjection (11.0.1), Microsoft.Extensions.Logging.Debug (11.0.0), Microsoft.Maui.Controls ($(MauiVersion)), Moq (4.21.0), sqlite-net-pcl (1.9.172) (+24 more)

### Community 20 - "MaoDeVaca.App"
Cohesion: 0.09
Nodes (19): IEnumerable, NumberFormatInfo, IReadOnlyList, string, ComparisonEngine, IReadOnlyDictionary, CostRuleRegistry, CostFormatter (+11 more)

### Community 21 - "ComparatorSession"
Cohesion: 0.10
Nodes (11): ClearSnapshot, Mock, IReadOnlyList, IStateRepository, int, IReadOnlyList, List, TimeSpan (+3 more)

### Community 22 - "AppiumSessionFixture"
Cohesion: 0.09
Nodes (22): AndroidDriver, MaoDeVaca.E2ETests, IClassFixture, AppiumElement, string, TimeSpan, AppiumSessionFixture, Fact (+14 more)

### Community 23 - "InMemoryStateRepository"
Cohesion: 0.17
Nodes (11): comparison-type-selection Specification, Purpose, Requirement: Adaptação de unidades e campos conforme o tipo selecionado, Requirement: Exibição e seleção dos cinco tipos de comparação, Requirement: Preservação de preço e limpeza de medidas ao trocar de tipo, Requirements, Scenario: Alternar para Líquido e depois Unidade e Comprimento, Scenario: Alternar para Papel higiênico (+3 more)

### Community 24 - "MaoDeVaca.UnitTests.Domain"
Cohesion: 0.27
Nodes (5): MaoDeVaca.Domain.Helpers, ComparisonHelpers, InlineData, Theory, ComparisonHelpersTests

### Community 25 - ".Format"
Cohesion: 0.22
Nodes (10): CancellationTokenSource, Action, bool, object, Task, TimeSpan, SystemUndoTimer, Fact (+2 more)

### Community 26 - "ContentView"
Cohesion: 0.04
Nodes (45): CanRemove, CardHintAutomationId, CardLabelAutomationId, CardPositionAutomationId, CardPrimaryCostAutomationId, CardSecondaryCostAutomationId, CardVerdictAutomationId, HasSecondaryCost (+37 more)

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
Cohesion: 0.10
Nodes (11): Action, TimeSpan, IUndoTimer, Action, TimeSpan, FakeUndoTimer, Action, Fact (+3 more)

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
Cohesion: 0.09
Nodes (22): AddCardCommand, BrandTitle, CanAdd, Cards, ClearAllCommand, IsCamadaMode, IsMetroMode, IsPaperModeVisible (+14 more)

### Community 36 - "ADDED Requirements"
Cohesion: 0.20
Nodes (9): ADDED Requirements, Requirement: Adaptação de unidades e campos conforme o tipo selecionado, Requirement: Exibição e seleção dos cinco tipos de comparação, Requirement: Preservação de preço e limpeza de medidas ao trocar de tipo, Scenario: Alternar para Líquido e depois Unidade e Comprimento, Scenario: Alternar para Papel higiênico, Scenario: Estado inicial do seletor de tipos, Scenario: Selecionar novamente o tipo já ativo (+1 more)

### Community 37 - "ProductCardViewModelTests"
Cohesion: 0.10
Nodes (10): CardResult, ComparisonResult, CostLine, int, MoneyInputHelper, InlineData, Theory, MoneyInputHelperTests (+2 more)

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
Cohesion: 0.23
Nodes (7): Action, bool, int, ObservableCollection, RelayCommand, string, ProductCardViewModel

### Community 42 - "DecimalInputHelper"
Cohesion: 0.08
Nodes (22): GeneratedRegex, Regex, Cost, RuleOptions, ICostRule, decimal, IReadOnlyDictionary, string (+14 more)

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
Nodes (14): AppSettingsRecord, IDisposable, SQLiteConnection, Action, bool, int, IReadOnlyList, object (+6 more)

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
Cohesion: 0.17
Nodes (10): MaoDeVaca.UnitTests.Application, MaoDeVaca.Infrastructure, MaoDeVaca.Infrastructure.Timers, MaoDeVaca.Infrastructure.Persistence, MaoDeVaca.Application.Abstractions, MaoDeVaca.UnitTests.Infrastructure, MaoDeVaca.Application.Sessions, ClearSnapshot (+2 more)

### Community 63 - "MaoDeVaca.Domain"
Cohesion: 0.18
Nodes (7): MaoDeVaca.UnitTests.Presentation, MaoDeVaca.Presentation.ViewModels, MaoDeVaca.Domain, decimal, int, ComparisonConstants, ProductInputPatch

### Community 64 - "MaoDeVaca.App"
Cohesion: 0.20
Nodes (5): MaoDeVaca.App, MauiAppCompatActivity, Shell, AppShell, MainActivity

### Community 65 - ".CreateMauiApp"
Cohesion: 0.25
Nodes (7): Capabilities, Impact, Modified Capabilities, New Capabilities, Proposal, What Changes, Why

### Community 66 - "Proposal"
Cohesion: 0.24
Nodes (3): IReadOnlyList, IComparatorSession, EventArgs

### Community 67 - "ADDED Requirements"
Cohesion: 0.25
Nodes (7): Capabilities, Impact, Modified Capabilities, New Capabilities, Proposal, What Changes, Why

### Community 68 - "Tasks"
Cohesion: 0.22
Nodes (8): offline-persistence-and-theme Specification, Purpose, Requirement: Alternância e persistência de tema claro e escuro, Requirement: Persistência offline e restauração sanitizada em SQLite, Requirements, Scenario: Alternar para tema escuro e persistir, Scenario: Persistir e restaurar comparação completa após reiniciar, Scenario: Sanitizar estado corrompido ou incompleto ao carregar

### Community 69 - "Design"
Cohesion: 0.33
Nodes (5): Context, Decisions, Design, Goals / Non-Goals, Risks / Trade-offs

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
Cohesion: 0.15
Nodes (10): ObservableObject, Action, bool, RelayCommand, ComparisonTypeOptionViewModel, Action, bool, int (+2 more)

### Community 78 - "PaperMode"
Cohesion: 0.18
Nodes (6): AppThemeMode, PaperMode, List, InMemoryStateRepository, Fact, DependencyInjectionTests

### Community 79 - "App"
Cohesion: 0.29
Nodes (5): Application, IActivationState, EventArgs, App, Window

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
Cohesion: 0.19
Nodes (9): Dictionary, IReadOnlyList, ComparisonTypeCatalog, ComparisonTypeMetadata, UnitOption, Fact, InlineData, Theory (+1 more)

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
Cohesion: 0.25
Nodes (5): MauiApplication, MauiApp, MauiProgram, MauiApp, MainApplication

### Community 91 - "Proposal"
Cohesion: 0.25
Nodes (7): Capabilities, Impact, Modified Capabilities, New Capabilities, Proposal, What Changes, Why

## Knowledge Gaps
- **405 isolated node(s):** `BrandTitle`, `ThemeButtonText`, `ThemeAccessibilityLabel`, `ToggleThemeCommand`, `ClearAllCommand` (+400 more)
  These have ≤1 connection - possible missing edges or undocumented components.
- **7 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `AppiumSessionFixture` connect `AppiumSessionFixture` to `ComparisonTypeCatalog.cs`?**
  _High betweenness centrality (0.052) - this node is a cross-community bridge._
- **Why does `ComparatorSession` connect `ComparatorSession` to `Proposal`, `ProductCardViewModelTests`, `DecimalInputHelper`, `PaperMode`, `Tasks`, `Proposal`, `MaoDeVaca.Application.Abstractions`?**
  _High betweenness centrality (0.049) - this node is a cross-community bridge._
- **Why does `MaoDeVaca.Domain.Enums` connect `Mão de Vaca (genovalv.iamstingy)` to `MaoDeVaca.App`, `ProductCardViewModelTests`, `PaperMode`, `Tasks`, `Proposal`, `MaoDeVaca.Application.Abstractions`, `MaoDeVaca.Domain`?**
  _High betweenness centrality (0.049) - this node is a cross-community bridge._
- **What connects `BrandTitle`, `ThemeButtonText`, `ThemeAccessibilityLabel` to the rest of the system?**
  _405 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Mão de Vaca (genovalv.iamstingy) — Instruções para Agentes de IA` be split into smaller, more focused modules?**
  _Cohesion score 0.06451612903225806 - nodes in this community are weakly interconnected._
- **Should `MaoDeVaca.UnitTests.csproj` be split into smaller, more focused modules?**
  _Cohesion score 0.0627177700348432 - nodes in this community are weakly interconnected._
- **Should `MaoDeVaca.App` be split into smaller, more focused modules?**
  _Cohesion score 0.09154437456324249 - nodes in this community are weakly interconnected._