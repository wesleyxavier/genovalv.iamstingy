# Tasks

Cada `git commit`, `git push`, PR, merge, tag e release exige `sim` explícito.

## 0. Branch

- [x] 0.1 Criar o worktree `worktrees/fix-crash-preco-v1-0-2` na branch `feature/fix-crash-preco-v1-0-2`, a partir de `develop`; verificar com `git worktree list`

## 1. Correção do crash

- [x] 1.1 Adicionar teste E2E que digita `8`, `3`, `3` no `Preço` por eventos de tecla e exige `8,33`; verificar que o teste falha na `1.0.1`
- [x] 1.2 Desligar o `EmojiCompat` nos `Entry` numéricos e mover o cursor do `Preço` para o fim; verificar que o teste 1.1 passa
- [x] 1.3 Digitar em `Quantidade`, `Rolos` e `Metros por rolo` pelo teclado na tela; verificar que o app permanece aberto
- [x] 1.4 `git commit` e `git push` do grupo, com autorização

## 2. Suíte E2E

- [x] 2.1 Buscar elementos por `resource-id` e desligar o paralelismo do xUnit; verificar que a sessão Appium abre em todas as classes
- [x] 2.2 Rolar até o elemento antes de ler e limpar os dados do app antes de cada teste; verificar 14/14 aprovados
- [x] 2.3 Documentar em `AGENTS.md` e `README.md` como rodar o E2E (APK `android-x64`, `APK_PATH` no emulador, `kvm-init`); verificar executando o comando documentado
- [x] 2.4 `git commit` e `git push` do grupo, com autorização

## 3. Versão 1.0.2

- [x] 3.1 Atualizar `ApplicationDisplayVersion` para `1.0.2` e `ApplicationVersion` para `3`; verificar com `aapt2 dump badging`
- [x] 3.2 Atualizar `CHANGELOG.md` com o crash, as versões afetadas e apenas verificações executadas
- [x] 3.3 Executar em Docker testes unitários, APK Release `arm64` e `x64`, `dotnet list package --vulnerable` e E2E; verificar 0 falhas
- [x] 3.4 `git commit` e `git push` do grupo, com autorização

## 4. Pré-PR e PR

- [x] 4.1 Registrar problema e solução no `MemoryGraph`; verificar com `memorygraph search`
- [x] 4.2 Executar `git fetch` e `git merge origin/develop` e repetir os testes; verificar resultado verde
- [ ] 4.3 Fazer `git commit` final, `git push` e criar PR → `develop`, com autorização

## Workflow follow-up

- Fazer merge do PR, arquivar a change e remover o worktree.
- Abrir e fazer merge do PR `develop` → `main`; criar a tag e a GitHub Release `v1.0.2`.
- Decidir se as releases `v1.0.0` e `v1.0.1` recebem aviso sobre o crash.
