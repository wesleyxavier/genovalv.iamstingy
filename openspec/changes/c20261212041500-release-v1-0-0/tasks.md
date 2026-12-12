# Tasks

## 0. Branch

- [x] 0.1 Atualizar `develop` com `origin/develop` e criar worktree em `worktrees/release-v1-0-0` na branch `feature/release-v1-0-0`

## 1. Preparação da Release v1.0.0

- [x] 1.1 Atualizar `ApplicationDisplayVersion` para `1.0.0` em `src/MaoDeVaca.App/MaoDeVaca.App.csproj`
- [x] 1.2 Criar `CHANGELOG.md` e atualizar `README.md` com resumo da versão `1.0.0` e estado real das verificações
- [x] 1.3 Re-executar suíte completa de testes unitários (`MaoDeVaca.UnitTests`), build E2E (`MaoDeVaca.E2ETests`) e build APK Release (`net11.0-android37`, `android-arm64`) no container `maodevaca-android-build`

## 2. Fechamento, PR para `main` e Tag `v1.0.0`

- [x] 2.1 Registrar resumo da release no `MemoryGraph` e abrir/aceitar PR `feature/release-v1-0-0` → `develop`
- [x] 2.2 Arquivar change `c20261212041500-release-v1-0-0` em `develop`, remover worktree e atualizar `develop`
- [x] 2.3 Abrir/aceitar PR `develop` → `main`, criar GitHub Release `v1.0.0` e deixar `develop` local limpa e atualizada
