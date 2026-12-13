# ⛔ REGRA ABSOLUTA DE TRIAGEM E DESENVOLVIMENTO

**NUNCA dê `commit`, `push` ou `PR` sem autorização explícita do usuário.**
**NUNCA implemente código ser criar fluxo do spec.**
**NUNCA decida por conta própria, sempre pergunte se nbão houve decisão explicita da minha parte antes de implementar, mesmo que seja para corrigir um erro ou falha de entendimento meu.**

## Delegation Rule (For Parent Agent)

Always pass the absolute path of the current repository in `workspace_path` when calling `delegate_local_executor or agent-minimal-executor`.

Sempre que for executar em um workspace filho, use um subagente para delegar a execução, passando o caminho absoluto do repositório atual em `workspace_path`. Isso garante que o subagente tenha contexto completo do ambiente e das dependências necessárias para a execução correta das tarefas
usando no gemini o comando `agent-minimal-executor`, já no claude use `delegate_local_executor` com sonnet 5.5 effort medium.

## Mão de Vaca (genovalv.iamstingy) — Instruções para Agentes de IA

> Documentação para humanos: [README.md](README.md).
> Campos "A definir" devem ser preenchidos pelo dono do projeto. Não invente valores.

## Propósito
App mobile offline-first que mostra em segundos qual produto compensa mais no corredor do mercado (peso, líquido, unidade, papel higiênico). Sem internet, login ou cadastro.

## Stack
- .NET 11 + .NET MAUI, Native AOT
- Android: targetSdk API 37 (`net11.0-android37`), minSdk API 24
- iOS: requer macOS (fora do container)
- Persistência: SQLite via `sqlite-net-pcl`
- Build Android: Docker (`mcr.microsoft.com/dotnet/sdk:11.0` + Microsoft OpenJDK 25 + workload `maui-android`)

## Comandos
| Ação | Comando |
| ---- | ------- |
| Imagem | `docker compose build` |
| Build APK (Native AOT) | `docker compose run --rm -e USER=root -e LOGNAME=root android-build bash -c "dotnet publish src/MaoDeVaca.App/MaoDeVaca.App.csproj -f net11.0-android37 -c Release -r android-arm64 -p:AndroidPackageFormat=apk"` |
| Testes Unit | `docker compose run --rm -e USER=root -e LOGNAME=root android-build bash -c "dotnet test tests/MaoDeVaca.UnitTests/MaoDeVaca.UnitTests.csproj"` |
| Testes E2E | ver "Como rodar o E2E" |

## Como rodar o E2E
```bash
docker compose -f ../../../../../docker-composes/AndroidEmulator/docker-compose.yml up -d
docker compose run --rm -e USER=root -e LOGNAME=root android-build bash -c "dotnet publish src/MaoDeVaca.App/MaoDeVaca.App.csproj -f net11.0-android37 -c Release -r android-x64 -p:AndroidPackageFormat=apk"
docker cp src/MaoDeVaca.App/bin/Release/net11.0-android37/android-x64/publish/com.genovalv.maodevaca-Signed.apk android-emulator:/tmp/maodevaca.apk
docker exec android-emulator adb uninstall com.genovalv.maodevaca
docker run --rm --network androidemulator_default -v "${PWD}:/src" -v maodevaca-nuget:/root/.nuget/packages maodevaca-android-build dotnet test tests/MaoDeVaca.E2ETests/MaoDeVaca.E2ETests.csproj
```
- Espere o Android terminar o boot (tela inicial em `http://localhost:6080`).
- O `adb uninstall` falha quando o app não está instalado; ignore o erro.
- A assinatura de debug muda a cada container, por isso a desinstalação.
- Os comandos valem no checkout principal. Num worktree, ajuste o `-f` e use `docker compose -p genovalviamstingy run` para reaproveitar o volume do Android SDK.

## Regras de operação
1. **Regra Zero:** nunca presuma. Requisito ambíguo vira pergunta curta ao usuário.
2. **Autorização:** nunca `commit`, `push` ou criar PR sem "sim" explícito do usuário na conversa.
3. **Nunca sobrescreva** arquivo existente sem perguntar.
4. **Docker:** todo build/teste Android roda em container; nada de toolchain local (JDK/Android SDK).
5. **graphify:** com `graphify-out/graph.json` presente, consulte `graphify query "<pergunta>"` antes de varrer arquivos. Após alterar código, rode `graphify update .`.

## Fluxo de especificação
OpenSpec (`openspec/`), artefatos em pt-BR. Proposta → aprovação → apply → archive.

## Convenções
- Change: `c<YYYYMMDDhhmmss>-<kebab-name>`
- Branch: `feature/<name>` (sem prefixo `c`/timestamp)
- PR target: `develop`
- Conventional Commits

## Restrições
- Offline: cálculo e OCR no aparelho, zero requisição de rede.
- Cálculo com aritmética decimal exata; arredondar só na exibição (RN09).
- Fotos processadas em memória e descartadas.
