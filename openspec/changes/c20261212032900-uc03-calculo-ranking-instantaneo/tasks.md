# Tasks

## 0. Branch

- [x] 0.1 Atualizar `develop` com `origin/develop` e criar worktree em `worktrees/uc03-calculo-ranking-instantaneo` na branch `feature/uc03-calculo-ranking-instantaneo`

## 1. Motor de Cálculo e Ranking no Domínio (TDD)

- [x] 1.1 Escrever testes unitários TDD (Red) para `DecimalInputHelper`, `CostFormatter`, `MeasureCostRule` (`Peso`, `Liquido`, `Unidade`, `Comprimento`), `ComparisonEngine` (RN01, RN02, RN04–RN09) e compatibilidade de tipos
- [x] 1.2 Implementar regras de cálculo, formatação pt-BR independente de locale e `ComparisonEngine` em `MaoDeVaca.Domain` até 100% dos testes de domínio passarem

## 2. Aplicação, Presentation MVVM e UI MAUI (TDD)

- [x] 2.1 Escrever testes unitários TDD (Red) para `ComparatorSession.Result` e `ProductCardViewModel` (`PositionText`, `PrimaryCostText`, `SecondaryCostText`, `VerdictText`, `IsWinner`, `IsReady`)
- [x] 2.2 Integrar `ComparisonEngine` em `ComparatorSession` e ViewModels e atualizar `ProductCardView.xaml` com rodapé de resultado e `AutomationId`s (`CardPosition_{Index}`, `CardPrimaryCost_{Index}`, `CardSecondaryCost_{Index}`, `CardVerdict_{Index}`, `CardHint_{Index}`), confirmando 100% dos testes unitários no container Docker

## 3. Build Android e Testes E2E (UC03)

- [x] 3.1 Compilar APK `net11.0-android37` (`android-arm64`) no container `maodevaca-android-build`
- [x] 3.2 Adicionar `PriceComparisonRankingE2ETests.cs` em `MaoDeVaca.E2ETests` e validar compilação limpa sem erros/avisos
- [ ] 3.3 Executar suíte E2E contra `android-emulator` (registrar resultado ou bloqueio `/dev/kvm` do host se aplicável) _(bloqueado no ambiente atual: Docker Desktop WSL2 sem `/dev/kvm`; Appium 3.9.1 responde `ready: true`, mas emulador Android não inicia AVD x86_64 sem KVM nem arm64 em host x86_64)_

## 4. Pré-PR e Fechamento

- [x] 4.1 Atualizar `README.md`, `AGENTS.md` e registrar achados no `MemoryGraph`
- [x] 4.2 Executar `git fetch`, `git merge origin/develop` e re-executar testes unitários e build Android/E2E
- [x] 4.3 Executar `git commit`, `git push`, criar/aceitar PR para `develop`, arquivar change no OpenSpec e remover worktree
