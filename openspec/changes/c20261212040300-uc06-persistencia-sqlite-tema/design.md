# Design

## Context

Veja `proposal.md`. `IStateRepository` já existe em `MaoDeVaca.Application`, mas atualmente usa `InMemoryStateRepository`. UC06 implementa `SqliteStateRepository` usando `sqlite-net-pcl`, integra `PaperMode` e `ThemeMode` na persistência e aplica `UserAppTheme` no MAUI.

## Goals / Non-Goals

**Goals:**
- Implementar `SqliteStateRepository` com `SQLiteConnection` (`sqlite-net-pcl`) usando entidades planas (`AppSettingsRecord`, `ProductCardRecord`) com `[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]` para compatibilidade com linker/AOT do Release Android.
- Sanitizar dados carregados garantindo invariantes do domínio (2..20 cartões, `PriceCents >= 0`, unidade válida, `Layers` 1 ou 2).
- Sincronizar `Application.Current.UserAppTheme` com `IComparatorSession.ThemeMode`.

**Non-Goals:**
- Sincronização em nuvem ou histórico de compras passadas (fora do escopo MVP).

## Decisions

1. **Entidades SQLite Tipadas (`sqlite-net-pcl`):**
   - `AppSettingsRecord` (PK fixa `Id = 1`, `ComparisonType`, `PaperMode`, `ThemeMode`) e `ProductCardRecord` (`OrderIndex`, `CardId`, `PriceCents`, `Qty`, `Unit`, `Rolls`, `Meters`, `Layers`).
   - Escrita transacional em `RunInTransaction` ao salvar cartões para evitar estado parcial.
2. **Injeção de Dependência:**
   - `AddInfrastructure(string? sqliteDatabasePath = null)`: registra `SqliteStateRepository` quando `sqliteDatabasePath` é fornecido (caso do `MauiProgram.cs`), mantendo fallback `InMemoryStateRepository` para cenários sem caminho de arquivo.
3. **Plano Macro E2E (UC06):**
   - Abrir app -> selecionar `Líquido` -> preencher `Produto A` (`590` -> `5,90`, `2`, `L`) -> tocar `ThemeToggleButton` -> executar `RestartApp()` (`TerminateApp` + `ActivateApp`) -> validar `PriceEntry_0` (`5,90`), `QtyEntry_0` (`2`), `Líquido` ativo e `ThemeToggleButton` indicando tema escuro ativo.
4. **Plano Submacro TDD (UC06):**
   - Red: testes de `SqliteStateRepository` com arquivo temporário (CRUD, transações, sanitização), `ComparatorSession` persistindo `PaperMode`, `ThemeMode` e `Cards`, e `ComparatorViewModel.ToggleThemeCommand`.
   - Green: implementar `SqliteStateRepository`, atualizar `IStateRepository`/`ComparatorSession`, `ComparatorViewModel`, `MainPage.xaml`, `MauiProgram.cs` e `App.xaml.cs`.

## Risks / Trade-offs

- [`illink` / Native AOT podar construtores ou propriedades das entidades `sqlite-net-pcl` em `Release`] → Anotar entidades com `[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]` e validar compilação Release APK (`net11.0-android37`).
