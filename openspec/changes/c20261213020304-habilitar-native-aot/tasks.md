# Tasks — Habilitar Native AOT (`c20261213020304-habilitar-native-aot`)

> **Regra:** Todo `git commit`, `git push` e criação de PR exige autorização explícita (`sim`) do usuário.

## 0. Branch

- [ ] 0.1 Criar worktree `worktrees/c20261213020304-habilitar-native-aot` na branch `feature/habilitar-native-aot` a partir de `develop` (ou `feature/novo-design-comparar` caso o PR #13 ainda não esteja mergeado) e validar com `git worktree list`

---

## 1. Configuração de Native AOT nos `.csproj` e Docker

- [ ] 1.1 Adicionar `<IsAotCompatible>true</IsAotCompatible>` em `Domain`, `Application`, `Infrastructure` e `Presentation`, e `<PublishAot Condition="'$(Configuration)' == 'Release'">true</PublishAot>` em `src/MaoDeVaca.App/MaoDeVaca.App.csproj`
- [ ] 1.2 Verificar se a imagem Docker (`Dockerfile`) possui NDK/dependências necessárias para `dotnet publish` Native AOT em `android-arm64` e `android-x64`; ajustar `Dockerfile` e reconstruir `docker compose build` se necessário
- [ ] 1.3 Corrigir eventuais warnings ou erros de AOT/trimming reportados durante `dotnet publish`
- [ ] 1.4 **Commit + push do grupo 1** (somente após autorização explícita)

---

## 2. Validação de Build, Unitários e E2E com APK Native AOT

- [ ] 2.1 Gerar APK `android-arm64` e `android-x64` com `dotnet publish -f net11.0-android37 -c Release -p:AndroidPackageFormat=apk` em Docker
- [ ] 2.2 Executar `MaoDeVaca.UnitTests` em Docker (`dotnet test tests/MaoDeVaca.UnitTests/MaoDeVaca.UnitTests.csproj`)
- [ ] 2.3 Instalar o APK `android-x64` Native AOT no `android-emulator` e executar toda a suíte `MaoDeVaca.E2ETests`
- [ ] 2.4 **Commit + push do grupo 2** (somente após autorização explícita)

---

## 3. Pré-PR e Final (PR)

- [ ] 3.1 Atualizar `AGENTS.md` e `README.md` com o comando `dotnet publish` Native AOT e registrar decisões/achados no `MemoryGraph`
- [ ] 3.2 Executar `git fetch` e `git merge origin/develop` na branch `feature/habilitar-native-aot`, resolver eventuais conflitos e re-executar os testes
- [ ] 3.3 **Commit final + push + criar PR** de `feature/habilitar-native-aot` para `develop` (somente após autorização explícita)
