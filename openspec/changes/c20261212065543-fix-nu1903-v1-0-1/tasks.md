# Tasks

Cada `git commit`, `git push`, PR, merge, tag e release exige `sim` explícito.

## 0. Branch

- [x] 0.1 Mover os artefatos desta change para o worktree `worktrees/fix-nu1903-v1-0-1` na branch `feature/fix-nu1903-v1-0-1` (já criada a partir de `develop`) e voltar o checkout principal para `develop`; verificar com `git worktree list` e `git status`

## 1. Correção da dependência

- [x] 1.1 Adicionar em `tests/MaoDeVaca.UnitTests` um teste que exige `sqlite_version()` `>= 3.50.2`; verificar que o teste falha antes da correção
- [x] 1.2 Adicionar `SQLitePCLRaw.lib.e_sqlite3` e `SQLitePCLRaw.lib.e_sqlite3.android` `2.1.14` em `MaoDeVaca.Infrastructure.csproj`; verificar que todos os testes unitários passam em Docker
- [x] 1.3 Executar `dotnet list <projeto> package --vulnerable --include-transitive` em todos os projetos; verificar zero vulnerabilidades
- [x] 1.4 `git commit` e `git push` do grupo, com autorização

## 2. Versão 1.0.1

- [x] 2.1 Atualizar `ApplicationDisplayVersion` para `1.0.1` e `ApplicationVersion` para `2`; verificar no APK com `aapt2 dump badging`
- [x] 2.2 Atualizar `CHANGELOG.md` e `README.md`; verificar que os textos citam apenas verificações executadas
- [x] 2.3 Executar em Docker os testes unitários, o build E2E e o build do APK Release `android-arm64`; verificar 0 falhas, 0 erros e nenhum `NU1903`
- [ ] 2.4 Instalar o APK em um celular Android e conferir persistência após reiniciar o app; se não houver celular, registrar a ausência no `CHANGELOG.md`
- [x] 2.5 `git commit` e `git push` do grupo, com autorização

## 3. Pré-PR e PR

- [x] 3.1 Atualizar `AGENTS.md` se necessário e registrar problema e solução no `MemoryGraph`; verificar com `memorygraph search`
- [x] 3.2 Executar `git fetch` e `git merge origin/develop` e repetir os testes; verificar resultado verde
- [x] 3.3 Fazer `git commit` final, `git push` e criar PR `feature/fix-nu1903-v1-0-1` → `develop`, com autorização

## Workflow follow-up

- Fazer merge do PR em `develop`, arquivar a change e remover o worktree.
- Abrir e fazer merge do PR `develop` → `main`.
- Criar a tag e a GitHub Release `v1.0.1`.
