# Tasks

## 0. Branch

- [x] 0.1 Atualizar `develop` com `origin/develop` e criar worktree em `worktrees/uc01-gerenciar-cartoes` na branch `feature/uc01-gerenciar-cartoes` (verificado via `git worktree list`)

## 1. Scaffold Clean Architecture e TDD de Domínio/Aplicação

- [x] 1.1 Criar `MaoDeVaca.sln` e projetos `MaoDeVaca.Domain`, `MaoDeVaca.Application`, `MaoDeVaca.Infrastructure`, `MaoDeVaca.App`, `MaoDeVaca.UnitTests` e `MaoDeVaca.E2ETests` e verificar `dotnet restore` no container `maodevaca-android-build`
- [x] 1.2 Escrever testes unitários TDD (Red) em `MaoDeVaca.UnitTests` para limites (`MinCards = 2`, `MaxCards = 20`), rótulos (`Produto A..T`), inicialização, adição até 20 e remoção segura (>= índice 2)
- [x] 1.3 Implementar modelos/formatador em `MaoDeVaca.Domain`, `IComparatorSession`/`ComparatorSession` em `MaoDeVaca.Application` e registro DI em `MaoDeVaca.Infrastructure` até 100% dos testes de domínio/aplicação passarem

## 2. Interface MAUI MVVM (UC01) e Testes Unitários de ViewModel

- [x] 2.1 Escrever testes unitários TDD (Red) para `ComparatorViewModel` e `ProductCardViewModel` validando propriedades observáveis, `CanAdd`, `CanRemove` e rótulos `Produto A..T`
- [x] 2.2 Implementar UI MAUI (`MainPage`, `ProductCardView`, ViewModels com `CommunityToolkit.Mvvm` e `AutomationId`s para Appium) e confirmar 100% dos testes em `MaoDeVaca.UnitTests` com `dotnet test` no container Docker

## 3. Build Android e Testes E2E com Appium (UC01)

- [x] 3.1 Instalar dependências Android SDK no volume `android-sdk` e compilar APK `net11.0-android37` (`android-arm64`) no container `maodevaca-android-build`
- [x] 3.2 Validar e detalhar plano E2E em `MaoDeVaca.E2ETests` (`Appium.WebDriver`): abrir app, confirmar 2 cartões (`Produto A`, `Produto B`) sem remover, adicionar `Produto C` com remover visível, remover `Produto C` e verificar retorno a 2 cartões
- [ ] 3.3 Executar suíte E2E contra o container `android-emulator` (Appium + `e2e_arm64`), corrigir eventuais falhas e confirmar aprovação _(bloqueado no ambiente atual: Docker Desktop WSL2 sem `/dev/kvm`; Appium 3.9.1 responde `ready: true`, mas emulador Android não inicia AVD x86_64 sem KVM nem arm64 em host x86_64)_

## 4. Pré-PR e Fechamento

- [x] 4.1 Atualizar `README.md`, `AGENTS.md` e registrar decisão/achados no `MemoryGraph`
- [x] 4.2 Executar `git fetch`, `git merge origin/develop` na branch `feature/uc01-gerenciar-cartoes` e re-executar testes unitários e build Android/E2E
- [x] 4.3 Executar `git commit`, `git push`, abrir e aceitar PR para `develop`, arquivar change no OpenSpec e remover worktree `worktrees/uc01-gerenciar-cartoes`
