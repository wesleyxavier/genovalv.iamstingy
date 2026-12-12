# Tasks

## 0. Branch

- [x] 0.1 Atualizar `develop` com `origin/develop` e criar worktree em `worktrees/uc06-persistencia-sqlite-tema` na branch `feature/uc06-persistencia-sqlite-tema`

## 1. Persistência SQLite e Tema no Domínio/Aplicação/Infra (TDD)

- [x] 1.1 Adicionar pacote `sqlite-net-pcl` em `MaoDeVaca.Infrastructure` e escrever testes unitários TDD (Red) para `SqliteStateRepository` (salvar, recarregar, sanitizar inválidos), `IStateRepository.LoadPaperMode/SavePaperMode` e `ComparatorSession.ToggleTheme`
- [x] 1.2 Implementar entidades SQLite AOT-safe, `SqliteStateRepository`, sanitização na `ComparatorSession` e registro em `DependencyInjection.AddInfrastructure(sqliteDatabasePath)` até 100% dos testes passarem

## 2. Presentation MVVM e UI MAUI (TDD)

- [x] 2.1 Escrever testes unitários TDD (Red) para `ComparatorViewModel` (`ThemeMode`, `IsDarkTheme`, `ThemeToggleAccessibilityLabel`, `ToggleThemeCommand`)
- [x] 2.2 Atualizar `ComparatorViewModel`, `MainPage.xaml` (`ThemeToggleButton`), `MauiProgram.cs` (`maodevaca.db3`) e `App.xaml.cs` (`UserAppTheme`), confirmando 100% dos testes unitários no container Docker

## 3. Build Android e Testes E2E (UC06)

- [x] 3.1 Compilar APK `net11.0-android37` (`android-arm64`) no container `maodevaca-android-build` validando `illink` com `sqlite-net-pcl`
- [x] 3.2 Adicionar `PersistenceAndThemeE2ETests.cs` em `MaoDeVaca.E2ETests` e validar compilação limpa sem erros/avisos
- [ ] 3.3 Executar suíte E2E contra `android-emulator` (registrar resultado ou bloqueio `/dev/kvm` do host se aplicável) _(bloqueado no ambiente atual: Docker Desktop WSL2 sem `/dev/kvm`; Appium 3.9.1 responde `ready: true`, mas emulador Android não inicia AVD x86_64 sem KVM nem arm64 em host x86_64)_

## 4. Pré-PR e Fechamento

- [x] 4.1 Atualizar `README.md`, `AGENTS.md` e registrar achados no `MemoryGraph`
- [x] 4.2 Executar `git fetch`, `git merge origin/develop` e re-executar testes unitários e build Android/E2E
- [x] 4.3 Executar `git commit`, `git push`, criar/aceitar PR para `develop`, arquivar change no OpenSpec e remover worktree
