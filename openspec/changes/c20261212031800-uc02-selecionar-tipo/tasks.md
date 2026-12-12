# Tasks

## 0. Branch

- [x] 0.1 Atualizar `develop` com `origin/develop` e criar worktree em `worktrees/uc02-selecionar-tipo` na branch `feature/uc02-selecionar-tipo`

## 1. Domínio e Aplicação (TDD)

- [x] 1.1 Escrever testes unitários TDD (Red) para `UnitOption`, `ComparisonTypeCatalog` (5 tipos, rótulos, unidades e unidade padrão) e `ComparatorSession.SetType` / `UpdateCard`
- [x] 1.2 Implementar `UnitOption`, `ComparisonTypeMetadata`, `ComparisonTypeCatalog` em `MaoDeVaca.Domain` e estender `IComparatorSession`/`ComparatorSession` em `MaoDeVaca.Application` até 100% dos testes passarem

## 2. Presentation MVVM e UI MAUI (TDD)

- [x] 2.1 Escrever testes unitários TDD (Red) para `ComparatorViewModel` (`TypeOptions`, `SelectTypeCommand`) e `ProductCardViewModel` (`IsPaper`, `ShowUnitSelector`, `UnitOptions`, `SelectUnitCommand`, `PriceText`, `Qty`, `Rolls`, `Meters`)
- [x] 2.2 Implementar ViewModels em `MaoDeVaca.Presentation` e atualizar `MainPage.xaml` / `ProductCardView.xaml` com barra de tipos, campos de entrada e `AutomationId`s (`TypeButton_{Type}`, `PriceEntry_{Index}`, `QtyEntry_{Index}`, `UnitChip_{Index}_{Unit}`, `RollsEntry_{Index}`, `MetersEntry_{Index}`), confirmando 100% dos testes unitários no container Docker

## 3. Build Android e Testes E2E (UC02)

- [x] 3.1 Compilar APK `net11.0-android37` (`android-arm64`) no container `maodevaca-android-build`
- [x] 3.2 Adicionar `TypeSelectionE2ETests.cs` em `MaoDeVaca.E2ETests` e validar compilação limpa sem erros/avisos
- [ ] 3.3 Executar suíte E2E contra `android-emulator` (registrar resultado ou bloqueio `/dev/kvm` do host se aplicável) _(bloqueado no ambiente atual: Docker Desktop WSL2 sem `/dev/kvm`; Appium 3.9.1 responde `ready: true`, mas emulador Android não inicia AVD x86_64 sem KVM nem arm64 em host x86_64)_

## 4. Pré-PR e Fechamento

- [x] 4.1 Atualizar `README.md`, `AGENTS.md` e registrar achados no `MemoryGraph`
- [x] 4.2 Executar `git fetch`, `git merge origin/develop` e re-executar testes unitários e build Android/E2E
- [x] 4.3 Executar `git commit`, `git push`, criar/aceitar PR para `develop`, arquivar change no OpenSpec e remover worktree
