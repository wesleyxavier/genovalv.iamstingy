# Tasks

## 0. Branch

- [x] 0.1 Atualizar `develop` com `origin/develop` e criar worktree em `worktrees/uc05-limpar-tudo-desfazer` na branch `feature/uc05-limpar-tudo-desfazer`

## 1. Snapshot, Temporizador e Sessão (TDD)

- [x] 1.1 Escrever testes unitários TDD (Red) em `MaoDeVaca.UnitTests` para `ClearAll`, `UndoClear`, `DismissUndo`, preservação de snapshot e expiração de 5 s com `IUndoTimer` falso
- [x] 1.2 Implementar `IUndoTimer` na `Application`, `SystemUndoTimer` na `Infrastructure` e `ClearAll`/`UndoClear`/`DismissUndo`/`UndoVisible` em `ComparatorSession` até 100% dos testes passarem

## 2. Presentation MVVM e UI MAUI (TDD)

- [x] 2.1 Escrever testes unitários TDD (Red) para `ComparatorViewModel` (`ClearAllCommand`, `UndoClearCommand`, `UndoVisible`)
- [x] 2.2 Atualizar `ComparatorViewModel` e `MainPage.xaml` com `Limpar Tudo` (`ClearAllButton`) e snackbar `Cartões limpos` + `Desfazer` (`UndoSnackbar`, `UndoClearButton`), confirmando 100% dos testes unitários no container Docker

## 3. Build Android e Testes E2E (UC05)

- [x] 3.1 Compilar APK `net11.0-android37` (`android-arm64`) no container `maodevaca-android-build`
- [x] 3.2 Adicionar `ClearAndUndoE2ETests.cs` em `MaoDeVaca.E2ETests` e validar compilação limpa sem erros/avisos
- [ ] 3.3 Executar suíte E2E contra `android-emulator` (registrar resultado ou bloqueio `/dev/kvm` do host se aplicável) _(bloqueado no ambiente atual: Docker Desktop WSL2 sem `/dev/kvm`; Appium 3.9.1 responde `ready: true`, mas emulador Android não inicia AVD x86_64 sem KVM nem arm64 em host x86_64)_

## 4. Pré-PR e Fechamento

- [x] 4.1 Atualizar `README.md`, `AGENTS.md` e registrar achados no `MemoryGraph`
- [x] 4.2 Executar `git fetch`, `git merge origin/develop` e re-executar testes unitários e build Android/E2E
- [x] 4.3 Executar `git commit`, `git push`, criar/aceitar PR para `develop`, arquivar change no OpenSpec e remover worktree
