# Proposal

## Why

Todos os seis casos de uso da Fase 1 no .NET 11 MAUI (`UC01` a `UC06`) estão integrados na branch `develop` com 225 testes unitários aprovados e build APK Android Release validado. É necessário consolidar a versão `v1.0.0`, gerar o `CHANGELOG.md`, atualizar a documentação final e promover a release para `main`.

## What Changes

- Definir `ApplicationDisplayVersion` = `1.0.0` e `ApplicationVersion` = `1` em `src/MaoDeVaca.App/MaoDeVaca.App.csproj`.
- Criar `CHANGELOG.md` na raiz documentando a release `v1.0.0` (UC01–UC06, arquitetura Clean Architecture + MVVM, TDD xUnit e suíte Appium E2E).
- Atualizar `README.md` com o resumo das 6 capabilities e observação explícita sobre a execução E2E no container Docker.
- Executar verificação completa pós-edição (`MaoDeVaca.UnitTests`, `MaoDeVaca.E2ETests`, `MaoDeVaca.App` Release APK), abrir/aceitar PR `feature/release-v1-0-0` → `develop`, arquivar a change, abrir/aceitar PR `develop` → `main`, criar release `v1.0.0` no GitHub e manter `develop` limpa e sincronizada.

## Capabilities

### New Capabilities
<!-- Release sem alteração de requisitos comportamentais (skip_specs: true). -->

### Modified Capabilities
<!-- Nenhuma capability modificada. -->

## Impact

- `src/MaoDeVaca.App/MaoDeVaca.App.csproj`, `CHANGELOG.md`, `README.md`.
- Branches `develop`, `main` e tag/release `v1.0.0` no GitHub.
