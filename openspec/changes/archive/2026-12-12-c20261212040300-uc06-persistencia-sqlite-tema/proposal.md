# Proposal

## Why

O aplicativo Mão de Vaca é offline-first e precisa persistir o estado da comparação (`tipo`, `modo do papel`, `cartões`) e a preferência de tema (`Claro`/`Escuro`) em banco SQLite local (`sqlite-net-pcl`), restaurando os dados ao reabrir o app sem perder o trabalho do usuário no supermercado.

## What Changes

- Adicionar pacote `sqlite-net-pcl` em `MaoDeVaca.Infrastructure` e implementar `SqliteStateRepository` (compatível com trimmer/Native AOT via preservação explícita de membros das entidades SQLite).
- Estender `IStateRepository` e `IComparatorSession`/`ComparatorSession` para persistir e restaurar `PaperMode`, `ComparisonType`, `AppThemeMode` e `Cards` com sanitização segura de dados inválidos (garantindo entre 2 e 20 cartões, `Layers` 1 ou 2 e unidade válida para o tipo).
- Adicionar `ToggleTheme()` / `SetThemeMode(AppThemeMode)` em `ComparatorSession` e `ToggleThemeCommand` / `IsDarkTheme` em `ComparatorViewModel`.
- Configurar `MauiProgram.cs` para registrar `SqliteStateRepository` apontando para `FileSystem.AppDataDirectory/maodevaca.db3`, sincronizar `UserAppTheme` em `App.xaml.cs` e adicionar botão de tema (`ThemeToggleButton`) em `MainPage.xaml`.
- Cobrir 100% via TDD em `MaoDeVaca.UnitTests` (incluindo testes reais contra SQLite em arquivo temporário) e adicionar `PersistenceAndThemeE2ETests.cs` em `MaoDeVaca.E2ETests`.

## Capabilities

### New Capabilities
- `offline-persistence-and-theme`: Persistência offline em SQLite (`sqlite-net-pcl`), sanitização na restauração e alternância persistida de tema claro/escuro.

### Modified Capabilities
<!-- Nenhuma capability existente modificada. -->

## Impact

- `src/MaoDeVaca.Application`, `src/MaoDeVaca.Infrastructure`, `src/MaoDeVaca.Presentation`, `src/MaoDeVaca.App`.
- `tests/MaoDeVaca.UnitTests` e `tests/MaoDeVaca.E2ETests`.
